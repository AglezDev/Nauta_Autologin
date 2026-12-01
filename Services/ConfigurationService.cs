using System.Collections.ObjectModel;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using NautaAutoLogin.Models;

namespace NautaAutoLogin.Services
{
    public class ConfigurationService : IConfigurationService
    {
        private readonly string _configPath = Path.Combine(FileSystem.AppDataDirectory, "config.json");
        private readonly string _usersPath = Path.Combine(FileSystem.AppDataDirectory, "users.json");
        private readonly string _networksPath = Path.Combine(FileSystem.AppDataDirectory, "networks.json");
        private readonly string _credentialsPath = Path.Combine(FileSystem.AppDataDirectory, "credentials.v1.bin");

        // Entropía de ámbito de aplicación; la clave efectiva la protege DPAPI para el usuario actual de Windows.
        private static readonly byte[] CredentialEntropy = Encoding.UTF8.GetBytes("NautaAutoLogin:credential-vault:v1");

        public async Task<Configuration> LoadConfigurationAsync()
        {
            var config = new Configuration();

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
                    config.UseVpn = savedConfig.UseVpn;
                    MergeUsers(config.Users, savedConfig.Users);
                    MergeNetworks(config.KnownNetworks, savedConfig.KnownNetworks);
                }
            }

            if (File.Exists(_usersPath))
            {
                var usersJson = await File.ReadAllTextAsync(_usersPath);
                var users = JsonSerializer.Deserialize(usersJson, AppJsonContext.Default.ListUser);
                if (users != null)
                    MergeUsers(config.Users, users);
            }

            if (File.Exists(_networksPath))
            {
                var networksJson = await File.ReadAllTextAsync(_networksPath);
                var networks = JsonSerializer.Deserialize(networksJson, AppJsonContext.Default.ListNetwork);
                if (networks != null)
                    MergeNetworks(config.KnownNetworks, networks);
            }

            var legacyPrimaryPassword = config.Password;
            var hasLegacyPasswords = !string.IsNullOrEmpty(legacyPrimaryPassword) ||
                                     config.Users.Any(user => !string.IsNullOrEmpty(user.Password));

            // Si la bóveda existe pero no puede abrirse (por ejemplo, bajo otra cuenta de Windows),
            // se falla sin tocar los JSON antiguos ni reemplazar la bóveda.
            var vault = File.Exists(_credentialsPath)
                ? await ReadCredentialVaultAsync()
                : new EncryptedCredentialVault();
            vault.Users ??= new List<ProtectedCredential>();

            if (hasLegacyPasswords)
            {
                MergeLegacyPasswords(vault, config, legacyPrimaryPassword);

                // Primero se escribe y verifica el archivo cifrado. Solo entonces se limpian los campos
                // Password de los dos archivos heredados conocidos; el resto del JSON se conserva.
                await WriteCredentialVaultAsync(vault);
                await RemoveLegacyPasswordFieldsAsync(_configPath);
                await RemoveLegacyPasswordFieldsAsync(_usersPath);
            }

            if (config.RememberCredentials)
            {
                var rememberedUsernameMatches = string.IsNullOrWhiteSpace(config.Username)
                    ? string.IsNullOrWhiteSpace(vault.RememberedUsername)
                    : string.Equals(vault.RememberedUsername, config.Username, StringComparison.OrdinalIgnoreCase);
                var rememberedUser = string.IsNullOrWhiteSpace(config.Username)
                    ? null
                    : vault.Users.FirstOrDefault(user =>
                        string.Equals(user.Username, config.Username, StringComparison.OrdinalIgnoreCase));
                config.Password = rememberedUsernameMatches
                    ? rememberedUser?.Password ?? vault.RememberedPassword ?? string.Empty
                    : string.Empty;
            }
            else
            {
                config.Password = string.Empty;
            }

            foreach (var user in config.Users)
            {
                var storedUser = vault.Users.FirstOrDefault(item =>
                    string.Equals(item.Username, user.Username, StringComparison.OrdinalIgnoreCase));
                if (storedUser != null)
                    user.Password = storedUser.Password;
            }

