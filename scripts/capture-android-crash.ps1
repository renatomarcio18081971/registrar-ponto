# Captura logs de crash do app no Android (requer adb no PATH ou Android SDK).
# Uso: .\scripts\capture-android-crash.ps1

$ErrorActionPreference = "Stop"

$adb = Get-Command adb -ErrorAction SilentlyContinue
if (-not $adb) {
    $sdkPaths = @(
        "$env:LOCALAPPDATA\Android\Sdk\platform-tools\adb.exe",
        "$env:ANDROID_HOME\platform-tools\adb.exe",
        "$env:ANDROID_SDK_ROOT\platform-tools\adb.exe"
    )
    foreach ($path in $sdkPaths) {
        if (Test-Path $path) {
            $adb = $path
            break
        }
    }
}

if (-not $adb) {
    throw "adb nao encontrado. Instale Android SDK Platform-Tools ou adicione adb ao PATH."
}

Write-Host "Dispositivos conectados:" -ForegroundColor Cyan
& $adb devices

Write-Host ""
Write-Host "Limpando log e aguardando crash (abra o app no celular)..." -ForegroundColor Yellow
& $adb logcat -c
& $adb logcat -v time *:S AndroidRuntime:E mono-rt:E RegistrarPonto:E DOTNET:E
