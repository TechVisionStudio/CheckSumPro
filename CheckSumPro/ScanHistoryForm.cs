using CheckSumPro.Configuration;
using CheckSumPro.Models;
using CheckSumPro.Services;

namespace CheckSumPro
{
    public partial class ScanHistoryForm : Form
    {
        private const string AutoBaselineLabel = "(Auto — Previous Scan)";

        private DbConnectionSettings _settings;
        private Guid? _preselectScanId;
        private bool _preselectApplied;
        private List<ScanSummary> _allScans = new();
        private List<ScanSummary> _filteredScans = new();
        private List<ScanComparisonRow> _displayedRows = new();
        private ScanComparisonResult? _currentComparison;
        private int _compareVersion;
        private bool _suppressSelectionEvents;

        public ScanHistoryForm(DbConnectionSettings settings, Guid? preselectScanId = null)
        {
            InitializeComponent();
            Icon = AppIcons.ScanHistory;
            _settings = settings;
            _preselectScanId = preselectScanId;
            UpdateFormTitle();
        }

        public async Task ShowScanAsync(DbConnectionSettings settings, Guid? preselectScanId)
        {
            _settings = settings;
            _preselectScanId = preselectScanId;
            _preselectApplied = false;
            UpdateFormTitle();
            await LoadScansAsync();
        }

        private void UpdateFormTitle()
        {
            Text = _preselectScanId.HasValue
                ? "Scan Report & History Comparison"
                : "Scan History & Hash Comparison";
        }

        private async void ScanHistoryForm_Load(object sender, EventArgs e)
        {
            ConfigureGrids();
            cboStatusFilter.Items.AddRange(new object[]
            {
                "All",
                ComparisonStatus.Match,
                ComparisonStatus.Mismatch,
                ComparisonStatus.Renamed,
                ComparisonStatus.Moved,
                ComparisonStatus.New,
                ComparisonStatus.Deleted
            });
            cboStatusFilter.SelectedIndex = 0;

            await LoadScansAsync();
        }

