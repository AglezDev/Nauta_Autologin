@echo off
echo ========================================
echo Compilando y Ejecutando Nauta Auto Login - MAUI
echo ========================================
echo.

REM Cambiar al directorio del script
cd /d "%~dp0"

REM Verificar que existe el archivo .csproj
if not exist "NautaAutoLogin.csproj" (
    echo ERROR: No se encuentra el archivo NautaAutoLogin.csproj
    echo Asegurate de ejecutar este script desde la carpeta del proyecto.
    pause
    exit /b 1
)

REM Verificar si .NET SDK está instalado
dotnet --version >nul 2>&1
if %errorlevel% neq 0 (
    echo ERROR: .NET SDK no encontrado
    echo Por favor instala .NET 8.0 SDK desde: https://dotnet.microsoft.com/download
    pause
    exit /b 1
)

echo [1/2] Restaurando y compilando proyecto...
dotnet build -c Release
if %errorlevel% neq 0 (
    echo ERROR: Fallo al compilar el proyecto
    pause
    exit /b 1
)

echo.
echo [2/2] Ejecutando aplicacion...
echo.
dotnet run -c Release

if %errorlevel% neq 0 (
    echo.
    echo ERROR: Fallo al ejecutar la aplicacion
    pause
    exit /b 1
)

pause

