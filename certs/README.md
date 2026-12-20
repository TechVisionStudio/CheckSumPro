# Local Self-Signed Code Signing

> **Note:** Self-signed certificates are strictly for **local testing and internal PCs**. They do **not** remove the Windows SmartScreen blue warning on external/public PCs unless the user manually trusts `TechVisionStudio.cer`.

## 1. Create the `.pfx` and `.cer` Files

Run from PowerShell in the repo root:

```powershell
.\certs\create-self-signed-cert.ps1
```

This creates:
- A code-signing certificate in `Cert:\CurrentUser\My` (`CN=Tech Vision Studio`)
- `certs\TechVisionStudio.cer` (public certificate — safe to install on internal PCs)
- `certs\TechVisionStudio.pfx` (private certificate — password-protected; keep private)

## 2. Sign `CheckSumPro.exe`

Exit `CheckSumPro.exe` from the system tray first so the file isn't locked, then run:

```powershell
.\certs\sign-exe.ps1
```

To sign a Release build or another `.exe`:

```powershell
.\certs\sign-exe.ps1 -TargetExe ".\CheckSumPro\bin\Release\net8.0-windows\CheckSumPro.exe" -Timestamp
```

## 3. Trust on Internal PCs (Optional)

On each internal PC, double-click `TechVisionStudio.cer` → **Install Certificate...** → place it in:
- **Trusted Root Certification Authorities**
- **Trusted Publishers**
