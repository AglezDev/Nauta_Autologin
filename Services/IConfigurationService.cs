using NautaAutoLogin.Models;

namespace NautaAutoLogin.Services
{
    public interface IConfigurationService
    {
        Task<Configuration> LoadConfigurationAsync();
        Task SaveConfigurationAsync(Configuration config);
        Task<bool> AddUserAsync(User user);
        Task<bool> RemoveUserAsync(string username);
        Task<bool> AddKnownNetworkAsync(Network network);
        Task<bool> RemoveKnownNetworkAsync(string ssid);
    }
}