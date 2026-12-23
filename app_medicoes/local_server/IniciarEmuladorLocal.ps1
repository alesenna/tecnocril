# =============================================================================
# Inicia o Servidor Localhost do App Android de Medições (porta 5188)
# Usa automaticamente a conexão MySQL do seu src\Tecnocril.WinForms\App.config!
#
# - Navegador no PC:     http://localhost:5188/
# - Emulador Android:    http://10.0.2.2:5188/
# =============================================================================
$ErrorActionPreference = 'Stop'
$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$proj = Join-Path $scriptDir 'Tecnocril.MedicoesLocalServer.csproj'

Write-Host 'Compilando e iniciando Servidor Local de Medicoes (porta 5188)...' -ForegroundColor Cyan
dotnet run --project $proj -- 5188