        private void ConfigureGrids()
        {
            dgvScans.AutoGenerateColumns = false;
            dgvScans.Columns.Clear();
            dgvScans.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ScanSummary.StartedOn),
                HeaderText = "Scan Started",
                Width = 145,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd HH:mm:ss" }
            });
            dgvScans.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ScanSummary.EndedOn),
                HeaderText = "Scan Ended",
                Width = 145,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd HH:mm:ss" }
            });
            dgvScans.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ScanSummary.ScanSourceDisplay),
                HeaderText = "Source",
                Width = 105
            });
            dgvScans.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ScanSummary.FileCount),
                HeaderText = "Files",
                Width = 75,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvScans.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ScanSummary.TotalSizeDisplay),
                HeaderText = "Total Size",
                Width = 95,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvScans.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ScanSummary.MachineName),
                HeaderText = "Machine",
                Width = 120
            });
            dgvScans.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ScanSummary.IpAddress),
                HeaderText = "IP Address",
                Width = 110
            });
            dgvScans.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ScanSummary.MACAddress),
                HeaderText = "MAC Address",
                Width = 130
            });
            dgvScans.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ScanSummary.DirectoryPath),
                HeaderText = "Directory Path",
                Width = 340
            });
            dgvScans.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ScanSummary.ScanNotes),
                HeaderText = "Notes",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                MinimumWidth = 140
            });

            dgvComparison.AutoGenerateColumns = false;
            dgvComparison.Columns.Clear();
            dgvComparison.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ScanComparisonRow.Status),
                HeaderText = "Status",
                Width = 85
            });
            dgvComparison.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ScanComparisonRow.HashMatch),
                HeaderText = "Hash Match",
                Width = 80
            });
            dgvComparison.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ScanComparisonRow.FileName),
                HeaderText = "File Name",
                Width = 170
            });
            dgvComparison.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ScanComparisonRow.PreviousFileName),
                HeaderText = "Previous Name",
                Width = 140
            });
            dgvComparison.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ScanComparisonRow.FileExtension),
                HeaderText = "Ext",
                Width = 65
            });
            dgvComparison.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ScanComparisonRow.FileSizeDisplay),
                HeaderText = "File Size",
                Width = 90,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvComparison.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ScanComparisonRow.PreviousFileSizeDisplay),
                HeaderText = "Prev. Size",
                Width = 90,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvComparison.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ScanComparisonRow.SizeChangeDisplay),
                HeaderText = "Size Change",
                Width = 90,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvComparison.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ScanComparisonRow.LastModifiedOn),
                HeaderText = "Modified On",
                Width = 135,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd HH:mm:ss" }
            });
            dgvComparison.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ScanComparisonRow.FileRelativePath),
                HeaderText = "Relative Path",
                Width = 210
            });
            dgvComparison.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ScanComparisonRow.Details),
                HeaderText = "Details",
                Width = 270
            });
            dgvComparison.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ScanComparisonRow.CurrentHash),
                HeaderText = "Current SHA-256",
                Width = 240
            });
            dgvComparison.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ScanComparisonRow.PreviousHash),
                HeaderText = "Previous SHA-256",
                Width = 240
            });
            dgvComparison.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ScanComparisonRow.Md5Hash),
                HeaderText = "MD5",
                Width = 190
            });
            dgvComparison.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ScanComparisonRow.Sha1Hash),
                HeaderText = "SHA-1",
                Width = 210
            });
            dgvComparison.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ScanComparisonRow.Sha512Hash),
                HeaderText = "SHA-512",
                Width = 240
            });
            dgvComparison.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ScanComparisonRow.CreatedOn),
                HeaderText = "Created On",
                Width = 135,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd HH:mm:ss" }
            });
            dgvComparison.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ScanComparisonRow.MachineName),
                HeaderText = "Machine",
                Width = 115
            });
            dgvComparison.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ScanComparisonRow.IpAddress),
                HeaderText = "IP Address",
                Width = 110
            });
            dgvComparison.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ScanComparisonRow.MACAddress),
                HeaderText = "MAC Address",
                Width = 130
            });
            dgvComparison.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(ScanComparisonRow.FileAbsolutePath),
                HeaderText = "Absolute Path",
                Width = 260
            });
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadScansAsync();
        }

        private async Task LoadScansAsync()
        {
            btnRefresh.Enabled = false;
            btnExport.Enabled = false;
            lblCompareSummary.Text = "Loading scan history...";
            dgvComparison.DataSource = null;
            _currentComparison = null;
            _displayedRows = new List<ScanComparisonRow>();
            Cursor = Cursors.WaitCursor;

            try
            {
                var db = new DatabaseService(_settings);
                _allScans = await db.GetScanHistoryAsync();

                PopulateDirectoryFilter();
                PopulateBaselineSelector();
                ApplyScanFilter();
            }
            catch (Exception ex)
            {
                lblCompareSummary.Text = "Failed to load scan history.";
                MessageBox.Show(this, $"Could not load scan history:\n\n{ex.Message}",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
                btnRefresh.Enabled = true;
            }
        }

        private void PopulateDirectoryFilter()
        {
            string? previousSelection = cboDirectoryFilter.SelectedItem?.ToString();

            _suppressSelectionEvents = true;
            try
            {
                cboDirectoryFilter.Items.Clear();
                cboDirectoryFilter.Items.Add("(All Directories)");

                var dirs = _allScans
                    .Select(s => s.DirectoryPath)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(d => d, StringComparer.OrdinalIgnoreCase);

                foreach (string dir in dirs)
                {
                    cboDirectoryFilter.Items.Add(dir);
                }

                if (!string.IsNullOrEmpty(previousSelection) && cboDirectoryFilter.Items.Contains(previousSelection))
                {
                    cboDirectoryFilter.SelectedItem = previousSelection;
                }
                else
                {
                    cboDirectoryFilter.SelectedIndex = 0;
                }
            }
            finally
            {
                _suppressSelectionEvents = false;
            }
        }

        private void PopulateBaselineSelector()
        {
            string? previousScanKey = (cboBaseline.SelectedItem as ScanSummary)?.ScanKey;

            _suppressSelectionEvents = true;
            try
            {
                cboBaseline.Items.Clear();
                cboBaseline.Items.Add(AutoBaselineLabel);

                int selectedIndex = 0;
                for (int i = 0; i < _allScans.Count; i++)
                {
                    cboBaseline.Items.Add(_allScans[i]);
                    if (previousScanKey != null && _allScans[i].ScanKey == previousScanKey)
                    {
                        selectedIndex = i + 1;
                    }
                }

                cboBaseline.SelectedIndex = selectedIndex;
            }
            finally
            {
                _suppressSelectionEvents = false;
            }
        }

        private void PopulateExtensionFilter()
        {
            string? previous = cboExtensionFilter.SelectedItem?.ToString();

            _suppressSelectionEvents = true;
            try
            {
                cboExtensionFilter.Items.Clear();
                cboExtensionFilter.Items.Add("All");

                if (_currentComparison != null)
                {
                    var extensions = _currentComparison.Rows
                        .Select(r => string.IsNullOrEmpty(r.FileExtension) ? "(no ext)" : r.FileExtension)
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .OrderBy(x => x, StringComparer.OrdinalIgnoreCase);

                    foreach (string ext in extensions)
                    {
                        cboExtensionFilter.Items.Add(ext);
                    }
                }

                if (!string.IsNullOrEmpty(previous) && cboExtensionFilter.Items.Contains(previous))
                {
                    cboExtensionFilter.SelectedItem = previous;
                }
                else
                {
                    cboExtensionFilter.SelectedIndex = 0;
                }
            }
            finally
            {
                _suppressSelectionEvents = false;
            }
        }

        private void ApplyScanFilter()
        {
            _suppressSelectionEvents = true;
            try
            {
                if (cboDirectoryFilter.SelectedIndex <= 0)
                {
                    _filteredScans = _allScans.ToList();
                }
                else
                {
                    string selectedDir = cboDirectoryFilter.SelectedItem?.ToString() ?? string.Empty;
                    _filteredScans = _allScans
                        .Where(s => string.Equals(s.DirectoryPath, selectedDir, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }

                dgvScans.DataSource = null;
                dgvScans.DataSource = _filteredScans;
            }
            finally
            {
                _suppressSelectionEvents = false;
            }

            if (_filteredScans.Count == 0)
            {
                lblCompareSummary.Text = "No scans found in the database yet. Run a scan first.";
                dgvComparison.DataSource = null;
                _currentComparison = null;
                _displayedRows = new List<ScanComparisonRow>();
                btnExport.Enabled = false;
                return;
            }

            int targetRowIndex = 0;
            if (!_preselectApplied && _preselectScanId.HasValue)
            {
                int foundIndex = _filteredScans.FindIndex(s => s.ScanId == _preselectScanId.Value);
                if (foundIndex < 0 && cboDirectoryFilter.SelectedIndex > 0)
                {
                    _suppressSelectionEvents = true;
                    try
                    {
                        cboDirectoryFilter.SelectedIndex = 0;
                        _filteredScans = _allScans.ToList();
                        dgvScans.DataSource = null;
                        dgvScans.DataSource = _filteredScans;
                    }
                    finally
                    {
                        _suppressSelectionEvents = false;
                    }
                    foundIndex = _filteredScans.FindIndex(s => s.ScanId == _preselectScanId.Value);
                }

                if (foundIndex >= 0)
                {
                    targetRowIndex = foundIndex;
                }
                _preselectApplied = true;
            }

            dgvScans.ClearSelection();
            dgvScans.Rows[targetRowIndex].Selected = true;
            dgvScans.CurrentCell = dgvScans.Rows[targetRowIndex].Cells[0];
            dgvScans.FirstDisplayedScrollingRowIndex = targetRowIndex;
            _ = LoadComparisonForSelectedScanAsync();
        }

        private void cboDirectoryFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_suppressSelectionEvents)
            {
                return;
            }
            ApplyScanFilter();
        }

        private async void cboBaseline_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_suppressSelectionEvents)
            {
                return;
            }
            await LoadComparisonForSelectedScanAsync();
        }

        private async void dgvScans_SelectionChanged(object sender, EventArgs e)
        {
            if (_suppressSelectionEvents)
            {
                return;
            }
            await LoadComparisonForSelectedScanAsync();
        }

        private async Task LoadComparisonForSelectedScanAsync()
        {
            if (dgvScans.CurrentRow?.DataBoundItem is not ScanSummary selectedScan)
            {
                return;
            }

            int requestId = Interlocked.Increment(ref _compareVersion);
            lblCompareSummary.Text = $"Comparing scan {selectedScan.StartedOn:yyyy-MM-dd HH:mm:ss}...";
            dgvComparison.DataSource = null;
            btnExport.Enabled = false;

            try
            {
                bool isCustomBaseline = cboBaseline.SelectedItem is ScanSummary;
                ScanSummary? baselineScan = isCustomBaseline
                    ? (ScanSummary)cboBaseline.SelectedItem!
                    : FindPreviousScan(selectedScan);

                var db = new DatabaseService(_settings);
                var currentRecordsTask = db.GetRecordsForScanAsync(selectedScan);
                Task<List<FileHashRecord>> baselineRecordsTask = baselineScan != null
                    ? db.GetRecordsForScanAsync(baselineScan)
                    : Task.FromResult(new List<FileHashRecord>());

                await Task.WhenAll(currentRecordsTask, baselineRecordsTask);

                if (requestId != _compareVersion)
                {
                    return;
                }

                _currentComparison = ScanComparisonService.Compare(
                    selectedScan,
                    currentRecordsTask.Result,
                    baselineScan,
                    baselineRecordsTask.Result,
                    isCustomBaseline);

                PopulateExtensionFilter();
                ApplyComparisonFilters();
            }
            catch (Exception ex)
            {
                if (requestId != _compareVersion)
                {
                    return;
                }
                lblCompareSummary.Text = "Error comparing scan.";
                MessageBox.Show(this, $"Could not compare scan:\n\n{ex.Message}",
                    "Comparison Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private ScanSummary? FindPreviousScan(ScanSummary currentScan)
        {
            return _allScans
                .Where(s => s.ScanKey != currentScan.ScanKey
                            && string.Equals(s.MachineName, currentScan.MachineName, StringComparison.OrdinalIgnoreCase)
                            && string.Equals(s.DirectoryPath, currentScan.DirectoryPath, StringComparison.OrdinalIgnoreCase)
                            && (s.StartedOn < currentScan.StartedOn
                                || (s.StartedOn == currentScan.StartedOn && s.FirstRecordId < currentScan.FirstRecordId)))
                .OrderByDescending(s => s.StartedOn)
                .ThenByDescending(s => s.FirstRecordId)
                .FirstOrDefault();
        }

        private void ApplyComparisonFilters()
        {
            if (_currentComparison == null)
            {
                dgvComparison.DataSource = null;
                _displayedRows = new List<ScanComparisonRow>();
                btnExport.Enabled = false;
                return;
            }

            string statusFilter = cboStatusFilter.SelectedItem?.ToString() ?? "All";
            string extFilter = cboExtensionFilter.SelectedItem?.ToString() ?? "All";
            string search = txtSearch.Text.Trim();

            IEnumerable<ScanComparisonRow> rows = _currentComparison.Rows;
            if (statusFilter != "All")
            {
                rows = rows.Where(r => string.Equals(r.Status, statusFilter, StringComparison.OrdinalIgnoreCase));
            }

            if (extFilter != "All")
            {
                if (extFilter == "(no ext)")
                {
                    rows = rows.Where(r => string.IsNullOrEmpty(r.FileExtension));
                }
                else
                {
                    rows = rows.Where(r => string.Equals(r.FileExtension, extFilter, StringComparison.OrdinalIgnoreCase));
                }
            }

            if (!string.IsNullOrEmpty(search))
            {
                rows = rows.Where(r =>
                    r.FileName.Contains(search, StringComparison.OrdinalIgnoreCase)
                    || r.PreviousFileName.Contains(search, StringComparison.OrdinalIgnoreCase)
                    || r.FileRelativePath.Contains(search, StringComparison.OrdinalIgnoreCase)
                    || r.CurrentHash.Contains(search, StringComparison.OrdinalIgnoreCase)
                    || r.PreviousHash.Contains(search, StringComparison.OrdinalIgnoreCase)
                    || r.Details.Contains(search, StringComparison.OrdinalIgnoreCase)
                    || (r.Md5Hash?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false)
                    || (r.Sha1Hash?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false)
                    || (r.Sha512Hash?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false));
            }

            _displayedRows = rows.ToList();
            dgvComparison.DataSource = _displayedRows;
            btnExport.Enabled = _displayedRows.Count > 0;

            string baselineText = _currentComparison.PreviousScan != null
                ? (_currentComparison.IsCustomBaseline
                    ? $"vs. custom baseline ({_currentComparison.PreviousScan.StartedOn:yyyy-MM-dd HH:mm:ss} [{_currentComparison.PreviousScan.ScanSourceDisplay}])"
                    : $"vs. previous scan ({_currentComparison.PreviousScan.StartedOn:yyyy-MM-dd HH:mm:ss} [{_currentComparison.PreviousScan.ScanSourceDisplay}])")
                : "(no baseline scan — all files shown as New)";

            string corruptionNote = _currentComparison.SilentCorruptionCount > 0
                ? $" [Silent Corruption?: {_currentComparison.SilentCorruptionCount:N0}]"
                : string.Empty;

            string totalSizeNote = _currentComparison.CurrentScan.TotalSizeBytes.HasValue
                ? $" | Total Size: {_currentComparison.CurrentScan.TotalSizeDisplay}"
                : string.Empty;

            lblCompareSummary.Text =
                $"Target {_currentComparison.CurrentScan.StartedOn:yyyy-MM-dd HH:mm:ss} [{_currentComparison.CurrentScan.ScanSourceDisplay}] {baselineText}{totalSizeNote}   |   " +
                $"Match: {_currentComparison.MatchCount:N0}   " +
                $"Mismatch: {_currentComparison.MismatchCount:N0}{corruptionNote}   " +
                $"Renamed: {_currentComparison.RenamedCount:N0}   " +
                $"Moved: {_currentComparison.MovedCount:N0}   " +
                $"New: {_currentComparison.NewCount:N0}   " +
                $"Deleted: {_currentComparison.DeletedCount:N0}   " +
                $"(Showing {_displayedRows.Count:N0})";
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (_currentComparison == null || _displayedRows.Count == 0)
            {
                return;
            }

            string defaultName = $"ScanReport_{_currentComparison.CurrentScan.StartedOn:yyyyMMdd_HHmmss}";
            using var dialog = new SaveFileDialog
            {
                Title = "Export Scan Report",
                FileName = defaultName,
                Filter = "Excel Workbook (*.xlsx)|*.xlsx|HTML Report (*.html)|*.html|CSV File (*.csv)|*.csv",
                DefaultExt = "xlsx"
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                var filterParts = new List<string>();
                if (cboStatusFilter.SelectedIndex > 0) filterParts.Add($"Status={cboStatusFilter.SelectedItem}");
                if (cboExtensionFilter.SelectedIndex > 0) filterParts.Add($"Ext={cboExtensionFilter.SelectedItem}");
                if (!string.IsNullOrWhiteSpace(txtSearch.Text)) filterParts.Add($"Search='{txtSearch.Text.Trim()}'");

                string filterDesc = filterParts.Count > 0 ? string.Join(", ", filterParts) : "None";
                ReportExportService.ExportComparison(dialog.FileName, _currentComparison, _displayedRows, filterDesc);

                var openPrompt = MessageBox.Show(this,
                    $"Exported {_displayedRows.Count:N0} row(s) to:\n{dialog.FileName}\n\nOpen file now?",
                    "Export Complete", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (openPrompt == DialogResult.Yes)
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = dialog.FileName,
                        UseShellExecute = true
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Could not export report:\n\n{ex.Message}",
                    "Export Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_suppressSelectionEvents) return;
            ApplyComparisonFilters();
        }

        private void cboExtensionFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_suppressSelectionEvents) return;
            ApplyComparisonFilters();
        }

        private async void btnDeleteScan_Click(object sender, EventArgs e)
        {
            if (dgvScans.CurrentRow?.DataBoundItem is not ScanSummary selectedScan)
            {
                return;
            }

            string msg =
                $"Delete this scan from the database?\n\n" +
                $"Date: {selectedScan.StartedOn:yyyy-MM-dd HH:mm:ss}\n" +
                $"Source: {selectedScan.ScanSourceDisplay}\n" +
                $"Files: {selectedScan.FileCount:N0}\n" +
                $"Directory: {selectedScan.DirectoryPath}";

            if (MessageBox.Show(this, msg, "Confirm Delete Scan", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                var db = new DatabaseService(_settings);
                int rows = await db.DeleteScanAsync(selectedScan);
                MessageBox.Show(this, $"Deleted scan ({rows:N0} row(s) removed).", "Scan Deleted",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadScansAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Could not delete scan:\n\n{ex.Message}", "Delete Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnCleanup_Click(object sender, EventArgs e)
        {
            using var dlg = new Form
            {
                Text = "History Cleanup / Retention Policy",
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                ClientSize = new Size(410, 175),
                Icon = AppIcons.ScanHistory
            };

            var rbDays = new RadioButton { Left = 16, Top = 18, AutoSize = true, Text = "Delete scans older than (days):", Checked = true };
            var nudDays = new NumericUpDown { Left = 265, Top = 16, Width = 80, Minimum = 1, Maximum = 3650, Value = 90 };

            var rbKeep = new RadioButton { Left = 16, Top = 56, AutoSize = true, Text = "Keep only last N scans per directory:" };
            var nudKeep = new NumericUpDown { Left = 265, Top = 54, Width = 80, Minimum = 1, Maximum = 500, Value = 10, Enabled = false };

            rbDays.CheckedChanged += (_, _) => { nudDays.Enabled = rbDays.Checked; nudKeep.Enabled = rbKeep.Checked; };

            var note = new Label
            {
                Left = 16,
                Top = 92,
                Width = 378,
                Height = 32,
                ForeColor = SystemColors.ControlDarkDark,
                Text = "Note: Deleted scan history cannot be recovered. Run after exporting any reports you want to keep."
            };

            var ok = new Button { Text = "Run Cleanup", Left = 200, Top = 132, Width = 100, DialogResult = DialogResult.OK };
            var cancel = new Button { Text = "Cancel", Left = 306, Top = 132, Width = 88, DialogResult = DialogResult.Cancel };
            dlg.Controls.AddRange(new Control[] { rbDays, nudDays, rbKeep, nudKeep, note, ok, cancel });
            dlg.AcceptButton = ok;
            dlg.CancelButton = cancel;

            if (dlg.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                var db = new DatabaseService(_settings);
                (int scansDeleted, int rowsDeleted) = rbDays.Checked
                    ? await db.PurgeOldScansByDaysAsync((int)nudDays.Value)
                    : await db.PurgeKeepLastNPerDirectoryAsync((int)nudKeep.Value);

                MessageBox.Show(this,
                    $"Cleanup complete.\n\nScans deleted: {scansDeleted:N0}\nRows removed: {rowsDeleted:N0}",
                    "Cleanup Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadScansAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Cleanup failed:\n\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyComparisonFilters();
        }

        private void dgvComparison_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.CellStyle == null || e.RowIndex < 0 || e.RowIndex >= dgvComparison.Rows.Count)
            {
                return;
            }

            if (dgvComparison.Rows[e.RowIndex].DataBoundItem is not ScanComparisonRow row)
            {
                return;
            }

            Color backColor = row.Status switch
            {
                ComparisonStatus.Match => Color.FromArgb(232, 245, 233),
                ComparisonStatus.Mismatch => row.PossibleSilentCorruption
                    ? Color.FromArgb(255, 205, 210) // stronger red for possible silent corruption
                    : Color.FromArgb(255, 235, 238),
                ComparisonStatus.Renamed => Color.FromArgb(255, 248, 225),
                ComparisonStatus.Moved => Color.FromArgb(243, 229, 245),
                ComparisonStatus.New => Color.FromArgb(227, 242, 253),
                ComparisonStatus.Deleted => Color.FromArgb(240, 240, 240),
                _ => SystemColors.Window
            };

            Color foreColor = row.Status == ComparisonStatus.Deleted
                ? Color.FromArgb(100, 100, 100)
                : SystemColors.ControlText;

            e.CellStyle.BackColor = backColor;
            e.CellStyle.ForeColor = foreColor;
            e.CellStyle.SelectionBackColor = SystemColors.Highlight;
            e.CellStyle.SelectionForeColor = SystemColors.HighlightText;
        }
    }
}
