@echo off
echo ========================================================
echo       GENERANDO VERSION PARA DISTRIBUCION (WIN64)
echo ========================================================
echo.

:: Limpiar publicaciones anteriores
if exist "Publicacion" (
    echo Limpiando carpeta Publicacion...
    rd /s /q "Publicacion"
)

echo Cerrando instancia abierta de la aplicacion (si existe)...
taskkill /F /IM NautaAutoLogin.exe >nul 2>&1

echo Compilando y Publicando...
echo Esto puede tardar unos minutos...
echo.

dotnet publish -f net8.0-windows10.0.19041.0 -c Release -p:WindowsPackageType=None -p:RuntimeIdentifier=win-x64 --self-contained -o Publicacion

if %ERRORLEVEL% NEQ 0 (
    echo.
    echo !!!!!!!!!!!!!!!! ERROR !!!!!!!!!!!!!!!!
    echo Hubo un error durante la publicacion.
    echo Revisa los mensajes de arriba.
    pause
    exit /b %ERRORLEVEL%
)

echo.
echo ========================================================
echo                 PUBLICACION COMPLETADA
echo ========================================================
echo.
echo Los archivos listos para distribuir estan en la carpeta:
echo    %~dp0Publicacion
echo.
echo Para distribuir:
echo 1. Entra a la carpeta "Publicacion".
echo 2. Busca el archivo "NautaAutoLogin.exe".
echo 3. Puedes comprimir toda la carpeta en un .ZIP o .RAR.
echo 4. Comparte ese archivo comprimido.
echo.
echo NOTA: Al ser "Self-Contained", no requiere que el usuario
echo tenga instalado .NET, ya viene incluido.
echo.
pause
