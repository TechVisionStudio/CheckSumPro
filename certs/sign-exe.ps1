param(
    [string]$TargetExe = "$PSScriptRoot\..\CheckSumPro\bin\Debug\net8.0-windows\CheckSumPro.exe",
    [string]$Subject = "CN=Tech Vision Studio",
    [switch]$Timestamp
)

$ErrorActionPreference = "Stop"

if (-not (Test-Path $TargetExe)) {
    throw "Target executable not found: $TargetExe"
}

$signtool = Get-ChildItem "${env:ProgramFiles(x86)}\Windows Kits\10\bin" -Recurse -Filter signtool.exe -ErrorAction SilentlyContinue |
    Where-Object { $_.FullName -like "*\x64\signtool.exe" } |
    Sort-Object FullName -Descending |
    Select-Object -First 1 -ExpandProperty FullName

if (-not $signtool) {
    throw "signtool.exe (x64) was not found in Windows Kits."
}

$cert = Get-ChildItem Cert:\CurrentUser\My -CodeSigningCert -ErrorAction SilentlyContinue |
    Where-Object { $_.Subject -eq $Subject -and $_.NotAfter -gt (Get-Date) } |
    Sort-Object NotAfter -Descending |
    Select-Object -First 1

if (-not $cert) {
    throw "No valid code-signing certificate found in Cert:\CurrentUser\My for '$Subject'. Run certs\create-self-signed-cert.ps1 first."
}

$signArgs = @(
    "sign",
    "/sha1", $cert.Thumbprint,
    "/fd", "SHA256"
)

if ($Timestamp) {
    $signArgs += @("/tr", "http://timestamp.digicert.com", "/td", "SHA256")
}

$signArgs += $TargetExe

Write-Host "Signing '$TargetExe' with $($cert.Subject) ($($cert.Thumbprint))..."
& $signtool @signArgs
if ($LASTEXITCODE -ne 0) {
    throw "signtool failed with exit code $LASTEXITCODE. Make sure CheckSumPro.exe is closed (exit from system tray)."
}

Write-Host "Signed successfully."
Get-AuthenticodeSignature -FilePath $TargetExe | Select-Object Status, StatusMessage, @{Name = "Signer"; Expression = { $_.SignerCertificate.Subject } } | Format-List
