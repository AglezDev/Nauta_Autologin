using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Text.Json;
using System.Diagnostics;
using NautaAutoLogin.Models;
using NautaAutoLogin.Services;

namespace NautaAutoLogin.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly IConfigurationService _configurationService;
        private readonly INautaAuthService _authService;
        private readonly INetworkMonitorService _networkMonitorService;
        private readonly IWindowsAuthService _windowsAuthService;
        private readonly IVpnService _vpnService;
        
        private bool _isInitialized = false;

        public async Task InitializeAsync()
        {
            if (_isInitialized) return;
            
            await LoadConfiguration();
            _isInitialized = true;
        }

        private string _statusText = "Desconectado";
        private string _timeRemaining = "No disponible";
        private string _timeConnected = "00:00:00";
        private string _selectedUser = string.Empty;
        private string _currentNetwork = "No conectado";
        private string _currentUsername = string.Empty;
        private string _currentPassword = string.Empty;
        private bool _isConnecting = false;
        private int _reconnectAttempts = 0;
        private const int MAX_RECONNECT_ATTEMPTS = 3;
        private bool _isAutoReconnecting = false;
        private DateTime? _connectionStartTime;
        private readonly string _historyPath;
        
        private string _uploadSpeed = "0 KB/s";
        private string _downloadSpeed = "0 KB/s";
        
        public ObservableCollection<User> Users { get; }
        public bool HasUsers => Users.Count > 0;
        public bool NoUsers => Users.Count == 0;
        public ObservableCollection<Network> KnownNetworks { get; }
        public ObservableCollection<ConnectionHistory> ConnectionHistory { get; }
        
        public string StatusText
        {
            get => _statusText;
            set => SetProperty(ref _statusText, value);
        }
        
        public string TimeRemaining
        {
            get => _timeRemaining;
            set => SetProperty(ref _timeRemaining, value);
        }
        
        public string TimeConnected
        {
            get => _timeConnected;
            set => SetProperty(ref _timeConnected, value);
        }

        public string UploadSpeed
        {
            get => _uploadSpeed;
            set => SetProperty(ref _uploadSpeed, value);
        }

        public string DownloadSpeed
        {
            get => _downloadSpeed;
            set => SetProperty(ref _downloadSpeed, value);
        }
        
        public string SelectedUser
        {
            get => _selectedUser;
            set
            {
                if (SetProperty(ref _selectedUser, value))
                {
                    if (!string.IsNullOrEmpty(value))
                    {
                        var user = Users.FirstOrDefault(u => u.Username == value);
                        if (user != null)
                        {
                            CurrentUsername = user.Username;
                            CurrentPassword = user.Password; // En producción, desencriptar
                        }
                    }
                }
            }
        }
        
        public string CurrentNetwork
        {
            get => _currentNetwork;
            set => SetProperty(ref _currentNetwork, value);
        }
        
        public string CurrentUsername
        {
            get => _currentUsername;
            set => SetProperty(ref _currentUsername, value);
        }

        public string CurrentPassword
        {
            get => _currentPassword;
            set => SetProperty(ref _currentPassword, value);
        }
        public string NewUsername { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
        private bool _rememberCredentials = false;
        public bool RememberCredentials
        {
            get => _rememberCredentials;
            set
            {
                if (SetProperty(ref _rememberCredentials, value))
                {
                    if (value && !string.IsNullOrWhiteSpace(CurrentUsername) && !string.IsNullOrWhiteSpace(CurrentPassword))
                    {
                        _ = SaveCurrentUserAsync();
                    }
                    _ = SaveConfigurationAsync(true);
                }
            }
        }
        
        private async Task SaveCurrentUserAsync()
        {
            var user = new User { Username = CurrentUsername, Password = CurrentPassword };
            var success = await _configurationService.AddUserAsync(user);
            if (success)
            {
                var existingUser = Users.FirstOrDefault(u => u.Username == CurrentUsername);
                if (existingUser != null)
                {
                    existingUser.Password = CurrentPassword;
                }
                else
                {
                    Users.Add(user);
                }
            }
        }

        private bool _autoConnect = false;
        public bool AutoConnect
        {
            get => _autoConnect;
            set
            {
                if (SetProperty(ref _autoConnect, value))
                {
                    _ = SaveConfigurationAsync(true);
                }
            }
        }

        
        private bool _startWithWindows = false;
        public bool StartWithWindows
        {
            get => _startWithWindows;
            set
            {
                if (SetProperty(ref _startWithWindows, value))
                {
                    _ = SaveConfigurationAsync(true);
                    ManageWindowsStartup(value);
                }
            }
        }

        private bool _detectDisconnections = false;
        public bool DetectDisconnections
        {
            get => _detectDisconnections;
            set
            {
                if (SetProperty(ref _detectDisconnections, value))
                {
                    _ = SaveConfigurationAsync(true);
                }
            }
        }

        private bool _useVpn = false;
        public bool UseVpn
        {
            get => _useVpn;
            set
            {
                if (SetProperty(ref _useVpn, value))
                {
                    _ = SaveConfigurationAsync(true);
                }
            }
        }

        public INetworkMonitorService NetworkMonitorService => _networkMonitorService;

        private DateTime _currentDateTime = DateTime.Now;
        public DateTime CurrentDateTime
        {
            get => _currentDateTime;
            set => SetProperty(ref _currentDateTime, value);
        }
        
        public bool IsConnecting
        {
            get => _isConnecting;
            set => SetProperty(ref _isConnecting, value);
        }

        public bool IsNotConnecting => !_isConnecting;

        private bool _isConnected = false;
        public bool IsConnected
        {
            get => _isConnected;
            set
            {
                if (SetProperty(ref _isConnected, value))
                {
                    OnPropertyChanged(nameof(IsNotConnected));
                    ((Command)ConnectCommand).ChangeCanExecute();
                    ((Command)DisconnectCommand).ChangeCanExecute();
                }
            }
        }

        public bool IsNotConnected => !_isConnected;
        

        private bool _isRefreshingTime = false;
        public bool IsRefreshingTime
        {
            get => _isRefreshingTime;
            set => SetProperty(ref _isRefreshingTime, value);
        }

        // Notification Properties
        private string _notificationMessage = string.Empty;
        public string NotificationMessage
        {
            get => _notificationMessage;
            set => SetProperty(ref _notificationMessage, value);
        }

        private string _notificationColor = "#107C10"; // Default Green
        public string NotificationColor
        {
            get => _notificationColor;
            set => SetProperty(ref _notificationColor, value);
        }

        private bool _isNotificationVisible = false;
        public bool IsNotificationVisible
        {
            get => _isNotificationVisible;
            set => SetProperty(ref _isNotificationVisible, value);
        }

        // New Notification System Properties
        private ObservableCollection<Notification> _notifications = new ObservableCollection<Notification>();
        public ObservableCollection<Notification> Notifications
        {
            get => _notifications;
            set => SetProperty(ref _notifications, value);
        }

        // VPN Properties
        public IVpnService VpnService => _vpnService;

        public bool IsVpnConnected => _vpnService.IsVpnConnected;

        public string VpnStatus => _vpnService.VpnStatus;

        public ICommand ConnectVpnCommand { get; }
        public ICommand DisconnectVpnCommand { get; }

        public ICommand ConnectCommand { get; }
        public ICommand DisconnectCommand { get; }
        public ICommand SaveConfigurationCommand { get; }
        public ICommand AddNewUserCommand { get; }
        public ICommand ManageUsersCommand { get; }
        public ICommand AddUserCommand { get; }
        public ICommand SaveNewUserCommand { get; }
        public ICommand EditUserCommand { get; }
        public ICommand DeleteUserCommand { get; }
        public ICommand ShowUsersCommand { get; }
        public ICommand RefreshHistoryCommand { get; }
        public ICommand ClearHistoryCommand { get; }
        public ICommand ExportHistoryCommand { get; }
        public ICommand UpdateNetworkInfoCommand { get; }
        public ICommand AddCurrentNetworkCommand { get; }
        public ICommand RemoveSelectedNetworkCommand { get; }
        public ICommand SelectNetworkCommand { get; }
        public ICommand ShowHelpCommand { get; }
        public ICommand RefreshTimeCommand { get; }

        public MainViewModel(IConfigurationService configurationService,
                            INautaAuthService authService,
                            INetworkMonitorService networkMonitorService,
                            IWindowsAuthService windowsAuthService,
                            IVpnService vpnService)
        {
            _configurationService = configurationService;
            _authService = authService;
            _networkMonitorService = networkMonitorService;
            _windowsAuthService = windowsAuthService;
            _vpnService = vpnService;
            
            Users = new ObservableCollection<User>();
            Users.CollectionChanged += (s, e) =>
            {
                OnPropertyChanged(nameof(HasUsers));
                OnPropertyChanged(nameof(NoUsers));
            };
            KnownNetworks = new ObservableCollection<Network>();
            ConnectionHistory = new ObservableCollection<ConnectionHistory>();
            
            _historyPath = Path.Combine(FileSystem.AppDataDirectory, "history.json");
            
            // Actualizar información de red periódicamente
            UpdateNetworkInfo();
            
            // Usar Dispatcher en lugar de Device.StartTimer (obsoleto)
            if (Application.Current?.Dispatcher != null)
            {
                Application.Current.Dispatcher.StartTimer(TimeSpan.FromSeconds(5), () =>
            {
                UpdateNetworkInfo();
                CurrentDateTime = DateTime.Now;
                return true; // Continuar el timer
            });
            }
            
            ConnectCommand = new Command(async () => await ConnectAsync(), () => !IsConnecting && !IsConnected);
            DisconnectCommand = new Command(async () => await DisconnectAsync(), () => !IsConnecting && IsConnected);
            SaveConfigurationCommand = new Command(async () => await SaveConfigurationAsync());
            AddNewUserCommand = new Command(async () => await AddNewUserAsync());
            SaveNewUserCommand = new Command(async () => await SaveNewUserAsync());
            SelectNetworkCommand = new Command<Network>(SelectNetwork);
            ManageUsersCommand = new Command(async () => await ManageUsersAsync());
            AddUserCommand = new Command(async () => await AddUserAsync());
            EditUserCommand = new Command<User>(async (user) => await EditUserAsync(user));
            DeleteUserCommand = new Command<User>(async (user) => await DeleteUserAsync(user));
            ShowUsersCommand = new Command(async () => await ShowUsersAsync());
            RefreshHistoryCommand = new Command(() => RefreshHistory());
            ClearHistoryCommand = new Command(async () => await ClearHistoryAsync());
            ExportHistoryCommand = new Command(async () => await ExportHistoryAsync());
            UpdateNetworkInfoCommand = new Command(() => UpdateNetworkInfo());
            AddCurrentNetworkCommand = new Command(() => AddCurrentNetwork());
            RemoveSelectedNetworkCommand = new Command(() => RemoveSelectedNetwork());
            ShowHelpCommand = new Command(async () => await ShowHelpAsync());
            RefreshTimeCommand = new Command(async () => await RefreshTimeAsync(), () => IsConnected && !IsRefreshingTime);

            // VPN Commands
            ConnectVpnCommand = new Command(async () => await ConnectVpnAsync());
            DisconnectVpnCommand = new Command(async () => await DisconnectVpnAsync());

            // LoadConfiguration(); // Removed duplicate and dangerous constructor calls
            
            // Suscribirse al cambio de red y propiedades del servicio
            _networkMonitorService.NetworkStatusChanged += OnNetworkStatusChanged;
            _networkMonitorService.InternetConnectivityChanged += OnInternetConnectivityChanged;
            if (_networkMonitorService is System.ComponentModel.INotifyPropertyChanged notifyService)
            {
                notifyService.PropertyChanged += OnServicePropertyChanged;
            }

            // Asegurar que el monitoreo inicie (si no estaba ya iniciado por LoadConfiguration -> AutoConnect)
            // Para ver la velocidad siempre, deberíamos iniciarlo, o solo cuando estamos en esta vista?
            // El usuario quiere verla en Acceso. Sería bueno iniciar el monitoreo siempre o al menos el de velocidad.
            _networkMonitorService.StartMonitoring();
        }

        private void OnInternetConnectivityChanged(object? sender, bool isConnected)
        {
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                try
                {
                    if (!isConnected && DetectDisconnections && IsConnected)
                    {
                        StatusText = "Desconectando por pérdida de internet...";
                        AddNotification("Conexión a internet perdida, desconectando de Nauta...", "warning");

                        await _authService.DisconnectAsync();

                        StatusText = "Desconectado por pérdida de internet";
                        IsConnected = false;
                        TimeConnected = "00:00:00";
                        TimeRemaining = "No disponible";

                        UpdateLastConnectionInHistory();
                        _connectionStartTime = null;
                        _reconnectAttempts = 0;
                        _isAutoReconnecting = false;
                    }
                    else if (isConnected && DetectDisconnections && IsConnected)
                    {
                        StatusText = "Verificando conectividad con portal Nauta...";
                        AddNotification("Verificando conectividad con portal Nauta...", "info");

                        bool canReachNauta = await _networkMonitorService.PingAsync("secure.etecsa.net");

                        if (!canReachNauta)
                        {
                            if (_reconnectAttempts >= MAX_RECONNECT_ATTEMPTS)
                            {
                                StatusText = "Error: máximo de reintentos alcanzado";
                                AddNotification($"No se pudo reconectar después de {_reconnectAttempts} intentos", "error");
                                _isAutoReconnecting = false;
                                _reconnectAttempts = 0;
                                return;
                            }

                            _isAutoReconnecting = true;
                            _reconnectAttempts++;
                            StatusText = $"Intentando reconectar ({_reconnectAttempts}/{MAX_RECONNECT_ATTEMPTS})...";
                            AddNotification($"Reconectando... intento {_reconnectAttempts} de {MAX_RECONNECT_ATTEMPTS}", "info");

                            await Task.Delay(2000 * _reconnectAttempts);
                            if (IsNotConnected)
                            {
                                await ConnectAsync();
                            }
                        }
                        else
                        {
                            StatusText = "✓ Conectado";
                            AddNotification("Conectividad restaurada", "success");
                            _reconnectAttempts = 0;
                            _isAutoReconnecting = false;
                        }
                    }
                    else if (isConnected && DetectDisconnections && IsNotConnected && AutoConnect)
                    {
                        if (!string.IsNullOrEmpty(CurrentUsername) && !string.IsNullOrEmpty(CurrentPassword))
                        {
                            if (_reconnectAttempts >= MAX_RECONNECT_ATTEMPTS)
                            {
                                _isAutoReconnecting = false;
                                _reconnectAttempts = 0;
                                return;
                            }

                            _isAutoReconnecting = true;
                            _reconnectAttempts++;
                            StatusText = $"Intentando reconectar ({_reconnectAttempts}/{MAX_RECONNECT_ATTEMPTS})...";
                            AddNotification($"Conexión restaurada, reconectando... intento {_reconnectAttempts}", "info");

                            await Task.Delay(2000 * _reconnectAttempts);
                            await ConnectAsync();
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Error en OnInternetConnectivityChanged: {ex}");
                    _isAutoReconnecting = false;
                }
            });
        }

        private void OnServicePropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (sender is NetworkMonitorService service)
            {
                if (e.PropertyName == nameof(NetworkMonitorService.UploadSpeed))
                {
                    UploadSpeed = service.UploadSpeed;
                }
                else if (e.PropertyName == nameof(NetworkMonitorService.DownloadSpeed))
                {
                    DownloadSpeed = service.DownloadSpeed;
                }
            }
        }
        
        private void OnNetworkStatusChanged(object? sender, string e)
        {
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                try
                {
                    var currentNetwork = _networkMonitorService.GetCurrentNetwork();
                    CurrentNetwork = currentNetwork;

                    // Solo procesar si es un cambio de red real (no InitialCheck)
                    if (e == "InitialCheck") return;

                    var isKnownNetwork = KnownNetworks.Count == 0 || KnownNetworks.Any(n => n.Ssid == currentNetwork);

                    if (isKnownNetwork && AutoConnect && !string.IsNullOrEmpty(CurrentUsername) && !string.IsNullOrEmpty(CurrentPassword) &&
                        StatusText != "✓ Conectado" && StatusText != "Conectando..." &&
                        !_isConnecting && !_isAutoReconnecting)
                    {
                        if (_reconnectAttempts >= MAX_RECONNECT_ATTEMPTS)
                        {
                            _reconnectAttempts = 0;
                            _isAutoReconnecting = false;
                            return;
                        }

                        _isAutoReconnecting = true;
                        _reconnectAttempts++;
                        AddNotification($"Cambiando a red conocida: {currentNetwork}, intentando reconectar ({_reconnectAttempts}/{MAX_RECONNECT_ATTEMPTS})...", "info");

                        await Task.Delay(2000);
                        if (IsNotConnected && !_isConnecting)
                        {
                            await ConnectAsync();
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Error en OnNetworkStatusChanged: {ex}");
                    _isAutoReconnecting = false;
                }
            });
        }
        
        private async Task ConnectAsync()
        {
            try
            {
                if (string.IsNullOrEmpty(CurrentUsername) || string.IsNullOrEmpty(CurrentPassword))
                {
                    AddNotification("Por favor ingrese usuario y contraseña", "error");
                    return;
                }
                
                IsConnecting = true;
                ((Command)ConnectCommand).ChangeCanExecute();
                ((Command)DisconnectCommand).ChangeCanExecute();
                
                try
                {
                    StatusText = "Conectando...";
                    
                    var success = await _authService.ConnectAsync(CurrentUsername, CurrentPassword);
                    if (success)
                    {
                        StatusText = "✓ Conectado";
                        IsConnected = true;
                        _connectionStartTime = DateTime.Now;
                        StartConnectionTimer();
                        
                        // Obtener el tiempo restante
                        var remainingTime = await _authService.GetRemainingTimeAsync();
                        TimeRemaining = remainingTime ?? "No disponible";
                        
                        // Agregar al historial
                        AddConnectionToHistory(CurrentUsername, TimeRemaining);

                        // Si se seleccionó "Recordar usuario", guardar/actualizar en la lista de usuarios
                        if (RememberCredentials)
                        {
                            var existingUser = Users.FirstOrDefault(u => u.Username == CurrentUsername);
                            if (existingUser != null)
                            {
                                existingUser.Password = CurrentPassword; // Actualizar contraseña si cambió
                            }
                            else
                            {
                                Users.Add(new User { Username = CurrentUsername, Password = CurrentPassword });
                            }
                        }
                        
                        // Always save configuration on successful connection to persist "Remember" state and credentials if applicable
                        await SaveConfigurationAsync(true);
                        
                        await SaveConfigurationAsync(true);

                        AddNotification("Conectado exitosamente al portal Nauta", "success");

                        // Reset auto-reconnect state on successful connection
                        _reconnectAttempts = 0;
                        _isAutoReconnecting = false;

                        // If VPN is enabled, activate it after 5 seconds
                        if (UseVpn)
                        {
                            // Wait 5 seconds before activating VPN
                            await Task.Delay(5000);

                            // Check if still connected before activating VPN
                            if (IsConnected)
                            {
                                await ConnectVpnAsync();
                            }
                        }
                    }
                    else
                    {
                        StatusText = "✗ Error de conexión";
                        AddNotification("No se pudo conectar al portal Nauta", "error");
                    }
                }
                finally
                {
                    IsConnecting = false;
                    ((Command)ConnectCommand).ChangeCanExecute();
                    ((Command)DisconnectCommand).ChangeCanExecute();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error crítico en ConnectAsync: {ex}");
                StatusText = "Error interno";
                AddNotification($"Ocurrió un error inesperado al conectar: {ex.Message}", "error");
            }
        }
        
        private bool _isDisconnecting = false;
        public bool IsDisconnecting
        {
            get => _isDisconnecting;
            set => SetProperty(ref _isDisconnecting, value);
        }

        private async Task DisconnectAsync()
        {
            IsConnecting = true;
            IsDisconnecting = true;
            ((Command)ConnectCommand).ChangeCanExecute();
            ((Command)DisconnectCommand).ChangeCanExecute();

            try
            {
                // If VPN is enabled, disconnect it first
                if (UseVpn && IsVpnConnected)
                {
                    await DisconnectVpnAsync();
                }

                // Wait 5 seconds before disconnecting from Nauta
                await Task.Delay(5000);

                var success = await _authService.DisconnectAsync();

                // Allow force disconnect or handle success
                if (success)
                {
                    StatusText = "Desconectado";
                    IsConnected = false;
                    TimeConnected = "00:00:00";
                    TimeRemaining = "No disponible";

                    // Actualizar historial con desconexión
                    UpdateLastConnectionInHistory();

                    _connectionStartTime = null;

                    // Reset auto-reconnect state on manual disconnect
                    _reconnectAttempts = 0;
                    _isAutoReconnecting = false;

                    if (Application.Current?.MainPage != null)
                        AddNotification("Desconectado correctamente", "success");
                }
                else
                {
                    AddNotification("No se pudo desconectar", "error");
                }
            }
            finally
            {
                IsConnecting = false;
                IsDisconnecting = false;
                ((Command)ConnectCommand).ChangeCanExecute();
                ((Command)DisconnectCommand).ChangeCanExecute();
            }
        }
        
        private async Task SaveConfigurationAsync(bool silent = false)
        {
            var config = new Configuration
            {
                Username = RememberCredentials ? CurrentUsername : string.Empty,
                Password = RememberCredentials ? CurrentPassword : string.Empty,
                RememberCredentials = RememberCredentials,
                AutoConnect = AutoConnect,
                StartWithWindows = StartWithWindows,
                DetectDisconnections = DetectDisconnections,
                UseVpn = UseVpn,
                Users = Users,
                KnownNetworks = KnownNetworks
            };

            await _configurationService.SaveConfigurationAsync(config);

            if (!silent)
            {
                AddNotification("Configuración guardada correctamente", "success");
            }
        }

        private async Task RefreshTimeAsync()
        {
            if (!IsConnected) return;

            try
            {
                IsRefreshingTime = true;
                ((Command)RefreshTimeCommand).ChangeCanExecute();
                
                    ((Command)RefreshTimeCommand).ChangeCanExecute();
                
                var remainingTime = await _authService.GetRemainingTimeAsync();
                if (remainingTime != null)
                {
                    TimeRemaining = remainingTime;
                    AddNotification("Tiempo actualizado", "success");
                }
                else
                {
                    TimeRemaining = "Error";
                    AddNotification("Error al actualizar tiempo", "error");
                }
            }
            finally
            {
                IsRefreshingTime = false;
                ((Command)RefreshTimeCommand).ChangeCanExecute();
            }
        }
        
        private async Task AddNewUserAsync()
        {
            var username = await Application.Current!.MainPage!.DisplayPromptAsync(
                "Agregar Usuario", 
                "Ingrese el nombre de usuario:", 
                "Agregar", 
                "Cancelar", 
                placeholder: "usuario@nauta.com.cu");
            
            if (string.IsNullOrWhiteSpace(username))
                return;
            
            // DisplayPromptAsync no soporta isPassword, usar DisplayAlert con entrada manual
            var password = await Application.Current!.MainPage!.DisplayPromptAsync(
                "Contraseña", 
                "Ingrese la contraseña:", 
                "Guardar", 
                "Cancelar", 
                placeholder: "Contraseña",
                keyboard: Keyboard.Default);
            
            if (string.IsNullOrWhiteSpace(password))
                return;
            
            var user = new User { Username = username, Password = password };
            var success = await _configurationService.AddUserAsync(user);
            
            if (success)
            {
                Users.Add(user);
                AddNotification($"Usuario '{username}' agregado correctamente", "success");
            }
            else
            {
                AddNotification("No se pudo agregar el usuario", "error");
            }
        }
        
        private async Task SaveNewUserAsync()
        {
            if (string.IsNullOrWhiteSpace(NewUsername) || string.IsNullOrWhiteSpace(NewPassword))
            {
                AddNotification("Completa todos los campos", "warning");
                return;
            }
            
            var user = new User { Username = NewUsername, Password = NewPassword };
            var success = await _configurationService.AddUserAsync(user);
            
            if (success)
            {
                Users.Add(user);
                NewUsername = string.Empty;
                NewPassword = string.Empty;
                OnPropertyChanged(nameof(NewUsername));
                OnPropertyChanged(nameof(NewPassword));
                AddNotification("Usuario guardado correctamente", "success");
            }
            else
            {
                AddNotification("No se pudo guardar el usuario", "error");
            }
        }
        
        private async Task LoadConfiguration()
        {
            try
            {
                var config = await _configurationService.LoadConfigurationAsync();
                
                if (!config.RememberCredentials) 
                {
                    CurrentUsername = string.Empty;
                    CurrentPassword = string.Empty;
                }
                else
                {
                    CurrentUsername = config.Username;
                    CurrentPassword = config.Password;
                }
                
                RememberCredentials = config.RememberCredentials;
                AutoConnect = config.AutoConnect;
                StartWithWindows = config.StartWithWindows;
                DetectDisconnections = config.DetectDisconnections;
                UseVpn = config.UseVpn;
                
                Users.Clear();
                foreach (var user in config.Users)
                {
                    Users.Add(user);
                }

                KnownNetworks.Clear();
                foreach (var network in config.KnownNetworks)
                {
                    KnownNetworks.Add(network);
                }
                
                // Iniciar el monitoreo de red
                _networkMonitorService.StartMonitoring();
                
                // Intentar auto-conexión si está habilitada
                if (AutoConnect)
                {
                    await TryAutoConnectAsync();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error al cargar configuración: {ex.Message}");
            }
        }

        private async Task TryAutoConnectAsync()
        {
            try
            {
                // Si no hay credenciales actuales, intentar usar el primer usuario guardado
                if (string.IsNullOrEmpty(CurrentUsername) || string.IsNullOrEmpty(CurrentPassword))
                {
                    if (Users.Count > 0)
                    {
                        var firstUser = Users[0];
                        CurrentUsername = firstUser.Username;
                        CurrentPassword = firstUser.Password;
                        Debug.WriteLine($"AutoConnect: Usando usuario guardado: {CurrentUsername}");
                    }
                    else
                    {
                        Debug.WriteLine("AutoConnect: No hay credenciales ni usuarios guardados");
                        return;
                    }
                }

                // Verificar que no estamos ya conectados
                if (IsConnected || _isConnecting)
                {
                    Debug.WriteLine("AutoConnect: Ya conectado o conectando");
                    return;
                }

                // Obtener la red actual
                var currentNetwork = _networkMonitorService.GetCurrentNetwork();
                CurrentNetwork = currentNetwork;

                // Verificar si es una red conocida o no hay redes guardadas
                var isKnownNetwork = KnownNetworks.Count == 0 || KnownNetworks.Any(n => n.Ssid == currentNetwork);

                if (!isKnownNetwork)
                {
                    Debug.WriteLine($"AutoConnect: Red '{currentNetwork}' no es conocida, no se autoconecta");
                    AddNotification($"Red '{currentNetwork}' no está registrada. Agregue la red en la pestaña Redes.", "info");
                    return;
                }

                Debug.WriteLine($"AutoConnect: Intentando conectar a {currentNetwork}...");
                StatusText = "Conectando automáticamente...";
                
                await ConnectAsync();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error en TryAutoConnectAsync: {ex.Message}");
                StatusText = "Error de conexión automática";
            }
        }
        
        private void StartConnectionTimer()
        {
            if (Application.Current?.Dispatcher != null)
            {
                Application.Current.Dispatcher.StartTimer(TimeSpan.FromSeconds(1), () =>
                {
                if (_connectionStartTime.HasValue)
                {
                    var elapsed = DateTime.Now - _connectionStartTime.Value;
                    TimeConnected = $"{elapsed.Hours:D2}:{elapsed.Minutes:D2}:{elapsed.Seconds:D2}";
                    return StatusText == "✓ Conectado"; // Continuar el timer mientras esté conectado
                }
                return false; // Detener el timer si no hay hora de inicio
            });
            }
        }

        private void SelectNetwork(Network network)
        {
            // Método para seleccionar una red de la lista
            if (network != null)
            {
                // Aquí se podría implementar la lógica para seleccionar una red
                // por ejemplo, guardarla como red predeterminada, etc.
            }
        }

        public void UpdateNetworkInfo()
        {
            var currentNetwork = _networkMonitorService.GetCurrentNetwork();
            MainThread.BeginInvokeOnMainThread(() =>
            {
                CurrentNetwork = currentNetwork;
            });
        }
        
        public void UpdateInfo()
        {
            UpdateNetworkInfo();
            MainThread.BeginInvokeOnMainThread(() =>
            {
                CurrentDateTime = DateTime.Now;
            });
        }

        public async void AddCurrentNetwork()
        {
            var currentNetwork = _networkMonitorService.GetCurrentNetwork();
            if (!string.IsNullOrEmpty(currentNetwork) && currentNetwork != "No conectado")
            {
                var network = new Network { Ssid = currentNetwork, DateAdded = DateTime.Now };
                var success = await _configurationService.AddKnownNetworkAsync(network);
                if (success)
                {
                    KnownNetworks.Add(network);
                    AddNotification($"Red '{currentNetwork}' agregada como conocida", "success");
                }
                else
                {
                    AddNotification("Ya existe una red con ese nombre", "error");
                }
            }
            else
            {
                AddNotification("No hay conexión a red Wi-Fi", "error");
            }
        }

        public async void RemoveSelectedNetwork()
        {
            if (KnownNetworks.Count == 0)
            {
                AddNotification("No hay redes para eliminar", "info");
                return;
            }
            
            var networkNames = KnownNetworks.Select(n => n.Ssid).ToArray();
            var selected = await Application.Current!.MainPage!.DisplayActionSheet(
                "Seleccione una red para eliminar:",
                "Cancelar",
                null,
                networkNames);
            
            if (selected != null && selected != "Cancelar")
            {
                var network = KnownNetworks.FirstOrDefault(n => n.Ssid == selected);
                if (network != null)
                {
                    var success = await _configurationService.RemoveKnownNetworkAsync(network.Ssid);
                    if (success)
                    {
                        KnownNetworks.Remove(network);
                        AddNotification($"Red '{selected}' eliminada", "success");
                    }
                }
            }
        }
        
        // Métodos de historial
        private void AddConnectionToHistory(string username, string timeRemaining)
        {
            var history = new ConnectionHistory
            {
                Username = username,
                TimeRemaining = timeRemaining,
                ConnectionDate = DateTime.Now.Date,
                ConnectionTime = DateTime.Now,
                Status = "En curso"
            };
            
            ConnectionHistory.Insert(0, history);
            SaveHistory();
        }
        
        private void UpdateLastConnectionInHistory()
        {
            var lastConnection = ConnectionHistory.FirstOrDefault(h => h.Status == "En curso");
            if (lastConnection != null)
            {
                lastConnection.DisconnectionTime = DateTime.Now;
                lastConnection.ConnectionDuration = (lastConnection.DisconnectionTime.Value - lastConnection.ConnectionTime);
                lastConnection.Status = "Completado";
                SaveHistory();
            }
        }
        
        private void LoadHistory()
        {
            try
            {
                if (File.Exists(_historyPath))
                {
                    var json = File.ReadAllText(_historyPath);
                    var history = JsonSerializer.Deserialize(json, AppJsonContext.Default.ListConnectionHistory);
                    if (history != null)
                    {
                        ConnectionHistory.Clear();
                        foreach (var item in history.OrderByDescending(h => h.ConnectionDate).ThenByDescending(h => h.ConnectionTime).Take(100))
                        {
                            ConnectionHistory.Add(item);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error al cargar historial: {ex.Message}");
            }
        }
        
        private void SaveHistory()
        {
            try
            {
                var history = ConnectionHistory.ToList();
                var json = JsonSerializer.Serialize(history, AppJsonContext.Default.ListConnectionHistory);
                File.WriteAllText(_historyPath, json);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error al guardar historial: {ex.Message}");
            }
        }
        
        public void RefreshHistory()
        {
            LoadHistory();
        }
        
        public async Task ClearHistoryAsync()
        {
            ConnectionHistory.Clear();
            try
            {
                if (File.Exists(_historyPath))
                {
                    File.Delete(_historyPath);
                }
                AddNotification("Historial limpiado correctamente", "success");
            }
            catch (Exception ex)
            {
                AddNotification($"Error al limpiar historial: {ex.Message}", "error");
            }
        }
        
        public async Task ExportHistoryAsync()
        {
            try
            {
                if (ConnectionHistory.Count == 0)
                {
                    AddNotification("No hay historial para exportar", "info");
                    return;
                }
                
                var filename = $"nauta_history_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
                var filePath = Path.Combine(FileSystem.AppDataDirectory, filename);
                
                using var writer = new StreamWriter(filePath);
                writer.WriteLine("HISTORIAL DE CONEXIONES NAUTA");
                writer.WriteLine(new string('=', 50));
                writer.WriteLine();
                
                foreach (var item in ConnectionHistory)
                {
                    writer.WriteLine($"Cuenta: {item.Username}");
                    writer.WriteLine($"Fecha/Hora de Conexión: {item.ConnectionDate:yyyy-MM-dd} {item.ConnectionTime:HH:mm:ss}");
                    if (item.DisconnectionTime.HasValue)
                    {
                        writer.WriteLine($"Fecha/Hora de Desconexión: {item.DisconnectionTime.Value:yyyy-MM-dd HH:mm:ss}");
                        writer.WriteLine($"Duración: {item.ConnectionDuration:hh\\:mm\\:ss}");
                    }
                    else
                    {
                        writer.WriteLine("Estado: En curso");
                    }
                    writer.WriteLine($"Tiempo Restante al Conectar: {item.TimeRemaining}");
                    writer.WriteLine(new string('-', 30));
                }
                
                AddNotification($"Historial exportado a:\n{filePath}", "success");
            }
            catch (Exception ex)
            {
                AddNotification($"Error al exportar historial: {ex.Message}", "error");
            }
        }

        private async Task ManageUsersAsync()
        {
            // Navegar directamente a la página de gestión de usuarios
            // Se ha eliminado la validación de autenticación de Windows a petición del usuario
            await Shell.Current.GoToAsync("UserManagementPage");
        }

        private async Task AddUserAsync()
        {
            if (string.IsNullOrWhiteSpace(NewUsername) || string.IsNullOrWhiteSpace(NewPassword))
            {
                AddNotification("Por favor ingrese usuario y contraseña", "error");
                return;
            }

            var user = new User { Username = NewUsername, Password = NewPassword };
            var success = await _configurationService.AddUserAsync(user);

            if (success)
            {
                Users.Add(user);
                NewUsername = string.Empty;
                NewPassword = string.Empty;
                AddNotification($"Usuario '{user.Username}' agregado correctamente", "success");
            }
            else
            {
                AddNotification("No se pudo agregar el usuario", "error");
            }
        }

        private async Task EditUserAsync(User user)
        {
            if (user == null)
                return;

            var newUsername = await Application.Current!.MainPage!.DisplayPromptAsync(
                "Editar Usuario",
                "Ingrese el nuevo nombre de usuario:",
                "Guardar",
                "Cancelar",
                initialValue: user.Username,
                placeholder: "usuario@nauta.com.cu");

            if (string.IsNullOrWhiteSpace(newUsername))
                return;

            var newPassword = await Application.Current!.MainPage!.DisplayPromptAsync(
                "Editar Contraseña",
                "Ingrese la nueva contraseña:",
                "Guardar",
                "Cancelar",
                initialValue: user.Password,
                placeholder: "Contraseña");

            if (string.IsNullOrWhiteSpace(newPassword))
                return;

            // Actualizar el usuario
            var index = Users.IndexOf(user);
            if (index >= 0)
            {
                user.Username = newUsername;
                user.Password = newPassword;
                Users[index] = user; // Esto dispara la notificación de cambio

                // Guardar la configuración actualizada
                var config = new Configuration
                {
                    Username = CurrentUsername,
                    Password = CurrentPassword,
                    RememberCredentials = RememberCredentials,
                    AutoConnect = AutoConnect,
                    Users = Users,
                    KnownNetworks = KnownNetworks
                };

                await _configurationService.SaveConfigurationAsync(config);
                AddNotification("Usuario actualizado correctamente", "success");
            }
        }

        private async Task DeleteUserAsync(User user)
        {
            if (user == null)
                return;

            bool confirm = await Application.Current!.MainPage!.DisplayAlert(
                "Confirmar Eliminación",
                $"¿Está seguro de que desea eliminar el usuario '{user.Username}'?",
                "Sí",
                "No");

            if (confirm)
            {
                var success = await _configurationService.RemoveUserAsync(user.Username);
                if (success)
                {
                    Users.Remove(user);
                    AddNotification("Usuario eliminado correctamente", "success");
                }
                else
                {
                    AddNotification("No se pudo eliminar el usuario", "error");
                }
            }
        }

        private async Task ShowUsersAsync()
        {
            if (Users.Count == 0)
            {
                AddNotification("No hay usuarios guardados", "info");
                return;
            }

            var userNames = Users.Select(u => u.Username).ToArray();
            var selectedUser = await Application.Current!.MainPage!.DisplayActionSheet(
                "Seleccionar Usuario:",
                null,
                null,
                userNames);

            if (!string.IsNullOrEmpty(selectedUser) && selectedUser != "Cancelar")
            {
                var user = Users.FirstOrDefault(u => u.Username == selectedUser);
                if (user != null)
                {
                    CurrentUsername = user.Username;
                    CurrentPassword = user.Password; // En una implementación real, desencriptar
                }
            }
        }
        private async Task ShowHelpAsync()
        {
            await Shell.Current.GoToAsync("HelpPage");
        }

        private void ManageWindowsStartup(bool enable)
        {
#if WINDOWS
            try
            {
                string runKey = "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run";
                string appName = "NautaAutoLogin";
                
                using (Microsoft.Win32.RegistryKey? key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(runKey, true))
                {
                    if (key == null) return;

                    if (enable)
                    {
                        // Obtener ruta del ejecutable actual
                        string exePath = Process.GetCurrentProcess().MainModule?.FileName ?? "";
                        if (string.IsNullOrEmpty(exePath)) return;
                        
                        // Si termina en "dotnet.exe" o "nauta-maui.dll", estamos en modo desarrollo o VS
                        // Pero intentaremos guardar lo que tenemos. En producción (Publish) debería ser el .exe correcto.
                        if (exePath.EndsWith(".dll")) 
                        {
                            exePath = exePath.Replace(".dll", ".exe");
                        }
                        
                        key.SetValue(appName, $"\"{exePath}\"");
                        Debug.WriteLine($"Startup activado: {exePath}");
                    }
                    else
                    {
                        key.DeleteValue(appName, false);
                        Debug.WriteLine("Startup desactivado");
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error cambiando startup: {ex.Message}");
            }
#endif
        }

        private void ShowNotification(string message, string type = "success")
        {
            NotificationMessage = message;
            NotificationColor = type == "success" ? "#107C10" : "#D13438"; // Green or Red
            IsNotificationVisible = true;

            // Auto ocultar después de 3 segundos
            if (Application.Current?.Dispatcher != null)
            {
                Application.Current.Dispatcher.StartTimer(TimeSpan.FromSeconds(3), () =>
                {
                    IsNotificationVisible = false;
                    return false; // Stop timer
                });
            }
        }

        public void AddNotification(string message, string type = "info", bool dismissible = true)
        {
            var notification = new Notification
            {
                Message = message,
                Type = type,
                IsDismissible = dismissible,
                Timestamp = DateTime.Now
            };

            // Add to the beginning of the list so new notifications appear on top
            MainThread.BeginInvokeOnMainThread(() =>
            {
                Notifications.Insert(0, notification);
            });

            // Auto-remove after 5 seconds
            Task.Delay(5000).ContinueWith(_ =>
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    if (Notifications.Contains(notification))
                    {
                        Notifications.Remove(notification);
                    }
                });
            });
        }

        private async Task ConnectVpnAsync()
        {
            try
            {
                // For now, we'll use placeholder values
                // In a real implementation, we would get these from user input or saved configuration
                string serverAddress = "vpn.example.com"; // This would come from configuration
                string username = "vpnuser"; // This would come from configuration
                string password = "vpnpass"; // This would come from secure storage

                bool success = await _vpnService.ConnectAsync(serverAddress, username, password);

                if (success)
                {
                    AddNotification("Conexión VPN establecida", "success");
                    Debug.WriteLine("VPN connection established successfully");
                }
                else
                {
                    AddNotification("Error al conectar a la VPN", "error");
                    Debug.WriteLine("Failed to establish VPN connection");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error connecting to VPN: {ex.Message}");
                AddNotification("Error al conectar a la VPN", "error");
            }
        }

        private async Task DisconnectVpnAsync()
        {
            try
            {
                bool success = await _vpnService.DisconnectAsync();

                if (success)
                {
                    AddNotification("Desconexión de VPN exitosa", "success");
                    Debug.WriteLine("VPN disconnected successfully");
                }
                else
                {
                    AddNotification("Error al desconectar de la VPN", "error");
                    Debug.WriteLine("Failed to disconnect from VPN");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error disconnecting from VPN: {ex.Message}");
                AddNotification("Error al desconectar de la VPN", "error");
            }
        }
    }
}