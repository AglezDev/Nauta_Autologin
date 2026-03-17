using System.ComponentModel;

namespace NautaAutoLogin.Services
{
    public interface IVpnService : INotifyPropertyChanged
    {
        bool IsVpnConnected { get; }
        string VpnStatus { get; }
        Task<bool> ConnectAsync(string serverAddress, string username, string password);
        Task<bool> DisconnectAsync();
        Task<bool> IsVpnAvailableAsync();
    }
}