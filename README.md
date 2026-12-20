# CheckSum Pro

A Windows Forms (.NET 8) file-integrity and audit tool backed by SQL Server. Recursively generates SHA-256 hashes (plus optional MD5, SHA-1, and SHA-512 in a single streaming pass), stores machine/network/file metadata in SQL Server, tracks scan history, detects changes and renamed files, finds duplicates, exports reports, and supports headless CLI / scheduled scans.

Developed by **Hiren Patel** — [Tech Vision Studio](https://techvisionstudio.in/) (*Web & Mobile App Development Company in Surat, India*).

- GitHub: [HirenPatelhv](https://github.com/HirenPatelhv) | [TechVisionStudio](https://github.com/TechVisionStudio)
- LinkedIn: [hirenpatelhv](https://www.linkedin.com/in/hirenpatelhv)
- Stack Overflow: [hirenpatelhv](https://stackoverflow.com/users/hirenpatelhv)

---

## Features

- **Dashboard (`Ctrl+Shift+D`)** — Visual landing screen with KPI cards (Total Scans, Tracked Files, Total Size, Recent Changes, Last Scan Source, Live Watcher status) and quick-launch buttons.
- **Recursive Multi-Algorithm Hashing, Profiles & Excludes (`Ctrl+G`)** — Always computes SHA-256, with optional MD5, SHA-1, and SHA-512 in one disk read (`IncrementalHash`). Includes exclude patterns (`.git; bin; obj; node_modules; *.tmp`), scan notes, saved scan profiles, controlled parallel hashing (`1–8` threads), and `SqlBulkCopy` batched inserts.
- **SQL Server Storage with Auto-Setup** — Stores `MachineName`, `IpAddress`, `MACAddress`, paths, `CreatedOn`, `FileName`, `Hash` (SHA-256), `ScanId`, `ScanSource`, `ScanNotes`, `Md5Hash`, `Sha1Hash`, `Sha512Hash`, `FileSize`, `LastModifiedOn`, and `FileExtension`. Creates/migrates the table automatically.
- **Scan History, Comparison & Retention (`Ctrl+H`)** — Shows `Match`, `Mismatch` (including **possible silent corruption**), `Renamed` (same folder), `Moved` (different folder), `New`, and `Deleted`. Compare against the previous scan or any custom baseline, delete individual scans, or run retention cleanup (older than N days / keep last N per folder).
- **Compare Two Folders (`Ctrl+B`)** — Live backup verifier comparing Folder A vs Folder B on disk (no DB required) with export.
- **Live Folder Watcher (`Ctrl+W`)** — Real-time `FileSystemWatcher` monitoring with exclude filters, debouncing, persistent watched list, auto-start option, and system tray balloon alerts.
- **Windows Integration** — Current-user (`HKCU`, no admin required) toggles for **Start with Windows (minimized to tray)** and Explorer right-click menu entries (*"Scan with CheckSum Pro"* / *"Verify Hash with CheckSum Pro"*).
- **Self-Contained Release & Installer** — Run `.\publish-release.ps1` to publish a standalone signed `win-x64` release and build the Inno Setup installer (or portable ZIP fallback).
- **Report Export (`.xlsx` / `.html` / `.csv`)** — Export scan comparison or duplicate reports directly with formatting and color-coded statuses.
- **Duplicate File Finder (`Ctrl+U`)** — Finds identical SHA-256 files across scanned machines/directories (latest snapshot per file) or a specific scan, showing reclaimable space.
- **Quick Hash Verifier (`Ctrl+Q`)** — Browse or drag-and-drop any file to compute all 4 hashes, verify against a pasted checksum (auto-detected by length), or look up matches in SQL Server.
- **MDI Workspace, System Tray & Single Instance** — All forms open inside one MDI container. Minimize/Close hides to the system tray (right-click → **Exit** to quit). Relaunching restores the existing instance.
- **In-App User Guide (`F1`)** — Built-in tabbed guide under **Help → User Guide & How-To**.
- **Automatic Code Signing** — Post-build and post-publish targets automatically sign `CheckSumPro.exe` via `certs\sign-exe.ps1` (see [certs/README.md](certs/README.md)).

---

## Quick Start

1. Launch `CheckSumPro.exe`.
2. Open **File → Database Settings** (`Ctrl+D`).
3. Set your SQL Server (default `.`), Database (default `HashInfo`), Table (default `FileHashes`), and authentication (Windows Auth recommended locally).
4. Click **Test Connection**, then **Save** (saved to `appsettings.json` beside `CheckSumPro.exe`).
5. Open **Generate Hashes** (`Ctrl+G`), click **Browse...**, pick optional extra algorithms, and click **Generate**.
6. When complete, the comparison report opens automatically.

---

## Keyboard Shortcuts

| Shortcut | Action |
|---|---|
| `Ctrl+Shift+D` | Dashboard |
| `Ctrl+G` | Generate Hashes |
| `Ctrl+H` | Scan History & Report |
| `Ctrl+B` | Compare Two Folders (Backup Verifier) |
| `Ctrl+W` | Live Folder Watcher |
| `Ctrl+D` | Database Settings |
| `Ctrl+U` | Duplicate File Finder |
| `Ctrl+Q` | Quick Hash Verifier |
| `F1` | User Guide & How-To |

---

## Command-Line & Task Scheduler Mode

Run headless scans without opening the GUI (bypasses the single-instance GUI lock so scheduled scans can run while the tray app is open):

```powershell
CheckSumPro.exe --scan "D:\ImportantDocs" --md5 --sha512 `
  --export "D:\Reports\Audit.xlsx" --log "D:\Reports\scan.log" --fail-on-changes
```

### Flags
- `--scan <path>` — Folder to scan recursively (required)
- `--exclude <patterns>` — Semicolon-separated exclusions (e.g. `".git;bin;*.tmp"`)
- `--parallel <1-8>` — Parallel hashing threads (default: auto, up to `4`)
- `--note <text>` — Optional scan note/tag saved in DB
- `--md5` / `--sha1` / `--sha512` — Optional extra algorithms alongside SHA-256
- `--config <path>` — Custom `appsettings.json` path
- `--export <path>` — Export comparison report (`.xlsx`, `.html`, or `.csv`)
- `--log <path>` — Append progress and summary to a log file
- `--source <label>` — Source label saved to DB (default: `CLI`; e.g., `"Task Scheduler"`)
- `--fail-on-changes` — Exit with code `2` if mismatches or deleted files are detected
- `--help`, `-h`, `/?` — Show CLI help

### Exit Codes
- `0` — Success
- `1` — Fatal error (bad args, missing folder, DB error)
- `2` — Changes detected (with `--fail-on-changes`)
- `3` — Completed with skipped/unreadable files

---

## Code Signing (Local / Internal)

See [certs/README.md](certs/README.md) for exporting `TechVisionStudio.pfx`, trusting `TechVisionStudio.cer` on internal PCs, and signing builds. To temporarily skip post-build signing:

```powershell
dotnet build CheckSumPro.sln -p:SkipCodeSign=true
```
