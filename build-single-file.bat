@echo off
chcp 65001 >nul
echo ===================================================
echo  InventoryMAUI Build Script (Windows Installer)
echo ===================================================
echo.

echo 1. Restaurando paquetes para Windows (win-x64)...
dotnet restore InventoryMAUI\InventoryMAUI.csproj -r win-x64 -p:TargetFramework=net10.0-windows10.0.19041.0 -p:WindowsPackageType=None -p:WindowsAppSDKSelfContained=true
if %errorlevel% neq 0 (
    echo [ERROR] Fallo en la restauracion.
    pause
    exit /b %errorlevel%
)

echo.
echo 2. Publicando aplicacion autocontenida (self-contained)...
dotnet publish InventoryMAUI\InventoryMAUI.csproj -f net10.0-windows10.0.19041.0 -r win-x64 -c Release -p:WindowsPackageType=None -p:WindowsAppSDKSelfContained=true -p:PublishReadyToRun=false --no-restore --self-contained true
if %errorlevel% neq 0 (
    echo [ERROR] Fallo en la publicacion.
    pause
    exit /b %errorlevel%
)

echo.
echo 3. Compilando instalador unico con Inno Setup...
set "ISCC="
if exist "%ProgramFiles(x86)%\Inno Setup 6\ISCC.exe" set "ISCC=%ProgramFiles(x86)%\Inno Setup 6\ISCC.exe"
if exist "%ProgramFiles%\Inno Setup 6\ISCC.exe" set "ISCC=%ProgramFiles%\Inno Setup 6\ISCC.exe"
if exist "%LOCALAPPDATA%\Programs\Inno Setup 6\ISCC.exe" set "ISCC=%LOCALAPPDATA%\Programs\Inno Setup 6\ISCC.exe"

if "%ISCC%"=="" (
    echo [ERROR] No se encontro Inno Setup 6 (ISCC.exe).
    echo La carpeta portable si se genero en:
    echo InventoryMAUI\bin\Release\net10.0-windows10.0.19041.0\win-x64\publish\
    pause
    exit /b 1
)

"%ISCC%" "installer\InventoryMAUI.iss"
if %errorlevel% neq 0 (
    echo [ERROR] Fallo al compilar el instalador con Inno Setup.
    pause
    exit /b %errorlevel%
)

echo.
echo ===================================================
echo  Build e instalador completados exitosamente!
echo ===================================================
echo.
echo Instalador unico (.exe):
echo dist\InventoryMAUI-Setup-1.1.0-win-x64.exe
echo.
pause
