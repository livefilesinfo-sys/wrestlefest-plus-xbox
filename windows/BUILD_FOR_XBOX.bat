@echo off
title WrestleFest Plus for Xbox
if not exist "%~dp0builder\build.ps1" (
  echo.
  echo   Please unzip the download first:
  echo   right-click the zip, choose "Extract All", then open the new folder
  echo   and double-click BUILD_FOR_XBOX there.
  echo.
  pause
  exit /b 1
)
"%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe" -NoProfile -STA -ExecutionPolicy Bypass -File "%~dp0builder\build.ps1"
