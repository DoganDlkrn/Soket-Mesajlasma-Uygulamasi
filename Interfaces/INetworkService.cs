using System.Threading.Tasks;

namespace SoketMesajlasma.Interfaces
{
    /// <summary>
    /// Ağ işlemleri için interface
    /// </summary>
    public interface INetworkService
    {
        /// <summary>
        /// Sunucu başlatır
        /// </summary>
        Task StartServerAsync(int port);
        
        /// <summary>
        /// İstemci olarak bağlanır
        /// </summary>
        Task ConnectAsClientAsync(string host, int port);
        
        /// <summary>
        /// Mesaj gönderir
        /// </summary>
        Task SendMessageAsync(string message);
        
        /// <summary>
        /// Bağlantıyı kapatır
        /// </summary>
        Task DisconnectAsync();
        
        /// <summary>
        /// Bağlantı durumunu döndürür
        /// </summary>
        bool IsConnected { get; }
    }
}




