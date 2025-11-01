using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using SoketMesajlasma.Interfaces;
using SoketMesajlasma.Models;

namespace SoketMesajlasma.Services
{
    /// <summary>
    /// TCP tabanlı ağ servisi implementasyonu
    /// </summary>
    public class TcpNetworkService : INetworkService
    {
        private readonly IMessageHandler _messageHandler;
        private readonly ILogger _logger;
        private readonly NetworkConfig _config;
        private TcpClient? _client;
        private TcpListener? _server;
        private NetworkStream? _stream;
        private CancellationTokenSource? _cancellationTokenSource;
        private bool _isServer;

        public bool IsConnected => _client?.Connected ?? false;

        public TcpNetworkService(IMessageHandler messageHandler, ILogger logger, NetworkConfig config)
        {
            _messageHandler = messageHandler ?? throw new ArgumentNullException(nameof(messageHandler));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _config = config ?? throw new ArgumentNullException(nameof(config));
        }

        public async Task StartServerAsync(int port)
        {
            try
            {
                _isServer = true;
                _server = new TcpListener(IPAddress.Any, port);
                _server.Start();
                
                var localIP = GetLocalIPAddress();
                _logger.LogInfo($"Sunucu başlatıldı: {localIP}:{port}");

                _client = await _server.AcceptTcpClientAsync();
                _stream = _client.GetStream();
                
                _logger.LogInfo("İstemci bağlantısı kabul edildi");

                _cancellationTokenSource = new CancellationTokenSource();
                _ = Task.Run(() => ReceiveMessagesAsync(_cancellationTokenSource.Token));
            }
            catch (Exception ex)
            {
                _messageHandler.OnError($"Sunucu başlatma hatası: {ex.Message}");
                _logger.LogError("Sunucu başlatma hatası", ex);
                throw;
            }
        }

        public async Task ConnectAsClientAsync(string host, int port)
        {
            try
            {
                _isServer = false;
                _logger.LogInfo($"Bağlantı denemesi: {host}:{port}");

                _client = new TcpClient();
                await _client.ConnectAsync(host, port);
                _stream = _client.GetStream();

                _logger.LogInfo($"Sunucuya bağlanıldı: {host}:{port}");

                _cancellationTokenSource = new CancellationTokenSource();
                _ = Task.Run(() => ReceiveMessagesAsync(_cancellationTokenSource.Token));
            }
            catch (Exception ex)
            {
                _messageHandler.OnError($"Bağlantı hatası: {ex.Message}");
                _logger.LogError("Bağlantı hatası", ex);
                throw;
            }
        }

        public async Task SendMessageAsync(string message)
        {
            if (_stream == null || !IsConnected)
            {
                _messageHandler.OnError("Bağlantı yok!");
                return;
            }

            try
            {
                var messageObj = new ChatMessage
                {
                    Content = message,
                    Sender = _isServer ? "Sunucu" : "İstemci",
                    Timestamp = DateTime.Now,
                    Type = MessageType.Text
                };

                var json = System.Text.Json.JsonSerializer.Serialize(messageObj);
                var data = Encoding.UTF8.GetBytes(json + "\n");
                
                await _stream.WriteAsync(data, 0, data.Length);
                await _stream.FlushAsync();
                
                _messageHandler.OnMessageSent(message);
                _logger.LogDebug($"Mesaj gönderildi: {message}");
            }
            catch (Exception ex)
            {
                _messageHandler.OnError($"Mesaj gönderme hatası: {ex.Message}");
                _logger.LogError("Mesaj gönderme hatası", ex);
            }
        }

        public async Task DisconnectAsync()
        {
            try
            {
                _logger.LogInfo("Bağlantı kapatılıyor...");
                
                _cancellationTokenSource?.Cancel();
                
                _stream?.Close();
                _client?.Close();
                _server?.Stop();

                _stream = null;
                _client = null;
                _server = null;

                _messageHandler.OnConnectionStatusChanged(false, "Bağlantı kapatıldı");
                _logger.LogInfo("Bağlantı başarıyla kapatıldı");
                
                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.LogError("Bağlantı kapatma hatası", ex);
            }
        }

        private async Task ReceiveMessagesAsync(CancellationToken cancellationToken)
        {
            var buffer = new byte[_config.BufferSize];
            var messageBuffer = new StringBuilder();

            try
            {
                while (!cancellationToken.IsCancellationRequested && _stream != null)
                {
                    var bytesRead = await _stream.ReadAsync(buffer, 0, buffer.Length, cancellationToken);
                    
                    if (bytesRead == 0)
                    {
                        _messageHandler.OnConnectionStatusChanged(false, 
                            _isServer ? "İstemci bağlantıyı kapattı" : "Sunucu bağlantıyı kapattı");
                        _logger.LogInfo("Bağlantı karşı tarafça kapatıldı");
                        break;
                    }

                    var receivedData = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    messageBuffer.Append(receivedData);

                    // Satır sonuna kadar bekle (\n ile ayrılmış mesajlar)
                    var messages = messageBuffer.ToString().Split('\n');
                    for (int i = 0; i < messages.Length - 1; i++)
                    {
                        if (!string.IsNullOrWhiteSpace(messages[i]))
                        {
                            ProcessReceivedMessage(messages[i]);
                        }
                    }
                    
                    // Son parça henüz tamamlanmamış olabilir
                    messageBuffer.Clear();
                    if (messages.Length > 0)
                    {
                        messageBuffer.Append(messages[messages.Length - 1]);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                _logger.LogInfo("Mesaj alma işlemi iptal edildi");
            }
            catch (Exception ex)
            {
                _messageHandler.OnError($"Mesaj alma hatası: {ex.Message}");
                _logger.LogError("Mesaj alma hatası", ex);
            }
            finally
            {
                await DisconnectAsync();
            }
        }

        private void ProcessReceivedMessage(string json)
        {
            try
            {
                var message = System.Text.Json.JsonSerializer.Deserialize<ChatMessage>(json);
                if (message != null)
                {
                    _messageHandler.OnMessageReceived(message.Content, message.Sender);
                }
            }
            catch
            {
                // Eski format için fallback (plain text)
                _messageHandler.OnMessageReceived(json, _isServer ? "İstemci" : "Sunucu");
            }
        }

        private string GetLocalIPAddress()
        {
            try
            {
                var host = Dns.GetHostEntry(Dns.GetHostName());
                foreach (var ip in host.AddressList)
                {
                    if (ip.AddressFamily == AddressFamily.InterNetwork)
                    {
                        return ip.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning($"IP adresi alınamadı: {ex.Message}");
            }
            
            return "localhost";
        }
    }
}




