@echo off
rem ============================================================
rem  Referrals Management System - dev server launcher
rem  Usage:   dev.cmd            (starts on http://localhost:9148)
rem           dev.cmd 5000       (custom port)
rem  Works on any Windows machine with IIS Express installed.
rem ============================================================
setlocal

set "APPS=%~dp01 Code Files\apps"
set "PORT=9148"
if not "%~1"=="" set "PORT=%~1"

if exist "%ProgramFiles%\IIS Express\iisexpress.exe" (
    set "IISEXPRESS=%ProgramFiles%\IIS Express\iisexpress.exe"
) else if exist "%ProgramFiles(x86)%\IIS Express\iisexpress.exe" (
    set "IISEXPRESS=%ProgramFiles(x86)%\IIS Express\iisexpress.exe"
) else (
    echo [dev] IIS Express was not found on this machine.
    echo [dev] Install it from: https://www.microsoft.com/en-us/download/details.aspx?id=48264
    exit /b 1
)

echo [dev] Starting Referrals Management System...
echo [dev] Open:  http://localhost:%PORT%/Default.aspx
echo [dev] Press Ctrl+C to stop.
"%IISEXPRESS%" /path:"%APPS%" /port:%PORT%
