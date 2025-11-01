namespace SoketMesajlasma.Models
{
    /// <summary>
    /// Ağ yapılandırma ayarlarını tutar
    /// </summary>
    public class NetworkConfig
    {
        public int DefaultPort { get; set; } = 9000;
        public int BufferSize { get; set; } = 4096;
        public int ConnectionTimeout { get; set; } = 30000; // ms
        public bool EnableLogging { get; set; } = true;
        public string DefaultHost { get; set; } = "localhost";
    }
}




