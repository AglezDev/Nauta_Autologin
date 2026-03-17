# Environment State — Estado del Entorno de Desarrollo

> **Actualizar este archivo cuando cambie el estado del entorno**  
> Útil para que los agentes sepan qué está corriendo y qué no.

---

## Estado Actual

**Última verificación:** 2026-03-15

### Desarrollo Local

| Componente | Estado | Notas |
|------------|--------|-------|
| .NET 8.0 SDK | ✅ Instalado | win-x64 |
| MAUI Workload | ✅ Instalado | Windows |
| Dependencias NuGet | ✅ Restauradas | Newtonsoft.Json, System.Management |

### Estado del Build

```
Build:        ✅ Última compilación exitosa
Release:      ✅ bin\Release\net8.0-windows10.0.19041.0\win-x64\publish\
Executable:   ✅ NautaAutoLogin.exe generado
```

---

## Cómo Levantar el Entorno

### Prerrequisitos

1. **.NET 8.0 SDK** - https://dotnet.microsoft.com/download/dotnet/8.0
2. **Visual Studio 2022** (opcional) - con MAUI workload

### Opción 1: Scripts Batch (Recomendado)

```batch
:: Instalar dependencias
instalar_dependencias.bat

:: Compilar Release
compilar.bat

:: Ejecutar
ejecutar.bat

:: O todo en uno
compilar_y_ejecutar.bat
```

### Opción 2: dotnet CLI

```bash
# Restaurar dependencias
dotnet restore

# Compilar Debug
dotnet build

# Compilar Release
dotnet build -c Release

# Ejecutar
dotnet run

# Publicar self-contained
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true
```

---

## Archivos de Configuración

### Proyecto (.csproj)

```xml
<TargetFramework>net8.0-windows10.0.19041.0</TargetFramework>
<RuntimeIdentifier>win-x64</RuntimeIdentifier>
<UseMaui>true</UseMaui>
```

### Paquetes NuGet

| Paquete | Versión | Propósito |
|---------|---------|-----------|
| Microsoft.Maui.Controls | 8.0.3 | UI Framework |
| Microsoft.Extensions.Logging.Debug | 8.0.0 | Logging |
| Newtonsoft.Json | 13.0.3 | Serialización JSON |
| System.Management | 8.0.0 | WMI queries |

---

## Estructura de Archivos Locales

### Datos de Usuario

Ubicación: `%LOCALAPPDATA%\NautaAutoLogin\`

| Archivo | Descripción |
|---------|-------------|
| config.json | Configuración de la app |
| users.json | Usuarios guardados |
| networks.json | Redes WiFi conocidas |
| history.json | Historial de conexiones |

### Logs

Ubicación: `nauta-maui\logs\`

```
logs/
├── compilation_2025-12-31_22-23-38.log
├── compilation_2026-01-01_08-51-18.log
└── [fecha]_[descripcion].txt
```

---

## Problemas Comunes y Soluciones

### Error: .NET SDK no encontrado

```bash
# Verificar instalación
dotnet --version

# Si no está, descargar e instalar
# https://dotnet.microsoft.com/download/dotnet/8.0
```

### Error: MAUI workload no instalado

```bash
# Instalar workload
dotnet workload install maui
```

### Error: Puerto en uso (raro en desktop app)

```bash
# Ver procesos .NET
dotnet build --list-sdks

# Limpiar y reconstruir
dotnet clean
dotnet build
```

### Error: No se genera el ejecutable

```bash
# Verificar RuntimeIdentifier
dotnet build -c Release -r win-x64

# O publicar
dotnet publish -c Release -r win-x64 --self-contained
```

---

## URLs de Desarrollo

| Recurso | Ubicación |
|---------|-----------|
| Código | nauta-maui/ |
| Executable | bin/Release/net8.0-windows10.0.19041.0/win-x64/publish/ |
| Logs | logs/ |

---

## Comandos Útiles

```bash
# Restaurar paquetes
dotnet restore

# Compilar
dotnet build

# Compilar Release
dotnet build -c Release

# Ejecutar
dotnet run

# Publicar
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true

# Limpiar
dotnet clean

# Ver información del SDK
dotnet --info
```

---

## Checklist de Entorno Saludable

```
[ ] .NET 8.0 SDK instalado
[ ] dotnet --version responde
[ ] dotnet restore funciona sin errores
[ ] dotnet build compila sin errores
[ ] Ejecutable se genera en bin/Release
[ ] La app corre sincrash
```

---

**Responsable de actualizar:** Orquestador (O)  
**Frecuencia:** Cada vez que cambie el estado significativamente
