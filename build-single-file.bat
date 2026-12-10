@echo off
echo ===================================================
echo  📦 InventoryMAUI Build Script (Single File Exe)
echo ===================================================
echo.

echo 1. Restaurando paquetes especificamente para Windows...
dotnet restore -r win10-x64 -p:TargetFramework=net10.0-windows10.0.19041.0 -p:WindowsPackageType=None -p:WindowsAppSDKSelfContained=true
if %errorlevel% neq 0 (
    echo [ERROR] Fallo en la restauracion.
    pause
    exit /b %errorlevel%
)

echo.
echo 2. Publicando archivo unico (.exe)...
dotnet publish -f net10.0-windows10.0.19041.0 -r win10-x64 -c Release -p:WindowsPackageType=None -p:WindowsAppSDKSelfContained=true --no-restore --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true
if %errorlevel% neq 0 (
    echo [ERROR] Fallo en la publicacion.
    pause
    exit /b %errorlevel%
)

echo.
echo ===================================================
echo  ✅ Build Completado Exitosamente!
echo ===================================================
echo.
echo Tu ejecutable se encuentra en:
echo bin\Release\net10.0-windows10.0.19041.0\win10-x64\publish\InventoryMAUI.exe
echo.
pause
