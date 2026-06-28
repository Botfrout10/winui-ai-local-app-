# Run script for WinUI3 AI Chat Application
# Starts backend and frontend services
# Usage: .\run.ps1 [-Backend] [-Frontend] [-BackendPort 5000]

param(
    [switch]$Backend = $true,
    [switch]$Frontend = $true,
    [int]$BackendPort = 5000
)

$currentDir = Get-Location

function Start-Backend {
    Write-Host ""
    Write-Host "Starting Backend Service..." -ForegroundColor Cyan
    Write-Host "Port: http://localhost:$BackendPort" -ForegroundColor Yellow
    
    Set-Location AIChatBackend
    Write-Host ""
    
    # Start backend in a new PowerShell window
    Start-Process powershell -ArgumentList "-NoExit", "-Command", `
        "Write-Host 'Backend starting...' -ForegroundColor Green; `
         `$env:ASPNETCORE_URLS = 'http://localhost:$BackendPort'; `
         dotnet run --urls=http://localhost:$BackendPort"
    
    Write-Host "✓ Backend started in new window" -ForegroundColor Green
    Set-Location $currentDir
    
    # Wait for backend to start
    Start-Sleep -Seconds 3
}

function Start-Frontend {
    Write-Host ""
    Write-Host "Starting Frontend Application..." -ForegroundColor Cyan
    
    Set-Location AIChatApp
    Write-Host ""
    
    # Start frontend in a new PowerShell window
    Start-Process powershell -ArgumentList "-NoExit", "-Command", `
        "Write-Host 'Frontend starting...' -ForegroundColor Green; `
         dotnet run"
    
    Write-Host "✓ Frontend started in new window" -ForegroundColor Green
    Set-Location $currentDir
}

Write-Host ""
Write-Host "======================================" -ForegroundColor Cyan
Write-Host "WinUI3 AI Chat - Run Script" -ForegroundColor Cyan
Write-Host "======================================" -ForegroundColor Cyan
Write-Host ""

# Check prerequisites
Write-Host "Checking prerequisites..." -ForegroundColor Yellow

$lmStudioPort = 1234
$lmStudioUrl = "http://localhost:$lmStudioPort"

# Try to connect to LM Studio
try {
    $response = Invoke-WebRequest -Uri $lmStudioUrl -TimeoutSec 2 -UseBasicParsing -ErrorAction Stop
    Write-Host "✓ LM Studio is running on $lmStudioUrl" -ForegroundColor Green
} catch {
    Write-Host ""
    Write-Host "⚠️  WARNING: LM Studio is not running!" -ForegroundColor Yellow
    Write-Host "Make sure LM Studio is running on $lmStudioUrl" -ForegroundColor Yellow
    Write-Host "Download: https://lmstudio.ai/" -ForegroundColor Cyan
    Write-Host ""
}

# Start services
if ($Backend) {
    Start-Backend
}

if ($Frontend) {
    Start-Sleep -Seconds 2
    Start-Frontend
}

Write-Host ""
Write-Host "======================================" -ForegroundColor Cyan
Write-Host "Services Started" -ForegroundColor Green
Write-Host "======================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Backend:  http://localhost:$BackendPort/api/conversations" -ForegroundColor Cyan
Write-Host "LM Studio: $lmStudioUrl" -ForegroundColor Cyan
Write-Host ""
Write-Host "Note: New PowerShell windows have been opened for each service." -ForegroundColor Yellow
Write-Host "Press Ctrl+C in each window to stop the services." -ForegroundColor Yellow
Write-Host ""
