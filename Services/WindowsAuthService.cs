using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Principal;
using Microsoft.Win32.SafeHandles;

namespace NautaAutoLogin.Services
{
    public interface IWindowsAuthService
    {
        Task<bool> AuthenticateUserAsync(string username, string password);
    }

    public class WindowsAuthService : IWindowsAuthService
    {
        public async Task<bool> AuthenticateUserAsync(string username, string password)
        {
            // En .NET MAUI, no hay una forma directa de validar credenciales de Windows
            // Esta implementación usa un enfoque que puede no funcionar en todos los casos
            // Para una implementación real, se necesitaría usar P/Invoke o una biblioteca específica
            
            return await Task.FromResult(ValidateCredentials(username, password));
        }

        private bool ValidateCredentials(string username, string password)
        {
            try
            {
                // Verificar si el usuario actual coincide con el nombre proporcionado
                var currentIdentity = WindowsIdentity.GetCurrent();
                var currentUsername = currentIdentity.Name.Split('\\')[1]; // Obtener solo el nombre de usuario
                
                if (username != currentUsername)
                    return false;

                // Para validar la contraseña, usar LogonUser API de Windows
                return LogonUser(username, Environment.MachineName, password,
                    LOGON32_LOGON_INTERACTIVE, LOGON32_PROVIDER_DEFAULT, out var token);
            }
            catch
            {
                return false;
            }
        }

        [DllImport("advapi32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        public static extern bool LogonUser(String lpszUsername, String lpszDomain, String lpszPassword,
            int dwLogonType, int dwLogonProvider, out SafeAccessTokenHandle phToken);

        const int LOGON32_LOGON_INTERACTIVE = 2;
        const int LOGON32_PROVIDER_DEFAULT = 0;
    }
}