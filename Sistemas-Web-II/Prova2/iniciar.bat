@echo off
rem Inicia API, Site e Desktop em janelas separadas (requer o .NET 8 SDK e o SQL Server em execução).
cd /d "%~dp0"

start "Prova2 - API (porta 5100)" cmd /k dotnet run --project Prova2.Api
timeout /t 8 /nobreak >nul
start "Prova2 - Site (porta 5200)" cmd /k dotnet run --project Prova2.Web
start "Prova2 - Desktop" cmd /k dotnet run --project Prova2.Desktop
