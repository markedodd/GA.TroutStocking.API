[CmdletBinding()]
param(
    [Parameter()]
    [string] $SolutionPath = (Join-Path $PSScriptRoot "..\GA.TroutStocking.sln"),

    [Parameter()]
    [string] $ReportDirectory = (Join-Path $PSScriptRoot "..\artifacts\coverage"),

    [Parameter()]
    [switch] $NoBuild
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

function Assert-ToolExists {
    param([Parameter(Mandatory)] [string] $ToolName)

    $cmd = Get-Command $ToolName -ErrorAction SilentlyContinue
    if ($null -eq $cmd)
    {
        throw "Required tool '$ToolName' was not found on PATH. Install it and try again."
    }
}

$repoRoot = Resolve-Path (Join-Path $PSScriptRoot "..")

# If the default path doesn't exist (or SolutionPath overridden incorrectly), auto-discover the first .sln in repo root.
if (-not (Test-Path -LiteralPath $SolutionPath))
{
    $sln = Get-ChildItem -Path $repoRoot -Filter *.sln -File | Select-Object -First 1
    if ($null -eq $sln)
    {
        throw "Could not find a solution file. Expected '$SolutionPath' or any '*.sln' under '$repoRoot'."
    }

    $SolutionPath = $sln.FullName
}

$solutionFullPath = Resolve-Path $SolutionPath

Write-Host "Repo root: $repoRoot"
Write-Host "Solution:  $solutionFullPath"
Write-Host "Report:    $ReportDirectory"

Assert-ToolExists -ToolName "dotnet"

if (-not $NoBuild)
{
    Write-Host "Running tests with coverage collection..."
    dotnet test $solutionFullPath --configuration Release --collect:"XPlat Code Coverage"
}
else
{
    Write-Host "Running tests with coverage collection (no-build)..."
    dotnet test $solutionFullPath --configuration Release --no-build --collect:"XPlat Code Coverage"
}

$reportGenerator = Get-Command "reportgenerator" -ErrorAction SilentlyContinue
if ($null -eq $reportGenerator)
{
    Write-Host "Installing ReportGenerator tool locally for current user..."
    dotnet tool install --global dotnet-reportgenerator-globaltool
    Assert-ToolExists -ToolName "reportgenerator"
}

New-Item -ItemType Directory -Force -Path $ReportDirectory | Out-Null

$reportsGlob = (Join-Path $repoRoot "**\TestResults\**\coverage.cobertura.xml")

Write-Host "Generating HTML report..."
reportgenerator `
    "-reports:$reportsGlob" `
    "-targetdir:$ReportDirectory" `
    "-reporttypes:Html;HtmlSummary" `
    "-sourcedirs:$repoRoot"

$indexPath = Join-Path $ReportDirectory "index.html"
if (Test-Path $indexPath)
{
    Write-Host "Coverage report generated: $indexPath"
}
else
{
    Write-Host "Coverage report directory: $ReportDirectory"
    Write-Warning "index.html not found. Check if coverage files exist under TestResults."
}