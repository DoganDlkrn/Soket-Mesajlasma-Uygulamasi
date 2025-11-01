using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using Avalonia.Threading;
using SoketMesajlasma.Models;
using SoketMesajlasma.Services;
using SoketMesajlasma.Interfaces;

namespace SoketMesajlasma.ViewModels
{
    /// <summary>
    /// Basit ve güvenilir ViewModel - ReactiveUI karmaşıklığı olmadan
    /// </summary>
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        private readonly INetworkService _networkService;
        private readonly ILogger _logger;
        private readonly NetworkConfig _config;
        
        private string _messageText = string.Empty;
        private string _statusText = "Bağlantı bekleniyor...";
        private bool _isConnected;
        private string _connectionMode = "Sunucu";
        private string _serverIp = "localhost";
        private int _serverPort = 9000;
        private bool _isServerMode = true;
        
        public ObservableCollection<ChatMessage> Messages { get; } = new();
        
        public string MessageText
        {
            get => _messageText;
            set => SetProperty(ref _messageText, value);
        }
        
        public string StatusText
        {
            get => _statusText;
            set => SetProperty(ref _statusText, value);
        }
        
        public bool IsConnected
        {
            get => _isConnected;
            set => SetProperty(ref _isConnected, value);
        }
        
        public string ConnectionMode
        {
            get => _connectionMode;
            set => SetProperty(ref _connectionMode, value);
        }
        
        public string ServerIp
        {
            get => _serverIp;
            set => SetProperty(ref _serverIp, value);
        }
        
        public int ServerPort
        {
            get => _serverPort;
            set => SetProperty(ref _serverPort, value);
        }
        
        public bool IsServerMode
        {
            get => _isServerMode;
            set
            {
                if (SetProperty(ref _isServerMode, value))
                {
                    ConnectionMode = value ? "Sunucu" : "İstemci";
                }
            }
        }
        
        public ICommand SendMessageCommand { get; }
        public ICommand ConnectCommand { get; }
        public ICommand DisconnectCommand { get; }
        
        public MainWindowViewModel()
        {
            _config = new NetworkConfig();
            _logger = new ConsoleLogger();
            
            var messageHandler = new UIMessageHandler(this);
            _networkService = new TcpNetworkService(messageHandler, _logger, _config);
            
            // Basit command'lar - thread sorunu YOK!
            SendMessageCommand = new RelayCommand(async () => await SendMessageAsync());
            ConnectCommand = new RelayCommand(async () => await ConnectAsync());
            DisconnectCommand = new RelayCommand(async () => await DisconnectAsync());
        }
        
        private async Task SendMessageAsync()
        {
            if (string.IsNullOrWhiteSpace(MessageText) || !IsConnected)
                return;
            
            var messageToSend = MessageText;
            MessageText = string.Empty;
            
            await _networkService.SendMessageAsync(messageToSend);
            
            // UI thread'de mesaj ekle
            await DispatchToUIThread(() =>
            {
                Messages.Add(new ChatMessage
                {
                    Content = messageToSend,
                    Sender = "Siz",
                    Timestamp = DateTime.Now,
                    IsOwnMessage = true
                });
            });
        }
        
        private async Task ConnectAsync()
        {
            try
            {
                await DispatchToUIThread(() => StatusText = "Bağlanıyor...");
                
                // Network işlemleri
                if (IsServerMode)
                {
                    await _networkService.StartServerAsync(ServerPort);
                }
                else
                {
                    await _networkService.ConnectAsClientAsync(ServerIp, ServerPort);
                }
                
                // Başarılı - UI'yı güncelle
                await DispatchToUIThread(() =>
                {
                    IsConnected = true;
                    StatusText = $"✅ Bağlı ({ConnectionMode})";
                    
                    Messages.Add(new ChatMessage
                    {
                        Content = $"{ConnectionMode} olarak bağlandı",
                        Sender = "Sistem",
                        Type = MessageType.System
                    });
                });
            }
            catch (Exception ex)
            {
                await DispatchToUIThread(() =>
                {
                    StatusText = $"❌ Hata: {ex.Message}";
                });
                _logger.LogError("Bağlantı hatası", ex);
            }
        }
        
        private async Task DisconnectAsync()
        {
            try
            {
                await _networkService.DisconnectAsync();
                
                await DispatchToUIThread(() =>
                {
                    IsConnected = false;
                    StatusText = "Bağlantı kesildi";
                    
                    Messages.Add(new ChatMessage
                    {
                        Content = "Bağlantı kesildi",
                        Sender = "Sistem",
                        Type = MessageType.System
                    });
                });
            }
            catch (Exception ex)
            {
                _logger.LogError("Bağlantı kesme hatası", ex);
            }
        }
        
        public void OnMessageReceived(string message, string sender)
        {
            DispatchToUIThreadSync(() =>
            {
                Messages.Add(new ChatMessage
                {
                    Content = message,
                    Sender = sender,
                    Timestamp = DateTime.Now,
                    IsOwnMessage = false
                });
            });
        }
        
        public void OnStatusChanged(string status)
        {
            DispatchToUIThreadSync(() =>
            {
                StatusText = status;
            });
        }
        
        // UI thread'e güvenli async dispatch
        private async Task DispatchToUIThread(Action action)
        {
            if (Dispatcher.UIThread.CheckAccess())
            {
                action();
            }
            else
            {
                await Dispatcher.UIThread.InvokeAsync(action);
            }
        }
        
        // UI thread'e güvenli sync dispatch (callback'ler için)
        private void DispatchToUIThreadSync(Action action)
        {
            if (Dispatcher.UIThread.CheckAccess())
            {
                action();
            }
            else
            {
                Dispatcher.UIThread.Post(action);
            }
        }
        
        // INotifyPropertyChanged implementation
        public event PropertyChangedEventHandler? PropertyChanged;
        
        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (Equals(field, value)) return false;
            
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
        
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            // MUTLAKA UI thread'de raise et!
            if (Dispatcher.UIThread.CheckAccess())
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
            else
            {
                Dispatcher.UIThread.Post(() =>
                {
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
                });
            }
        }
    }
    
    /// <summary>
    /// Basit RelayCommand implementasyonu
    /// </summary>
    public class RelayCommand : ICommand
    {
        private readonly Func<Task> _execute;
        private bool _isExecuting;
        
        public RelayCommand(Func<Task> execute)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
        }
        
        public event EventHandler? CanExecuteChanged;
        
        public bool CanExecute(object? parameter)
        {
            return !_isExecuting;
        }
        
        public async void Execute(object? parameter)
        {
            if (_isExecuting) return;
            
            _isExecuting = true;
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
            
            try
            {
                await _execute();
            }
            finally
            {
                _isExecuting = false;
                CanExecuteChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }
    
    /// <summary>
    /// UI için özel message handler
    /// </summary>
    public class UIMessageHandler : IMessageHandler
    {
        private readonly MainWindowViewModel _viewModel;
        
        public UIMessageHandler(MainWindowViewModel viewModel)
        {
            _viewModel = viewModel;
        }
        
        public void OnMessageReceived(string message, string sender)
        {
            _viewModel.OnMessageReceived(message, sender);
        }
        
        public void OnMessageSent(string message)
        {
            // UI'da zaten gösteriyoruz
        }
        
        public void OnError(string error)
        {
            _viewModel.OnStatusChanged($"❌ {error}");
        }
        
        public void OnConnectionStatusChanged(bool isConnected, string info)
        {
            // Manuel yönetiliyor
        }
    }
}
