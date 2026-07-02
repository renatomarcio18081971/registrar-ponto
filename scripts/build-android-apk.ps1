# Gera APK Release assinado para instalação em dispositivo Android (testes).
# Uso: .\scripts\build-android-apk.ps1

$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $PSScriptRoot
$project = Join-Path $root "src\app\RegistrarPonto.App\RegistrarPonto.App.csproj"
$publishDir = Join-Path $root "src\app\RegistrarPonto.App\bin\Release\net9.0-android\publish"
$artifactsDir = Join-Path $root "artifacts"
$buildStarted = Get-Date

# Release nao deve embutir certificado de debug local.
$certRawDir = Join-Path $root "src\app\RegistrarPonto.App\Platforms\Android\Resources\raw"
foreach ($file in @("server", "server.crt")) {
    $path = Join-Path $certRawDir $file
    if (Test-Path $path) {
        Remove-Item $path -Force
        Write-Host "Removido certificado de debug antes do build Release: $path" -ForegroundColor DarkGray
    }
}

Write-Host "Restaurando dependencias..." -ForegroundColor Cyan
dotnet restore $project
if ($LASTEXITCODE -ne 0) {
    throw "Falha ao restaurar pacotes (exit code $LASTEXITCODE)."
}

Write-Host "Limpando build anterior..." -ForegroundColor Cyan
dotnet clean $project -c Release -f net9.0-android --verbosity quiet
if ($LASTEXITCODE -ne 0) {
    throw "Falha ao limpar build Release (exit code $LASTEXITCODE)."
}

Write-Host "Publicando APK Release..." -ForegroundColor Cyan
$publishArgs = @(
    "publish", $project,
    "-f", "net9.0-android",
    "-c", "Release",
    "-p:AndroidPackageFormat=apk",
    "-p:AndroidCreatePackagePerAbi=false",
    "--no-restore"
)
& dotnet @publishArgs

if ($LASTEXITCODE -ne 0) {
    throw "Falha ao publicar APK (exit code $LASTEXITCODE)."
}

$signedApk = Join-Path $publishDir "com.registraponto.app-Signed.apk"
if (-not (Test-Path $signedApk)) {
    throw "APK assinado nao encontrado em: $signedApk"
}

$publishTime = (Get-Item $signedApk).LastWriteTime
if ($publishTime -lt $buildStarted.AddMinutes(-1)) {
    throw "APK gerado parece antigo ($publishTime). A publicacao pode nao ter recompilado o projeto."
}

New-Item -ItemType Directory -Force -Path $artifactsDir | Out-Null
$destino = Join-Path $artifactsDir "RegistrarPonto-Release.apk"
Copy-Item -Path $signedApk -Destination $destino -Force

$destTime = (Get-Item $destino).LastWriteTime
$version = (Select-Xml -Path $project -XPath "//ApplicationDisplayVersion" -ErrorAction SilentlyContinue).Node.'#text'
if (-not $version) { $version = "?" }

Write-Host ""
Write-Host "APK gerado com sucesso!" -ForegroundColor Green
Write-Host "Versao: $version" -ForegroundColor Green
Write-Host "Horario: $destTime" -ForegroundColor Green
Write-Host "Tamanho: $([math]::Round((Get-Item $destino).Length / 1MB, 1)) MB" -ForegroundColor Green
Write-Host "Instale no celular:" -ForegroundColor Yellow
Write-Host "  $destino"
Write-Host ""
Write-Host "Alternativa (pasta publish):" -ForegroundColor DarkGray
Write-Host "  $signedApk"
