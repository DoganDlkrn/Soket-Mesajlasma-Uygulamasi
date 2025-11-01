using System;
using SoketMesajlasma.Interfaces;

namespace SoketMesajlasma.Services
{
    /// <summary>
    /// Console tabanlı logger implementasyonu
    /// </summary>
    public class ConsoleLogger : ILogger
    {
        private readonly object _lockObject = new object();
        
        public void LogInfo(string message)
        {
            Log("INFO", message, ConsoleColor.White);
        }

        public void LogWarning(string message)
        {
            Log("WARN", message, ConsoleColor.Yellow);
        }

        public void LogError(string message, Exception? exception = null)
        {
            var fullMessage = exception != null 
                ? $"{message}\nException: {exception.Message}\nStackTrace: {exception.StackTrace}"
                : message;
            Log("ERROR", fullMessage, ConsoleColor.Red);
        }

        public void LogDebug(string message)
        {
            Log("DEBUG", message, ConsoleColor.Gray);
        }

        private void Log(string level, string message, ConsoleColor color)
        {
            lock (_lockObject)
            {
                var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                Console.ForegroundColor = color;
                Console.WriteLine($"[{timestamp}] [{level}] {message}");
                Console.ResetColor();
            }
        }
    }
}




