using System;

namespace SoketMesajlasma.Models
{
    /// <summary>
    /// Chat mesajı modeli - UI için genişletilmiş
    /// </summary>
    public class ChatMessage
    {
        public string Content { get; set; } = string.Empty;
        public string Sender { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public MessageType Type { get; set; } = MessageType.Text;
        public bool IsOwnMessage { get; set; }
        public string AvatarInitials => GetInitials(Sender);
        public string TimeString => Timestamp.ToString("HH:mm");
        
        private string GetInitials(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "?";
            var parts = name.Split(' ');
            if (parts.Length >= 2)
                return $"{parts[0][0]}{parts[1][0]}".ToUpper();
            return name[0].ToString().ToUpper();
        }
        
        public override string ToString()
        {
            return $"[{TimeString}] {Sender}: {Content}";
        }
    }
    
    public enum MessageType
    {
        Text,
        System,
        Command
    }
}

