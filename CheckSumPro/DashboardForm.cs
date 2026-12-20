using CheckSumPro.Configuration;
using CheckSumPro.Models;
using CheckSumPro.Services;

namespace CheckSumPro
{
    public partial class DashboardForm : Form
    {
        private DbConnectionSettings _settings;
        private readonly FolderWatcherService _watcherService;

        public DashboardForm(DbConnectionSettings settings, FolderWatcherService watcherService)
        {
            InitializeComponent();
            Icon = AppIcons.Dashboard;
            _settings = settings;
            _watcherService = watcherService;
        }

        public void ApplyConnectionSettings(DbConnectionSettings settings)
        {
            _settings = settings;
            _ = RefreshDashboardAsync();
        }

        private async void DashboardForm_Load(object sender, EventArgs e)
        {
            ConfigureGrid();
            _watcherService.RunningStateChanged += OnWatcherStateChanged;
            UpdateWatcherCard();
            await RefreshDashboardAsync();
        }

        private void OnWatcherStateChanged(bool running)
        {
            if (IsDisposed || !IsHandleCreated) return;
            try { BeginInvoke(() => { if (!IsDisposed) UpdateWatcherCard(); }); }
            catch (InvalidOperationException) { }
        }

        private void UpdateWatcherCard()
        {
            lblWatcherValue.Text = _watcherService.IsRunning
                ? $"{_watcherService.WatchedFolderCount} Active"
                : "Stopped";
            lblWatcherSub.Text = _watcherService.IsRunning
                ? "Real-time tray alerts ON"
                : "Click Live Watcher to enable";
        }

