# Build script for AI Image Generator Extension
# Run this to create a NuGet package for distribution

param(
    [string]$Version = "1.0.0",
    [string]$Configuration = "Release"
)

Write-Host "Building AI Image Generator v$Version..." -ForegroundColor Cyan

# Clean previous builds
Write-Host "Cleaning previous builds..." -ForegroundColor Yellow
if (Test-Path ".\bin") { Remove-Item ".\bin" -Recurse -Force }
if (Test-Path ".\obj") { Remove-Item ".\obj" -Recurse -Force }

# Restore dependencies
Write-Host "Restoring NuGet packages..." -ForegroundColor Yellow
dotnet restore

# Build the project
Write-Host "Building project..." -ForegroundColor Yellow
dotnet build -c $Configuration

if ($LASTEXITCODE -ne 0) {
    Write-Host "Build failed!" -ForegroundColor Red
    exit $LASTEXITCODE
}

# Create NuGet package
Write-Host "Creating NuGet package..." -ForegroundColor Yellow
dotnet pack -c $Configuration -p:PackageVersion=$Version

if ($LASTEXITCODE -ne 0) {
    Write-Host "Package creation failed!" -ForegroundColor Red
    exit $LASTEXITCODE
}

# Display package location
$packagePath = Get-ChildItem -Path ".\bin\$Configuration" -Filter "*.nupkg" | Select-Object -First 1
Write-Host "`nPackage created successfully!" -ForegroundColor Green
Write-Host "Location: $($packagePath.FullName)" -ForegroundColor Cyan

# Optional: Push to NuGet feed
Write-Host "`nTo publish to NuGet feed, run:" -ForegroundColor Yellow
Write-Host "dotnet nuget push `"$($packagePath.FullName)`" --source https://api.nuget.org/v3/index.json --api-key YOUR_API_KEY_HERE" -ForegroundColor Gray

Write-Host "`nBuild completed successfully!" -ForegroundColor Green
