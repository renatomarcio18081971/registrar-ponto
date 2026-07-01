# Script de análise SonarQube para projeto registrar-ponto

# Passo 1: Begin
dotnet sonarscanner begin `
  /k:"registrar-ponto" `
  /d:sonar.host.url="http://192.168.18.70:9000" `
  /d:sonar.login="sqp_a715e7305d503e85e2d597b634fe66bbea54746e" `
  /d:sonar.sources="src/api,src/app" `
  /d:sonar.tests="tests" `
  /d:sonar.exclusions="**/bin/**,**/obj/**"

# Passo 2: Build da solução completa
dotnet build registrar-ponto.sln

# Passo 3: End
dotnet sonarscanner end /d:sonar.login="sqp_a715e7305d503e85e2d597b634fe66bbea54746e"
