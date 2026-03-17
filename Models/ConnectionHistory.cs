namespace NautaAutoLogin.Models
{
    public class ConnectionHistory
    {
        public string Username { get; set; } = string.Empty;
        public string TimeRemaining { get; set; } = string.Empty;
        public TimeSpan ConnectionDuration { get; set; } = TimeSpan.Zero;
        public DateTime ConnectionDate { get; set; } = DateTime.Now;
        public DateTime ConnectionTime { get; set; } = DateTime.Now;
        public DateTime? DisconnectionTime { get; set; } = null;
        public string Status { get; set; } = "En curso"; // "En curso", "Completado", "Error"
    }
}