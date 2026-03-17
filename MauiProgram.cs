using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using NautaAutoLogin.Services;
using NautaAutoLogin.ViewModels;
using NautaAutoLogin.Views;
using System.IO;
using System;
using System.Diagnostics;

namespace NautaAutoLogin;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        // Setup raw logging for startup
        var logPath = Path.Combine(FileSystem.AppDataDirectory, "startup_mauiprogram.log");
        void Log(string msg) 
        {
            try { File.AppendAllText(logPath, $"{DateTime.Now}: {msg}{Environment.NewLine}"); } catch {}
        }

        try 
        {
            Log("Starting CreateMauiApp");
            
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            // Always add debug logging
            builder.Logging.AddDebug();

#if WINDOWS
            Microsoft.Maui.Handlers.SwitchHandler.Mapper.AppendToMapping("NoLabel", (handler, view) =>
            {
                handler.PlatformView.OnContent = null;
                handler.PlatformView.OffContent = null;
            });
#endif

            // Registrar servicios
            builder.Services.AddSingleton<IConfigurationService, ConfigurationService>();
            builder.Services.AddSingleton<INautaAuthService, NautaAuthService>();
            builder.Services.AddSingleton<INetworkMonitorService, NetworkMonitorService>();
            builder.Services.AddSingleton<IWindowsAuthService, WindowsAuthService>();
            builder.Services.AddSingleton<IVpnService, VpnService>();
            
            // Registrar ViewModels
            builder.Services.AddSingleton<MainViewModel>();

            // Registrar Vistas
            builder.Services.AddTransient<AccessPage>();
            builder.Services.AddTransient<NetworkPage>();
            builder.Services.AddTransient<HistoryPage>();
            builder.Services.AddTransient<InfoPage>();
            builder.Services.AddTransient<SettingsPage>();
            builder.Services.AddTransient<VpnSettingsPage>();
            builder.Services.AddTransient<UserManagementPage>();
            builder.Services.AddTransient<HelpPage>();

            // Registrar App y AppShell
            builder.Services.AddSingleton<App>();
            builder.Services.AddSingleton<AppShell>();

            Log("All services registered. Building app.");
            
            return builder.Build();
        }
        catch (Exception ex)
        {
            Log($"FATAL ERROR in CreateMauiApp: {ex}");
            throw;
        }
    }
}