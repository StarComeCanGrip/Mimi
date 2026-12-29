@echo off
setlocal
if not defined VCToolsInstallDir (
  call "%ProgramFiles%\Microsoft Visual Studio\18\Community\VC\Auxiliary\Build\vcvars64.bat" > nul
  if errorlevel 1 exit /b 1
)
if not defined CUDA_PATH set "CUDA_PATH=%ProgramFiles%\NVIDIA GPU Computing Toolkit\CUDA\v12.9"
if not exist artifacts\League mkdir artifacts\League
if "%1"=="suo" (
  cl /utf-8 /std:c++17 /fp:strict /O2 /openmp /EHsc /nologo /DENTRY_STUDY /Iartifacts\League "%~dp0teams.cpp" /Foartifacts\League\suo.obj /Feartifacts\League\suo.exe
  if errorlevel 1 exit /b 1
  exit /b 0
)
if "%1"=="entries" (
  cl /utf-8 /std:c++17 /fp:strict /O2 /openmp /EHsc /nologo /Iartifacts\League "%~dp0entries.cpp" /Foartifacts\League\entries.obj /Feartifacts\League\entries.exe
  if errorlevel 1 exit /b 1
  exit /b 0
)
cl /utf-8 /std:c++17 /fp:strict /O2 /openmp /EHsc /nologo /Iartifacts\League "%~dp0teams.cpp" /Foartifacts\League\teams.obj /Feartifacts\League\teams.exe
if errorlevel 1 exit /b 1
if "%1"=="teams" exit /b 0
cl /utf-8 /std:c++17 /fp:strict /O2 /openmp /EHsc /nologo /I"%CUDA_PATH%\include" /Iartifacts\League "%~dp0league.cpp" /Foartifacts\League\league.obj /Feartifacts\League\league.exe /link /LIBPATH:"%CUDA_PATH%\lib\x64" cuda.lib nvrtc.lib
exit /b %errorlevel%
