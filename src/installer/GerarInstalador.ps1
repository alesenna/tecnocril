# =============================================================================
# Script auxiliar para compilar o Tecnocril ERP em Release e gerar o instalador
# Uso: .\GerarInstalador.ps1
# =============================================================================
$ErrorActionPreference = 'Stop'

$installerDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$srcDir = Split-Path -Parent $installerDir
$slnPath = Join-Path $srcDir 'Tecnocril.sln'
$issPath = Join-Path $installerDir 'Tecnocril.iss'

Write-Host '1/2 Compilando Tecnocril.sln em modo Release...' -ForegroundColor Cyan
dotnet build $slnPath -c Release
if ($LASTEXITCODE -ne 0) { throw "Falha ao compilar $slnPath." }

$isccCandidates = @(
    (Join-Path $env:LOCALAPPDATA 'Programs\Inno Setup 6\ISCC.exe'),
    'C:\Program Files (x86)\Inno Setup 6\ISCC.exe',
    'C:\Program Files\Inno Setup 6\ISCC.exe'
)
$iscc = $isccCandidates | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $iscc) {
    $cmd = Get-Command ISCC.exe -ErrorAction SilentlyContinue
    if ($cmd) { $iscc = $cmd.Source }
}
if (-not $iscc) {
    throw 'Inno Setup 6 (ISCC.exe) nao encontrado. Instale o Inno Setup 6 para gerar o instalador.'
}

Write-Host "2/2 Gerando instalador com Inno Setup ($iscc)..." -ForegroundColor Cyan
& $iscc $issPath
if ($LASTEXITCODE -ne 0) { throw "Falha ao compilar instalador $issPath." }

Write-Host 'Instalador gerado com sucesso em src\installer\output\' -ForegroundColor Green
