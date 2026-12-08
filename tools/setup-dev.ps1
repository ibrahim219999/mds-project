# Dev environment setup for the Medical Device Safety & Recall Notice Platform.
# Run once on each team member's Windows machine:  powershell -ExecutionPolicy Bypass -File tools\setup-dev.ps1
# Safe to re-run: winget skips what is already installed.

$ErrorActionPreference = "Stop"

function Refresh-Path {
    $env:Path = [Environment]::GetEnvironmentVariable("Path", "Machine") + ";" + [Environment]::GetEnvironmentVariable("Path", "User")
}

Write-Host "1/4  Installing .NET 10 SDK and Git..." -ForegroundColor Cyan
winget install --id Microsoft.DotNet.SDK.10 -e --accept-package-agreements --accept-source-agreements --disable-interactivity
winget install --id Git.Git -e --accept-package-agreements --accept-source-agreements --disable-interactivity
Refresh-Path

Write-Host "2/4  Installing global .NET tools (pinned to 10.x to match the SDK)..." -ForegroundColor Cyan
# dotnet-ef must be 10.x. The newest (11.x) does not match a .NET 10 project.
dotnet tool update --global dotnet-ef --version "10.*"
dotnet tool update --global dotnet-reportgenerator-globaltool

Write-Host "3/4  Installing VS Code extensions (skipped if 'code' is not on PATH)..." -ForegroundColor Cyan
if (Get-Command code -ErrorAction SilentlyContinue) {
    code --install-extension ms-dotnettools.csdevkit
    code --install-extension ms-dotnettools.csharp
    code --install-extension alexcvzz.vscode-sqlite
    code --install-extension bierner.markdown-mermaid
}

Write-Host "4/4  Verifying..." -ForegroundColor Cyan
dotnet --list-sdks
dotnet ef --version
git --version

Write-Host @"

NuGet reminder: Entity Framework Core / Identity packages must be added with --version "10.*".
The latest 11.x packages only support .NET 11 and fail to restore on net10.0, for example:
    dotnet add package Microsoft.EntityFrameworkCore.Sqlite --version "10.*"
"@ -ForegroundColor Yellow
