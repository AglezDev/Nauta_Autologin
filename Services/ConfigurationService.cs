using System.Text.Json;
using NautaAutoLogin.Models;

namespace NautaAutoLogin.Services
{
    public class ConfigurationService : IConfigurationService
    {
        private readonly string _configPath = Path.Combine(FileSystem.AppDataDirectory, "config.json");
        private readonly string _usersPath = Path.Combine(FileSystem.AppDataDirectory, "users.json");
        private readonly string _networksPath = Path.Combine(FileSystem.AppDataDirectory, "networks.json");

        public async Task<Configuration> LoadConfigurationAsync()
        {
            var config = new Configuration();

            // Cargar configuración principal
            if (File.Exists(_configPath))
            {
                var configJson = await File.ReadAllTextAsync(_configPath);
                var savedConfig = JsonSerializer.Deserialize(configJson, AppJsonContext.Default.Configuration);
                if (savedConfig != null)
                {
                    config.Username = savedConfig.Username;
                    config.Password = savedConfig.Password;
                    config.RememberCredentials = savedConfig.RememberCredentials;
                    config.AutoConnect = savedConfig.AutoConnect;
                    config.StartWithWindows = savedConfig.StartWithWindows;
                    config.DetectDisconnections = savedConfig.DetectDisconnections;
                }
            }

            // Cargar usuarios
            if (File.Exists(_usersPath))
            {
                var usersJson = await File.ReadAllTextAsync(_usersPath);
                var users = JsonSerializer.Deserialize(usersJson, AppJsonContext.Default.ListUser);
                if (users != null)
                {
                    foreach (var user in users)
                    {
                        config.Users.Add(user);
                    }
                }
            }

            // Cargar redes conocidas
            if (File.Exists(_networksPath))
            {
                var networksJson = await File.ReadAllTextAsync(_networksPath);
                var networks = JsonSerializer.Deserialize(networksJson, AppJsonContext.Default.ListNetwork);
                if (networks != null)
                {
                    foreach (var network in networks)
                    {
                        config.KnownNetworks.Add(network);
                    }
                }
            }

            return config;
        }

        public async Task SaveConfigurationAsync(Configuration config)
        {
            // Guardar configuración principal
            var configJson = JsonSerializer.Serialize(config, AppJsonContext.Default.Configuration);
            await File.WriteAllTextAsync(_configPath, configJson);

            // Guardar usuarios
            var usersList = config.Users.ToList();
            var usersJson = JsonSerializer.Serialize(usersList, AppJsonContext.Default.ListUser);
            await File.WriteAllTextAsync(_usersPath, usersJson);

            // Guardar redes conocidas
            var networksList = config.KnownNetworks.ToList();
            var networksJson = JsonSerializer.Serialize(networksList, AppJsonContext.Default.ListNetwork);
            await File.WriteAllTextAsync(_networksPath, networksJson);
        }

        public async Task<bool> AddUserAsync(User user)
        {
            try
            {
                var config = await LoadConfigurationAsync();
                var existingUser = config.Users.FirstOrDefault(u => u.Username == user.Username);
                
                if (existingUser != null)
                {
                    existingUser.Password = user.Password;
                }
                else
                {
                    config.Users.Add(user);
                }
                
                await SaveConfigurationAsync(config);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> RemoveUserAsync(string username)
        {
            try
            {
                var config = await LoadConfigurationAsync();
                var userToRemove = config.Users.FirstOrDefault(u => u.Username == username);
                
                if (userToRemove != null)
                {
                    config.Users.Remove(userToRemove);
                    await SaveConfigurationAsync(config);
                    return true;
                }
                
                return false;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> AddKnownNetworkAsync(Network network)
        {
            try
            {
                var config = await LoadConfigurationAsync();
                
                if (!config.KnownNetworks.Any(n => n.Ssid == network.Ssid))
                {
                    config.KnownNetworks.Add(network);
                    await SaveConfigurationAsync(config);
                    return true;
                }
                
                return false; // La red ya existe
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> RemoveKnownNetworkAsync(string ssid)
        {
            try
            {
                var config = await LoadConfigurationAsync();
                var networkToRemove = config.KnownNetworks.FirstOrDefault(n => n.Ssid == ssid);
                
                if (networkToRemove != null)
                {
                    config.KnownNetworks.Remove(networkToRemove);
                    await SaveConfigurationAsync(config);
                    return true;
                }
                
                return false;
            }
            catch
            {
                return false;
            }
        }
    }
}