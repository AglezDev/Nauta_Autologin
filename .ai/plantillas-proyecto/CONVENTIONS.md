# Conventions — Convenciones de Código y Patrones del Equipo

> **Este archivo define las convenciones que TODOS los agentes deben seguir**  
> Actualizar cuando se acuerden nuevos patrones en equipo.

---

## Principios Generales

```
1. Legibilidad sobre cleverness
2. Consistencia sobre preferencia personal
3. Explícito sobre implícito
4. Simple sobre complejo
5. Patrón MVVM para UI
```

---

## Naming Conventions

### C# (.NET)

```csharp
// Variables y parámetros — camelCase
var userName = "John";
string password = "secret";
int totalCount = 0;

// Propiedades — PascalCase
public string UserName { get; set; }
public bool IsConnected { get; private set; }

// Métodos — PascalCase (verbo + sustantivo)
public async Task<User> GetUserByIdAsync(string id) { ... }
public void SaveConfiguration() { ... }

// Clases y Tipos — PascalCase
public class UserService { ... }
public interface IAuthenticationService { ... }
public record LoginResult { ... }

// Constantes — PascalCase
public const int MaxRetryCount = 3;
public const string ApiBaseUrl = "http://localhost";

// Enums — PascalCase
public enum ConnectionStatus
{
    Disconnected,
    Connecting,
    Connected,
    Error
}

// Archivos — PascalCase
// UserService.cs
// MainViewModel.cs
// AccessPage.xaml.cs

// Campos privados — _camelCase
private readonly HttpClient _httpClient;
private string _configPath;
```

---

## Estructura de Archivos

### Service

```csharp
using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace NautaAutoLogin.Services;

public class UserService
{
    private readonly HttpClient _httpClient;
    private readonly string _configPath;
    
    public UserService(HttpClient httpClient)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _configPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "NautaAutoLogin"
        );
    }
    
    public async Task<User?> GetUserByIdAsync(string id)
    {
        var filePath = Path.Combine(_configPath, "users.json");
        var json = await File.ReadAllTextAsync(filePath);
        var users = JsonConvert.DeserializeObject<List<User>>(json);
        return users?.FirstOrDefault(u => u.Id == id);
    }
}
```

### ViewModel

```csharp
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace NautaAutoLogin.ViewModels;

public class BaseViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    
    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
    
    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return false;
            
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }
}

public class AccessViewModel : BaseViewModel
{
    private bool _isConnected;
    private string _statusMessage = "Desconectado";
    
    public bool IsConnected
    {
        get => _isConnected;
        set => SetProperty(ref _isConnected, value);
    }
    
    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }
    
    public ICommand ConnectCommand { get; }
    
    public AccessViewModel()
    {
        ConnectCommand = new Command(async () => await ConnectAsync());
    }
    
    private async Task ConnectAsync()
    {
        // Implementation
    }
}
```

### XAML Page

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:vm="clr-namespace:NautaAutoLogin.ViewModels"
             x:Class="NautaAutoLogin.Views.AccessPage"
             Title="Acceso">
    
    <ContentPage.BindingContext>
        <vm:AccessViewModel />
    </ContentPage.BindingContext>
    
    <VerticalStackLayout Padding="20" Spacing="10">
        <Label Text="{Binding StatusMessage}" 
               FontSize="Medium" 
               HorizontalOptions="Center" />
        
        <Button Text="{Binding ConnectButtonText}"
                Command="{Binding ConnectCommand}"
                IsEnabled="{Binding CanConnect}"
                HorizontalOptions="Center" />
    </VerticalStackLayout>
</ContentPage>
```

---

## Patrones de Código

### Async/Await

```csharp
// ✅ BUENO: Async para operaciones I/O
public async Task<User> GetUserAsync(string id)
{
    var json = await _httpClient.GetStringAsync($"users/{id}");
    return JsonConvert.DeserializeObject<User>(json);
}

