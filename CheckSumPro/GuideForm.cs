namespace CheckSumPro
{
    public partial class GuideForm : Form
    {
        public GuideForm()
        {
            InitializeComponent();
            Icon = AppIcons.UserGuide;
        }

        private void GuideForm_Load(object sender, EventArgs e)
        {
            PopulateOverviewTab();
            PopulateHowToTab();
            PopulateCliTab();
            PopulateDatabaseTab();
        }

        private void PopulateOverviewTab()
        {
            var rtb = rtbOverview;
            rtb.Clear();

            AppendHeading(rtb, "CheckSum Pro — Overview");
            AppendBody(rtb,
                "A desktop file-integrity and audit tool built for Windows (.NET 8 WinForms + SQL Server). " +
                "It recursively scans folders, computes cryptographic file hashes in a single streaming pass, " +
                "saves every scan with machine/network metadata to SQL Server, and lets you detect modified, " +
                "renamed, new, deleted, and duplicate files over time.");

            AppendSubheading(rtb, "Key Features");
            AppendBullet(rtb, "Recursive SHA-256 Hashing: ", "Streams large files with low memory usage and skips symlink/reparse loops and inaccessible system folders.");
            AppendBullet(rtb, "Multi-Algorithm Support: ", "Always computes SHA-256, with optional MD5, SHA-1, and SHA-512 computed in the same single disk read.");
            AppendBullet(rtb, "SQL Server History & Auto-Setup: ", "Saves every scan with a unique ScanId, automatically creating and migrating the database table when needed.");
            AppendBullet(rtb, "Scan Comparison & Silent Corruption Detection: ", "Detects Match, Mismatch, Renamed (same directory), Moved (different directory), New, and Deleted files, and flags possible silent corruption when a hash changes while size and modified date stay identical.");
            AppendBullet(rtb, "Exclude Patterns & Saved Scan Profiles: ", "Skip folders (.git, bin, obj, node_modules) or wildcards (*.tmp, *.log), attach scan notes, and save named presets for 1-click scanning.");
            AppendBullet(rtb, "Parallel Hashing & SqlBulkCopy: ", "Multi-threaded hashing with batched SqlBulkCopy inserts handles large folders (50,000+ files) fast.");
            AppendBullet(rtb, "Compare Two Folders Directly: ", "Verify backups or copied drives live on disk (Folder A vs Folder B) with no database required.");
            AppendBullet(rtb, "Live Folder Watcher: ", "Monitors selected folders in real time from the system tray and alerts on create, modify, rename, or delete events.");
            AppendBullet(rtb, "Dashboard & History Cleanup: ", "Visual landing screen with KPI cards, recent scans, delete individual scans, and retention cleanup rules.");
            AppendBullet(rtb, "Windows Integration: ", "Optional Start with Windows (minimized to tray) and Explorer right-click menu entries (HKCU — no admin required).");
            AppendBullet(rtb, "Compare Any Two Scans: ", "Compare against the previous scan automatically, or select any custom Baseline scan manually.");
            AppendBullet(rtb, "Rich Export Formats: ", "Export scan comparisons and duplicate reports to Excel (.xlsx), HTML (.html), or CSV (.csv).");
            AppendBullet(rtb, "Duplicate File Finder: ", "Identifies identical SHA-256 files across scanned folders or machines and calculates reclaimable disk space.");
            AppendBullet(rtb, "Quick Hash Verifier: ", "Drag-and-drop any file to compute all 4 hashes, verify against a pasted checksum, or search the database.");
            AppendBullet(rtb, "Headless CLI / Task Scheduler Mode: ", "Run automated scans without a GUI using command-line flags, log files, exports, and exit codes.");
            AppendBullet(rtb, "MDI Workspace, System Tray & Single Instance: ", "All forms open inside one main window; Minimize/Close keeps it in the system tray, and relaunching restores the running instance.");

            AppendSubheading(rtb, "Data & Metadata Captured Per File");
            AppendBody(rtb,
                "• Machine Name, Local IPv4 Address, and MAC Address (from the primary active network adapter)\n" +
                "• Root Directory Path, Parent Folder Path, Relative Path, and Full Absolute Path\n" +
                "• File Name, Extension, File Size (bytes), and Last Modified Timestamp\n" +
                "• Scan ID (GUID), Scan Source (GUI / CLI / custom label), Record Created On timestamp\n" +
                "• SHA-256 Hash (always) plus optional MD5, SHA-1, and SHA-512 hashes");

            AppendSubheading(rtb, "Keyboard Shortcuts");
            AppendBullet(rtb, "Ctrl + Shift + D — ", "Open Dashboard");
            AppendBullet(rtb, "Ctrl + G         — ", "Open Generate Hashes");
            AppendBullet(rtb, "Ctrl + H         — ", "Open Scan History & Report");
            AppendBullet(rtb, "Ctrl + B         — ", "Open Compare Two Folders (Backup Verifier)");
            AppendBullet(rtb, "Ctrl + W         — ", "Open Live Folder Watcher");
            AppendBullet(rtb, "Ctrl + D         — ", "Open Database Settings");
            AppendBullet(rtb, "Ctrl + U         — ", "Open Duplicate File Finder");
            AppendBullet(rtb, "Ctrl + Q         — ", "Open Quick Hash Verifier");
            AppendBullet(rtb, "F1               — ", "Open User Guide & How-To");

            AppendSubheading(rtb, "Developer & Company Information");
            AppendBody(rtb,
                "Developed by: Hiren Patel\n" +
                "Company: Tech Vision Studio — Web & Mobile App Development Company in Surat, India\n" +
                "Website: https://techvisionstudio.in/\n" +
                "GitHub (Personal): https://github.com/HirenPatelhv\n" +
                "GitHub (Studio): https://github.com/TechVisionStudio\n" +
                "LinkedIn: https://www.linkedin.com/in/hirenpatelhv\n" +
                "Stack Overflow: https://stackoverflow.com/users/hirenpatelhv");

            rtb.Select(0, 0);
        }

        private void PopulateHowToTab()
        {
            var rtb = rtbHowTo;
            rtb.Clear();

            AppendHeading(rtb, "How-To Guide (Step by Step)");

            AppendSubheading(rtb, "1. Configure the Database (First Time)");
            AppendBody(rtb,
                "1) Click 'DB Settings...' (or File → Database Settings, Ctrl+D).\n" +
                "2) Enter your SQL Server instance (e.g., '.' for local default instance, or 'localhost\\SQLEXPRESS').\n" +
                "3) Enter the Database name (default: 'HashInfo') and Table Name (default: 'FileHashes').\n" +
                "4) Choose Windows Authentication (recommended locally) or SQL Server Authentication.\n" +
                "5) Click 'Test Connection' to verify access, then click 'Save'.\n" +
                "   • Settings are saved to appsettings.json next to CheckSumPro.exe.\n" +
                "   • If the table does not exist yet, it is created automatically on your first scan.");

            AppendSubheading(rtb, "2. Generate Hashes for a Folder");
            AppendBody(rtb,
                "1) Open 'Generate Hashes' (Ctrl+G).\n" +
                "2) Click 'Browse...' and choose the root folder to scan.\n" +
                "3) (Optional) Check MD5, SHA-1, and/or SHA-512 if you want extra hashes stored alongside SHA-256.\n" +
                "4) Click 'Generate'. Files are hashed recursively and saved into SQL Server.\n" +
                "5) You can click 'Cancel' at any time during a large scan.\n" +
                "6) When complete, the Scan Report opens automatically showing changes compared to the previous scan.");

            AppendSubheading(rtb, "3. View History & Compare Any Two Scans");
            AppendBody(rtb,
                "1) Open 'Scan History & Report' (Ctrl+H).\n" +
                "2) Optionally filter the top grid by Directory, then select any Target scan row.\n" +
                "3) Use the 'Baseline' dropdown:\n" +
                "   • '(Auto — Previous Scan)' compares against the immediately older scan for the same machine & folder.\n" +
                "   • Or pick ANY scan in history to compare two custom points in time.\n" +
                "4) Filter results by Status, File Extension (Ext.), or live Search text.\n\n" +
                "Status Color Legend:\n" +
                "  • Green  (Match)    : Same relative path, identical SHA-256 hash.\n" +
                "  • Red    (Mismatch) : Same relative path, hash changed (deeper red = possible silent corruption!).\n" +
                "  • Amber  (Renamed)  : Old file disappeared and a new name with the same hash appeared in the same folder.\n" +
                "  • Purple (Moved)    : Old file disappeared and the same hash appeared in a different subfolder.\n" +
                "  • Blue   (New)      : File appeared for the first time (or first scan with no baseline).\n" +
                "  • Gray   (Deleted)  : Present in baseline scan, missing in target scan.");

            AppendSubheading(rtb, "4. Export a Report");
            AppendBody(rtb,
                "In Scan History or Duplicate File Finder, click 'Export Report...' and choose:\n" +
                "  • Excel Workbook (.xlsx) — Styled header, frozen row, auto-filter, column widths, color-coded rows.\n" +
                "  • HTML Report (.html)    — Self-contained report with summary cards and color-coded table.\n" +
                "  • CSV File (.csv)        — UTF-8 with BOM for easy import into Excel, scripts, or BI tools.\n" +
                "Note: Active filters (Status, Extension, Search) control which rows are exported.");

            AppendSubheading(rtb, "5. Find Duplicate Files");
            AppendBody(rtb,
                "1) Open Tools → Duplicate File Finder (Ctrl+U).\n" +
                "2) Choose a Scope:\n" +
                "   • All Scanned Machines & Directories (latest snapshot per file — no false history duplicates).\n" +
                "   • Selected Directory (latest snapshot per file).\n" +
                "   • Specific Scan.\n" +
                "3) Click 'Find Duplicates'. Identical SHA-256 groups are grouped and shaded alternately.\n" +
                "4) Review Reclaimable Space, right-click/use 'Open Containing Folder', 'Copy Hash', or 'Export Report...'.");

            AppendSubheading(rtb, "6. Verify a Single File (Quick Hash Verifier)");
            AppendBody(rtb,
                "1) Open Tools → Quick Hash Verifier (Ctrl+Q).\n" +
                "2) Click 'Browse...' or drag-and-drop any file onto the window.\n" +
                "3) All four hashes (SHA-256, MD5, SHA-1, SHA-512) are computed in one pass.\n" +
                "4) Paste a known checksum into 'Expected Hash' — the algorithm is auto-detected by length\n" +
                "   (32=MD5, 40=SHA-1, 64=SHA-256, 128=SHA-512) and shows a MATCH or MISMATCH banner.\n" +
                "5) Click 'Lookup in Database' to find every previous scan record matching that hash.");

            AppendSubheading(rtb, "7. System Tray & Single Instance");
            AppendBody(rtb,
                "• Clicking Minimize (_) or Close (X) hides the app to the Windows system tray.\n" +
                "• Double-click the shield tray icon (or right-click → Open) to restore the window.\n" +
                "• To quit completely, right-click the tray icon → Exit (or use File → Exit).\n" +
                "• Launching CheckSumPro.exe again while it is running automatically restores the existing instance.\n" +
                "  (Headless CLI --scan commands bypass the GUI lock so scheduled scans can run anytime.)");

            rtb.Select(0, 0);
        }

        private void PopulateCliTab()
        {
            var rtb = rtbCli;
            rtb.Clear();

            AppendHeading(rtb, "Command-Line & Windows Task Scheduler");

            AppendSubheading(rtb, "Syntax");
            AppendCode(rtb, "CheckSumPro.exe --scan \"<FolderPath>\" [options]");

            AppendSubheading(rtb, "Available Options");
            AppendCode(rtb,
                "--scan <path>        Folder to scan recursively (always computes SHA-256)\n" +
                "--exclude <patterns> Semicolon-separated exclusions (e.g. \".git;bin;*.tmp\")\n" +
                "--parallel <1-8>     Parallel hashing threads (default: auto, up to 4)\n" +
                "--note <text>        Optional scan note/tag saved in DB\n" +
                "--md5                Also compute and store MD5 hash\n" +
                "--sha1               Also compute and store SHA-1 hash\n" +
                "--sha512             Also compute and store SHA-512 hash\n" +
                "--config <path>      Use a custom appsettings.json file\n" +
                "--export <path>      Export comparison report (.xlsx, .html, or .csv)\n" +
                "--log <path>         Append progress and summary lines to a log file\n" +
                "--source <label>     Source label saved in DB (default: CLI; e.g., \"Task Scheduler\")\n" +
                "--fail-on-changes    Return exit code 2 if mismatches or deleted files are found\n" +
                "--help, -h, /?       Show usage help");

            AppendSubheading(rtb, "Exit Codes");
            AppendBody(rtb,
                "  0  Success (no fatal errors)\n" +
                "  1  Fatal error (invalid arguments, missing folder, database connection error)\n" +
                "  2  Changes detected (only when --fail-on-changes is specified)\n" +
                "  3  Completed with some skipped/unreadable files");

            AppendSubheading(rtb, "Examples");
            AppendCode(rtb,
                "# Basic headless scan\n" +
                "CheckSumPro.exe --scan \"D:\\ImportantDocs\"\n\n" +
                "# Full audit scan with Excel report & log file\n" +
                "CheckSumPro.exe --scan \"D:\\ImportantDocs\" --md5 --sha512 `\n" +
                "  --export \"D:\\Reports\\Audit.xlsx\" --log \"D:\\Reports\\scan.log\" --fail-on-changes");

            AppendSubheading(rtb, "Schedule Automatically with Windows Task Scheduler");
            AppendBody(rtb,
                "1) Open Windows Task Scheduler → 'Create Task...'.\n" +
                "2) On the General tab, name it (e.g., 'Nightly Hash Integrity Scan').\n" +
                "   • If using Windows Authentication, run under the user account that has SQL Server access.\n" +
                "3) On the Triggers tab, click 'New...' and pick a schedule (e.g., Daily at 2:00 AM).\n" +
                "4) On the Actions tab, click 'New...' → Start a program:\n" +
                "   • Program/script:  Full path to CheckSumPro.exe\n" +
                "   • Add arguments:   --scan \"D:\\Data\" --export \"D:\\Reports\\latest.xlsx\" --log \"D:\\Reports\\scan.log\"\n" +
                "   • Start in:        Folder containing CheckSumPro.exe (so it finds appsettings.json)\n" +
                "5) Save the task and test it via right-click → Run.");

            rtb.Select(0, 0);
        }

        private void PopulateDatabaseTab()
        {
            var rtb = rtbDatabase;
            rtb.Clear();

            AppendHeading(rtb, "Database Schema & Troubleshooting");

            AppendSubheading(rtb, "Configuration File (appsettings.json)");
            AppendBody(rtb,
                "Stored next to CheckSumPro.exe. You can edit it directly or via DB Settings (Ctrl+D):");
            AppendCode(rtb,
                "{\n" +
                "  \"ConnectionSettings\": {\n" +
                "    \"Server\": \".\",\n" +
                "    \"Database\": \"HashInfo\",\n" +
                "    \"UseWindowsAuth\": true,\n" +
                "    \"UserId\": \"\",\n" +
                "    \"Password\": \"\",\n" +
                "    \"TrustServerCertificate\": true,\n" +
                "    \"TableName\": \"FileHashes\"\n" +
                "  }\n" +
                "}");

            AppendSubheading(rtb, "Table Schema (Auto-Created & Auto-Migrated)");
            AppendCode(rtb,
                "Id                BIGINT IDENTITY(1,1) PRIMARY KEY\n" +
                "ScanId            UNIQUEIDENTIFIER NULL     (groups all files in one scan run)\n" +
                "ScanSource        NVARCHAR(50) NULL         (GUI, CLI, or custom --source label)\n" +
                "ScanNotes         NVARCHAR(500) NULL        (optional scan note/tag)\n" +
                "MachineName       NVARCHAR(255) NOT NULL\n" +
                "IpAddress         NVARCHAR(100) NOT NULL\n" +
                "MACAddress        NVARCHAR(100) NOT NULL\n" +
                "DirectoryPath     NVARCHAR(1024) NOT NULL   (root folder scanned)\n" +
                "FilePath          NVARCHAR(2048) NOT NULL   (parent directory of file)\n" +
                "FileRelativePath  NVARCHAR(2048) NOT NULL   (relative to DirectoryPath)\n" +
                "FileAbsolutePath  NVARCHAR(2048) NOT NULL   (full path incl. filename)\n" +
                "CreatedOn         DATETIME2 NOT NULL        (when record was created)\n" +
                "FileName          NVARCHAR(512) NOT NULL\n" +
                "Hash              CHAR(64) NOT NULL         (SHA-256 hex, lowercase)\n" +
                "Md5Hash           VARCHAR(32) NULL\n" +
                "Sha1Hash          VARCHAR(40) NULL\n" +
                "Sha512Hash        VARCHAR(128) NULL\n" +
                "FileSize          BIGINT NULL               (bytes)\n" +
                "LastModifiedOn    DATETIME2 NULL\n" +
                "FileExtension     NVARCHAR(64) NULL");

            AppendSubheading(rtb, "Troubleshooting");
            AppendBullet(rtb, "Cannot connect to SQL Server: ", "Verify the SQL Server service is running, confirm the Server name ('.', 'localhost', or 'localhost\\SQLEXPRESS'), confirm the database exists (e.g., HashInfo), and keep 'Trust Server Certificate' checked for local instances.");
            AppendBullet(rtb, "Skipped / locked files during scan: ", "Files exclusively locked by another program are skipped and reported at the end of the scan without aborting the entire run.");
            AppendBullet(rtb, "Old rows show blank Size or Modified On: ", "Rows recorded before file metadata tracking was added stay intact; new scans populate all metadata columns automatically.");
            AppendBullet(rtb, "Duplicate Finder shows partial reclaimable size: ", "Older scans without FileSize count as 0 bytes for reclaimable estimates.");
            AppendBullet(rtb, "SQL Auth password security: ", "When using SQL Server Authentication, credentials are saved in plain text inside appsettings.json. Prefer Windows Authentication where possible.");
            AppendBullet(rtb, "Windows SmartScreen blue warning: ", "Self-signed certificates (certs\\TechVisionStudio.cer) work for local/internal PCs after importing into Trusted Root. Public distribution requires a publicly trusted certificate (e.g., Azure Trusted Signing or OV/EV cert).");

            rtb.Select(0, 0);
        }

        private static void AppendHeading(RichTextBox rtb, string text)
        {
            rtb.SelectionFont = new Font("Segoe UI", 14f, FontStyle.Bold);
            rtb.SelectionColor = Color.FromArgb(30, 58, 138);
            rtb.AppendText(text + Environment.NewLine + Environment.NewLine);
        }

        private static void AppendSubheading(RichTextBox rtb, string text)
        {
            rtb.SelectionFont = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            rtb.SelectionColor = Color.FromArgb(15, 23, 42);
            rtb.AppendText(text + Environment.NewLine);
        }

        private static void AppendBody(RichTextBox rtb, string text)
        {
            rtb.SelectionFont = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            rtb.SelectionColor = Color.FromArgb(51, 65, 85);
            rtb.AppendText(text + Environment.NewLine + Environment.NewLine);
        }

        private static void AppendBullet(RichTextBox rtb, string lead, string body)
        {
            rtb.SelectionFont = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            rtb.SelectionColor = Color.FromArgb(30, 41, 59);
            rtb.AppendText("• " + lead);

            rtb.SelectionFont = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            rtb.SelectionColor = Color.FromArgb(51, 65, 85);
            rtb.AppendText(body + Environment.NewLine);
        }

        private static void AppendCode(RichTextBox rtb, string code)
        {
            rtb.SelectionFont = new Font("Consolas", 9f, FontStyle.Regular);
            rtb.SelectionColor = Color.FromArgb(17, 24, 39);
            rtb.SelectionBackColor = Color.FromArgb(241, 245, 249);
            rtb.AppendText(code + Environment.NewLine);
            rtb.SelectionBackColor = Color.White;
            rtb.AppendText(Environment.NewLine);
        }

        private void btnOpenWebsite_Click(object sender, EventArgs e)
        {
            AboutForm.OpenCompanyWebsite();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
