$ErrorActionPreference = 'Stop'
$project = Join-Path $PSScriptRoot 'src/GuitarTuner.App/GuitarTuner.App.csproj'
$framework = 'net10.0-android'

Write-Host 'Przywracanie pakietów...' -ForegroundColor Cyan
dotnet restore $project
if ($LASTEXITCODE -ne 0) { throw 'NuGet restore nie powiódł się.' }

Write-Host 'Budowanie Guitar Tuner v1.3 (Release APK)...' -ForegroundColor Cyan
dotnet publish $project -f $framework -c Release -p:AndroidPackageFormat=apk
if ($LASTEXITCODE -ne 0) { throw 'Kompilacja APK nie powiodła się.' }

$apk = Get-ChildItem (Join-Path $PSScriptRoot 'src/GuitarTuner.App/bin/Release/net10.0-android') -Recurse -Filter *.apk |
    Where-Object { $_.Name -notmatch 'aligned|unsigned' } |
    Sort-Object LastWriteTime -Descending |
    Select-Object -First 1

if (-not $apk) { throw 'Nie znaleziono APK. Sprawdź log kompilacji.' }
$outDir = Join-Path $PSScriptRoot 'artifacts'
New-Item -ItemType Directory -Force $outDir | Out-Null
$destination = Join-Path $outDir 'GuitarTuner-v1.3.apk'
Copy-Item $apk.FullName $destination -Force
Write-Host "Gotowe: $destination" -ForegroundColor Green
