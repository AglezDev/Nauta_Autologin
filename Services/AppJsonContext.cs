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
    public partial class AppJsonContext : JsonSerializerContext
    {
    }
}
