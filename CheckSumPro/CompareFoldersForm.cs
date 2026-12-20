using System.Collections.Concurrent;
using System.Diagnostics;
using CheckSumPro.Models;
using CheckSumPro.Services;

namespace CheckSumPro
{
    public partial class CompareFoldersForm : Form
    {
        private ScanComparisonResult? _result;
        private List<ScanComparisonRow> _displayedRows = new();
        private CancellationTokenSource? _cts;

        public CompareFoldersForm()
        {
            InitializeComponent();
            Icon = AppIcons.CompareFolders;
        }

        private void CompareFoldersForm_Load(object sender, EventArgs e)
        {
            ConfigureGrid();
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
        }

        private void ConfigureGrid()
        {
            dgvResults.AutoGenerateColumns = false;
            dgvResults.Columns.Clear();
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(ScanComparisonRow.Status), HeaderText = "Status", Width = 85 });
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(ScanComparisonRow.HashMatch), HeaderText = "Hash Match", Width = 80 });
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(ScanComparisonRow.FileName), HeaderText = "File Name", Width = 170 });
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(ScanComparisonRow.FileExtension), HeaderText = "Ext", Width = 60 });
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(ScanComparisonRow.FileSizeDisplay), HeaderText = "Target Size", Width = 85, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight } });
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(ScanComparisonRow.PreviousFileSizeDisplay), HeaderText = "Source Size", Width = 85, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight } });
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(ScanComparisonRow.SizeChangeDisplay), HeaderText = "Size Diff", Width = 85, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight } });
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(ScanComparisonRow.FileRelativePath), HeaderText = "Relative Path", Width = 220 });
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(ScanComparisonRow.Details), HeaderText = "Details", Width = 270 });
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(ScanComparisonRow.CurrentHash), HeaderText = "Folder B SHA-256", Width = 230 });
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(ScanComparisonRow.PreviousHash), HeaderText = "Folder A SHA-256", Width = 230 });
        }

        private void btnBrowseA_Click(object sender, EventArgs e) => BrowseFolder(txtFolderA, "Select Folder A (Source / Baseline)");
        private void btnBrowseB_Click(object sender, EventArgs e) => BrowseFolder(txtFolderB, "Select Folder B (Target / Backup)");

        private void BrowseFolder(TextBox target, string title)
        {
            using var dialog = new FolderBrowserDialog { Description = title, UseDescriptionForTitle = true, ShowNewFolderButton = false };
            if (!string.IsNullOrWhiteSpace(target.Text) && Directory.Exists(target.Text))
            {
                dialog.InitialDirectory = target.Text;
            }
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                target.Text = dialog.SelectedPath;
            }
        }

        private async void btnCompare_Click(object sender, EventArgs e)
        {
            string dirA = txtFolderA.Text.Trim();
            string dirB = txtFolderB.Text.Trim();

            if (!Directory.Exists(dirA) || !Directory.Exists(dirB))
            {
                MessageBox.Show(this, "Please select valid existing paths for both Folder A and Folder B.",
                    "Invalid Folder", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string fullA = Path.GetFullPath(dirA);
            string fullB = Path.GetFullPath(dirB);
            var excludes = FileHashService.ParseExcludePatterns(txtExclude.Text);
            int parallel = Math.Clamp(Environment.ProcessorCount, 1, 4);

            _cts = new CancellationTokenSource();
            SetRunning(true);
            progressBar.Style = ProgressBarStyle.Marquee;
            lblSummary.Text = "Hashing Folder A and Folder B...";
            dgvResults.DataSource = null;

            var sw = Stopwatch.StartNew();
            try
            {
                var taskA = HashFolderAsync(fullA, excludes, parallel, _cts.Token);
                var taskB = HashFolderAsync(fullB, excludes, parallel, _cts.Token);
                await Task.WhenAll(taskA, taskB);

                var recordsA = taskA.Result;
                var recordsB = taskB.Result;

                var scanA = new ScanSummary
                {
                    ScanKey = "FOLDER_A",
                    ScanSource = "Folder A",
                    MachineName = Environment.MachineName,
                    DirectoryPath = fullA,
                    StartedOn = DateTime.Now,
                    EndedOn = DateTime.Now,
                    FileCount = recordsA.Count,
                    TotalSizeBytes = recordsA.Sum(r => r.FileSize ?? 0L)
                };
                var scanB = new ScanSummary
                {
                    ScanKey = "FOLDER_B",
                    ScanSource = "Folder B",
                    MachineName = Environment.MachineName,
                    DirectoryPath = fullB,
                    StartedOn = DateTime.Now,
                    EndedOn = DateTime.Now,
                    FileCount = recordsB.Count,
                    TotalSizeBytes = recordsB.Sum(r => r.FileSize ?? 0L)
                };

                _result = ScanComparisonService.Compare(scanB, recordsB, scanA, recordsA, isCustomBaseline: true);
                sw.Stop();
                ApplyFilter(sw.Elapsed);
            }
            catch (OperationCanceledException)
            {
                lblSummary.Text = "Comparison cancelled.";
            }
            catch (Exception ex)
            {
                lblSummary.Text = "Comparison failed.";
                MessageBox.Show(this, $"Error comparing folders:\n\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                progressBar.Style = ProgressBarStyle.Blocks;
                SetRunning(false);
                _cts?.Dispose();
                _cts = null;
            }
        }

        private static async Task<List<FileHashRecord>> HashFolderAsync(
            string rootDir,
            List<string> excludes,
            int maxParallel,
            CancellationToken ct)
        {
            var bag = new ConcurrentBag<FileHashRecord>();
            var options = new ParallelOptions { MaxDegreeOfParallelism = maxParallel, CancellationToken = ct };

            await Parallel.ForEachAsync(FileHashService.EnumerateFilesRecursively(rootDir, excludes), options, async (filePath, token) =>
            {
                try
                {
                    string full = Path.GetFullPath(filePath);
                    var fi = new FileInfo(full);
                    string hash = await FileHashService.ComputeSha256Async(full, token);

                    bag.Add(new FileHashRecord
                    {
                        DirectoryPath = rootDir,
                        FilePath = Path.GetDirectoryName(full) ?? rootDir,
                        FileRelativePath = Path.GetRelativePath(rootDir, full),
                        FileAbsolutePath = full,
                        FileName = Path.GetFileName(full),
                        FileExtension = fi.Extension.ToLowerInvariant(),
                        FileSize = fi.Length,
                        LastModifiedOn = fi.LastWriteTime,
                        CreatedOn = DateTime.Now,
                        Hash = hash
                    });
                }
                catch (OperationCanceledException) { throw; }
                catch { /* skip inaccessible files */ }
            });

            return bag.ToList();
        }

        private void ApplyFilter(TimeSpan? elapsed = null)
        {
            if (_result == null)
            {
                dgvResults.DataSource = null;
                btnExport.Enabled = false;
                return;
            }

            string status = cboStatusFilter.SelectedItem?.ToString() ?? "All";
            string search = txtSearch.Text.Trim();

            IEnumerable<ScanComparisonRow> rows = _result.Rows;
            if (status != "All")
            {
                rows = rows.Where(r => string.Equals(r.Status, status, StringComparison.OrdinalIgnoreCase));
            }
            if (!string.IsNullOrEmpty(search))
            {
                rows = rows.Where(r =>
                    r.FileName.Contains(search, StringComparison.OrdinalIgnoreCase)
                    || r.FileRelativePath.Contains(search, StringComparison.OrdinalIgnoreCase)
                    || r.Details.Contains(search, StringComparison.OrdinalIgnoreCase)
                    || r.CurrentHash.Contains(search, StringComparison.OrdinalIgnoreCase)
                    || r.PreviousHash.Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            _displayedRows = rows.ToList();
            dgvResults.DataSource = _displayedRows;
            btnExport.Enabled = _displayedRows.Count > 0;

            string timeNote = elapsed.HasValue ? $" ({elapsed.Value:mm\\:ss})" : string.Empty;
            lblSummary.Text =
                $"Done{timeNote} | Match: {_result.MatchCount:N0} | Mismatch: {_result.MismatchCount:N0} | " +
                $"Renamed: {_result.RenamedCount:N0} | Moved: {_result.MovedCount:N0} | " +
                $"Only in B (New): {_result.NewCount:N0} | Only in A (Missing): {_result.DeletedCount:N0}";
        }

        private void btnCancel_Click(object sender, EventArgs e) => _cts?.Cancel();
        private void cboStatusFilter_SelectedIndexChanged(object sender, EventArgs e) => ApplyFilter();
        private void txtSearch_TextChanged(object sender, EventArgs e) => ApplyFilter();

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (_result == null || _displayedRows.Count == 0) return;

            using var dialog = new SaveFileDialog
            {
                Title = "Export Folder Comparison Report",
                FileName = $"FolderCompare_{DateTime.Now:yyyyMMdd_HHmmss}",
                Filter = "Excel Workbook (*.xlsx)|*.xlsx|HTML Report (*.html)|*.html|CSV File (*.csv)|*.csv",
                DefaultExt = "xlsx"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                ReportExportService.ExportComparison(dialog.FileName, _result, _displayedRows, $"Status={cboStatusFilter.SelectedItem}");
                if (MessageBox.Show(this, $"Exported {_displayedRows.Count:N0} row(s).\n\nOpen file now?", "Export Complete",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    Process.Start(new ProcessStartInfo { FileName = dialog.FileName, UseShellExecute = true });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Export failed:\n\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvResults_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.CellStyle == null || e.RowIndex < 0 || e.RowIndex >= dgvResults.Rows.Count) return;
            if (dgvResults.Rows[e.RowIndex].DataBoundItem is not ScanComparisonRow row) return;

            e.CellStyle.BackColor = row.Status switch
            {
                ComparisonStatus.Match => Color.FromArgb(232, 245, 233),
                ComparisonStatus.Mismatch => row.PossibleSilentCorruption ? Color.FromArgb(255, 205, 210) : Color.FromArgb(255, 235, 238),
                ComparisonStatus.Renamed => Color.FromArgb(255, 248, 225),
                ComparisonStatus.Moved => Color.FromArgb(243, 229, 245),
                ComparisonStatus.New => Color.FromArgb(227, 242, 253),
                ComparisonStatus.Deleted => Color.FromArgb(240, 240, 240),
                _ => SystemColors.Window
            };
            e.CellStyle.SelectionBackColor = SystemColors.Highlight;
            e.CellStyle.SelectionForeColor = SystemColors.HighlightText;
        }

        private void SetRunning(bool running)
        {
            txtFolderA.Enabled = !running;
            txtFolderB.Enabled = !running;
            txtExclude.Enabled = !running;
            btnBrowseA.Enabled = !running;
            btnBrowseB.Enabled = !running;
            btnCompare.Enabled = !running;
            btnCancel.Enabled = running;
        }

        private void CompareFoldersForm_FormClosing(object sender, FormClosingEventArgs e) => _cts?.Cancel();
    }
}
