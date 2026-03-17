@echo off
echo ========================================
echo Instalando dependencias - Nauta Auto Login MAUI
echo ========================================
echo.

REM Cambiar al directorio del script
cd /d "%~dp0"

REM Verificar si .NET SDK está instalado
dotnet --version >nul 2>&1
if %errorlevel% neq 0 (
    echo ERROR: .NET SDK no encontrado
    echo.
    echo Por favor instala .NET 8.0 SDK desde:
    echo https://dotnet.microsoft.com/download
    echo.
    pause
    exit /b 1
)

echo Verificando version de .NET SDK...
dotnet --version
echo.

echo Restaurando paquetes NuGet...
echo.
dotnet restore

if %errorlevel% neq 0 (
    echo.
    echo ERROR: Fallo al restaurar paquetes NuGet
    pause
    exit /b 1
)

echo.
echo ========================================
echo Dependencias instaladas correctamente!
echo ========================================
echo.
echo Ahora puedes ejecutar el proyecto con:
echo   ejecutar.bat
echo.
echo O compilar el proyecto con:
echo   compilar.bat
echo.
pause

