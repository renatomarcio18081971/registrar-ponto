# Remove artefatos locais antes de commit/push (bin, obj, caches, APK).
# Uso: .\scripts\cleanup-local.ps1

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$sln = Join-Path $root "registrar-ponto.sln"

Write-Host "Limpando build (dotnet clean)..." -ForegroundColor Cyan
dotnet clean $sln -c Debug | Out-Null
dotnet clean $sln -c Release | Out-Null

Write-Host "Removendo bin/ e obj/..." -ForegroundColor Cyan
Get-ChildItem -Path $root -Directory -Recurse -Force -ErrorAction SilentlyContinue |
    Where-Object { $_.Name -in @('bin', 'obj') } |
    ForEach-Object { Remove-Item -LiteralPath $_.FullName -Recurse -Force -ErrorAction SilentlyContinue }

$removeDirs = @(
    (Join-Path $root ".nuget-packages"),
    (Join-Path $root "artifacts"),
    (Join-Path $root ".vs"),
    (Join-Path $root ".tmp")
)

foreach ($dir in $removeDirs) {
    if (Test-Path $dir) {
        Write-Host "Removendo $dir..." -ForegroundColor Cyan
        Remove-Item -LiteralPath $dir -Recurse -Force -ErrorAction SilentlyContinue
    }
}

Write-Host ""
Write-Host "Limpeza concluida." -ForegroundColor Green
Write-Host "Pastas ignoradas pelo Git: bin/, obj/, .nuget-packages/, artifacts/, assinatura/, .vs/, .tmp/" -ForegroundColor DarkGray
