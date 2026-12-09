<#
Builds the submission ZIP of the application (source only: no bin/obj, no local database, no course material).
Usage:  powershell -ExecutionPolicy Bypass -File tools\make-submission.ps1 [-Output C:\path\Hms-submission.zip]
#>
param(
    [string]$Output = (Join-Path (Split-Path $PSScriptRoot -Parent) "Hms-submission.zip")
)

$ErrorActionPreference = "Stop"
$root = Split-Path $PSScriptRoot -Parent
$staging = Join-Path ([System.IO.Path]::GetTempPath()) ("hms-submission-" + [guid]::NewGuid().ToString("N"))
$target = Join-Path $staging "Hms"

New-Item -ItemType Directory -Path $target | Out-Null

# Copy the project, leaving out build output, databases, git data and course material.
$excludeDirs = @("bin", "obj", ".git", ".vs", "ref", "TestResults", "coverage")
robocopy $root $target /E /NFL /NDL /NJH /NJS /NP /XD $excludeDirs /XF "*.db" "*.db-shm" "*.db-wal" "*.zip" "*.log" | Out-Null
if ($LASTEXITCODE -ge 8) { throw "robocopy failed with exit code $LASTEXITCODE" }

if (Test-Path $Output) { Remove-Item $Output -Force }
Compress-Archive -Path $target -DestinationPath $Output -CompressionLevel Optimal
Remove-Item $staging -Recurse -Force

$size = [math]::Round((Get-Item $Output).Length / 1MB, 2)
Write-Host "Created $Output ($size MB)"
