# Tek dosyalık kurulum programını (AkilliCiftlikSetup.exe) üretir.
# Hedef bilgisayarda .NET veya DevExpress kurulu olması gerekmez; hepsi pakete girer.
# Çalıştırma: powershell -ExecutionPolicy Bypass -File kurulum\setup-olustur.ps1
param([string]$Cikti = (Join-Path $PSScriptRoot 'cikti'))
$ErrorActionPreference = 'Stop'

$ui = Join-Path $PSScriptRoot '..\src\AkilliCiftlik.UI'
$ikon = Join-Path $ui 'uygulama.ico'
$manifest = Join-Path $PSScriptRoot 'kurulum.manifest'
$kaynak = Join-Path $PSScriptRoot 'Kurulum.cs'
$derleyici = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$gecici = Join-Path ([IO.Path]::GetTempPath()) ('AkilliCiftlikSetup-' + [Guid]::NewGuid())
$yayin = Join-Path $gecici 'yayin'
$paket = Join-Path $gecici 'paket.zip'

function Invoke-Derleyici([string]$hedef, [string[]]$ek) {
    & $derleyici /nologo /target:winexe /platform:x64 /optimize+ /codepage:65001 "/win32icon:$ikon" "/win32manifest:$manifest" `
        /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll /r:Microsoft.CSharp.dll "/out:$hedef" @ek $kaynak
    if ($LASTEXITCODE -ne 0) { throw "Derlenemedi: $hedef" }
}

try {
    New-Item -ItemType Directory -Force $Cikti, $yayin | Out-Null
    dotnet publish $ui -c Release -r win-x64 --self-contained -p:SatelliteResourceLanguages=tr -p:DebugType=none -o $yayin --nologo -v q
    if ($LASTEXITCODE -ne 0) { throw 'Yayınlama başarısız.' }

    # Geliştiricinin API anahtarı pakete girmesin: ayar dosyası her zaman boş şablonla değiştirilir.
    Copy-Item (Join-Path $ui 'appsettings.example.json') (Join-Path $yayin 'appsettings.json') -Force
    if (Get-ChildItem $yayin -Recurse -Include *.db, appsettings.Local.json) { throw 'Pakette olmaması gereken dosya var.' }

    Invoke-Derleyici (Join-Path $yayin 'Kaldir.exe') @('/define:KALDIR')
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    [IO.Compression.ZipFile]::CreateFromDirectory($yayin, $paket)
    Invoke-Derleyici (Join-Path $Cikti 'AkilliCiftlikSetup.exe') @("/resource:$paket,paket.zip")
    Write-Host "Hazır: $(Join-Path $Cikti 'AkilliCiftlikSetup.exe')"
}
finally { Remove-Item $gecici -Recurse -Force -ErrorAction SilentlyContinue }
