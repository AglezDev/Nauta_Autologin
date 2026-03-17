using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Net.NetworkInformation;
using NautaAutoLogin.Models;

namespace NautaAutoLogin.Services
{
    public class NetworkMonitorService : INetworkMonitorService, INotifyPropertyChanged
    {
        private Timer? _timer;
        private Timer? _speedTimer;
        private Timer? _internetCheckTimer;
        private string _currentNetwork = string.Empty;
        private volatile bool _isMonitoring = false;
        private volatile bool _isConnectedToInternet = false;
        private int _pingFailureCount = 0;

        private long _prevBytesSent = 0;
        private long _prevBytesReceived = 0;
        private string _uploadSpeed = "0 KB/s";
        private string _downloadSpeed = "0 KB/s";

        public event EventHandler<string>? NetworkStatusChanged;
        public event EventHandler<bool>? InternetConnectivityChanged;
        public event PropertyChangedEventHandler? PropertyChanged;

        public bool IsMonitoring => _isMonitoring;

        public string CurrentNetwork
        {
            get => _currentNetwork;
            private set
            {
                if (_currentNetwork != value)
                {
                    _currentNetwork = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsConnectedToInternet
        {
            get => _isConnectedToInternet;
            private set
            {
                if (_isConnectedToInternet != value)
                {
                    _isConnectedToInternet = value;
                    OnPropertyChanged();
                    InternetConnectivityChanged?.Invoke(this, value);
                }
            }
        }

        public string UploadSpeed
        {
            get => _uploadSpeed;
            private set
            {
                if (_uploadSpeed != value)
                {
                    _uploadSpeed = value;
                    OnPropertyChanged();
                }
            }
        }

        public string DownloadSpeed
        {
            get => _downloadSpeed;
            private set
            {
                if (_downloadSpeed != value)
                {
                    _downloadSpeed = value;
                    OnPropertyChanged();
                }
            }
        }

        public async Task<bool> PingAsync(string host, int timeout = 3000)
        {
            try
            {
                using var ping = new Ping();
                var reply = await ping.SendPingAsync(host, timeout);
                return reply.Status == IPStatus.Success;
            }
            catch
            {
                return false;
            }
        }

        public string GetCurrentNetwork()
        {
            return GetWindowsNetworkName();
        }

        public void StartMonitoring()
        {
            if (_isMonitoring) return;

            _isMonitoring = true;
            CurrentNetwork = GetCurrentNetwork();

            // Timer para monitoreo de red (cambio de red) cada 5 segundos
            _timer = new Timer(async _ => await CheckNetworkStatusAsync(), null, TimeSpan.Zero, TimeSpan.FromSeconds(5));

            // Inicializar contadores previos
            UpdateNetworkStats(out _prevBytesSent, out _prevBytesReceived);

            // Timer para velocidad de red (cada 1 segundo)
            _speedTimer = new Timer(_ => CalculateNetworkSpeed(), null, TimeSpan.Zero, TimeSpan.FromSeconds(1));

            // Timer para verificar conectividad a internet (cada 10 segundos)
            _internetCheckTimer = new Timer(async _ => await CheckInternetConnectivityAsync(), null, TimeSpan.Zero, TimeSpan.FromSeconds(10));
        }

        public void StopMonitoring()
        {
            _isMonitoring = false;
            _timer?.Dispose();
            _timer = null;
            _speedTimer?.Dispose();
            _speedTimer = null;
            _internetCheckTimer?.Dispose();
            _internetCheckTimer = null;
        }

        private void CalculateNetworkSpeed()
        {
            if (!_isMonitoring) return;

            long currentBytesSent, currentBytesReceived;
            UpdateNetworkStats(out currentBytesSent, out currentBytesReceived);

            long bytesSentDelta = currentBytesSent - _prevBytesSent;
            long bytesReceivedDelta = currentBytesReceived - _prevBytesReceived;

            // Evitar valores negativos si se reinician las interfaces
            if (bytesSentDelta < 0) bytesSentDelta = 0;
            if (bytesReceivedDelta < 0) bytesReceivedDelta = 0;

            UploadSpeed = FormatSpeed(bytesSentDelta);
            DownloadSpeed = FormatSpeed(bytesReceivedDelta);

            _prevBytesSent = currentBytesSent;
            _prevBytesReceived = currentBytesReceived;
        }

        private void UpdateNetworkStats(out long bytesSent, out long bytesReceived)
        {
            bytesSent = 0;
            bytesReceived = 0;

            if (!NetworkInterface.GetIsNetworkAvailable()) return;

            var interfaces = NetworkInterface.GetAllNetworkInterfaces();
            foreach (var ni in interfaces)
            {
                // Solo considerar interfaces activas y que no sean loopback o túneles si es posible
                if (ni.OperationalStatus == OperationalStatus.Up &&
                    ni.NetworkInterfaceType != NetworkInterfaceType.Loopback &&
                    ni.NetworkInterfaceType != NetworkInterfaceType.Tunnel)
                {
                    var stats = ni.GetIPStatistics();
                    bytesSent += stats.BytesSent;
                    bytesReceived += stats.BytesReceived;
                }
            }
        }

        private string FormatSpeed(long bytesPerSecond)
        {
            if (bytesPerSecond < 1024)
                return $"{bytesPerSecond} B/s";
            else if (bytesPerSecond < 1024 * 1024)
                return $"{bytesPerSecond / 1024.0:F1} KB/s";
            else
                return $"{bytesPerSecond / (1024.0 * 1024.0):F1} MB/s";
        }

        private async Task CheckNetworkStatusAsync()
        {
            if (!_isMonitoring) return;

            try
            {
                var newNetwork = GetCurrentNetwork();

                if (newNetwork != CurrentNetwork)
                {
                    var oldNetwork = CurrentNetwork;
                    CurrentNetwork = newNetwork;

                    // Disparar evento de cambio de red
                    await MainThread.InvokeOnMainThreadAsync(() =>
                    {
                        NetworkStatusChanged?.Invoke(this, $"Cambio de red detectado: {oldNetwork} -> {newNetwork}");
                    });
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error en monitoreo de red: {ex.Message}");
            }
        }

        private string GetWindowsNetworkName()
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                try
                {
                    // Comando para obtener la red actual en Windows
                    var startInfo = new ProcessStartInfo
                    {
                        FileName = "netsh",
                        Arguments = "wlan show interfaces",
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        UseShellExecute = false,
                        CreateNoWindow = true
                    };

                    using var process = Process.Start(startInfo);
                    if (process != null)
                    {
                        var output = process.StandardOutput.ReadToEnd();
                        process.WaitForExit();

                        // Buscar el SSID en la salida
                        var lines = output.Split('\n');
                        foreach (var line in lines)
                        {
                            if (line.Contains("SSID", StringComparison.OrdinalIgnoreCase) && 
                                !line.Contains("BSSID", StringComparison.OrdinalIgnoreCase))
                            {
                                var parts = line.Split(':');
                                if (parts.Length > 1)
                                {
                                    var ssid = parts[1].Trim();
                                    if (!string.IsNullOrEmpty(ssid))
                                    {
                                        return ssid;
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Error al obtener red actual: {ex.Message}");
                }
            }

            return "No conectado";
        }
        
        private async Task CheckInternetConnectivityAsync()
        {
            if (!_isMonitoring) return;

            try
            {
                // Check connectivity to multiple hosts to be more reliable
                bool hasInternet = await PingAsync("8.8.8.8") || await PingAsync("1.1.1.1");

                if (!hasInternet)
                {
                    _pingFailureCount++;

                    // If we've had 5 consecutive ping failures, consider internet disconnected
                    if (_pingFailureCount >= 5 && IsConnectedToInternet)
                    {
                        IsConnectedToInternet = false;
                        Debug.WriteLine($"Internet connectivity lost after {_pingFailureCount} failed attempts");
                        _pingFailureCount = 0; // Reset counter
                    }
                }
                else
                {
                    // If we have internet, reset the failure counter
                    _pingFailureCount = 0;

                    if (!IsConnectedToInternet)
                    {
                        IsConnectedToInternet = true;
                        Debug.WriteLine("Internet connectivity restored");
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error checking internet connectivity: {ex.Message}");
                _pingFailureCount++;

                // If we've had 5 consecutive errors, consider internet disconnected
                if (_pingFailureCount >= 5 && IsConnectedToInternet)
                {
                    IsConnectedToInternet = false;
                    Debug.WriteLine($"Internet connectivity lost after {_pingFailureCount} errors");
                    _pingFailureCount = 0; // Reset counter
                }
            }
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}