using CheckSumPro.Configuration;
using CheckSumPro.Models;
using CheckSumPro.Services;

namespace CheckSumPro
{
    public partial class MainMdiForm : Form
    {
        private readonly string[] _startupArgs;
        private readonly FolderWatcherService _watcherService = new();
        private DbConnectionSettings _connectionSettings = new();
        private bool _allowExit;
        private bool _shownTrayHint;
        private bool _startMinimized;
        private DateTime _lastBalloonUtc = DateTime.MinValue;
        private FormWindowState _lastVisibleWindowState = FormWindowState.Maximized;

        public MainMdiForm() : this(Array.Empty<string>())
        {
        }

        public MainMdiForm(string[] startupArgs)
        {
            _startupArgs = startupArgs;
            InitializeComponent();
            notifyIcon.Icon = AppIcons.AppShield;
            Icon = AppIcons.AppShield;
        }

        private void MainMdiForm_Load(object sender, EventArgs e)
        {
            notifyIcon.Visible = true;
            _watcherService.EventOccurred += OnWatcherEvent;

            LoadSettings();
            AutoStartWatcherIfConfigured();

            _startMinimized = _startupArgs.Any(a => string.Equals(a, "--minimized", StringComparison.OrdinalIgnoreCase));
            OpenOrActivateDashboard();

            HandleStartupArgs(_startupArgs);

            if (_startMinimized)
            {
                BeginInvoke(() => HideToTray(showBalloon: false));
            }
        }

        private void AutoStartWatcherIfConfigured()
        {
            try
            {
                var config = AppConfigManager.LoadFull();
                if (config.AutoStartWatcher && config.WatchedFolders.Count > 0)
                {
                    _watcherService.Start(config.WatchedFolders, config.WatcherExcludePatterns);
                }
            }
            catch { }
        }

        private void OnWatcherEvent(WatcherEventRecord record)
        {
            if (IsDisposed || !IsHandleCreated) return;

            // Throttle Windows tray balloon popups so bulk file copies don't flood notifications.
            DateTime now = DateTime.UtcNow;
            if ((now - _lastBalloonUtc).TotalSeconds < 5)
            {
                return;
            }
            _lastBalloonUtc = now;

            try
            {
                BeginInvoke(() =>
                {
                    if (IsDisposed) return;
                    string title = $"Folder Watcher: {record.ChangeType}";
                    string body = $"{Path.GetFileName(record.FullPath)} — {record.Details}";
                    ToolTipIcon icon = record.ChangeType is "Deleted" or "Error" ? ToolTipIcon.Warning : ToolTipIcon.Info;
                    notifyIcon.ShowBalloonTip(3000, title, body, icon);
                });
            }
            catch (InvalidOperationException) { }
        }

