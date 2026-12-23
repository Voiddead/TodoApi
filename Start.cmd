@echo off
cd /d "%~dp0"
dotnet run --launch-profile http
if errorlevel 1 pause
