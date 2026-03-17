using NautaAutoLogin.Models;

namespace NautaAutoLogin.Services
{
    public interface INetworkMonitorService
    {
        event EventHandler<string>? NetworkStatusChanged;
        event EventHandler<bool>? InternetConnectivityChanged;
        string GetCurrentNetwork();
        string CurrentNetwork { get; }
        bool IsConnectedToInternet { get; }
        void StartMonitoring();
        void StopMonitoring();
        bool IsMonitoring { get; }

        string UploadSpeed { get; }
        string DownloadSpeed { get; }

        Task<bool> PingAsync(string host, int timeout = 3000);
    }
}