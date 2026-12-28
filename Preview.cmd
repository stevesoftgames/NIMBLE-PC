@echo off
setlocal
cd /d "%~dp0"
set "SDK=dotnet"
if exist ".tools\dotnet.exe" set "SDK=.tools\dotnet.exe"
set "DOTNET_CLI_HOME=%CD%\.cli"
set "DOTNET_CLI_TELEMETRY_OPTOUT=1"
set "DOTNET_ADD_GLOBAL_TOOLS_TO_PATH=false"
set "DOTNET_GENERATE_ASPNET_CERTIFICATE=false"
call :build
if errorlevel 1 (
  echo Preview build or checks failed. Verify that the .NET 10 x64 SDK is available.
  pause
  exit /b 1
)
if /i "%~1"=="--check" exit /b 0
"%SDK%" src\Nimble.Desktop\bin\Release\net10.0-windows\win-x64\Nimble.Desktop.dll
exit /b %errorlevel%

:build
setlocal
set "APPDATA=%DOTNET_CLI_HOME%"
if not exist ".cli" mkdir ".cli"
"%SDK%" build Nimble.slnx -m:1 -c Release -p:RestoreSources="%CD%\.cli" -p:UseSharedCompilation=false || exit /b 1
"%SDK%" tests\Nimble.Checks\bin\Release\net10.0-windows\win-x64\Nimble.Checks.dll
exit /b %errorlevel%
