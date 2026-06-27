# Remove arquivos legados "Usuario" da API apos migracao para Empregado.
# Uso: .\scripts\cleanup-usuario-api-leftovers.ps1

$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $PSScriptRoot
$paths = @(
    "src\api\RegistrarPonto.Api\Controllers\UsuarioController.cs",
    "src\api\RegistrarPonto.Api\Authorization\UsuarioAutenticadoHandler.cs",
    "src\api\RegistrarPonto.Api\Authorization\UsuarioAutenticadoRequirement.cs",
    "src\api\RegistrarPonto.Api.Domain\Entities\Usuario.cs",
    "src\api\RegistrarPonto.Api.Application\Services\UsuarioService.cs",
    "src\api\RegistrarPonto.Api.Infrastructure\Repositories\UsuarioRepository.cs"
)

foreach ($relativePath in $paths) {
    $fullPath = Join-Path $root $relativePath
    if (Test-Path $fullPath) {
        Remove-Item $fullPath -Force
        Write-Host "Removido: $relativePath" -ForegroundColor Yellow
    }
}

Write-Host "Limpeza concluida. Controllers ativos: EmpregadoController." -ForegroundColor Green
