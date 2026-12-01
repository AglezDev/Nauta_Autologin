# Nauta Auto Login - Versión MAUI .NET

Aplicación de Windows para conectarse automáticamente al portal Nauta de Cuba, desarrollada con .NET MAUI.

## Características

- ✅ Interfaz moderna con .NET MAUI
- ✅ Guardar credenciales de forma segura
- ✅ Recordar usuario y contraseña
- ✅ Conexión automática al iniciar el programa
- ✅ Botón de conectar/desconectar
- ✅ Indicador de estado de conexión
- 👥 Gestión de múltiples usuarios
- 📡 Monitoreo de red WiFi
- 📊 Historial de conexiones
- 💾 Exportar historial
- 🔄 Auto-conexión en redes conocidas

## Requisitos

- .NET 8.0 SDK o superior
- Visual Studio 2022 (recomendado) o Visual Studio Code
- Windows 10/11 (versión 1809 o superior)

## Instalación

### Opción 1: Usando Scripts Batch (Recomendado)

1. **Instalar dependencias:**
   - Doble clic en `instalar_dependencias.bat`
   - Esto restaurará todos los paquetes NuGet necesarios

2. **Ejecutar la aplicación:**
   - Doble clic en `ejecutar.bat`
   - O usar `compilar_y_ejecutar.bat` para compilar y ejecutar

