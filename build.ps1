$ErrorActionPreference = "Stop"

Write-Host "Cleaning previous outputs..."
dotnet clean

Write-Host "Publishing RoShare..."
dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true

$exe = Join-Path $PSScriptRoot "bin\Release\net10.0-windows\win-x64\publish\RoShare.exe"

Write-Host ""
if (Test-Path $exe) {
    Write-Host "BUILD OK" -ForegroundColor Green
    Write-Host "EXE: $exe"
} else {
    Write-Host "BUILD FAILED: executable not found." -ForegroundColor Red
    exit 1
}
