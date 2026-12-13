<#
.SYNOPSIS
Repacks the local Kit package, restores it in the independent consumer solution, and builds a host.
.EXAMPLE
.\scripts\refresh-verification.ps1 -Run
#>
[CmdletBinding()]
param(
    [ValidateSet('Desktop', 'Browser', 'Android', 'iOS')]
    [string] $Platform = 'Desktop',
    [switch] $Run
)
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path $PSScriptRoot -Parent
& (Join-Path $PSScriptRoot 'pack-local.ps1') -SkipVerification
$project = Join-Path $repoRoot "verification\Verification.$Platform\Verification.$Platform.csproj"
& dotnet restore $project --force
if ($LASTEXITCODE -ne 0) { throw "Restore failed for $Platform." }
& dotnet build $project --configuration Debug --no-restore --no-incremental
if ($LASTEXITCODE -ne 0) { throw "Build failed for $Platform." }
if ($Run) {
    if ($Platform -in 'Android', 'iOS') {
        Write-Host 'Built the mobile host. Select an emulator/device in Rider to deploy and run it.'
    } else {
        & dotnet run --project $project --configuration Debug --no-build --no-restore
        if ($LASTEXITCODE -ne 0) { throw "Run failed for $Platform." }
    }
}