3. **Compilar ejecutable:**
   - Doble clic en `compilar.bat`
   - El ejecutable estará en `bin\Release\net8.0-windows10.0.19041.0\win-x64\publish\`

### Opción 2: Usando Línea de Comandos

1. **Clonar o descargar el proyecto**

2. **Abrir el proyecto:**
   - Abre `NautaAutoLogin.csproj` en Visual Studio 2022
   - O usa la línea de comandos:
     ```bash
     dotnet restore
     ```

3. **Compilar el proyecto:**
   ```bash
   dotnet build
   ```

4. **Ejecutar la aplicación:**
   ```bash
   dotnet run
   ```

   O desde Visual Studio, presiona F5

## Uso

1. **Primera vez:**
   - Abre el programa
   - Ve a la pestaña "Acceso"
   - Ingresa tu usuario de Nauta (ejemplo: usuario@nauta.com.cu)
   - Ingresa tu contraseña
   - Marca "Recordar credenciales" si quieres guardar tus datos
   - Marca "Conectar automáticamente al iniciar" si quieres que se conecte solo
   - Haz clic en "Guardar Configuración"

2. **Conectar:**
   - Ve a la pestaña "Acceso"
   - Haz clic en el botón "Conectar"
   - El programa intentará conectarse al portal Nauta
   - Verás el estado de la conexión en pantalla

3. **Desconectar:**
   - Haz clic en "Desconectar" cuando termines de navegar
   - Esto cerrará tu sesión en el portal

## Pestañas de la Aplicación

### Acceso
- Ingresar credenciales
- Conectar/Desconectar
- Gestión de usuarios
- Estado de conexión

### Red
- Información de red actual (SSID, IP, Gateway)
- Gestión de redes conocidas
- Agregar/Eliminar redes

### Historial
- Ver historial de conexiones
- Exportar historial
- Limpiar historial

### Información
- Información del sistema
- Configuración actual
- Estado de conexión

## Crear ejecutable

### Opción 1: Usando Script Batch (Más fácil)

Simplemente ejecuta:
```bash
compilar.bat
```

El ejecutable estará en `bin\Release\net8.0-windows10.0.19041.0\win-x64\publish\NautaAutoLogin.exe`

### Opción 2: Desde Visual Studio

1. Click derecho en el proyecto → Publicar
2. Selecciona "Carpeta" como destino
3. Configura para "win-x64"
4. Publica

### Opción 3: Desde línea de comandos

```bash
dotnet publish -c Release -f net8.0-windows10.0.19041.0 -r win-x64 --self-contained -p:PublishSingleFile=true
```

El ejecutable estará en `bin/Release/net8.0-windows10.0.19041.0/win-x64/publish/`

## Configuración

La configuración se guarda automáticamente en:
- Windows: `%LOCALAPPDATA%\NautaAutoLogin\`

Archivos de configuración:
- `config.json` - Configuración principal
- `users.json` - Usuarios guardados
- `networks.json` - Redes conocidas
- `history.json` - Historial de conexiones
- `credentials.v1.bin` - Bóveda cifrada de credenciales, protegida con DPAPI para el usuario actual de Windows

### Seguridad de credenciales y conexión

- Las contraseñas guardadas se cifran con **Windows DPAPI (`CurrentUser`)** y se mantienen en `credentials.v1.bin`. Solo el mismo usuario de Windows puede descifrarlas; no se trata de un hash porque la aplicación necesita recuperar la contraseña para iniciar sesión en Nauta.
- `config.json` y `users.json` conservan preferencias, nombres de usuario y metadatos, pero no guardan contraseñas en claro. `networks.json` sigue guardando la configuración no sensible de redes conocidas.
- Al abrir una versión con contraseñas heredadas en los `config.json`/`users.json` de esta aplicación, la aplicación las pasa primero a DPAPI y verifica que la bóveda pueda leerse. Solo después elimina las propiedades `Password` de esos dos JSON; los demás campos se conservan. Archivos en otras rutas no forman parte de esa migración. Si el cifrado/verificado falla, los JSON heredados no se reescriben.
- Los guardados conservan propiedades JSON desconocidas en la configuración, usuarios y redes existentes; si DPAPI no puede abrir una bóveda existente, la aplicación no la reemplaza.
- La comunicación con `secure.etecsa.net:8443` usa la validación TLS predeterminada de .NET. Las redirecciones de solicitudes de autenticación solo se siguen si permanecen en HTTPS y en el mismo origen del portal.
- DPAPI protege datos en reposo frente a la lectura casual de los JSON, pero no protege contra malware ejecutado como el mismo usuario ni contra la inspección de memoria mientras la aplicación está iniciada.

## Estructura del Proyecto

```
nauta-maui/
├── NautaAutoLogin.csproj   # Archivo de proyecto
├── MauiProgram.cs          # Configuración de la aplicación
├── App.xaml                # Aplicación principal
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
│   └── InfoPage.xaml
├── Platforms/              # Código específico de plataforma
│   └── Windows/
└── Resources/              # Recursos (iconos, imágenes)
```

## Capturas de Pantalla

| Pantalla Principal | Gestión de Redes | Configuraciones |
| :---: | :---: | :---: |
| ![Pantalla 1](Screenshoots/Captura%20de%20pantalla%202026-12-01%20095317.png) | ![Pantalla 2](Screenshoots/Captura%20de%20pantalla%202026-12-01%20095326.png) | ![Pantalla 3](Screenshoots/Captura%20de%20pantalla%202026-12-01%20095340.png) |

## Solución de problemas

**Error de conexión:**
- Verifica que estés conectado a la red WiFi del router Nauta
- Verifica que tus credenciales sean correctas
- Intenta abrir el portal manualmente en el navegador primero

**El programa no compila:**
- Verifica que tengas .NET 8.0 SDK instalado
- Ejecuta `dotnet restore` para restaurar paquetes NuGet
- Verifica que Visual Studio 2022 esté actualizado

**El programa no guarda las credenciales:**
- Verifica que tengas permisos de escritura en `%LOCALAPPDATA%`
- Asegúrate de hacer clic en "Guardar Configuración"

## Tecnologías Utilizadas

- .NET MAUI 8.0
- C# 12
- XAML
- MVVM Pattern
- System.Net.Http (para conexiones HTTP)
- System.Management (para monitoreo de red)

## Licencia

Proyecto de código abierto para uso personal.
