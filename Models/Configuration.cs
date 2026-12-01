using System.Collections.ObjectModel;

namespace NautaAutoLogin.Models
{
    public class Configuration
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty; // En memoria; ConfigurationService la persiste cifrada.
        public bool RememberCredentials { get; set; } = false;
        public bool AutoConnect { get; set; } = false;
        public bool StartWithWindows { get; set; } = false;
        public bool DetectDisconnections { get; set; } = false;
        public bool UseVpn { get; set; } = false;
        public ObservableCollection<User> Users { get; set; } = new ObservableCollection<User>();
        public ObservableCollection<Network> KnownNetworks { get; set; } = new ObservableCollection<Network>();
    }
}
