@echo off
echo ========================================
echo Compilando Nauta Auto Login - MAUI
echo ========================================
echo.

REM --- Configuracion de Logs ---
cd /d "%~dp0"
if not exist "logs" mkdir "logs"
FOR /f "tokens=2 delims==" %%a in ('wmic OS Get localdatetime /value') do set "dt=%%a"
set "log_file=logs\compilation_%dt:~0,4%-%dt:~4,2%-%dt:~6,2%_%dt:~8,2%-%dt:~10,2%-%dt:~12,2%.log"
echo Se guardara un log en: %log_file%
echo.
REM -----------------------------

REM Iniciar proceso y guardar log usando redireccion al final (o simple console)
REM Para ver errores en pantalla, NO usaremos el bloque ( ) >> log por ahora.

echo Log de Compilacion - %date% %time% > "%log_file%"
echo ------------------------------------- >> "%log_file%"

REM Verificar que existe el archivo .csproj
if not exist "NautaAutoLogin.csproj" (
    echo ERROR: No se encuentra el archivo NautaAutoLogin.csproj
    exit /b 1
)

echo.
echo [1/4] Limpiando proyecto (Eliminando bin y obj)...
if exist "bin" (
    echo Eliminando carpeta bin...
    rd /s /q "bin"
)
if exist "obj" (
    echo Eliminando carpeta obj...
    rd /s /q "obj"
)

echo.
echo [2/4] Restaurando paquetes NuGet...
dotnet restore
if %errorlevel% neq 0 (
    echo ERROR: Fallo al restaurar paquetes NuGet
    pause
    exit /b 1
)

echo.
echo [3/4] Compilando proyecto para Windows...
dotnet build -f net8.0-windows10.0.19041.0 -c Release
if %errorlevel% neq 0 (
    echo ERROR: Fallo al compilar el proyecto
    pause
    exit /b 1
)

echo.
echo [4/4] Publicando ejecutable para Windows...
dotnet publish -f net8.0-windows10.0.19041.0 -c Release -r win-x64 --self-contained -p:WindowsPackageType=None -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true
if %errorlevel% neq 0 (
    echo ERROR: Fallo al publicar el ejecutable
    pause
    exit /b 1
)

echo.
echo ========================================
echo Compilacion completada exitosamente!
echo ========================================
echo El ejecutable se encuentra en:
echo bin\Release\net8.0-windows10.0.19041.0\win-x64\publish\NautaAutoLogin.exe

echo.
echo Presione una tecla para salir...
pause
