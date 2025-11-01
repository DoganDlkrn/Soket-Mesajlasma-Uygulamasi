using System;

namespace SoketMesajlasma.Interfaces
{
    /// <summary>
    /// Loglama işlemleri için interface
    /// </summary>
    public interface ILogger
    {
        void LogInfo(string message);
        void LogWarning(string message);
        void LogError(string message, Exception? exception = null);
        void LogDebug(string message);
    }
}




