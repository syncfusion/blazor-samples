# Publishes the .NET 10 Blazor Server demos for Linux into container/app (the Docker build context).
# By default, packages restore from nuget.org (see Blazor-Server-Demos/NuGet.Config).
#
# -NuGetConfig  Use a different NuGet.config (for example, one with your own package feed).
#               Packages are then restored into a separate, clean folder (-PackagesDir), so a
#               package with the same version number from another feed is never reused from
#               the global NuGet cache.
param(
    [string]$Configuration = "Release",
    [string]$Output = (Join-Path $PSScriptRoot "container/app"),
    [string]$NuGetConfig = "",
    [string]$PackagesDir = (Join-Path $PSScriptRoot ".nuget-packages")
)
$ErrorActionPreference = "Stop"
$repoRoot = Resolve-Path (Join-Path $PSScriptRoot "../..")
$project = Join-Path $repoRoot "Blazor-Server-Demos/Blazor_Server_Demos_NET10.csproj"

# The Release build runs Common/AssetMinifier, which targets .NET 9. Let it run on a newer runtime.
$env:DOTNET_ROLL_FORWARD = "Major"

# BUILD_ENV: use the full themes from Syncfusion.Blazor.Themes (this repo does not include the
# per-component sample stylesheets).
$publishArgs = @($project, "-c", $Configuration, "-r", "linux-x64", "--self-contained", "false",
                 "/p:BUILD_ENV=true", "-o", $Output)

if ($NuGetConfig) {
    $NuGetConfig = (Resolve-Path $NuGetConfig).Path
    if (Test-Path $PackagesDir) { Remove-Item $PackagesDir -Recurse -Force }
    Write-Host "Restoring with $NuGetConfig into $PackagesDir"
    dotnet restore $project -r linux-x64 --configfile $NuGetConfig --packages $PackagesDir `
        --force-evaluate --no-http-cache --interactive false
    if ($LASTEXITCODE -ne 0) { throw "dotnet restore failed" }
    $publishArgs += @("--no-restore")
}

if (Test-Path $Output) { Remove-Item $Output -Recurse -Force }

dotnet publish @publishArgs
if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed" }

$files = Get-ChildItem $Output -Recurse -File
$sizeMb = [math]::Round((($files | Measure-Object Length -Sum).Sum) / 1MB)
Write-Host "Published $($files.Count) files ($sizeMb MB) to $Output"
