# Script de análise SonarQube para projeto registrar-ponto
# Token: variável SONAR_TOKEN ou arquivo local .sonar-token (não versionado)

$ErrorActionPreference = "Stop"

$sonarTokenPath = Join-Path $PSScriptRoot ".sonar-token"
$sonarToken = $env:SONAR_TOKEN

if ([string]::IsNullOrWhiteSpace($sonarToken) -and (Test-Path $sonarTokenPath)) {
    $sonarToken = (Get-Content $sonarTokenPath -Raw).Trim()
}

if ([string]::IsNullOrWhiteSpace($sonarToken)) {
    throw "Token SonarQube não encontrado. Defina SONAR_TOKEN ou crie o arquivo .sonar-token na raiz do repositório."
}

# Passo 1: Begin
dotnet sonarscanner begin `
  /k:"registrar-ponto" `
  /d:sonar.host.url="http://192.168.18.70:9000" `
  /d:sonar.token="$sonarToken" `
  /d:sonar.sources="src/api,src/app" `
  /d:sonar.tests="tests" `
  /d:sonar.exclusions="**/bin/**,**/obj/**"

if ($LASTEXITCODE -ne 0) {
    throw "Falha no sonarscanner begin (exit code $LASTEXITCODE)."
}

# Passo 2: Build da solução completa
dotnet build registrar-ponto.sln

if ($LASTEXITCODE -ne 0) {
    throw "Falha no build da solução (exit code $LASTEXITCODE)."
}

# Passo 3: End
dotnet sonarscanner end /d:sonar.token="$sonarToken"

if ($LASTEXITCODE -ne 0) {
    throw "Falha no sonarscanner end (exit code $LASTEXITCODE)."
}
