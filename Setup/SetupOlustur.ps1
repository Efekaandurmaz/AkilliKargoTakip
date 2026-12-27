$ErrorActionPreference = "Stop"
$env:DOTNET_CLI_TELEMETRY_OPTOUT = "1"

$kokDizin = Split-Path -Parent $PSScriptRoot
$projeDosyasi = Join-Path $kokDizin "AkilliKargoTakip\AkilliKargoTakip.csproj"
$publishDizini = Join-Path $kokDizin "publish\app"
$issDosyasi = Join-Path $PSScriptRoot "AkilliKargoTakip.iss"
$isccYolu = "C:\Program Files (x86)\Inno Setup 6\ISCC.exe"

Write-Host "Release publish baslatiliyor..."
dotnet publish $projeDosyasi -c Release -o $publishDizini
if ($LASTEXITCODE -ne 0) {
    throw "dotnet publish basarisiz oldu."
}

$gizliAyar = Join-Path $publishDizini "appsettings.json"
if (Test-Path $gizliAyar) {
    Remove-Item $gizliAyar -Force
}

Get-ChildItem -Path $publishDizini -Filter "*.db*" -ErrorAction SilentlyContinue | Remove-Item -Force

if (Test-Path $isccYolu) {
    Write-Host "Inno Setup ile AkilliKargoTakip_Setup.exe olusturuluyor..."
    & $isccYolu $issDosyasi
    if ($LASTEXITCODE -ne 0) {
        throw "Inno Setup derlemesi basarisiz oldu."
    }
    Write-Host "Kurulum dosyasi hazir: publish\setup\AkilliKargoTakip_Setup.exe"
} else {
    Write-Host "Inno Setup 6 bulunamadi. https://jrsoftware.org/isdl.php adresinden kurup bu betigi tekrar calistirin."
    Write-Host "Publish cikti klasoru hazir: $publishDizini"
}
