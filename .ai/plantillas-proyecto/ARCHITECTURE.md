# Architecture — Arquitectura del Sistema

> **⚠️ SOLO EL HUMANO O EL ORQUESTADOR PUEDEN MODIFICAR ESTE ARCHIVO**  
> Este documento define la arquitectura base del proyecto.

---

## Diagrama de Arquitectura

```
┌─────────────────────────────────────────────────────────────┐
│                    APLICACIÓN ESCRITORIO                     │
│                      (Windows 10/11)                         │
├─────────────────────────────────────────────────────────────┤
│  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐         │
│  │   Views     │  │ ViewModels  │  │  Services   │         │
│  │   (XAML)    │◄─┤   (MVVM)    │◄─┤  (Lógica)   │         │
│  └─────────────┘  └─────────────┘  └──────┬──────┘         │
│                                            │                │
│                                            ▼                │
│                                    ┌─────────────┐         │
│                                    │   Models    │         │
│                                    │  (Datos)    │         │
│                                    └─────────────┘         │
│                                            │                │
│                                            ▼                │
│                                    ┌─────────────┐         │
│                                    │ JSON Files  │         │
│                                    │  (Storage)  │         │
│                                    └─────────────┘         │
├─────────────────────────────────────────────────────────────┤
│                    EXTERNAL SERVICES                         │
│  ┌─────────────┐  ┌─────────────┐  ┌─────────────┐         │
│  │   Nauta     │  │  WiFi      │  │   HTTP     │         │
│  │   Portal    │  │  Network   │  │  Requests   │         │
│  └─────────────┘  └─────────────┘  └─────────────┘         │
└─────────────────────────────────────────────────────────────┘
```

---

## Componentes Principales

### 1. Views (Capa de Presentación)

**Tecnologías:**
- Framework: MAUI XAML
- Lenguaje: C# 12
- Pattern: Data Binding

**Estructura:**
```
Views/
├── AccessPage.xaml        # Login/Logout, credenciales
├── NetworkPage.xaml       # Info de red, redes conocidas
├── HistoryPage.xaml       # Historial de conexiones
├── SettingsPage.xaml      # Configuración VPN/app
├── InfoPage.xaml          # Información del sistema
└── HelpPage.xaml          # Ayuda yAcerca de
```

### 2. ViewModels (Capa de Lógica de Presentación)

**Pattern:** MVVM con INotifyPropertyChanged

**Estructura:**
```
ViewModels/
├── BaseViewModel.cs       # Clase base con INotifyPropertyChanged
├── MainViewModel.cs       # Lógica principal
└── [Feature]ViewModel.cs  # ViewModels específicos
```

**Responsabilidades:**
- Exponer propiedades para data binding
- Manejar comandos (ICommand)
- Coordinar servicios
- Manejar estado de UI

### 3. Services (Capa de Negocio)

**Tecnologías:**
- C# 12
- System.Net.Http
- Newtonsoft.Json

**Estructura:**
```
Services/
├── NautaAuthService.cs       # Autenticación Nauta
├── NetworkMonitorService.cs # Monitoreo WiFi
├── ConfigurationService.cs   # Gestión config
└── HistoryService.cs         # Historial conexiones
```

### 4. Models (Capa de Datos)

```
Models/
├── User.cs                  # Usuario Nauta
├── Network.cs               # Red WiFi
├── Configuration.cs          # Configuración app
├── ConnectionHistory.cs      # Registro conexión
└── LoginResult.cs           # Resultado login
```

### 5. Almacenamiento

**Tipo:** Archivos JSON locales

**Ubicación:** `%LOCALAPPDATA%\NautaAutoLogin\`

**Archivos:**
- `config.json` - Configuración principal
- `users.json` - Usuarios guardados
- `networks.json` - Redes conocidas
- `history.json` - Historial conexiones

---

## Flujos Principales

### 1. Login Automático

```
┌──────┐     ┌──────────────┐     ┌────────────┐     ┌─────────┐
│User UI│     │ AccessVM    │     │ NautaAuth  │     │ Nauta   │
└──┬───┘     └──────┬───────┘     └─────┬──────┘     └────┬────┘
   │                │                    │                 │
   │ Click Login    │                    │                 │
   │───────────────>│                    │                 │
   │                │                    │                 │
   │                │ LoginAsync()       │                 │
   │                │───────────────────>│                 │
   │                │                    │                 │
   │                │                    │ HTTP POST       │
   │                │                    │────────────────>│
   │                │                    │                 │
   │                │                    │ Response        │
   │                │                    │<────────────────│
   │                │                    │                 │
   │                │<───────────────────┤                 │
   │                │                    │                 │
   │ Update UI      │                    │                 │
   │<───────────────│                    │                 │
   │                │                    │                 │
```

### 2. Monitoreo de Red

```
┌─────────────┐     ┌──────────────┐     ┌────────────┐
│ NetworkVM   │     │ NetworkSvc   │     │ System.Net │
└──────┬──────┘     └──────┬───────┘     └─────┬──────┘
       │                  │                    │
       │ GetNetworks()    │                    │
       │─────────────────>│                    │
       │                  │                    │
       │                  │ WMI Query          │
       │                  │───────────────────>│
       │                  │                    │
       │                  │ Network Info       │
       │                  │<───────────────────│
       │                  │                    │
       │ Network List     │                    │
       │<─────────────────│                    │
       │                  │                    │
```

---

## Decisiones Arquitectónicas

### 1. Patrón MVVM

**Por qué:**
- Separación clara de responsabilidades
- Facilita testing de ViewModels
- Data binding nativo en XAML
- Patrón recomendado por Microsoft para MAUI

### 2. JSON Files en lugar de DB

**Por qué:**
- Aplicación de escritorio simple
- No requiere instalación de BD
- Facilita portabilidad
- Suficiente para el volumen de datos

### 3. Base64 para contraseñas

**Por qué:**
- Implementación simple inicial
- Advertencia en README sobre mejora needed

### 4. Self-contained deployment

**Por qué:**
- No requiere .NET instalado en cliente
- Facilita distribución
- Un solo archivo executable

---

## Seguridad

### Consideraciones Actuales

1. **Credenciales:** Almacenamiento básico (Base64)
2. **Puerto 80/443:** Comunicación HTTP/HTTPS
3. **Sistema de archivos:** Permisos de usuario Windows

### Mejoras Recomendadas

1. **Encriptación:** Usar DPAPI o AES para contraseñas
2. **Secure Storage:** MAUI SecureStorage
3. **HTTPS:** Forzar HTTPS en requests

---

## Referencias

- [.NET MAUI Documentation](https://docs.microsoft.com/es-es/dotnet/maui/)
- [MVVM Pattern](https://docs.microsoft.com/es-es/dotnet/maui/xaml/)
- [MAUI Community Toolkit](https://github.com/CommunityToolkit/Mvvm)

---

**Última actualización:** 2026-03-15
