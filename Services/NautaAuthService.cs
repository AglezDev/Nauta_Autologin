using System.Text;
using System.Text.Json;
using System.Net.Http;
using Microsoft.Extensions.Logging;
using NautaAutoLogin.Models;
using System.Text.RegularExpressions;
using System.Diagnostics;

namespace NautaAutoLogin.Services
{
    public class NautaSession
    {
        public string Username { get; set; } = string.Empty;
        public string CsrfHw { get; set; } = string.Empty;
        public string AttributeUuid { get; set; } = string.Empty;
        public string WlanUserIp { get; set; } = string.Empty;
        public string Ssid { get; set; } = "nauta_hogar"; // Default value or extracted
        public string LoggerId { get; set; } = string.Empty;
        public string WlanAcName { get; set; } = string.Empty;
        public string WlanMac { get; set; } = string.Empty;
        
        public bool IsValid => !string.IsNullOrEmpty(CsrfHw) && !string.IsNullOrEmpty(AttributeUuid) && !string.IsNullOrEmpty(Username);
    }

    public class NautaAuthService : INautaAuthService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<NautaAuthService>? _logger;
        private readonly HttpClientHandler _httpClientHandler;
        private readonly HttpClient _connectivityClient;
        
        // Almacenar la sesión activa
        private NautaSession? _currentSession;

        public NautaAuthService(ILogger<NautaAuthService>? logger = null)
        {
            _logger = logger;
            
            _httpClientHandler = new HttpClientHandler
            {
                UseCookies = true,
                CookieContainer = new System.Net.CookieContainer(),
                // Las redirecciones de solicitudes con credenciales se validan antes de seguirlas.
                AllowAutoRedirect = false
            };
            
            _httpClient = new HttpClient(_httpClientHandler)
            {
                Timeout = TimeSpan.FromSeconds(30),
                BaseAddress = new Uri("https://secure.etecsa.net:8443/")
            };

            // Sonda separada: no lleva credenciales ni comparte cookies con el portal Nauta.
            _connectivityClient = new HttpClient(new HttpClientHandler { AllowAutoRedirect = true })
            {
                Timeout = TimeSpan.FromSeconds(10)
            };
            
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/90.0.4430.212 Safari/537.36");
        }

