@echo off
setlocal
pushd "%~dp0.."
set "task=tests/CombatRecoveryChecks/Simulation/Zero/continuous.py"
if exist "artifacts\retrain10000\artifacts\ZeroTrial\continuous\state.json" if /I not "%~2"=="original" (
    cd /d "artifacts\retrain10000"
    set "task=../../tests/CombatRecoveryChecks/Simulation/Zero/continuous.py"
)
if /I "%~1"=="start" (
    powershell.exe -NoProfile -Command "Start-Process -FilePath 'py' -ArgumentList '-3.13 -X utf8 -u %task% start' -WorkingDirectory (Get-Location).Path -WindowStyle Hidden"
    powershell.exe -NoProfile -Command "Start-Sleep -Seconds 2"
)
if /I "%~1"=="pause" py -3.13 -X utf8 "%task%" pause
py -3.13 -X utf8 "%task%" status
if "%~1"=="" pause
popd
