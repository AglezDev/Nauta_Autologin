using NautaAutoLogin.ViewModels;
using NautaAutoLogin.Views;
using Microsoft.Extensions.DependencyInjection;

namespace NautaAutoLogin;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Registrar las rutas para las vistas
        Routing.RegisterRoute(nameof(MainPage), typeof(MainPage));
        Routing.RegisterRoute("AccessPage", typeof(AccessPage));
        Routing.RegisterRoute("NetworkPage", typeof(NetworkPage));
        Routing.RegisterRoute("HistoryPage", typeof(HistoryPage));
        Routing.RegisterRoute("InfoPage", typeof(InfoPage));
        Routing.RegisterRoute("SettingsPage", typeof(SettingsPage));
        Routing.RegisterRoute("UserManagementPage", typeof(UserManagementPage));
        Routing.RegisterRoute("HelpPage", typeof(HelpPage));

        // Configurar las páginas con el ViewModel cuando se navegue
        Navigated += OnNavigated;
    }

    private void OnNavigated(object? sender, ShellNavigatedEventArgs e)
    {
        // El ViewModel ahora se inyecta por constructor en cada página (DI), 
        // ya no es necesario asignarlo manualmente aquí.
    }
}