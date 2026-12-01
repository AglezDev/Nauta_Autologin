@echo off
setlocal EnableExtensions

REM Crea un ZIP para compartir; no compila ni modifica el proyecto original.
set "SRC=D:\PROYECTOS\otros NO TOCAR\nauta-auto-login\nauta-maui"
set "TEMP_COPY=%TEMP%\nauta-maui-share-%RANDOM%-%RANDOM%"

if not exist "%SRC%\." (
    echo ERROR: No se encuentra la carpeta del proyecto:
    echo %SRC%
    echo.
    echo Edita la variable SRC de este archivo si el proyecto esta en otra ruta.
    pause
    exit /b 1
)

mkdir "%TEMP_COPY%" >nul 2>&1
if errorlevel 1 (
    echo ERROR: No se pudo crear la carpeta temporal.
    pause
    exit /b 1
)

echo Copiando el proyecto a una carpeta temporal, sin modificar el original...
robocopy "%SRC%" "%TEMP_COPY%" /E /R:1 /W:1 /XD "bin" "obj" ".vs" ".git" "node_modules" ".gradle" /XF "*.user" "*.suo" ".env" ".env.*" "appsettings*.json" "secrets.json" "*.pfx" "*.p12" "*.keystore" "*.jks" "*.pem" "*.key" "google-services.json"
set "ROBOCOPY_RESULT=%ERRORLEVEL%"
if %ROBOCOPY_RESULT% GEQ 8 goto COPY_ERROR

for /f %%i in ('powershell.exe -NoProfile -Command "Get-Date -Format yyyyMMdd-HHmmss"') do set "STAMP=%%i"
if not defined STAMP set "STAMP=%RANDOM%"
set "ZIP=%USERPROFILE%\Desktop\nauta-maui-%STAMP%.zip"

echo Creando el ZIP en el Escritorio...
powershell.exe -NoProfile -ExecutionPolicy Bypass -Command "Compress-Archive -Path (Join-Path $env:TEMP_COPY '*') -DestinationPath $env:ZIP -CompressionLevel Optimal -Force"
if errorlevel 1 goto ZIP_ERROR
if not exist "%ZIP%" goto ZIP_ERROR

rmdir /s /q "%TEMP_COPY%" >nul 2>&1
echo.
echo Listo. Revisa este archivo antes de adjuntarlo:
echo %ZIP%
echo.
echo Se excluyeron carpetas compiladas y archivos de configuracion/credenciales comunes.
echo Comprueba que el ZIP no contenga contrasenas, tokens, certificados ni claves privadas.
pause
exit /b 0

:COPY_ERROR
echo.
echo ERROR: No se pudo copiar el proyecto completamente (Robocopy %ROBOCOPY_RESULT%).
echo La carpeta original no fue modificada.
rmdir /s /q "%TEMP_COPY%" >nul 2>&1
pause
exit /b %ROBOCOPY_RESULT%

:ZIP_ERROR
echo.
echo ERROR: No se pudo crear el ZIP con PowerShell.
echo La carpeta original no fue modificada.
rmdir /s /q "%TEMP_COPY%" >nul 2>&1
pause
exit /b 1