            return config;
        }

        public async Task SaveConfigurationAsync(Configuration config)
        {
            ArgumentNullException.ThrowIfNull(config);

            var vault = new EncryptedCredentialVault
            {
                RememberedUsername = config.RememberCredentials ? config.Username : null,
                Users = new List<ProtectedCredential>()
            };

            foreach (var user in config.Users.Where(user =>
                         !string.IsNullOrWhiteSpace(user.Username) && !string.IsNullOrEmpty(user.Password)))
            {
                UpsertCredential(vault.Users, user.Username, user.Password);
            }

            if (config.RememberCredentials && !string.IsNullOrWhiteSpace(config.Username) &&
                !string.IsNullOrEmpty(config.Password))
            {
                UpsertCredential(vault.Users, config.Username, config.Password);
            }

            // Nunca reemplazar una bóveda existente que no pueda descifrarse bajo este usuario de Windows.
            if (File.Exists(_credentialsPath))
                _ = await ReadCredentialVaultAsync();

            // Fallar aquí evita escribir contraseñas en claro si DPAPI no está disponible.
            await WriteCredentialVaultAsync(vault);

            var safeConfig = new Configuration
            {
                Username = config.RememberCredentials ? config.Username : string.Empty,
                Password = string.Empty,
                RememberCredentials = config.RememberCredentials,
                AutoConnect = config.AutoConnect,
                StartWithWindows = config.StartWithWindows,
                DetectDisconnections = config.DetectDisconnections,
                UseVpn = config.UseVpn,
                Users = new ObservableCollection<User>(config.Users.Select(user => new User
                {
                    Username = user.Username,
                    Password = string.Empty
                })),
                KnownNetworks = new ObservableCollection<Network>(config.KnownNetworks)
            };

            var configNode = JsonSerializer.SerializeToNode(safeConfig, AppJsonContext.Default.Configuration)
                             ?? throw new InvalidDataException("No se pudo serializar la configuración.");
            await MergeAndWriteJsonAsync(_configPath, configNode, stripCredentialFields: true);

            var usersList = config.Users.Select(user => new User
            {
                Username = user.Username,
                Password = string.Empty
            }).ToList();
            var usersNode = JsonSerializer.SerializeToNode(usersList, AppJsonContext.Default.ListUser)
                            ?? throw new InvalidDataException("No se pudo serializar la lista de usuarios.");
            await MergeAndWriteJsonAsync(_usersPath, usersNode, "Username", stripCredentialFields: true);

            var networksList = config.KnownNetworks.ToList();
            var networksNode = JsonSerializer.SerializeToNode(networksList, AppJsonContext.Default.ListNetwork)
                               ?? throw new InvalidDataException("No se pudo serializar la lista de redes.");
            await MergeAndWriteJsonAsync(_networksPath, networksNode, "Ssid");
        }

        public async Task<bool> AddUserAsync(User user)
        {
            try
            {
                var config = await LoadConfigurationAsync();
                var existingUser = config.Users.FirstOrDefault(u =>
                    string.Equals(u.Username, user.Username, StringComparison.OrdinalIgnoreCase));

                if (existingUser != null)
                    existingUser.Password = user.Password;
                else
                    config.Users.Add(user);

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
                var userToRemove = config.Users.FirstOrDefault(u =>
                    string.Equals(u.Username, username, StringComparison.OrdinalIgnoreCase));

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

                return false;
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

        private async Task<EncryptedCredentialVault> ReadCredentialVaultAsync()
        {
            var encryptedBytes = await File.ReadAllBytesAsync(_credentialsPath);
            var plainBytes = ProtectedData.Unprotect(
                encryptedBytes,
                CredentialEntropy,
                DataProtectionScope.CurrentUser);

            try
            {
                return JsonSerializer.Deserialize(plainBytes, AppJsonContext.Default.EncryptedCredentialVault)
                       ?? throw new InvalidDataException("La bóveda de credenciales está vacía o dañada.");
            }
            finally
            {
                CryptographicOperations.ZeroMemory(plainBytes);
            }
        }

        private async Task WriteCredentialVaultAsync(EncryptedCredentialVault vault)
        {
            var plainBytes = JsonSerializer.SerializeToUtf8Bytes(vault, AppJsonContext.Default.EncryptedCredentialVault);
            byte[] encryptedBytes;
            try
            {
                encryptedBytes = ProtectedData.Protect(
                    plainBytes,
                    CredentialEntropy,
                    DataProtectionScope.CurrentUser);
            }
            finally
            {
                CryptographicOperations.ZeroMemory(plainBytes);
            }

            await WriteBytesAtomicallyAsync(_credentialsPath, encryptedBytes);

            // Verificación de lectura antes de permitir que una migración retire los secretos heredados.
            var verifiedBytes = ProtectedData.Unprotect(
                await File.ReadAllBytesAsync(_credentialsPath),
                CredentialEntropy,
                DataProtectionScope.CurrentUser);
            try
            {
                _ = JsonSerializer.Deserialize(verifiedBytes, AppJsonContext.Default.EncryptedCredentialVault)
                    ?? throw new InvalidDataException("No se pudo verificar la bóveda de credenciales.");
            }
            finally
            {
                CryptographicOperations.ZeroMemory(verifiedBytes);
                CryptographicOperations.ZeroMemory(encryptedBytes);
            }
        }

        private static void MergeLegacyPasswords(
            EncryptedCredentialVault vault,
            Configuration config,
            string legacyPrimaryPassword)
        {
            if (!string.IsNullOrEmpty(legacyPrimaryPassword))
            {
                if (!string.IsNullOrWhiteSpace(config.Username))
                {
                    var existing = vault.Users.FirstOrDefault(user =>
                        string.Equals(user.Username, config.Username, StringComparison.OrdinalIgnoreCase));
                    if (existing == null || string.IsNullOrEmpty(existing.Password))
                        UpsertCredential(vault.Users, config.Username, legacyPrimaryPassword);
                }
                else if (string.IsNullOrEmpty(vault.RememberedPassword))
                {
                    vault.RememberedPassword = legacyPrimaryPassword;
                }

                if (config.RememberCredentials && !string.IsNullOrWhiteSpace(config.Username))
                    vault.RememberedUsername = config.Username;
            }

            foreach (var user in config.Users.Where(user =>
                         !string.IsNullOrWhiteSpace(user.Username) && !string.IsNullOrEmpty(user.Password)))
            {
                var existing = vault.Users.FirstOrDefault(item =>
                    string.Equals(item.Username, user.Username, StringComparison.OrdinalIgnoreCase));
                if (existing == null || string.IsNullOrEmpty(existing.Password))
                    UpsertCredential(vault.Users, user.Username, user.Password);
            }
        }

        private static void UpsertCredential(List<ProtectedCredential> credentials, string username, string password)
        {
            var existing = credentials.FirstOrDefault(item =>
                string.Equals(item.Username, username, StringComparison.OrdinalIgnoreCase));
            if (existing == null)
                credentials.Add(new ProtectedCredential { Username = username, Password = password });
            else
                existing.Password = password;
        }

        private static void MergeUsers(ObservableCollection<User> target, IEnumerable<User>? source)
        {
            if (source == null)
                return;

            foreach (var user in source)
            {
                var existing = target.FirstOrDefault(item =>
                    string.Equals(item.Username, user.Username, StringComparison.OrdinalIgnoreCase));
                if (existing == null)
                    target.Add(new User { Username = user.Username, Password = user.Password });
                else if (!string.IsNullOrEmpty(user.Password))
                    existing.Password = user.Password;
            }
        }

        private static void MergeNetworks(ObservableCollection<Network> target, IEnumerable<Network>? source)
        {
            if (source == null)
                return;

            foreach (var network in source)
            {
                if (!target.Any(item => string.Equals(item.Ssid, network.Ssid, StringComparison.Ordinal)))
                    target.Add(network);
            }
        }

        private static async Task RemoveLegacyPasswordFieldsAsync(string path)
        {
            if (!File.Exists(path))
                return;

            var json = await File.ReadAllTextAsync(path);
            var root = JsonNode.Parse(json);
            if (root == null)
                return;

            RemoveCredentialFields(root);
            await WriteTextAtomicallyAsync(path, root.ToJsonString());
        }

        private static void RemoveCredentialFields(JsonNode node)
        {
            if (node is JsonObject jsonObject)
            {
                RemovePropertyIgnoreCase(jsonObject, "Password");
                if (TryGetPropertyIgnoreCase(jsonObject, "Users", out var usersNode) && usersNode is JsonArray users)
                    RemoveUserPasswordFields(users);
            }
            else if (node is JsonArray jsonArray)
            {
                RemoveUserPasswordFields(jsonArray);
            }
        }

        private static void RemoveUserPasswordFields(JsonArray users)
        {
            foreach (var user in users)
            {
                if (user is JsonObject userObject)
                    RemovePropertyIgnoreCase(userObject, "Password");
            }
        }

        private static void RemovePropertyIgnoreCase(JsonObject jsonObject, string propertyName)
        {
            foreach (var key in jsonObject.Select(property => property.Key).Where(key =>
                         string.Equals(key, propertyName, StringComparison.OrdinalIgnoreCase)).ToArray())
            {
                jsonObject.Remove(key);
            }
        }

        private static bool TryGetPropertyIgnoreCase(JsonObject jsonObject, string propertyName, out JsonNode? value)
        {
            foreach (var property in jsonObject)
            {
                if (string.Equals(property.Key, propertyName, StringComparison.OrdinalIgnoreCase))
                {
                    value = property.Value;
                    return true;
                }
            }

            value = null;
            return false;
        }

        private static async Task WriteTextAtomicallyAsync(string path, string contents)
        {
            await WriteBytesAtomicallyAsync(path, Encoding.UTF8.GetBytes(contents));
        }

        private static async Task MergeAndWriteJsonAsync(
            string path,
            JsonNode updates,
            string? rootIdentityKey = null,
            bool stripCredentialFields = false)
        {
            JsonNode? existing = null;
            if (File.Exists(path))
            {
                existing = JsonNode.Parse(await File.ReadAllTextAsync(path))
                           ?? throw new InvalidDataException($"El archivo JSON no contiene un documento válido: {Path.GetFileName(path)}");
            }

            var merged = MergeJsonPreservingUnknown(existing, updates, rootIdentityKey);
            if (stripCredentialFields)
                RemoveCredentialFields(merged);
            await WriteTextAtomicallyAsync(path, merged.ToJsonString());
        }

        private static JsonNode MergeJsonPreservingUnknown(JsonNode? existing, JsonNode updates, string? identityKey = null)
        {
            if (updates is JsonObject updatesObject)
            {
                var existingObject = existing as JsonObject;
                var merged = existingObject == null
                    ? new JsonObject()
                    : (JsonObject)existingObject.DeepClone();

                foreach (var property in updatesObject.ToArray())
                {
                    JsonNode? oldValue = null;
                    if (existingObject != null)
                        existingObject.TryGetPropertyValue(property.Key, out oldValue);
                    if (property.Value is null)
                    {
                        merged[property.Key] = null;
                    }
                    else if (property.Value is JsonObject)
                    {
                        merged[property.Key] = MergeJsonPreservingUnknown(oldValue, property.Value);
                    }
                    else if (property.Value is JsonArray array)
                    {
                        var itemIdentity = IdentityKeyForProperty(property.Key);
                        merged[property.Key] = itemIdentity == null
                            ? array.DeepClone()
                            : MergeJsonPreservingUnknown(oldValue, array, itemIdentity);
                    }
                    else
                    {
                        merged[property.Key] = property.Value.DeepClone();
                    }
                }

                return merged;
            }

            if (updates is JsonArray updatesArray && identityKey != null)
            {
                var existingArray = existing as JsonArray;
                var merged = new JsonArray();
                foreach (var item in updatesArray)
                {
                    if (item == null)
                    {
                        merged.Add((JsonNode?)null);
                        continue;
                    }

                    var identity = GetStringProperty(item, identityKey);
                    var oldItem = identity == null
                        ? null
                        : existingArray?.FirstOrDefault(candidate => string.Equals(
                            GetStringProperty(candidate, identityKey), identity, StringComparison.OrdinalIgnoreCase));
                    merged.Add(MergeJsonPreservingUnknown(oldItem, item));
                }

                return merged;
            }

            return updates.DeepClone();
        }

        private static string? IdentityKeyForProperty(string propertyName) => propertyName switch
        {
            "Users" => "Username",
            "KnownNetworks" => "Ssid",
            _ => null
        };

        private static string? GetStringProperty(JsonNode? node, string propertyName)
        {
            if (node is JsonObject jsonObject &&
                jsonObject.TryGetPropertyValue(propertyName, out var value) &&
                value is JsonValue jsonValue &&
                jsonValue.TryGetValue<string>(out var result))
            {
                return result;
            }

            return null;
        }

        private static async Task WriteBytesAtomicallyAsync(string path, byte[] contents)
        {
            var directory = Path.GetDirectoryName(path)!;
            Directory.CreateDirectory(directory);
            var temporaryPath = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                await File.WriteAllBytesAsync(temporaryPath, contents);
                File.Move(temporaryPath, path, overwrite: true);
            }
            finally
            {
                if (File.Exists(temporaryPath))
                    File.Delete(temporaryPath);
            }
        }
    }
}
