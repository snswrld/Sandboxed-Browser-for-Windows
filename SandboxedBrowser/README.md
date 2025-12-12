# Sandboxed Browser

A secure, sandboxed web browser for Windows that isolates browsing sessions and blocks all cookies.

## Features

- **Complete Sandbox Isolation**: Uses WebView2 with isolated user data directory
- **Cookie Blocking**: Automatically blocks and discards all cookies (session and persistent)
- **Network Isolation**: Browser runs with security restrictions and no-sandbox flags
- **Automatic Cleanup**: All browsing data is automatically deleted on exit
- **Simple GUI**: Easy-to-use interface with URL input and status monitoring

## Security Features

- Isolated temporary directory for all browser data
- Disabled web security for controlled environment
- Cookie interception and removal at HTTP level
- Periodic cookie cleanup
- No persistent storage of browsing data
- Automatic cleanup on application exit

## Build Instructions

### Prerequisites
- Windows 10/11 (64-bit)
- .NET 6.0 SDK or later
- Visual Studio 2022 (recommended) or Visual Studio Code

### Building from Source

1. **Clone or download the source code**
2. **Open Command Prompt/PowerShell in the project directory**
3. **Restore dependencies:**
   ```cmd
   dotnet restore
   ```
4. **Build the application:**
   ```cmd
   dotnet build --configuration Release
   ```
5. **Create standalone executable:**
   ```cmd
   dotnet publish --configuration Release --runtime win-x64 --self-contained true --output ./publish
   ```

### Alternative: Visual Studio Build

1. Open `SandboxedBrowser.csproj` in Visual Studio 2022
2. Set build configuration to "Release"
3. Build → Publish → Folder → Configure
4. Target Runtime: `win-x64`
5. Deployment Mode: `Self-contained`
6. Click "Publish"

## Usage

1. **Launch the application** (`SandboxedBrowser.exe`)
2. **Enter a URL** in the text field (default: https://www.google.com)
3. **Click "Launch Sandboxed Browser"**
4. **Browse safely** - all cookies are automatically blocked and discarded
5. **Monitor status** via the status indicators
6. **Close the application** to automatically cleanup all browsing data

## Technical Implementation

### Sandbox Architecture
- **WebView2**: Microsoft's modern web browser control
- **Isolated User Data**: Temporary directory created per session
- **Process Isolation**: WebView2 runs in separate process with restricted permissions
- **Memory-only Storage**: No persistent cookies or browsing data

### Cookie Blocking Mechanism
- **Request Interception**: Removes Cookie headers from outgoing requests
- **Response Filtering**: Strips Set-Cookie headers from incoming responses
- **Periodic Cleanup**: Timer-based cookie deletion every 5 seconds
- **Session Isolation**: Each session uses fresh, isolated storage

### Security Measures
- No admin privileges required
- Disabled dangerous browser features (autofill, password save, etc.)
- Restricted browser arguments for enhanced security
- Automatic cleanup prevents data persistence

## Dependencies

- **Microsoft.Web.WebView2** (1.0.2210.55): Modern web browser control
- **.NET 6.0**: Runtime framework
- **Windows Forms**: GUI framework

## License

MIT License - See source code for full license text.

## Compatibility

- **OS**: Windows 10 version 1903+ or Windows 11
- **Architecture**: x64 (64-bit)
- **Runtime**: .NET 6.0 or later
- **WebView2**: Automatically installed on Windows 11, may require installation on Windows 10

## Troubleshooting

### WebView2 Not Found
If you get WebView2 runtime errors:
1. Download WebView2 Runtime from Microsoft
2. Install the Evergreen Standalone Installer
3. Restart the application

### Permission Errors
- Ensure the application has write access to temp directory
- Run as regular user (admin not required)
- Check Windows Defender exclusions if needed

### Build Errors
- Verify .NET 6.0 SDK is installed: `dotnet --version`
- Clear NuGet cache: `dotnet nuget locals all --clear`
- Restore packages: `dotnet restore --force`