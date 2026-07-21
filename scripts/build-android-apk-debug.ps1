# Gera APK Debug para testes locais (HTTPS com certificado Docker embutido no APK).
# Uso: .\scripts\build-android-apk-debug.ps1

$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $PSScriptRoot
$project = Join-Path $root "src\app\RegistrarPonto.App\RegistrarPonto.App.csproj"
$publishDir = Join-Path $root "src\app\RegistrarPonto.App\bin\Debug\net9.0-android\publish"
$artifactsDir = Join-Path $root "artifacts"
$certSrc = Join-Path $root "docker\certs\server.crt"
$certDestDir = Join-Path $root "src\app\RegistrarPonto.App\Platforms\Android\Resources\raw"
$certDestDer = Join-Path $certDestDir "server"
$certDestPem = Join-Path $certDestDir "server.crt"
$buildStarted = Get-Date

function Convert-PemToDer {
    param(
        [string]$PemPath,
        [string]$DerPath
    )

    if (Get-Command docker -ErrorAction SilentlyContinue) {
        $certsDir = Split-Path -Parent $PemPath
        docker run --rm `
            -v "${certsDir}:/certs" `
            alpine/openssl x509 -in /certs/server.crt -outform DER -out /certs/server.der
        Move-Item -Path (Join-Path $certsDir "server.der") -Destination $DerPath -Force
        return
    }

    if (Get-Command openssl -ErrorAction SilentlyContinue) {
        & openssl x509 -in $PemPath -outform DER -out $DerPath
        return
    }

    throw "Instale Docker ou OpenSSL para converter server.crt em DER."
}

function Test-ApkDebugCertificado {
    param(
        [string]$ApkPath,
        [string]$ExpectedDerPath
    )

    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $zip = [System.IO.Compression.ZipFile]::OpenRead($ApkPath)
    try {
        $entry = $zip.Entries | Where-Object { $_.FullName -replace '\\', '/' -eq 'res/raw/server' } | Select-Object -First 1
        if (-not $entry) {
            throw "APK nao contem res/raw/server (certificado DER)"
        }

        $tempDer = Join-Path ([System.IO.Path]::GetTempPath()) ("apk-server-" + [Guid]::NewGuid().ToString("N") + ".der")
        try {
            [System.IO.Compression.ZipFileExtensions]::ExtractToFile($entry, $tempDer, $true)
            $hashApk = (Get-FileHash -Path $tempDer -Algorithm SHA256).Hash
            $hashSrc = (Get-FileHash -Path $ExpectedDerPath -Algorithm SHA256).Hash
            if ($hashApk -ne $hashSrc) {
                throw "Hash do certificado DER no APK difere do gerado a partir de docker/certs/server.crt"
            }
            Write-Host "Validacao OK: certificado DER embutido confere com docker/certs/server.crt" -ForegroundColor Green
        }
        finally {
            if (Test-Path $tempDer) { Remove-Item $tempDer -Force }
        }
    }
    finally {
        $zip.Dispose()
    }
}

if (-not (Test-Path $certSrc)) {
    Write-Host "Certificado Docker nao encontrado. Gerando..." -ForegroundColor Yellow
    & (Join-Path $root "scripts\generate-nginx-certs.ps1")
}

if (-not (Test-Path $certSrc)) {
    throw "Certificado nao encontrado em docker\certs\server.crt. Execute scripts\generate-nginx-certs.ps1"
}

New-Item -ItemType Directory -Force -Path $certDestDir | Out-Null
if (Test-Path $certDestPem) { Remove-Item $certDestPem -Force }
Convert-PemToDer -PemPath $certSrc -DerPath $certDestDer
Write-Host "Certificado DER copiado para o APK Debug: $certDestDer" -ForegroundColor DarkGray

Write-Host "Restaurando dependencias..." -ForegroundColor Cyan
dotnet restore $project
if ($LASTEXITCODE -ne 0) {
    throw "Falha ao restaurar pacotes (exit code $LASTEXITCODE)."
}

Write-Host "Publicando APK Debug..." -ForegroundColor Cyan
$publishArgs = @(
    "publish", $project,
    "-f", "net9.0-android",
    "-c", "Debug",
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

Test-ApkDebugCertificado -ApkPath $signedApk -ExpectedDerPath $certDestDer

New-Item -ItemType Directory -Force -Path $artifactsDir | Out-Null
$destino = Join-Path $artifactsDir "RegistrarPonto-Debug.apk"
Copy-Item -Path $signedApk -Destination $destino -Force
Copy-Item -Path $certSrc -Destination (Join-Path $artifactsDir "server.crt") -Force

$destTime = (Get-Item $destino).LastWriteTime
$version = (Select-Xml -Path $project -XPath "//ApplicationDisplayVersion" -ErrorAction SilentlyContinue).Node.'#text'
if (-not $version) { $version = "?" }

Write-Host ""
Write-Host "APK Debug gerado com sucesso!" -ForegroundColor Green
Write-Host "Versao: $version" -ForegroundColor Green
Write-Host "Horario: $destTime" -ForegroundColor Green
Write-Host "Tamanho: $([math]::Round((Get-Item $destino).Length / 1MB, 1)) MB" -ForegroundColor Green
Write-Host "Instale no celular (desinstale a versao anterior antes):" -ForegroundColor Yellow
Write-Host "  $destino"
Write-Host ""
Write-Host "Fallback manual (se ainda crashar): instale artifacts/server.crt no Android." -ForegroundColor DarkYellow
Write-Host ""
Write-Host "Alternativa (pasta publish):" -ForegroundColor DarkGray
Write-Host "  $signedApk"
