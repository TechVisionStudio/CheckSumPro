using System.Diagnostics;
using CheckSumPro.Configuration;
using CheckSumPro.Models;
using CheckSumPro.Services;

namespace CheckSumPro
{
    public partial class DuplicateFinderForm : Form
    {
        private DbConnectionSettings _settings;
        private List<ScanSummary> _allScans = new();
        private List<DuplicateFileRow> _allDuplicates = new();
        private List<DuplicateFileRow> _displayedDuplicates = new();
        private bool _suppressEvents;

        public DuplicateFinderForm(DbConnectionSettings settings)
        {
            InitializeComponent();
            Icon = AppIcons.DuplicateFinder;
            _settings = settings;
        }

        public void ApplyConnectionSettings(DbConnectionSettings settings)
        {
            _settings = settings;
        }

        private async void DuplicateFinderForm_Load(object sender, EventArgs e)
        {
            ConfigureGrid();
            cboScope.Items.AddRange(new object[]
            {
                "All Scanned Machines & Directories (latest per file)",
                "Selected Directory (latest per file)",
                "Specific Scan"
            });
            cboScope.SelectedIndex = 0;

            await LoadOptionsAndFindAsync();
        }

        private void ConfigureGrid()
        {
            dgvDuplicates.AutoGenerateColumns = false;
            dgvDuplicates.Columns.Clear();

            dgvDuplicates.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(DuplicateFileRow.GroupNumber),
                HeaderText = "Group",
                Width = 58,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvDuplicates.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(DuplicateFileRow.FileCountInGroup),
                HeaderText = "Copies",
                Width = 58,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvDuplicates.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(DuplicateFileRow.FileName),
                HeaderText = "File Name",
                Width = 180
            });
            dgvDuplicates.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(DuplicateFileRow.FileExtension),
                HeaderText = "Ext",
                Width = 65
            });
            dgvDuplicates.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(DuplicateFileRow.FileSizeDisplay),
                HeaderText = "File Size",
                Width = 90,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvDuplicates.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(DuplicateFileRow.ReclaimableDisplay),
                HeaderText = "Reclaimable",
                Width = 95,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvDuplicates.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(DuplicateFileRow.MachineName),
                HeaderText = "Machine",
                Width = 115
            });
            dgvDuplicates.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(DuplicateFileRow.IpAddress),
                HeaderText = "IP Address",
                Width = 110
            });
            dgvDuplicates.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(DuplicateFileRow.MACAddress),
                HeaderText = "MAC Address",
                Width = 130
            });
            dgvDuplicates.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(DuplicateFileRow.FileRelativePath),
                HeaderText = "Relative Path",
                Width = 220
            });
            dgvDuplicates.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(DuplicateFileRow.DirectoryPath),
                HeaderText = "Directory Path",
                Width = 210
            });
            dgvDuplicates.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(DuplicateFileRow.Hash),
                HeaderText = "SHA-256 Hash",
                Width = 240
            });
            dgvDuplicates.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(DuplicateFileRow.LastModifiedOn),
                HeaderText = "Modified On",
                Width = 135,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd HH:mm:ss" }
            });
            dgvDuplicates.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(DuplicateFileRow.FileAbsolutePath),
                HeaderText = "Absolute Path",
                Width = 260
            });
        }

        private async Task LoadOptionsAndFindAsync()
        {
            SetBusy(true);
            lblSummary.Text = "Loading scan options...";
            try
            {
                var db = new DatabaseService(_settings);
                _allScans = await db.GetScanHistoryAsync();
                PopulateTargetCombo();
                await FindDuplicatesCoreAsync();
            }
            catch (Exception ex)
            {
                lblSummary.Text = "Error loading duplicate data.";
                MessageBox.Show(this, $"Could not load duplicate file data:\n\n{ex.Message}",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void PopulateTargetCombo()
        {
            _suppressEvents = true;
            try
            {
                cboTarget.Items.Clear();
                if (cboScope.SelectedIndex == 0)
                {
                    cboTarget.Enabled = false;
                    cboTarget.Items.Add("(All scanned machines & directories)");
                    cboTarget.SelectedIndex = 0;
                }
                else if (cboScope.SelectedIndex == 1)
                {
                    cboTarget.Enabled = true;
                    var dirs = _allScans
                        .Select(s => s.DirectoryPath)
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .OrderBy(d => d, StringComparer.OrdinalIgnoreCase);

                    foreach (string dir in dirs)
                    {
                        cboTarget.Items.Add(dir);
                    }
                    if (cboTarget.Items.Count > 0) cboTarget.SelectedIndex = 0;
                }
                else
                {
                    cboTarget.Enabled = true;
                    foreach (var scan in _allScans)
                    {
                        cboTarget.Items.Add(scan);
                    }
                    if (cboTarget.Items.Count > 0) cboTarget.SelectedIndex = 0;
                }
            }
            finally
            {
                _suppressEvents = false;
            }
        }

        private async Task FindDuplicatesCoreAsync()
        {
            var db = new DatabaseService(_settings);
            List<FileHashRecord> candidates;

            if (cboScope.SelectedIndex == 0)
            {
                candidates = await db.GetLatestFilesSnapshotAsync();
            }
            else if (cboScope.SelectedIndex == 1)
            {
                string? dir = cboTarget.SelectedItem?.ToString();
                candidates = string.IsNullOrWhiteSpace(dir)
                    ? new List<FileHashRecord>()
                    : await db.GetLatestFilesSnapshotAsync(dir);
            }
            else
            {
                candidates = cboTarget.SelectedItem is ScanSummary scan
                    ? await db.GetRecordsForScanAsync(scan)
                    : new List<FileHashRecord>();
            }

            var groups = candidates
                .GroupBy(r => r.Hash.Trim().ToLowerInvariant(), StringComparer.OrdinalIgnoreCase)
                .Where(g => g.Count() > 1)
                .OrderByDescending(g => ComputeReclaimable(g))
                .ThenByDescending(g => g.Count())
                .ToList();

            _allDuplicates = new List<DuplicateFileRow>();
            int groupNum = 1;
            foreach (var group in groups)
            {
                var ordered = group
                    .OrderBy(r => r.MachineName, StringComparer.OrdinalIgnoreCase)
                    .ThenBy(r => r.FileAbsolutePath, StringComparer.OrdinalIgnoreCase)
                    .ToList();

                long reclaimable = ComputeReclaimable(ordered);
                foreach (var rec in ordered)
                {
                    _allDuplicates.Add(new DuplicateFileRow
                    {
                        GroupNumber = groupNum,
                        Hash = rec.Hash,
                        FileCountInGroup = ordered.Count,
                        FileSize = rec.FileSize,
                        ReclaimableBytes = reclaimable,
                        FileName = rec.FileName,
                        FileExtension = string.IsNullOrEmpty(rec.FileExtension)
                            ? Path.GetExtension(rec.FileName).ToLowerInvariant()
                            : rec.FileExtension,
                        LastModifiedOn = rec.LastModifiedOn,
                        MachineName = rec.MachineName,
                        IpAddress = rec.IpAddress,
                        MACAddress = rec.MACAddress,
                        DirectoryPath = rec.DirectoryPath,
                        FileRelativePath = rec.FileRelativePath,
                        FileAbsolutePath = rec.FileAbsolutePath,
                        CreatedOn = rec.CreatedOn
                    });
                }
                groupNum++;
            }

            ApplySearchFilter();
        }

        private static long ComputeReclaimable(IEnumerable<FileHashRecord> group)
        {
            var list = group.ToList();
            if (list.Count <= 1) return 0;
            long singleSize = list.Select(r => r.FileSize ?? 0L).Max();
            return singleSize * (list.Count - 1);
        }

        private void ApplySearchFilter()
        {
            string search = txtSearch.Text.Trim();
            IEnumerable<DuplicateFileRow> rows = _allDuplicates;

            if (!string.IsNullOrEmpty(search))
            {
                rows = rows.Where(r =>
                    r.FileName.Contains(search, StringComparison.OrdinalIgnoreCase)
                    || r.FileRelativePath.Contains(search, StringComparison.OrdinalIgnoreCase)
                    || r.DirectoryPath.Contains(search, StringComparison.OrdinalIgnoreCase)
                    || r.MachineName.Contains(search, StringComparison.OrdinalIgnoreCase)
                    || r.Hash.Contains(search, StringComparison.OrdinalIgnoreCase)
                    || r.FileExtension.Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            _displayedDuplicates = rows.ToList();
            dgvDuplicates.DataSource = _displayedDuplicates;

            int groupCount = _displayedDuplicates.Select(r => r.GroupNumber).Distinct().Count();
            long reclaimableTotal = _displayedDuplicates
                .GroupBy(r => r.GroupNumber)
                .Sum(g => g.First().ReclaimableBytes);

            bool hasMissingSize = _displayedDuplicates.Any(r => !r.FileSize.HasValue);
            string sizeNote = hasMissingSize ? " (partial — older scans lack file size)" : string.Empty;

            lblSummary.Text =
                $"Duplicate groups: {groupCount:N0}   |   " +
                $"Duplicate file entries: {_displayedDuplicates.Count:N0}   |   " +
                $"Reclaimable space: {FormattingHelper.FormatFileSize(reclaimableTotal)}{sizeNote}";

            btnExport.Enabled = _displayedDuplicates.Count > 0;
        }

        private void cboScope_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            PopulateTargetCombo();
        }

        private async void btnFind_Click(object sender, EventArgs e)
        {
            await LoadOptionsAndFindAsync();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplySearchFilter();
        }

        private void btnOpenFolder_Click(object sender, EventArgs e)
        {
            if (dgvDuplicates.CurrentRow?.DataBoundItem is not DuplicateFileRow row)
            {
                return;
            }

            try
            {
                if (File.Exists(row.FileAbsolutePath))
                {
                    Process.Start("explorer.exe", $"/select,\"{row.FileAbsolutePath}\"");
                }
                else
                {
                    string? folder = Path.GetDirectoryName(row.FileAbsolutePath);
                    if (!string.IsNullOrEmpty(folder) && Directory.Exists(folder))
                    {
                        Process.Start("explorer.exe", $"\"{folder}\"");
                    }
                    else
                    {
                        MessageBox.Show(this, $"File or folder no longer exists on this machine:\n{row.FileAbsolutePath}",
                            "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Could not open folder:\n\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCopyHash_Click(object sender, EventArgs e)
        {
            if (dgvDuplicates.CurrentRow?.DataBoundItem is not DuplicateFileRow row)
            {
                return;
            }

            Clipboard.SetText(row.Hash);
            lblSummary.Text = $"Copied SHA-256 hash for '{row.FileName}' to clipboard.";
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (_displayedDuplicates.Count == 0)
            {
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Title = "Export Duplicate Files Report",
                FileName = $"DuplicateFiles_{DateTime.Now:yyyyMMdd_HHmmss}",
                Filter = "Excel Workbook (*.xlsx)|*.xlsx|HTML Report (*.html)|*.html|CSV File (*.csv)|*.csv",
                DefaultExt = "xlsx"
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                string scopeDesc = $"{cboScope.SelectedItem}: {cboTarget.SelectedItem}";
                ReportExportService.ExportDuplicates(dialog.FileName, _displayedDuplicates, scopeDesc);

                var openPrompt = MessageBox.Show(this,
                    $"Exported {_displayedDuplicates.Count:N0} duplicate row(s) to:\n{dialog.FileName}\n\nOpen file now?",
                    "Export Complete", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (openPrompt == DialogResult.Yes)
                {
                    Process.Start(new ProcessStartInfo { FileName = dialog.FileName, UseShellExecute = true });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Could not export duplicates report:\n\n{ex.Message}",
                    "Export Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvDuplicates_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.CellStyle == null || e.RowIndex < 0 || e.RowIndex >= dgvDuplicates.Rows.Count)
            {
                return;
            }

            if (dgvDuplicates.Rows[e.RowIndex].DataBoundItem is not DuplicateFileRow row)
            {
                return;
            }

            e.CellStyle.BackColor = row.GroupNumber % 2 == 0
                ? Color.FromArgb(227, 242, 253)
                : SystemColors.Window;
            e.CellStyle.SelectionBackColor = SystemColors.Highlight;
            e.CellStyle.SelectionForeColor = SystemColors.HighlightText;
        }

        private void SetBusy(bool busy)
        {
            btnFind.Enabled = !busy;
            cboScope.Enabled = !busy;
            cboTarget.Enabled = !busy && cboScope.SelectedIndex > 0;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        }
    }
}