        private void ConfigureGrid()
        {
            dgvRecentScans.AutoGenerateColumns = false;
            dgvRecentScans.Columns.Clear();
            dgvRecentScans.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ScanSummary.StartedOn),
                HeaderText = "Date & Time",
                Width = 145,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd HH:mm:ss" }
            });
            dgvRecentScans.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ScanSummary.ScanSourceDisplay),
                HeaderText = "Source",
                Width = 100
            });
            dgvRecentScans.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ScanSummary.FileCount),
                HeaderText = "Files",
                Width = 75,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvRecentScans.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ScanSummary.TotalSizeDisplay),
                HeaderText = "Total Size",
                Width = 95,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvRecentScans.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ScanSummary.MachineName),
                HeaderText = "Machine",
                Width = 115
            });
            dgvRecentScans.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ScanSummary.IpAddress),
                HeaderText = "IP Address",
                Width = 110
            });
            dgvRecentScans.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ScanSummary.MACAddress),
                HeaderText = "MAC Address",
                Width = 130
            });
            dgvRecentScans.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ScanSummary.DirectoryPath),
                HeaderText = "Directory Path",
                Width = 340
            });
            dgvRecentScans.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ScanSummary.ScanNotes),
                HeaderText = "Notes",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                MinimumWidth = 120
            });
        }

        private async Task RefreshDashboardAsync()
        {
            btnRefresh.Enabled = false;
            lblStatus.Text = "Loading dashboard stats...";
            UpdateWatcherCard();

            try
            {
                var db = new DatabaseService(_settings);
                var stats = await db.GetDashboardStatsAsync();

                lblTotalScansValue.Text = stats.TotalScans.ToString("N0");
                lblTotalScansSub.Text = $"{stats.DistinctDirectories:N0} folder(s) • {stats.TotalRowsStored:N0} history rows";

                lblTrackedFilesValue.Text = stats.TrackedFilesLatest.ToString("N0");
                lblTrackedFilesSub.Text = "Latest snapshot per file";

                lblTotalSizeValue.Text = FormattingHelper.FormatFileSize(stats.TotalTrackedBytesLatest);
                lblTotalSizeSub.Text = "Across tracked folders";

                if (stats.LatestScan != null)
                {
                    lblLastScanValue.Text = stats.LatestScan.ScanSourceDisplay;
                    lblLastScanSub.Text = $"{stats.LatestScan.StartedOn:yyyy-MM-dd HH:mm} ({stats.LatestScan.FileCount:N0} files)";

                    if (stats.PreviousScanForLatest != null)
                    {
                        var currTask = db.GetRecordsForScanAsync(stats.LatestScan);
                        var prevTask = db.GetRecordsForScanAsync(stats.PreviousScanForLatest);
                        await Task.WhenAll(currTask, prevTask);
                        var cmp = ScanComparisonService.Compare(stats.LatestScan, currTask.Result, stats.PreviousScanForLatest, prevTask.Result);

                        int totalChanges = cmp.MismatchCount + cmp.RenamedCount + cmp.MovedCount + cmp.NewCount + cmp.DeletedCount;
                        lblRecentChangesValue.Text = totalChanges.ToString("N0");
                        lblRecentChangesSub.Text = $"Δ Mismatch:{cmp.MismatchCount} Ren:{cmp.RenamedCount} Mov:{cmp.MovedCount} Del:{cmp.DeletedCount}";
                    }
                    else
                    {
                        lblRecentChangesValue.Text = "Baseline";
                        lblRecentChangesSub.Text = "Run 2nd scan to compare";
                    }
                }
                else
                {
                    lblLastScanValue.Text = "None yet";
                    lblLastScanSub.Text = "Click Generate Hashes to start";
                    lblRecentChangesValue.Text = "0";
                    lblRecentChangesSub.Text = "No scans recorded yet";
                }

                dgvRecentScans.DataSource = stats.RecentScans;
                lblStatus.Text = $"Updated {DateTime.Now:HH:mm:ss} — DB: {_settings.BuildSummary()}";
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Could not load database stats: {ex.Message} — click DB Settings to configure.";
                lblTotalScansValue.Text = "—";
                lblTrackedFilesValue.Text = "—";
                lblTotalSizeValue.Text = "—";
                lblLastScanValue.Text = "Offline";
                lblLastScanSub.Text = "Configure DB Settings";
                lblRecentChangesValue.Text = "—";
                lblRecentChangesSub.Text = "Database unavailable";
            }
            finally
            {
                btnRefresh.Enabled = true;
            }
        }

        private async void btnRefresh_Click(object sender, EventArgs e) => await RefreshDashboardAsync();

        private void btnOpenGenerate_Click(object sender, EventArgs e) => (MdiParent as MainMdiForm)?.OpenOrActivateGenerateHash();
        private void btnOpenHistory_Click(object sender, EventArgs e) => (MdiParent as MainMdiForm)?.OpenScanHistory();
        private void btnOpenCompare_Click(object sender, EventArgs e) => (MdiParent as MainMdiForm)?.OpenOrActivateCompareFolders();
        private void btnOpenDuplicates_Click(object sender, EventArgs e) => (MdiParent as MainMdiForm)?.OpenOrActivateDuplicateFinder();
        private void btnOpenVerifier_Click(object sender, EventArgs e) => (MdiParent as MainMdiForm)?.OpenOrActivateQuickVerifier();
        private void btnOpenWatcher_Click(object sender, EventArgs e) => (MdiParent as MainMdiForm)?.OpenOrActivateFolderWatcher();
        private void btnOpenDbSettings_Click(object sender, EventArgs e) => (MdiParent as MainMdiForm)?.OpenOrActivateDbSettings();
        private void btnOpenIntegration_Click(object sender, EventArgs e) => (MdiParent as MainMdiForm)?.OpenOrActivateIntegration();

        private void dgvRecentScans_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvRecentScans.Rows[e.RowIndex].DataBoundItem is ScanSummary scan && scan.ScanId.HasValue)
            {
                (MdiParent as MainMdiForm)?.OpenScanHistory(scan.ScanId.Value);
            }
        }

        private void DashboardForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _watcherService.RunningStateChanged -= OnWatcherStateChanged;
        }
    }
}
