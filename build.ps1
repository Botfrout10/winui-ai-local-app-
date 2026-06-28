# Build script for WinUI3 AI Chat Application
# Usage: .\build.ps1 -Target backend|frontend|both|clean

param(
    [ValidateSet('backend', 'frontend', 'both', 'clean')]
    [string]$Target = 'both',
    [switch]$Release = $false
)

$config = if ($Release) { 'Release' } else { 'Debug' }
$currentDir = Get-Location

function Build-Backend {
    Write-Host ""
    Write-Host "[1/2] Building Backend..." -ForegroundColor Cyan
    
    Set-Location AIChatBackend
    $result = & dotnet build -c $config
    
    if ($LASTEXITCODE -ne 0) {
        Write-Host "❌ Backend build FAILED" -ForegroundColor Red
        Set-Location $currentDir
        exit 1
    }
    
    Set-Location $currentDir
    Write-Host "✓ Backend build SUCCESS" -ForegroundColor Green
}

function Build-Frontend {
    Write-Host ""
    Write-Host "[2/2] Building Frontend..." -ForegroundColor Cyan
    
    Set-Location AIChatApp
    $result = & dotnet build -c $config
    
    if ($LASTEXITCODE -ne 0) {
        Write-Host "❌ Frontend build FAILED" -ForegroundColor Red
        Set-Location $currentDir
        exit 1
    }
    
    Set-Location $currentDir
    Write-Host "✓ Frontend build SUCCESS" -ForegroundColor Green
}

function Clean-Projects {
    Write-Host ""
    Write-Host "Cleaning projects..." -ForegroundColor Cyan
    
    Write-Host "  - Cleaning Backend..."
    Set-Location AIChatBackend
    & dotnet clean | Out-Null
    Set-Location $currentDir
    
    Write-Host "  - Cleaning Frontend..."
    Set-Location AIChatApp
    & dotnet clean | Out-Null
    Set-Location $currentDir
    
    Write-Host "✓ Clean complete" -ForegroundColor Green
}

Write-Host ""
Write-Host "======================================" -ForegroundColor Cyan
Write-Host "WinUI3 AI Chat - Build Script" -ForegroundColor Cyan
Write-Host "======================================" -ForegroundColor Cyan
Write-Host "Target: $Target | Configuration: $config" -ForegroundColor Yellow
Write-Host ""

switch ($Target) {
    'backend' { Build-Backend }
    'frontend' { Build-Frontend }
    'both' {
        Build-Backend
        Build-Frontend
    }
    'clean' { Clean-Projects }
}

Write-Host ""
Write-Host "Build complete!" -ForegroundColor Green
