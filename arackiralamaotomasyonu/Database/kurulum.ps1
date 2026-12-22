# DriveFlow icin yerel PostgreSQL veritabanini kurar.
# Kullanim (proje klasorunde):  powershell -ExecutionPolicy Bypass -File Database\kurulum.ps1
# - %LOCALAPPDATA%\DriveFlow\pgdata altinda uygulamaya ozel bir PostgreSQL kumesi olusturur (127.0.0.1:55432).
# - driveflow veritabanini, sema sahibi driveflow_owner rolunu ve uygulamanin baglandigi driveflow_app rolunu
#   rastgele parolalarla olusturur. driveflow_app yalnizca okuyup yazabilir; tablo olusturamaz ve silemez.
# - Baglanti bilgisini Windows hesabina bagli (DPAPI) olarak saklar; uygulama sunucuyu gerektiginde kendisi baslatir.
# Semayi ve rastgele ornek verileri uygulama ilk acilista olusturur.
param([int]$Port = 55432, [switch]$Sifirla)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Security

$klasor = Join-Path $env:LOCALAPPDATA 'DriveFlow'
$veriKlasoru = Join-Path $klasor 'pgdata'
$baglantiDosyasi = Join-Path $klasor 'postgresql.dpapi'
$sahipDosyasi = Join-Path $klasor 'postgresql-owner.dpapi'
$sunucuDosyasi = Join-Path $klasor 'postgresql-server.txt'
$gunluk = Join-Path $klasor 'postgresql.log'

$pgKok = Get-ChildItem 'C:\Program Files\PostgreSQL' -Directory -ErrorAction SilentlyContinue |
    Where-Object { Test-Path (Join-Path $_.FullName 'bin\pg_ctl.exe') } |
    Sort-Object { [int]($_.Name -replace '\D', '') } -Descending | Select-Object -First 1
if (-not $pgKok) { throw 'PostgreSQL bulunamadi. https://www.postgresql.org/download/windows/ adresinden kurun.' }
$bin = Join-Path $pgKok.FullName 'bin'
$pgCtl = Join-Path $bin 'pg_ctl.exe'
$psql = Join-Path $bin 'psql.exe'

function Yeni-Parola { -join ((48..57) + (65..90) + (97..122) | Get-Random -Count 32 | ForEach-Object { [char]$_ }) }
function Koru([string]$metin) {
    [Convert]::ToBase64String([Security.Cryptography.ProtectedData]::Protect(
        [Text.Encoding]::UTF8.GetBytes($metin), $null, 'CurrentUser'))
}

# Baglanti ayari var ama yerel sunucu kaydi yoksa veritabani baska bir sunucuya tasinmistir (or. PostgreSQL servisi, 5432).
# Bu durumda -Sifirla dahil hicbir sey yapilmaz; yoksa uygulamanin baglantisi silinir.
if ((Test-Path $baglantiDosyasi) -and -not (Test-Path $sunucuDosyasi)) {
    Write-Host 'DriveFlow baska bir PostgreSQL sunucusuna bagli. Hicbir sey degistirilmedi.'
    exit 0
}

if ($Sifirla -and (Test-Path $veriKlasoru)) {
    & $pgCtl -D $veriKlasoru stop -m fast 2>$null | Out-Null
    Start-Sleep -Seconds 1
    Remove-Item -Recurse -Force $veriKlasoru
    Remove-Item -Force $baglantiDosyasi, $sahipDosyasi, $sunucuDosyasi -ErrorAction SilentlyContinue
}

if ((Test-Path (Join-Path $veriKlasoru 'PG_VERSION')) -and (Test-Path $baglantiDosyasi)) {
    Write-Host "DriveFlow veritabani zaten kurulu: $veriKlasoru  (yeniden kurmak icin -Sifirla)"
    exit 0
}

New-Item -ItemType Directory -Force $klasor | Out-Null
$yoneticiParola = Yeni-Parola
$uygulamaParola = Yeni-Parola
$sahipParola = Yeni-Parola
$parolaDosyasi = Join-Path $klasor 'ilk-parola.tmp'
[IO.File]::WriteAllText($parolaDosyasi, $yoneticiParola)
try {
    & (Join-Path $bin 'initdb.exe') -D $veriKlasoru -U postgres -E UTF8 --no-locale --auth=scram-sha-256 --pwfile=$parolaDosyasi | Out-Null
    if ($LASTEXITCODE -ne 0) { throw 'initdb basarisiz oldu.' }
} finally { Remove-Item -Force $parolaDosyasi -ErrorAction SilentlyContinue }

# Sunucu sureci pg_ctl'in ciktisini devralmasin diye ayri bir surec olarak baslatilir.
$baslat = New-Object Diagnostics.ProcessStartInfo $pgCtl, "-D `"$veriKlasoru`" -l `"$gunluk`" -o `"-h 127.0.0.1 -p $Port`" -w -t 30 start"
$baslat.UseShellExecute = $false
$baslat.CreateNoWindow = $true
$surec = [Diagnostics.Process]::Start($baslat)
if (-not $surec.WaitForExit(40000) -or $surec.ExitCode -ne 0) { throw "PostgreSQL baslatilamadi. Gunluk: $gunluk" }

$env:PGPASSWORD = $yoneticiParola
& $psql -h 127.0.0.1 -p $Port -U postgres -d postgres -v ON_ERROR_STOP=1 -q `
    -c "CREATE ROLE driveflow_owner LOGIN PASSWORD '$sahipParola';" `
    -c "CREATE ROLE driveflow_app LOGIN PASSWORD '$uygulamaParola';" `
    -c "CREATE DATABASE driveflow OWNER driveflow_owner ENCODING 'UTF8';" `
    -c "REVOKE ALL ON DATABASE driveflow FROM PUBLIC;" `
    -c "GRANT CONNECT ON DATABASE driveflow TO driveflow_app;"
$sonuc = $LASTEXITCODE
Remove-Item Env:PGPASSWORD
if ($sonuc -ne 0) { throw 'Veritabani veya rol olusturulamadi.' }

$baglanti = "Host=127.0.0.1;Port=$Port;Database=driveflow;Username=driveflow_app;Password=$uygulamaParola"
Set-Content -Path $baglantiDosyasi -Value (Koru $baglanti) -Encoding ASCII
$sahipBaglantisi = "Host=127.0.0.1;Port=$Port;Database=driveflow;Username=driveflow_owner;Password=$sahipParola"
Set-Content -Path $sahipDosyasi -Value (Koru $sahipBaglantisi) -Encoding ASCII
Set-Content -Path (Join-Path $klasor 'postgresql-admin.dpapi') -Value (Koru $yoneticiParola) -Encoding ASCII
[IO.File]::WriteAllLines($sunucuDosyasi, [string[]]@($pgCtl, $veriKlasoru))

Write-Host "DriveFlow veritabani hazir: 127.0.0.1:$Port / driveflow"
Write-Host 'Uygulamayi baslatin; sema ve rastgele ornek veriler ilk acilista olusturulur.'
