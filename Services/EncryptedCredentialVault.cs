namespace NautaAutoLogin.Services;

// Estos tipos solo se serializan dentro de un bloque protegido por DPAPI.
internal sealed class EncryptedCredentialVault
{
    public string? RememberedUsername { get; set; }
    public string? RememberedPassword { get; set; }
    public List<ProtectedCredential> Users { get; set; } = new();
}

internal sealed class ProtectedCredential
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
