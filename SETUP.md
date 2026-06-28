# Setup Guide - WinUI3 AI Chat Application

This guide provides step-by-step instructions to build and run the application locally.

## Prerequisites

### Required
- **Windows 10/11** (WinUI3 is Windows-only)
- **.NET 10 SDK** - Download from [dotnet.microsoft.com](https://dotnet.microsoft.com/)
- **LM Studio** - Download from [lmstudio.ai](https://lmstudio.ai/)
- **Git** - For version control

### Optional but Recommended
- **Visual Studio 2024** - Community Edition free for learning
- **Visual Studio Code** - With C# Dev Kit extension

## Step 1: Clone or Extract Repository

```bash
cd C:\Users\YourUsername\Documents
git clone https://github.com/Botfrout10/winui-ai-local-app-.git
cd winui-ai-local-app-
```

## Step 2: Set Up LM Studio

1. Download and install **LM Studio** from [lmstudio.ai](https://lmstudio.ai/)
2. Launch LM Studio
3. Download a model (e.g., **Mistral 7B Instruct** - recommended starting point)
4. Click **Load Model** once downloaded
5. Once loaded, go to **Local Server** tab
6. Click **Start Server**
7. Verify it says: `Server listening on http://localhost:1234`

## Step 3: Build and Run Backend

### Open PowerShell or Command Prompt

```bash
cd AIChatBackend
```

### Option A: Simple Build & Run (Recommended)

```bash
# Restore packages and build
dotnet build

# Run the backend service
dotnet run --urls=http://localhost:5000
```

You should see:
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
```

### Option B: If Build Fails (File Lock Issues)

Try these steps:

```bash
# Clean previous build artifacts
dotnet clean

# Wait a moment
Start-Sleep -Seconds 2

# Remove obj directory manually if needed
Remove-Item -Recurse -Force .\obj -ErrorAction SilentlyContinue

# Restore and build
dotnet restore
dotnet build -c Debug
```

If issues persist:
1. Close any open instances of Visual Studio
2. Check if antivirus is blocking file access
3. Try building in Release mode: `dotnet build -c Release`

## Step 4: Build and Run Frontend

### Open a NEW PowerShell or Command Prompt window

```bash
cd AIChatApp

# Build the WinUI3 application
dotnet build

# Run the application
dotnet run
```

The WinUI3 window should open automatically.

## Step 5: Test the Application

1. **Create a conversation**: Click "New Chat" or similar button
2. **Type a message**: E.g., "Hello, what is 2+2?"
3. **Send**: Press Enter or click Send
4. **Watch the response stream**: You should see tokens appearing in real-time
5. **View history**: Click on the conversation in the sidebar to see past messages

## Troubleshooting

### Backend Issues

#### "Connection refused" when frontend tries to connect
- ✅ Backend running? Check: `http://localhost:5000/api/conversations`
- ✅ LM Studio running? Check: `http://localhost:1234` in browser
- ✅ Firewall allowing localhost? Try: `netstat -ano | findstr :5000`

#### Backend build fails with "Impossible de lire le fichier"
- This is a file lock issue (antivirus or VS locking files)
- Solutions:
  ```bash
  # Close Visual Studio completely
  # Then try:
  dotnet clean
  Start-Sleep -Seconds 2
  dotnet build
  ```
- If still failing, try Release build: `dotnet build -c Release`

#### Port 5000 already in use
```bash
# Find process using port 5000
netstat -ano | findstr :5000

# Kill the process (replace PID with actual number)
taskkill /PID <PID> /F

# Or use different port
dotnet run --urls=http://localhost:5001
# Then update frontend to use 5001
```

### Frontend Issues

#### "Cannot find dotnet.exe" or SDK not found
- Install .NET 10 SDK: [dotnet.microsoft.com](https://dotnet.microsoft.com/)
- Verify: `dotnet --version` should show 10.x.x

#### WinUI3 app won't launch
- Ensure Windows SDK 10.0.26100 or higher is installed
- Close any other instances of the app
- Try: `dotnet clean` then `dotnet run`

#### UI is blank or messages don't appear
- Check backend is running (`http://localhost:5000/api/conversations`)
- Open browser DevTools (F12) and check network requests
- Look for errors in backend console

### LM Studio Issues

#### Backend can't connect to LM Studio (status 404)
- Verify LM Studio server is running
- Check it's on `http://localhost:1234`
- Try in browser: `http://localhost:1234/v1/models`
- Should show your loaded model

#### LM Studio no model loaded
- Open LM Studio
- Click **Search Models** to find models
- Click **Download** on a model (Mistral 7B recommended)
- Once downloaded, click **Load Model**

### Database Issues

#### "Database is locked" error
- Close all instances of the application
- Delete `aichat.db` file if corrupted:
  ```bash
  cd AIChatBackend
  Remove-Item aichat.db -ErrorAction SilentlyContinue
  ```
- Restart backend and frontend

## Development Workflow

### Recommended Setup
1. **Terminal 1**: LM Studio running
2. **Terminal 2**: Backend (`cd AIChatBackend && dotnet run`)
3. **Terminal 3**: Frontend (`cd AIChatApp && dotnet run`)

### Making Changes

#### Backend Changes
```bash
cd AIChatBackend
# Make changes
dotnet build  # Verify compilation
# Restart backend (Ctrl+C then dotnet run)
```

#### Frontend Changes
```bash
cd AIChatApp
# Make changes
dotnet build  # Verify compilation
# Restart frontend (Ctrl+C then dotnet run)
```

### Committing Changes
```bash
git add .
git commit -m "feat: description of changes"
git push origin main
```

## Environment Variables (Optional)

You can override configuration via environment variables:

```bash
# Windows PowerShell
$env:LMStudio__ApiUrl = "http://localhost:1234/v1"

# Windows Command Prompt
set LMStudio__ApiUrl=http://localhost:1234/v1
```

## Performance Tips

- **LM Studio**: Use a quantized model (Q4_K) for better speed
- **Backend**: Run in Release mode for production: `dotnet run -c Release`
- **Database**: SQLite is fast for local use; scale to SQL Server if needed

## Next Steps

Once everything is running:

1. **Phase 2**: Implement markdown rendering and code highlighting
2. **Phase 3**: Add settings UI for model selection
3. **Phase 4**: Evaluate Copilot Agents integration

See `README.md` for full feature roadmap.

## Getting Help

- Check `README.md` for architecture and endpoints
- Review `Program.cs` for service configuration
- Inspect `MainWindow.xaml.cs` for UI event handlers
- Check LM Studio logs for API issues

---

**Last Updated**: June 2026
**Status**: MVP Ready for Testing
