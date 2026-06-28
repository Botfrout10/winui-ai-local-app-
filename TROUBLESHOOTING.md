# Troubleshooting Guide

This document covers common issues and solutions for building and running the WinUI3 AI Chat application.

## Build Issues

### MSBuild File Lock Errors

**Symptom:**
```
error MSB3492: Impossible de lire le fichier existant "obj\Debug\net10.0\..."
```

**Causes:**
- Antivirus software blocking file access
- Visual Studio or other processes holding file handles
- Network drive latency

**Solutions:**

1. **Simple Recovery:**
   ```powershell
   # Clean and rebuild
   dotnet clean
   Start-Sleep -Seconds 2
   dotnet build
   ```

2. **Nuclear Option:**
   ```powershell
   # Remove obj and bin directories completely
   Remove-Item -Recurse -Force .\obj -ErrorAction SilentlyContinue
   Remove-Item -Recurse -Force .\bin -ErrorAction SilentlyContinue
   dotnet restore
   dotnet build
   ```

3. **Close All Instances:**
   - Close Visual Studio
   - Close any PowerShell or cmd windows running dotnet
   - Close any Explorer windows in the project directory
   - Wait 10 seconds
   - Try building again

4. **Antivirus Check:**
   - Temporarily disable antivirus
   - Try building
   - If successful, add project directory to antivirus whitelist

5. **Release Configuration:**
   ```powershell
   # Sometimes Debug config has issues
   dotnet build -c Release
   ```

### Port Already in Use

**Symptom:**
```
fail: Microsoft.Hosting.Lifetime[12]
      Hosting failed to start
```

**Solution:**
```powershell
# Find what's using port 5000
netstat -ano | findstr :5000

# Kill the process (replace PID with actual number)
taskkill /PID 12345 /F

# Or use a different port
$env:ASPNETCORE_URLS = "http://localhost:5001"
dotnet run
```

### SDK Not Found

**Symptom:**
```
A required .NET SDK cannot be found
```

