param(
    [string]$Configuration = "Release",
    [string]$Runtime = "win-x64",
    [switch]$SelfContained = $true,
    [string]$OutputRoot = "$PSScriptRoot\dist"
)

$ErrorActionPreference = "Stop"

$projectPath = "$PSScriptRoot\CheckSumPro\CheckSumPro.csproj"
$publishDir = Join-Path $OutputRoot "CheckSumPro-$Runtime"

Write-Host "Publishing $projectPath ($Configuration, $Runtime, SelfContained=$SelfContained)..."
if (Test-Path $publishDir) {
    Remove-Item -Recurse -Force $publishDir
}

$scFlag = if ($SelfContained) { "true" } else { "false" }

dotnet publish $projectPath `
    -c $Configuration `
    -r $Runtime `
    --self-contained $scFlag `
    -p:PublishSingleFile=false `
    -p:PublishReadyToRun=true `
    -o $publishDir

if ($LASTEXITCODE -ne 0) {
    throw "dotnet publish failed with exit code $LASTEXITCODE"
}

# Copy documentation and public certificate (NOT the private .pfx!)
if (Test-Path "$PSScriptRoot\README.md") {
    Copy-Item "$PSScriptRoot\README.md" -Destination $publishDir -Force
}
if (Test-Path "$PSScriptRoot\certs\TechVisionStudio.cer") {
    Copy-Item "$PSScriptRoot\certs\TechVisionStudio.cer" -Destination $publishDir -Force
}

# Check for Inno Setup compiler (ISCC.exe)
$isccCandidates = @(
    "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe",
    "$env:ProgramFiles\Inno Setup 6\ISCC.exe"
)
$iscc = $isccCandidates | Where-Object { Test-Path $_ } | Select-Object -First 1

if ($iscc -and (Test-Path "$PSScriptRoot\installer\CheckSumPro.iss")) {
    Write-Host "Building installer with Inno Setup: $iscc"
    & $iscc "/DSourceDir=$publishDir" "/DOutputDir=$OutputRoot" "$PSScriptRoot\installer\CheckSumPro.iss"
    if ($LASTEXITCODE -eq 0) {
        Write-Host "Installer built successfully in: $OutputRoot"
    }
}
else {
    $zipPath = Join-Path $OutputRoot "CheckSumPro-$Runtime-portable.zip"
    if (Test-Path $zipPath) { Remove-Item -Force $zipPath }
    Compress-Archive -Path "$publishDir\*" -DestinationPath $zipPath -CompressionLevel Optimal
    Write-Host "Inno Setup not found; created portable ZIP package: $zipPath"
    Write-Host "To build a Setup.exe installer, install Inno Setup 6 and re-run .\publish-release.ps1."
}

Write-Host "Release ready in: $publishDir"
