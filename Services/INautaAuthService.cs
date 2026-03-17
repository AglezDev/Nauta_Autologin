using NautaAutoLogin.Models;

namespace NautaAutoLogin.Services
{
    public interface INautaAuthService
    {
        Task<bool> ConnectAsync(string username, string password);
        Task<bool> DisconnectAsync();
        Task<string?> GetRemainingTimeAsync();
        Task<bool> IsConnectedAsync();
    }
}