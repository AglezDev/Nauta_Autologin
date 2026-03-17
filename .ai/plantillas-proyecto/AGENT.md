# NautaAutoLogin — Agent Configuration

> **Este es el archivo principal de contexto del proyecto**  
> Se carga automáticamente en cada sesión con la IA. Mantener actualizado.

---

## Descripción del Proyecto

Aplicación de escritorio Windows (.NET MAUI) que automatiza el login al portal Nauta de Cuba. Permite guardar múltiples usuarios, conexión automática, monitoreo de red WiFi e historial de conexiones.

**Versión:** 1.0.0  
**Inicio:** 2025-12-25  
**Equipo:** Desarrollo asistido por IA

---

## Stack Técnico

### Backend
- **Lenguaje:** C# 12
- **Framework:** .NET 8.0 MAUI
- **Runtime:** .NET 8.0 (Windows 10+)

### Frontend
- **Framework:** MAUI (XAML)
- **Lenguaje:** C# 12
- **Pattern:** MVVM
- **UI:** Microsoft.Maui.Controls

### Base de Datos
- **Almacenamiento:** JSON files (Local)
- **Serialización:** Newtonsoft.Json
- **Ubicación:** %LOCALAPPDATA%\NautaAutoLogin\

### Infraestructura
- **Build:** dotnet publish
- **Plataforma:** Windows 10/11 (win-x64)
- **Deploy:** Self-contained executable

---

## Comandos del Proyecto

```bash
# Desarrollo
dotnet run                    # Compilar y ejecutar
dotnet build                 # Compilar

# Build
dotnet build -c Release      # Build Release
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true  # Publicar exe

# Restaurar dependencias
dotnet restore

# Limpiar
dotnet clean
```

### Scripts disponibles

```bash
instalar_dependencias.bat   # Restaura paquetes NuGet
compilar.bat                # Compila Release
compilar_y_ejecutar.bat     # Compila y ejecuta
ejecutar.bat                 # Ejecuta la app
publicar.bat                 # Publica ejecutable
```

---

## Estructura del Proyecto

```
nauta-maui/
├── NautaAutoLogin.csproj   # Proyecto principal
├── MauiProgram.cs         # Configuración de la app
├── App.xaml                # Aplicación principal
├── App.xaml.cs             # Code-behind
├── AppShell.xaml           # Shell de navegación
├── MainPage.xaml           # Página principal
├── Models/                 # Modelos de datos
│   ├── User.cs
│   ├── Network.cs
│   ├── Configuration.cs
│   └── ConnectionHistory.cs
├── Services/               # Servicios
│   ├── NautaAuthService.cs
│   ├── NetworkMonitorService.cs
│   └── ConfigurationService.cs
├── ViewModels/             # ViewModels (MVVM)
│   ├── BaseViewModel.cs
│   └── MainViewModel.cs
├── Views/                  # Vistas (XAML)
│   ├── AccessPage.xaml
│   ├── NetworkPage.xaml
│   ├── HistoryPage.xaml
│   ├── SettingsPage.xaml
│   ├── InfoPage.xaml
│   └── HelpPage.xaml
├── Converters/            # Convertidores XAML
├── Controls/               # Controles personalizados
├── Platforms/              # Código específico de plataforma
│   └── Windows/
├── Resources/              # Recursos (iconos, imágenes)
└── logs/                   # Logs de compilación
```

---

## Convenciones de Código

### Naming
- **Variables y métodos:** camelCase (`getUserById`, `userName`)
- **Clases y componentes:** PascalCase (`UserService`, `MainViewModel`)
- **Constantes:** PascalCase (`MaxRetryCount`, `ApiBaseUrl`)
- **Archivos:** PascalCase (`UserService.cs`, `MainViewModel.cs`)
- **Propiedades:** PascalCase (`UserName`, `IsConnected`)

### Imports
```csharp
// 1. Librerías externas
using System.Net.Http;
using Newtonsoft.Json;

// 2. Imports internos (si aplica)
using NautaAutoLogin.Services;
using NautaAutoLogin.Models;

// 3. Imports relativos
using Converters;
```

### Estructura de archivos
```csharp
// 1. Imports
using System;
using System.Collections.Generic;

// 2. Namespace
namespace NautaAutoLogin.Services;

// 3. Clase
public class UserService
{
    // Propiedades
    private readonly HttpClient _httpClient;
    
    // Constructor
    public UserService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }
    
    // Métodos públicos
    public async Task<User> GetUserAsync(string id)
    {
        // Implementación
    }
    
    // Métodos privados
    private bool ValidateCredentials(User user)
    {
        // Implementación
    }
}
```

---

## Patrones de Código

### MVVM Pattern
```csharp
// ViewModel base con INotifyPropertyChanged
public class BaseViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler PropertyChanged;
    
    protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
    
    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return false;
            
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }
}

// ViewModel concreto
public class MainViewModel : BaseViewModel
{
    private bool _isConnected;
    public bool IsConnected
    {
        get => _isConnected;
        set => SetProperty(ref _isConnected, value);
    }
    
    public ICommand ConnectCommand { get; }
}
```

### Service Pattern
```csharp
public class NautaAuthService
{
    private readonly HttpClient _httpClient;
    private readonly ConfigurationService _configService;
    
    public NautaAuthService(HttpClient httpClient, ConfigurationService configService)
    {
        _httpClient = httpClient;
        _configService = configService;
    }
    
    public async Task<LoginResult> LoginAsync(string username, string password)
    {
        // Validar
        // Autenticar
        // Guardar sesión
        // Retornar
    }
}
```

### XAML Data Binding
```xml
<ContentPage xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:vm="clr-namespace:NautaAutoLogin.ViewModels"
             x:Class="NautaAutoLogin.Views.AccessPage">
    
    <ContentPage.BindingContext>
        <vm:AccessViewModel />
    </ContentPage.BindingContext>
    
    <StackLayout>
        <Label Text="{Binding StatusMessage}" />
        <Button Text="{Binding ConnectButtonText}" Command="{Binding ConnectCommand}" />
    </StackLayout>
</ContentPage>
```

---

## Funcionalidades Principales

### Autenticación Nauta
- Login automático al portal Nauta (wifi.nauta.com.cu)
- Soporte para múltiples usuarios
- Recordar credenciales
- Conexión automática al iniciar

### Monitoreo de Red
- Detección de red WiFi actual (SSID)
- Información de IP, gateway, DNS
- Lista de redes conocidas
- Auto-conexión en redes conocidas

### Gestión de Sesiones
- Historial de conexiones
- Exportar historial
- Estadísticas de uso
- Estado de conexión en tiempo real

---

## Configuración y Almacenamiento

### Archivos de Configuración
Ubicación: `%LOCALAPPDATA%\NautaAutoLogin\`

| Archivo | Descripción |
|---------|-------------|
| config.json | Configuración principal |
| users.json | Usuarios guardados |
| networks.json | Redes conocidas |
| history.json | Historial de conexiones |

### Seguridad
- Las contraseñas se almacenan codificadas (Base64)
- **NOTA:** Para producción, considerar encriptación más robusta

---

## Tareas Activas

Ver `plantillas-proyecto/TASKS.md` para el backlog completo.

---

## Notas Importantes

- Aplicación de escritorio Windows (no móvil ni web)
- Usa .NET MAUI con patrón MVVM
- Configuración almacenada en archivos JSON locales
- Requiere .NET 8.0 SDK para desarrollo
- Target: Windows 10 (1809+) / Windows 11

---

**Última actualización:** 2026-03-15
