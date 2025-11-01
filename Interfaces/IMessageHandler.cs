using System.Threading.Tasks;

namespace SoketMesajlasma.Interfaces
{
    /// <summary>
    /// Mesaj işleme operasyonları için interface
    /// </summary>
    public interface IMessageHandler
    {
        /// <summary>
        /// Gelen mesajı işler
        /// </summary>
        void OnMessageReceived(string message, string sender);
        
        /// <summary>
        /// Gönderilen mesajı işler
        /// </summary>
        void OnMessageSent(string message);
        
        /// <summary>
        /// Hata durumunu işler
        /// </summary>
        void OnError(string error);
        
        /// <summary>
        /// Bağlantı durumunu işler
        /// </summary>
        void OnConnectionStatusChanged(bool isConnected, string info);
    }
}




