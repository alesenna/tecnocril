@echo off
chcp 65001 >nul
echo =================================================================
echo   TECNOCRIL - Iniciando Servidor Local do App de Medicoes (5188)
echo =================================================================
dotnet run --project "%~dp0Tecnocril.MedicoesLocalServer.csproj" -- 5188
pause