**Solution:**
1. Download .NET 10 SDK from [dotnet.microsoft.com](https://dotnet.microsoft.com/)
2. Install it
3. Restart your terminal/IDE
4. Verify: `dotnet --version`

### Package Restore Issues

**Symptom:**
```
error NU1000: Unable to resolve dependency
```

**Solution:**
```powershell
# Clear NuGet cache
dotnet nuget locals all --clear

# Force restore
dotnet restore --no-cache

# Build
dotnet build
```

## Runtime Issues

### Backend Connection Refused

**Symptom:**
Frontend can't connect to backend API

**Debugging:**
```powershell
# Check if backend is running
curl http://localhost:5000/api/conversations

# Check if Windows Firewall is blocking
netstat -ano | findstr :5000

# Check backend logs for errors
```

**Solution:**
1. Ensure backend is running: `dotnet run --urls=http://localhost:5000`
2. Check firewall allows localhost on port 5000
3. Verify backend is listening: `netstat -ano | findstr :5000` should show a PID
4. Check for error messages in backend console

### LM Studio Connection Failed

**Symptom:**
```
Exception: Unable to connect to LM Studio at http://localhost:1234
```

**Debugging:**
```powershell
# Test LM Studio connectivity
curl http://localhost:1234/v1/models

# Should return JSON with available models
```

**Solution:**
1. Ensure LM Studio is running
2. Verify port 1234 is not blocked by firewall
3. Check LM Studio has a model loaded
4. Verify in browser: `http://localhost:1234`
5. Check LM Studio logs for errors

### Database Locked

**Symptom:**
```
SQLite Error 5: 'database is locked'
```

**Causes:**
- Multiple app instances accessing same database
- Database file corrupted

**Solution:**
```powershell
# Stop all instances of the app

# Delete the database (it will be recreated)
Remove-Item AIChatBackend\aichat.db -ErrorAction SilentlyContinue

# Restart backend (creates fresh database)
cd AIChatBackend
dotnet run
```

### Messages Not Appearing

**Symptom:**
- Send message button doesn't work
- Messages don't show in UI
- No backend errors

**Debugging:**
1. Open browser DevTools (F12)
2. Go to Network tab
3. Send a message
4. Look for failed requests
5. Check response status and body

**Solution:**
- Verify backend is running
- Check network requests are reaching backend
- Look for 404 or 500 errors
- Check backend console for exceptions

## Frontend Issues

### WinUI3 App Won't Start

**Symptom:**
```
Exception: System.DllNotFoundException: Unable to load DLL 'WindowsApp'
```

**Solution:**
1. Verify Windows SDK 10.0.26100 or higher is installed
2. Try: `winget install Microsoft.WindowsAppSDK`
3. Clean and rebuild: `dotnet clean && dotnet build`

### Blank UI / No Content Visible

**Causes:**
- Binding errors
- Backend not running
- Database not initialized

**Debugging:**
```csharp
// In MainWindow.xaml.cs, add debugging
Debug.WriteLine("LoadConversationsAsync called");
// Check Output window in Visual Studio
```

**Solution:**
1. Verify backend is running
2. Check database exists: `AIChatBackend/aichat.db`
3. Look for binding errors in Visual Studio Output window
4. Try restarting frontend

### High Memory Usage

**Causes:**
- Large number of messages in memory
- Memory leak in streaming handler

**Solution:**
1. Close and reopen app
2. Start with new conversation
3. If persists, check for debug output or error logs

## Deployment Issues

### Building for Release

**Issue:**
```
PublishSingleFile requires self-contained deployment
```

**Solution:**
```bash
# Build self-contained release
dotnet publish -c Release -p:PublishSingleFile=true \
  -p:SelfContained=true -p:RuntimeIdentifier=win-x64
```

### App Crashes on Different Machine

**Causes:**
- Missing .NET runtime
- Missing Windows App SDK
- Database not initialized

**Solution:**
1. Ensure target machine has .NET 10 Runtime installed
2. Install Windows App SDK: `winget install Microsoft.WindowsAppSDK`
3. Copy entire directory with database
4. Or regenerate database on first run

## Performance Optimization

### Slow Startup

**Solutions:**
- Use Release configuration: `dotnet run -c Release`
- Reduce model size in LM Studio
- Increase system RAM

### Slow Message Streaming

**Causes:**
- Network latency
- LM Studio CPU bound
- UI thread blocking

**Solutions:**
- Use faster model in LM Studio
- Ensure no other processes using CPU
- Check network connectivity

### High CPU Usage

**Causes:**
- Model inference in LM Studio
- UI re-rendering
- Inefficient event handlers

**Solutions:**
- Use quantized model (Q4_K or Q5_K)
- Reduce UI update frequency
- Profile code with Visual Studio Profiler

## Logging & Debugging

### Enable Debug Logging

Backend:
```csharp
// In Program.cs
builder.Logging.SetMinimumLevel(LogLevel.Debug);
```

Frontend:
```csharp
// In MainWindow.xaml.cs
System.Diagnostics.Debug.WriteLine($"[DEBUG] Message: {message}");
```

### Check Application Logs

**Backend:**
- Console output shows info/error messages
- Enable diagnostic mode: `DOTNET_ENVIRONMENT=Development dotnet run`

**Frontend:**
- Visual Studio Output window (View > Output)
- Debug logs appear when app runs in VS
- File-based logging can be added if needed

### Network Inspection

```powershell
# Monitor all traffic on port 5000
netsh trace start tracefile=C:\trace.etl interface=Loopback

# Run your app...

# Stop tracing
netsh trace stop

# View in Network Monitor or Wireshark
```

## Getting Help

1. **Check logs first** - frontend Output window, backend console
2. **Verify prerequisites** - .NET SDK, Windows App SDK, LM Studio
3. **Try clean rebuild** - `dotnet clean && dotnet build`
4. **Check GitHub Issues** - Similar problems might be documented
5. **Reproduce with new conversation** - Test case isolation

## Emergency Reset

If everything is broken:

```powershell
# Full nuclear reset
Remove-Item -Recurse -Force .\AIChatBackend\obj
Remove-Item -Recurse -Force .\AIChatBackend\bin
Remove-Item -Recurse -Force .\AIChatApp\obj
Remove-Item -Recurse -Force .\AIChatApp\bin
Remove-Item -Force .\AIChatBackend\aichat.db

# Restore packages and rebuild
dotnet restore
dotnet build

# Start fresh
.\run.ps1
```

---

**Last Updated**: June 2026
