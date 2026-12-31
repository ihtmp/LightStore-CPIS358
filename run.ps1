# Starts the Light Store website on http://localhost:8130
# Usage:  .\run.ps1
$ErrorActionPreference = 'Stop'
$project = Join-Path $PSScriptRoot 'LightStoreAspNet.csproj'

# Prefer a dotnet on PATH, otherwise the per-user install in %USERPROFILE%\.dotnet
$dotnet = (Get-Command dotnet -ErrorAction SilentlyContinue | Select-Object -First 1).Source
if (-not $dotnet -or -not (Test-Path (Join-Path (Split-Path $dotnet) 'sdk'))) {
    $userDotnet = Join-Path $env:USERPROFILE '.dotnet\dotnet.exe'
    if (Test-Path $userDotnet) { $dotnet = $userDotnet }
}

if (-not $dotnet) {
    Write-Host 'The .NET SDK was not found. Install .NET 8 SDK from https://dotnet.microsoft.com/download/dotnet/8.0' -ForegroundColor Red
    exit 1
}

Write-Host "Starting Light Store with $dotnet"
Write-Host 'Open http://localhost:8130 in your browser. Press Ctrl+C to stop.'
& $dotnet run --project $project
