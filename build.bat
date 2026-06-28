@echo off
REM Build script for WinUI3 AI Chat Application
REM Usage: build.bat [backend|frontend|both|clean]

setlocal enabledelayedexpansion

if "%~1"=="" (
    set TARGET=both
) else (
    set TARGET=%~1
)

echo.
echo ======================================
echo WinUI3 AI Chat - Build Script
echo ======================================
echo Target: %TARGET%
echo.

if "%TARGET%"=="clean" (
    echo Cleaning backend...
    cd AIChatBackend
    call dotnet clean
    cd ..
    
    echo Cleaning frontend...
    cd AIChatApp
    call dotnet clean
    cd ..
    
    echo Clean complete.
    goto :eof
)

if "%TARGET%"=="backend" goto :build_backend
if "%TARGET%"=="frontend" goto :build_frontend
if "%TARGET%"=="both" goto :build_both

echo Invalid target. Use: backend, frontend, both, or clean
exit /b 1

:build_both
call :build_backend
if !errorlevel! neq 0 exit /b 1
call :build_frontend
exit /b !errorlevel!

:build_backend
echo.
echo [1/2] Building Backend...
cd AIChatBackend
call dotnet build
if !errorlevel! neq 0 (
    echo Backend build FAILED
    exit /b 1
)
cd ..
echo Backend build SUCCESS
exit /b 0

:build_frontend
echo.
echo [2/2] Building Frontend...
cd AIChatApp
call dotnet build
if !errorlevel! neq 0 (
    echo Frontend build FAILED
    exit /b 1
)
cd ..
echo Frontend build SUCCESS
exit /b 0
