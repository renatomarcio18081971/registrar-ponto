# Gera certificado autoassinado para o proxy Nginx (HTTPS em ambiente de testes).
# Execute na raiz do repositório antes do primeiro "docker compose up".
param(
    [string]$ServerIp = "192.168.18.70"
)

$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $PSScriptRoot
$certsDir = Join-Path $root "docker\certs"

New-Item -ItemType Directory -Force -Path $certsDir | Out-Null

Write-Host "Gerando certificado autoassinado para $ServerIp em $certsDir ..."

$subjectAltName = "subjectAltName=IP:${ServerIp},DNS:localhost,DNS:host.docker.internal"
$opensslArgs = @(
    "req", "-x509", "-nodes", "-days", "365", "-newkey", "rsa:2048",
    "-keyout", (Join-Path $certsDir "server.key"),
    "-out", (Join-Path $certsDir "server.crt"),
    "-subj", "/CN=$ServerIp",
    "-addext", $subjectAltName
)

if (Get-Command docker -ErrorAction SilentlyContinue) {
    docker run --rm `
        -v "${certsDir}:/certs" `
        alpine/openssl req -x509 -nodes -days 365 -newkey rsa:2048 `
        -keyout /certs/server.key `
        -out /certs/server.crt `
        -subj "/CN=$ServerIp" `
        -addext $subjectAltName
}
elseif (Get-Command openssl -ErrorAction SilentlyContinue) {
    & openssl @opensslArgs
}
else {
    throw "Instale Docker ou OpenSSL para gerar os certificados em docker/certs."
}

Write-Host ""
Write-Host "Certificados criados:"
Write-Host "  docker/certs/server.crt"
Write-Host "  docker/certs/server.key"
Write-Host ""
Write-Host "API HTTPS: https://${ServerIp}/"
Write-Host "HTTP (redireciona): http://${ServerIp}:9080/"
Write-Host ""
Write-Host "No Android, instale server.crt como CA confiavel ou use build Debug (validacao SSL relaxada)."