        public async Task<bool> ConnectAsync(string username, string password)
        {
            try
            {
                _logger?.LogInformation($"Iniciando conexión para {username}...");
                
                // URL de Login
                var loginUrl = "https://secure.etecsa.net:8443/LoginServlet";
                
                var formData = new Dictionary<string, string>
                {
                    ["username"] = username,
                    ["password"] = password,
                    ["CSRFHW"] = "",
                    ["wlanuserip"] = "",
                    ["wlanacname"] = "",
                    ["wlanmac"] = ""
                };

                using var response = await SendNautaRequestAsync(HttpMethod.Post, loginUrl, formData);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    // Buscar indicadores de éxito
                    if (responseContent.Contains("ATTRIBUTE_UUID") && responseContent.Contains("CSRFHW"))
                    {
                        // Parsear tokens
                        _currentSession = ExtractSessionInfo(responseContent, username);
                        
                        if (_currentSession.IsValid)
                        {
                            _logger?.LogInformation("✓ Conexión exitosa y tokens extraídos.");
                            return true;
                        }
                        else 
                        {
                            _logger?.LogWarning("Login parece exitoso pero no se pudieron extraer los tokens completos.");
                            // A veces el portal redirige o la estructura cambia, pero si logramos login básico, retornamos true
                            // Aunque el logout/tiempo podría fallar.
                            return true;
                        }
                    }
                    else if (responseContent.Contains("bienvenido") || responseContent.Contains("logout"))
                    {
                        // Login simple sin tokens visibles (raro en versiones nuevas)
                        _logger?.LogInformation("✓ Conexión exitosa (Simple).");
                        _currentSession = new NautaSession { Username = username }; 
                        return true;
                    }
                }
                
                _logger?.LogWarning("Fallo en login. Respuesta: " + response.StatusCode);
                return false;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Excepción en ConnectAsync");
                return false;
            }
        }

        private async Task<HttpResponseMessage> SendNautaRequestAsync(
            HttpMethod method,
            string url,
            IReadOnlyDictionary<string, string>? formData = null)
        {
            var requestUri = new Uri(url, UriKind.Absolute);
            if (!IsAllowedNautaUri(requestUri))
                throw new InvalidOperationException("La solicitud Nauta debe usar el origen HTTPS configurado.");

            for (var redirectCount = 0; redirectCount <= 5; redirectCount++)
            {
                using var request = new HttpRequestMessage(method, requestUri);
                if (method == HttpMethod.Post && formData != null)
                    request.Content = new FormUrlEncodedContent(formData);

                var response = await _httpClient.SendAsync(request);
                var statusCode = (int)response.StatusCode;
                var isRedirect = statusCode is 301 or 302 or 303 or 307 or 308;
                if (!isRedirect || response.Headers.Location == null)
                    return response;

                var nextUri = new Uri(requestUri, response.Headers.Location);
                if (!IsAllowedNautaUri(nextUri))
                {
                    _logger?.LogWarning("Se bloqueó una redirección Nauta fuera del origen HTTPS permitido.");
                    return response;
                }

                if (redirectCount == 5)
                {
                    _logger?.LogWarning("Se alcanzó el límite de redirecciones del portal Nauta.");
                    return response;
                }

                var changesPostToGet = ((statusCode == 301 || statusCode == 302) && method == HttpMethod.Post) ||
                                       (statusCode == 303 && method != HttpMethod.Head);
                if (changesPostToGet)
                {
                    method = HttpMethod.Get;
                    formData = null;
                }

                response.Dispose();
                requestUri = nextUri;
            }

            throw new InvalidOperationException("No se pudo completar la solicitud al portal Nauta.");
        }

        private static bool IsAllowedNautaUri(Uri uri) =>
            string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(uri.Host, "secure.etecsa.net", StringComparison.OrdinalIgnoreCase) &&
            uri.Port == 8443 &&
            string.IsNullOrEmpty(uri.UserInfo);

        private NautaSession ExtractSessionInfo(string html, string username)
        {
            var session = new NautaSession { Username = username };
            
            try 
            {
                // Extraer CSRFHW
                var matchCsrf = Regex.Match(html, @"CSRFHW\s*[=:]\s*[""']?([a-fA-F0-9]+)[""']?");
                if (!matchCsrf.Success) matchCsrf = Regex.Match(html, @"CSRFHW=([a-fA-F0-9]+)"); // URL param style
                if (matchCsrf.Success) session.CsrfHw = matchCsrf.Groups[1].Value;

                // Extraer UUID
                var matchUuid = Regex.Match(html, @"ATTRIBUTE_UUID\s*[=:]\s*[""']?([a-fA-F0-9]+)[""']?"); 
                if (!matchUuid.Success) matchUuid = Regex.Match(html, @"ATTRIBUTE_UUID=([a-fA-F0-9]+)");
                if (matchUuid.Success) session.AttributeUuid = matchUuid.Groups[1].Value;

                // Extraer wlanuserip
                var matchIp = Regex.Match(html, @"wlanuserip\s*[=:]\s*[""']?(\d+\.\d+\.\d+\.\d+)[""']?");
                if (!matchIp.Success) matchIp = Regex.Match(html, @"wlanuserip=(\d+\.\d+\.\d+\.\d+)");
                if (matchIp.Success) session.WlanUserIp = matchIp.Groups[1].Value;

                // Extraer loggerId si existe explicitamente, si no, construirlo?
                // En el ejemplo del usuario: loggerId=20251225195142874+213735511594@nautaplus
                // Parece un timestamp + username. Trataremos de buscarlo.
                var matchLogger = Regex.Match(html, @"loggerId\s*[=:]\s*[""']?([^""'&]+)[""']?");
                if (matchLogger.Success) 
                    session.LoggerId = matchLogger.Groups[1].Value;
                else
                    session.LoggerId = $"{DateTime.Now:yyyyMMddHHmmssfff}+{username}"; // Fallback format

                // Extraer SSID por si acaso
                var matchSsid = Regex.Match(html, @"ssid\s*[=:]\s*[""']?([^""'&]+)[""']?");
                if (matchSsid.Success) session.Ssid = matchSsid.Groups[1].Value;
            }
            catch (Exception ex)
            {
                _logger?.LogError($"Error parseando tokens: {ex.Message}");
            }

            return session;
        }

        public async Task<string?> GetRemainingTimeAsync()
        {
            if (_currentSession == null || !_currentSession.IsValid) return "No disponible";

            try
            {
                var url = "https://secure.etecsa.net:8443/EtecsaQueryServlet";
                
                // Construir POST data exacto
                var formData = new Dictionary<string, string>
                {
                    ["op"] = "getLeftTime",
                    ["ATTRIBUTE_UUID"] = _currentSession.AttributeUuid,
                    ["CSRFHW"] = _currentSession.CsrfHw,
                    ["wlanuserip"] = _currentSession.WlanUserIp,
                    ["ssid"] = _currentSession.Ssid,
                    ["loggerId"] = _currentSession.LoggerId,
                    ["domain"] = "",
                    ["username"] = _currentSession.Username,
                    ["wlanacname"] = _currentSession.WlanAcName,
                    ["wlanmac"] = _currentSession.WlanMac
                };

                using var response = await SendNautaRequestAsync(HttpMethod.Post, url, formData);
                
                if (response.IsSuccessStatusCode)
                {
                    var responseText = await response.Content.ReadAsStringAsync();
                    // El usuario indica que devuelve el tiempo directo, ej: "625:51:15" 
                    // O a veces "errorop"
                    
                    if (responseText.Contains("errorop")) return "Error";
                    return responseText.Trim();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error obteniendo tiempo: {ex.Message}");
            }
            
            return "No disponible";
        }

        public async Task<bool> DisconnectAsync()
        {
            if (_currentSession == null || !_currentSession.IsValid) 
            {
                _logger?.LogWarning("Intentando desconectar sin sesión válida. Forzando logout genérico.");
                // Intentar logout genérico si no hay sesión capturada
            }

            try
            {
                var url = "https://secure.etecsa.net:8443/LogoutServlet";
                
                var formData = new Dictionary<string, string>
                {
                    ["ATTRIBUTE_UUID"] = _currentSession?.AttributeUuid ?? "",
                    ["CSRFHW"] = _currentSession?.CsrfHw ?? "",
                    ["wlanuserip"] = _currentSession?.WlanUserIp ?? "",
                    ["ssid"] = _currentSession?.Ssid ?? "nauta_hogar",
                    ["loggerId"] = _currentSession?.LoggerId ?? "",
                    ["domain"] = "",
                    ["username"] = _currentSession?.Username ?? "",
                    ["wlanacname"] = "",
                    ["wlanmac"] = "",
                    ["remove"] = "1"
                };

                using var response = await SendNautaRequestAsync(HttpMethod.Post, url, formData);
                var responseText = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                     if (responseText.Contains("SUCCESS") || responseText.Contains("REMOVE_AUTHINFO_SUCCESS"))
                     {
                         _currentSession = null; // Limpiar sesión
                         return true;
                     }
                }
                
                // Fallback: Intentar método GET si POST falla
                // A veces el logout por GET a LogoutServlet también funciona si las cookies se mantienen
                using var getResponse = await SendNautaRequestAsync(HttpMethod.Get, url);
                if (getResponse.IsSuccessStatusCode) return true;
                
                return false;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> IsConnectedAsync()
        {
            try
            {
                using var response = await _connectivityClient.GetAsync("http://www.google.com");
                var finalUri = response.RequestMessage?.RequestUri?.ToString() ?? "";
                return !finalUri.Contains("secure.etecsa.net");
            }
            catch
            {
                return false;
            }
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
            _httpClientHandler?.Dispose();
            _connectivityClient?.Dispose();
        }
    }
}
