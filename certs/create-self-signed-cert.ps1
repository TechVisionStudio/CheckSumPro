param(
    [string]$Subject = "CN=Tech Vision Studio",
    [int]$ValidYears = 3,
    [string]$OutputDir = $PSScriptRoot
)

$ErrorActionPreference = "Stop"
New-Item -ItemType Directory -Force -Path $OutputDir | Out-Null

$existing = Get-ChildItem Cert:\CurrentUser\My -CodeSigningCert -ErrorAction SilentlyContinue |
    Where-Object { $_.Subject -eq $Subject -and $_.NotAfter -gt (Get-Date) } |
    Sort-Object NotAfter -Descending |
    Select-Object -First 1

if ($existing) {
    Write-Host "Using existing certificate: $($existing.Subject) ($($existing.Thumbprint))"
    $cert = $existing
}
else {
    Write-Host "Creating self-signed code-signing certificate '$Subject' (valid $ValidYears years)..."
    $cert = New-SelfSignedCertificate `
        -Type CodeSigningCert `
        -Subject $Subject `
        -CertStoreLocation "Cert:\CurrentUser\My" `
        -KeyAlgorithm RSA `
        -KeyLength 2048 `
        -HashAlgorithm SHA256 `
        -NotAfter (Get-Date).AddYears($ValidYears) `
        -FriendlyName "Tech Vision Studio - Local Code Signing"
    Write-Host "Created certificate: $($cert.Thumbprint)"
}

$cerPath = Join-Path $OutputDir "TechVisionStudio.cer"
Export-Certificate -Cert $cert -FilePath $cerPath -Force | Out-Null
Write-Host "Exported public certificate to: $cerPath"

$pfxPath = Join-Path $OutputDir "TechVisionStudio.pfx"
$pwd = Read-Host -AsSecureString "Enter a password to protect TechVisionStudio.pfx"
Export-PfxCertificate -Cert $cert -FilePath $pfxPath -Password $pwd -Force | Out-Null
Write-Host "Exported private PFX certificate to: $pfxPath"

Write-Host ""
Write-Host "Next steps:"
Write-Host "  1. Keep TechVisionStudio.pfx private (do NOT share or commit it)."
Write-Host "  2. Run .\certs\sign-exe.ps1 to sign CheckSumPro.exe."
Write-Host "  3. On your local/internal PCs, import TechVisionStudio.cer into"
Write-Host "     'Trusted Root Certification Authorities' (and 'Trusted Publishers') to trust it."
Write-Host "     Note: Self-signed certs do NOT remove SmartScreen warnings for external public users."
