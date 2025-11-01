using System;
using SoketMesajlasma.Interfaces;

namespace SoketMesajlasma.Services
{
    /// <summary>
    /// Console tabanlı mesaj işleyici
    /// </summary>
    public class ConsoleMessageHandler : IMessageHandler
    {
        private readonly ILogger _logger;
        private readonly object _lockObject = new object();

        public ConsoleMessageHandler(ILogger logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public void OnMessageReceived(string message, string sender)
        {
            lock (_lockObject)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"💬 {sender}: {message}");
                Console.ResetColor();
                Console.Write("Siz: ");
            }
            
            _logger.LogDebug($"Mesaj alındı: {sender} -> {message}");
        }

        public void OnMessageSent(string message)
        {
            _logger.LogDebug($"Mesaj gönderildi: {message}");
        }

        public void OnError(string error)
        {
            lock (_lockObject)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n❌ Hata: {error}");
                Console.ResetColor();
            }
            
            _logger.LogError(error);
        }

        public void OnConnectionStatusChanged(bool isConnected, string info)
        {
            lock (_lockObject)
            {
                if (isConnected)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"✅ {info}");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"⚠️  {info}");
                }
                Console.ResetColor();
            }
            
            _logger.LogInfo($"Bağlantı durumu değişti: {info}");
        }
    }
}




