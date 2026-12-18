$ErrorActionPreference = 'Stop'

Write-Host 'Przygotowanie workloadu MAUI Android...'
dotnet workload restore .\GuitarTuner.csproj

Write-Host 'Budowanie APK (Debug)...'
dotnet publish .\GuitarTuner.csproj -f net10.0-android -c Debug

$apk = Get-ChildItem .\bin\Debug\net10.0-android -Recurse -Filter *.apk |
    Sort-Object LastWriteTime -Descending |
    Select-Object -First 1

if (-not $apk) {
    throw 'Nie znaleziono APK. Sprawdź komunikaty kompilatora powyżej.'
}

New-Item -ItemType Directory -Force .\artifacts | Out-Null
$destination = Join-Path (Resolve-Path .\artifacts) 'GuitarTuner-debug.apk'
Copy-Item $apk.FullName $destination -Force
Write-Host "Gotowe: $destination" -ForegroundColor Green
