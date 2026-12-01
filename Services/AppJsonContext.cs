using System.Text.Json.Serialization;
using NautaAutoLogin.Models;

namespace NautaAutoLogin.Services
{
    [JsonSerializable(typeof(Configuration))]
    [JsonSerializable(typeof(List<User>))]
    [JsonSerializable(typeof(List<Network>))]
    [JsonSerializable(typeof(List<ConnectionHistory>))]
    [JsonSerializable(typeof(User))]
    [JsonSerializable(typeof(Network))]
    [JsonSerializable(typeof(ConnectionHistory))]
    [JsonSerializable(typeof(EncryptedCredentialVault))]
    internal partial class AppJsonContext : JsonSerializerContext
    {
    }
}
