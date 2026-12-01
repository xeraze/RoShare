$ErrorActionPreference = "Stop"

Write-Host "Starting RoShare with console diagnostics..."
dotnet run

Write-Host ""
Write-Host "Finished. Check RoShare_crash.log next to the executable/output folder if needed."
