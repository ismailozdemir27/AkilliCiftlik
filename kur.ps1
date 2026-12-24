# Uygulamayı Release olarak yayınlar ve masaüstüne kısayol koyar.
# Kod değişince tekrar çalıştırmak yeterlidir; kurulu uygulamanın veritabanı (AkilliCiftlik.db) korunur.
# Çalıştırma: powershell -ExecutionPolicy Bypass -File kur.ps1
param([string]$Hedef = (Join-Path $env:USERPROFILE 'AkilliCiftlik'))
$ErrorActionPreference = 'Stop'

$proje = Join-Path $PSScriptRoot 'src\AkilliCiftlik.UI\AkilliCiftlik.UI.csproj'
$ayar = Join-Path $PSScriptRoot 'src\AkilliCiftlik.UI\appsettings.json'
$exe = Join-Path $Hedef 'AkilliCiftlik.UI.exe'

if (-not (Test-Path $ayar)) { throw "appsettings.json bulunamadı. README'deki kurulum adımlarına bakın." }
if (Get-Process AkilliCiftlik.UI -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq $exe }) {
    throw 'Kurulu uygulama açık. Kapatıp tekrar deneyin.'
}

dotnet publish $proje -c Release -o $Hedef --nologo -v q
if ($LASTEXITCODE -ne 0) { throw 'Yayınlama başarısız.' }

$kisayolYolu = Join-Path ([Environment]::GetFolderPath('Desktop')) 'Akıllı Çiftlik.lnk'
$kisayol = (New-Object -ComObject WScript.Shell).CreateShortcut($kisayolYolu)
$kisayol.TargetPath = $exe
$kisayol.WorkingDirectory = $Hedef
$kisayol.IconLocation = "$exe,0"
$kisayol.Description = 'Akıllı Çiftlik Yönetimi ve Canlı Hayvan Pazarı'
$kisayol.Save()
Write-Host "Hazır: $kisayolYolu"
