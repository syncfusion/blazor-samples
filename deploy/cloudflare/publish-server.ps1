# Publishes the .NET 10 Blazor Server demos for Linux into container/app (the Docker build context).
# Packages restore from nuget.org (see Blazor-Server-Demos/NuGet.Config).
param(
    [string]$Configuration = "Release",
    [string]$Output = (Join-Path $PSScriptRoot "container/app")
)
$ErrorActionPreference = "Stop"
$repoRoot = Resolve-Path (Join-Path $PSScriptRoot "../..")
$project = Join-Path $repoRoot "Blazor-Server-Demos/Blazor_Server_Demos_NET10.csproj"

# The Release build runs Common/AssetMinifier, which targets .NET 9. Let it run on a newer runtime.
$env:DOTNET_ROLL_FORWARD = "Major"

if (Test-Path $Output) { Remove-Item $Output -Recurse -Force }

# BUILD_ENV: use the full themes from Syncfusion.Blazor.Themes (this repo does not include the
# per-component sample stylesheets).
dotnet publish $project -c $Configuration -r linux-x64 --self-contained false /p:BUILD_ENV=true -o $Output
if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed" }

$files = Get-ChildItem $Output -Recurse -File
$sizeMb = [math]::Round((($files | Measure-Object Length -Sum).Sum) / 1MB)
Write-Host "Published $($files.Count) files ($sizeMb MB) to $Output"