        public void HandleStartupArgs(string[] args)
        {
            for (int i = 0; i < args.Length; i++)
            {
                if (string.Equals(args[i], "--open-scan", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
                {
                    string dir = args[++i];
                    OpenOrActivateGenerateHash(dir);
                }
                else if (string.Equals(args[i], "--verify", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
                {
                    string file = args[++i];
                    OpenOrActivateQuickVerifier(file);
                }
            }
        }

        private void LoadSettings()
        {
            try
            {
                _connectionSettings = AppConfigManager.Load();
                UpdateStatusStrip();
            }
            catch (Exception ex)
            {
                lblStatusDb.Text = "DB: Error loading appsettings.json";
                MessageBox.Show(this,
                    $"Could not load configuration file:\n{AppConfigManager.ConfigFilePath}\n\n{ex.Message}",
                    "Configuration Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void UpdateStatusStrip()
        {
            try
            {
                lblStatusDb.Text = $"DB: {_connectionSettings.BuildSummary()}";
            }
            catch (Exception ex)
            {
                lblStatusDb.Text = $"DB: Invalid settings ({ex.Message})";
            }
        }

        public void NotifySettingsUpdated(DbConnectionSettings settings)
        {
            _connectionSettings = settings;
            UpdateStatusStrip();

            foreach (var child in MdiChildren)
            {
                if (child.IsDisposed) continue;
                switch (child)
                {
                    case GenerateHash gh: gh.ApplyConnectionSettings(settings); break;
                    case DuplicateFinderForm df: df.ApplyConnectionSettings(settings); break;
                    case QuickVerifierForm qv: qv.ApplyConnectionSettings(settings); break;
                    case DashboardForm db: db.ApplyConnectionSettings(settings); break;
                }
            }
        }

        public void OpenOrActivateDashboard()
        {
            var existing = MdiChildren.OfType<DashboardForm>().FirstOrDefault(f => !f.IsDisposed);
            if (existing != null) { ActivateChild(existing); return; }

            var form = new DashboardForm(_connectionSettings, _watcherService)
            {
                MdiParent = this,
                WindowState = FormWindowState.Maximized
            };
            form.Show();
        }

        public void OpenOrActivateGenerateHash(string? prefillDir = null)
        {
            var existing = MdiChildren.OfType<GenerateHash>().FirstOrDefault(f => !f.IsDisposed);
            if (existing != null)
            {
                ActivateChild(existing);
                if (!string.IsNullOrWhiteSpace(prefillDir)) existing.SetDirectoryPath(prefillDir);
                return;
            }

            var form = new GenerateHash(_connectionSettings)
            {
                MdiParent = this,
                WindowState = FormWindowState.Maximized
            };
            form.Show();
            if (!string.IsNullOrWhiteSpace(prefillDir)) form.SetDirectoryPath(prefillDir);
        }

        public void OpenScanHistory(Guid? preselectScanId = null)
        {
            if (!ValidateSettingsOrPrompt()) return;

            var existing = MdiChildren.OfType<ScanHistoryForm>().FirstOrDefault(f => !f.IsDisposed);
            if (existing != null)
            {
                ActivateChild(existing);
                _ = existing.ShowScanAsync(_connectionSettings, preselectScanId);
                return;
            }

            var form = new ScanHistoryForm(_connectionSettings, preselectScanId)
            {
                MdiParent = this,
                WindowState = FormWindowState.Maximized
            };
            form.Show();
        }

        public void OpenOrActivateCompareFolders()
        {
            var existing = MdiChildren.OfType<CompareFoldersForm>().FirstOrDefault(f => !f.IsDisposed);
            if (existing != null) { ActivateChild(existing); return; }

            var form = new CompareFoldersForm
            {
                MdiParent = this,
                WindowState = FormWindowState.Maximized
            };
            form.Show();
        }

        public void OpenOrActivateFolderWatcher()
        {
            var existing = MdiChildren.OfType<FolderWatcherForm>().FirstOrDefault(f => !f.IsDisposed);
            if (existing != null) { ActivateChild(existing); return; }

            var form = new FolderWatcherForm(_watcherService)
            {
                MdiParent = this,
                WindowState = FormWindowState.Maximized
            };
            form.Show();
        }

        public void OpenOrActivateDbSettings()
        {
            var existing = MdiChildren.OfType<ConnectionSettingsForm>().FirstOrDefault(f => !f.IsDisposed);
            if (existing != null) { ActivateChild(existing); return; }

            var form = new ConnectionSettingsForm(_connectionSettings) { MdiParent = this };
            form.Show();
        }

        public void OpenOrActivateDuplicateFinder()
        {
            if (!ValidateSettingsOrPrompt()) return;

            var existing = MdiChildren.OfType<DuplicateFinderForm>().FirstOrDefault(f => !f.IsDisposed);
            if (existing != null) { ActivateChild(existing); return; }

            var form = new DuplicateFinderForm(_connectionSettings)
            {
                MdiParent = this,
                WindowState = FormWindowState.Maximized
            };
            form.Show();
        }

        public void OpenOrActivateQuickVerifier(string? fileToVerify = null)
        {
            var existing = MdiChildren.OfType<QuickVerifierForm>().FirstOrDefault(f => !f.IsDisposed);
            if (existing != null)
            {
                ActivateChild(existing);
                if (!string.IsNullOrWhiteSpace(fileToVerify)) _ = existing.VerifyFileAsync(fileToVerify);
                return;
            }

            var form = new QuickVerifierForm(_connectionSettings)
            {
                MdiParent = this,
                WindowState = FormWindowState.Maximized
            };
            form.Show();
            if (!string.IsNullOrWhiteSpace(fileToVerify)) _ = form.VerifyFileAsync(fileToVerify);
        }

        public void OpenOrActivateIntegration()
        {
            var existing = MdiChildren.OfType<SystemIntegrationForm>().FirstOrDefault(f => !f.IsDisposed);
            if (existing != null) { ActivateChild(existing); return; }

            var form = new SystemIntegrationForm { MdiParent = this };
            form.Show();
        }

        public void OpenOrActivateGuide()
        {
            var existing = MdiChildren.OfType<GuideForm>().FirstOrDefault(f => !f.IsDisposed);
            if (existing != null) { ActivateChild(existing); return; }

            var form = new GuideForm
            {
                MdiParent = this,
                WindowState = FormWindowState.Maximized
            };
            form.Show();
        }

        public void OpenOrActivateAbout()
        {
            var existing = MdiChildren.OfType<AboutForm>().FirstOrDefault(f => !f.IsDisposed);
            if (existing != null) { ActivateChild(existing); return; }

            var form = new AboutForm { MdiParent = this };
            form.Show();
        }

        private bool ValidateSettingsOrPrompt()
        {
            try
            {
                _connectionSettings.Validate();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    $"Please configure valid database connection settings first:\n\n{ex.Message}",
                    "Database Settings Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                OpenOrActivateDbSettings();
                return false;
            }
        }

        private static void ActivateChild(Form child)
        {
            if (child.WindowState == FormWindowState.Minimized) child.WindowState = FormWindowState.Normal;
            child.Activate();
            child.BringToFront();
        }

        private void mnuDashboard_Click(object sender, EventArgs e) => OpenOrActivateDashboard();
        private void mnuGenerateHash_Click(object sender, EventArgs e) => OpenOrActivateGenerateHash();
        private void mnuScanHistory_Click(object sender, EventArgs e) => OpenScanHistory();
        private void mnuDbSettings_Click(object sender, EventArgs e) => OpenOrActivateDbSettings();
        private void mnuCompareFolders_Click(object sender, EventArgs e) => OpenOrActivateCompareFolders();
        private void mnuFolderWatcher_Click(object sender, EventArgs e) => OpenOrActivateFolderWatcher();
        private void mnuDuplicateFinder_Click(object sender, EventArgs e) => OpenOrActivateDuplicateFinder();
        private void mnuQuickVerifier_Click(object sender, EventArgs e) => OpenOrActivateQuickVerifier();
        private void mnuIntegration_Click(object sender, EventArgs e) => OpenOrActivateIntegration();
        private void mnuGuide_Click(object sender, EventArgs e) => OpenOrActivateGuide();
        private void mnuAbout_Click(object sender, EventArgs e) => OpenOrActivateAbout();
        private void lblStatusCredit_Click(object sender, EventArgs e) => AboutForm.OpenCompanyWebsite();
        private void mnuExit_Click(object sender, EventArgs e) => ExitApplication();

        private void mnuCascade_Click(object sender, EventArgs e) => LayoutMdi(MdiLayout.Cascade);
        private void mnuTileHorizontal_Click(object sender, EventArgs e) => LayoutMdi(MdiLayout.TileHorizontal);
        private void mnuTileVertical_Click(object sender, EventArgs e) => LayoutMdi(MdiLayout.TileVertical);
        private void mnuCloseActive_Click(object sender, EventArgs e) => ActiveMdiChild?.Close();
        private void mnuCloseAll_Click(object sender, EventArgs e)
        {
            foreach (Form child in MdiChildren.ToArray()) child.Close();
        }

        private void MainMdiForm_Resize(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Minimized) HideToTray();
            else if (Visible) _lastVisibleWindowState = WindowState;
        }

        private void MainMdiForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!_allowExit && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                HideToTray();
                return;
            }

            _watcherService.EventOccurred -= OnWatcherEvent;
            _watcherService.Dispose();
            notifyIcon.Visible = false;
        }

        private void HideToTray(bool showBalloon = true)
        {
            if (!Visible) return;

            ShowInTaskbar = false;
            Hide();
            notifyIcon.Visible = true;

            if (showBalloon && !_shownTrayHint)
            {
                _shownTrayHint = true;
                notifyIcon.ShowBalloonTip(
                    2500,
                    "CheckSum Pro",
                    "Running in the system tray. Double-click the icon to restore, or right-click and choose Exit to close.",
                    ToolTipIcon.Info);
            }
        }

        public void ShowFromTray()
        {
            Show();
            ShowInTaskbar = true;
            if (WindowState == FormWindowState.Minimized)
            {
                WindowState = _lastVisibleWindowState;
            }
            bool wasTopMost = TopMost;
            TopMost = true;
            Activate();
            BringToFront();
            TopMost = wasTopMost;
        }

        private void ExitApplication()
        {
            _allowExit = true;
            _watcherService.Dispose();
            notifyIcon.Visible = false;
            Close();
        }

        private void notifyIcon_DoubleClick(object sender, EventArgs e) => ShowFromTray();
        private void trayOpen_Click(object sender, EventArgs e) => ShowFromTray();
        private void trayGenerateHash_Click(object sender, EventArgs e) { ShowFromTray(); OpenOrActivateGenerateHash(); }
        private void trayScanHistory_Click(object sender, EventArgs e) { ShowFromTray(); OpenScanHistory(); }
        private void trayCompareFolders_Click(object sender, EventArgs e) { ShowFromTray(); OpenOrActivateCompareFolders(); }
        private void trayFolderWatcher_Click(object sender, EventArgs e) { ShowFromTray(); OpenOrActivateFolderWatcher(); }
        private void trayDuplicateFinder_Click(object sender, EventArgs e) { ShowFromTray(); OpenOrActivateDuplicateFinder(); }
        private void trayQuickVerifier_Click(object sender, EventArgs e) { ShowFromTray(); OpenOrActivateQuickVerifier(); }
        private void trayGuide_Click(object sender, EventArgs e) { ShowFromTray(); OpenOrActivateGuide(); }
        private void trayExit_Click(object sender, EventArgs e) => ExitApplication();
    }
}
