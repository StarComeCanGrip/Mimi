@echo off
setlocal
cd /d "%~dp0"
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0scripts\Build.ps1" %*
set "buildExit=%ERRORLEVEL%"
pause
exit /b %buildExit%