// ✅ BUENO: Promise.all equivalente con Task.WhenAll
public async Task<DashboardData> GetDashboardAsync()
{
    var userTask = _userService.GetCurrentUserAsync();
    var networkTask = _networkService.GetNetworkInfoAsync();
    var historyTask = _historyService.GetRecentHistoryAsync();
    
    await Task.WhenAll(userTask, networkTask, historyTask);
    
    return new DashboardData
    {
        User = userTask.Result,
        Network = networkTask.Result,
        History = historyTask.Result
    };
}

// ❌ MALO: Blocking call en UI thread
public void LoadData()
{
    var json = File.ReadAllText("file.json"); // Bloquea UI
}
```

### Error Handling

```csharp
// ✅ BUENO: Try-catch con logging
public async Task<LoginResult> LoginAsync(string username, string password)
{
    try
    {
        var response = await _httpClient.PostAsync("/login", content);
        response.EnsureSuccessStatusCode();
        return LoginResult.Success;
    }
    catch (HttpRequestException ex)
    {
        _logger.LogError(ex, "Login failed for user {Username}", username);
        return LoginResult.Failed(ex.Message);
    }
}

// ❌ MALO: Swallow exceptions
public async Task<User> GetUser(string id)
{
    try { ... }
    catch { return null; } // ❌ Pierde información
}
```

### Dependency Injection

```csharp
// ✅ BUENO: Inyección por constructor
public class MainViewModel
{
    private readonly IAuthService _authService;
    private readonly INetworkService _networkService;
    
    public MainViewModel(IAuthService authService, INetworkService networkService)
    {
        _authService = authService ?? throw new ArgumentNullException(nameof(authService));
        _networkService = networkService ?? throw new ArgumentNullException(nameof(networkService));
    }
}
```

---

## Comentarios y Documentación

### Cuándo comentar

```csharp
// ✅ BUENO: Explica el POR QUÉ, no el QUÉ
// Timeout de 30s para dar tiempo a la red lenta de Nauta
const int LoginTimeoutMs = 30000;

// ✅ BUENO: Documenta decisiones no obvias
// Usamos Base64 temporal; mejorar con DPAPI en producción
string encodedPassword = Convert.ToBase64String(Encoding.UTF8.GetBytes(password));

// ❌ MALO: Comenta lo obvio
// Asigna el nombre
user.Name = name;

// ❌ MALO: Comentario desactualizado
// Retorna usuario (ahora retorna LoginResult)
```

### XML Docs

```csharp
/// <summary>
/// Autentica un usuario en el portal Nauta.
/// </summary>
/// <param name="username">Usuario con dominio @nauta.com.cu</param>
/// <param name="password">Contraseña del usuario</param>
/// <returns>LoginResult con estado y mensaje</returns>
/// <exception cref="ArgumentException">Si username o password vacíos</exception>
public async Task<LoginResult> LoginAsync(string username, string password)
{
    // ...
}
```

---

## Git Conventions

### Commit Messages

```
<tipo>(<scope>): <descripción breve>

[cuerpo opcional]

[footer opcional]
```

**Tipos:**
- `feat`: Nueva funcionalidad
- `fix`: Corrección de bug
- `refactor`: Refactorización
- `test`: Tests
- `docs`: Documentación
- `chore`: Configuración/build

**Ejemplos:**
```bash
feat(auth): add auto-login on startup
fix(network): resolve WiFi detection timeout
refactor(vm): extract base ViewModel
docs(readme): add installation instructions
chore(deps): update Newtonsoft.Json to 13.0.3
```

---

## Code Review Checklist

```
[ ] El código hace lo que se propone
[ ] Los nombres son descriptivos y consistentes
[ ] Los métodos son pequeños (<50 líneas idealmente)
[ ] No hay código duplicado
[ ] Los errores se manejan apropiadamente
[ ] Usar async/await para operaciones I/O
[ ] No hay blocking calls en UI thread
[ ] MVVM separation respetada
[ ] Resources properly disposed (HttpClient, streams)
```

---

## Referencias

- [C# Coding Conventions](https://docs.microsoft.com/es-es/dotnet/csharp/fundamentals/coding-style/coding-conventions)
- [MAUI Documentation](https://docs.microsoft.com/es-es/dotnet/maui/)
- [XAML Patterns](https://docs.microsoft.com/es-es/dotnet/maui/xaml/)

---

**Última actualización:** 2026-03-15
