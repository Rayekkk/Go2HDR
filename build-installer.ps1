[CmdletBinding()]
param(
    [ValidateSet("Debug", "Release")]
    [string]$Configuration = "Release"
)

$ErrorActionPreference = "Stop"
Set-StrictMode -Version Latest

$projectRoot = $PSScriptRoot
$projectFile = Join-Path $projectRoot "Go2HDR.csproj"
$agentProject = Join-Path $projectRoot "Go2HDR.Agent\Go2HDR.Agent.csproj"
$publishDir = Join-Path $projectRoot "obj\InstallerPublish"
$artifactsDir = Join-Path $projectRoot "obj\InstallerArtifacts"
$installerDir = Join-Path $projectRoot "Installer"
$installerScript = Join-Path $installerDir "Go2HDR.iss"
$projectXml = [xml](Get-Content -LiteralPath $projectFile -Raw)
$appVersion = [string]$projectXml.Project.PropertyGroup.Version
if ([string]::IsNullOrWhiteSpace($appVersion)) {
    throw "The application version is missing from Go2HDR.csproj."
}

$resolvedRoot = [System.IO.Path]::GetFullPath($projectRoot) + [System.IO.Path]::DirectorySeparatorChar
$resolvedPublish = [System.IO.Path]::GetFullPath($publishDir)
$resolvedArtifacts = [System.IO.Path]::GetFullPath($artifactsDir)
if (-not $resolvedPublish.StartsWith($resolvedRoot, [System.StringComparison]::OrdinalIgnoreCase)) {
    throw "Refusing to clean a publish directory outside the project: $resolvedPublish"
}
if (-not $resolvedArtifacts.StartsWith($resolvedRoot, [System.StringComparison]::OrdinalIgnoreCase)) {
    throw "Refusing to clean an artifacts directory outside the project: $resolvedArtifacts"
}

Write-Host "Publishing Go2HDR ($Configuration)..."
if (Test-Path -LiteralPath $resolvedPublish) {
    Remove-Item -LiteralPath $resolvedPublish -Recurse -Force
}
if (Test-Path -LiteralPath $resolvedArtifacts) {
    Remove-Item -LiteralPath $resolvedArtifacts -Recurse -Force
}
dotnet publish $projectFile `
    --configuration $Configuration `
    --runtime win-x64 `
    --self-contained true `
    --artifacts-path $resolvedArtifacts `
    --output $publishDir
if ($LASTEXITCODE -ne 0) {
    throw "dotnet publish failed with exit code $LASTEXITCODE."
}

# The window's publish brings the agent along as a managed copy; the installed agent is the NativeAOT build.
Write-Host "Publishing the tray agent (NativeAOT)..."
Get-ChildItem -LiteralPath $publishDir -Filter "Go2HDRAgent.*" | Remove-Item -Force
$agentPublishDir = Join-Path $resolvedArtifacts "agent"
dotnet publish $agentProject `
    --configuration $Configuration `
    --runtime win-x64 `
    --output $agentPublishDir
if ($LASTEXITCODE -ne 0) {
    throw "dotnet publish of the agent failed with exit code $LASTEXITCODE."
}
Copy-Item -LiteralPath (Join-Path $agentPublishDir "Go2HDRAgent.exe") -Destination $publishDir

$iscc = Get-Command "ISCC.exe" -ErrorAction SilentlyContinue
if ($null -eq $iscc) {
    $knownPaths = @(
        (Join-Path $env:LOCALAPPDATA "Programs\Inno Setup 7\ISCC.exe"),
        (Join-Path $env:ProgramFiles "Inno Setup 7\ISCC.exe"),
        (Join-Path $env:LOCALAPPDATA "Programs\Inno Setup 6\ISCC.exe"),
        (Join-Path ${env:ProgramFiles(x86)} "Inno Setup 6\ISCC.exe"),
        (Join-Path $env:ProgramFiles "Inno Setup 6\ISCC.exe")
    )
    $isccPath = $knownPaths | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
} else {
    $isccPath = $iscc.Source
}

if ([string]::IsNullOrWhiteSpace($isccPath)) {
    throw "Inno Setup was not found. Install Inno Setup 7 (winget install JRSoftware.InnoSetup.7) and run this script again."
}
Write-Host "Building the installer..."
$outputPath = Join-Path $installerDir "Output\Go2HDR-Setup-$appVersion.exe"
Remove-Item -LiteralPath $outputPath -Force -ErrorAction SilentlyContinue
& $isccPath "/DAppVersion=$appVersion" "/DSourceDir=$publishDir" $installerScript
if ($LASTEXITCODE -ne 0) {
    throw "Inno Setup failed with exit code $LASTEXITCODE."
}

if (-not (Test-Path -LiteralPath $outputPath)) {
    throw "The expected installer was not created: $outputPath"
}

Write-Host "Installer ready: $outputPath"
