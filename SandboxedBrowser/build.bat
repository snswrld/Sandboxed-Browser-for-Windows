@echo off
echo Building Sandboxed Browser...

REM Check if .NET SDK is installed
dotnet --version >nul 2>&1
if %errorlevel% neq 0 (
    echo ERROR: .NET SDK not found. Please install .NET 6.0 SDK or later.
    pause
    exit /b 1
)

REM Restore dependencies
echo Restoring NuGet packages...
dotnet restore
if %errorlevel% neq 0 (
    echo ERROR: Failed to restore packages.
    pause
    exit /b 1
)

REM Build application
echo Building application...
dotnet build --configuration Release
if %errorlevel% neq 0 (
    echo ERROR: Build failed.
    pause
    exit /b 1
)

REM Publish standalone executable
echo Publishing standalone executable...
dotnet publish --configuration Release --runtime win-x64 --self-contained true --output ./publish
if %errorlevel% neq 0 (
    echo ERROR: Publish failed.
    pause
    exit /b 1
)

echo.
echo SUCCESS: Build completed!
echo Executable location: .\publish\SandboxedBrowser.exe
echo.
pause