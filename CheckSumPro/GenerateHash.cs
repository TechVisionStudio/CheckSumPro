using System.Collections.Concurrent;
using System.ComponentModel;
using System.Diagnostics;
using CheckSumPro.Configuration;
using CheckSumPro.Models;
using CheckSumPro.Services;

namespace CheckSumPro
{
    public partial class GenerateHash : Form
    {
        private const int MaxDisplayedRows = 5000;
        private const int BulkInsertBatchSize = 500;

        private DbConnectionSettings _connectionSettings = new();
        private readonly bool _settingsPassedIn;
        private MachineIdentity _machineIdentity = new("N/A", "N/A", "N/A");
        private CancellationTokenSource? _cts;
        private readonly BindingList<FileHashRecord> _displayedRecords = new();
        private List<ScanProfile> _profiles = new();
        private bool _suppressProfileChange;

        public GenerateHash()
        {
            InitializeComponent();
            Icon = AppIcons.GenerateHash;
        }

        public GenerateHash(DbConnectionSettings initialSettings) : this()
        {
            _connectionSettings = initialSettings;
            _settingsPassedIn = true;
        }

        public void ApplyConnectionSettings(DbConnectionSettings settings)
        {
            _connectionSettings = settings;
            UpdateDbSummaryLabel();
            lblStatus.Text = $"Updated database settings from {Path.GetFileName(AppConfigManager.ConfigFilePath)}.";
        }

        public void SetDirectoryPath(string directoryPath)
        {
            if (Directory.Exists(directoryPath))
            {
                txtDirPath.Text = Path.GetFullPath(directoryPath);
                txtDirPath.Focus();
            }
        }

        private void GenerateHash_Load(object sender, EventArgs e)
        {
            _machineIdentity = SystemInfoHelper.GetMachineIdentity();
            lblMachineInfo.Text = $"Machine: {_machineIdentity.MachineName}   |   IP: {_machineIdentity.IpAddress}   |   MAC: {_machineIdentity.MacAddress}";

            nudParallel.Value = Math.Clamp(Environment.ProcessorCount, 1, 4);

            ConfigureGrid();
            if (_settingsPassedIn)
            {
                UpdateDbSummaryLabel();
            }
            else
            {
                LoadConfig();
            }

            LoadProfiles();
        }

        private void ConfigureGrid()
        {
            dgvResults.AutoGenerateColumns = false;
            dgvResults.Columns.Clear();

            dgvResults.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(FileHashRecord.FileName),
                HeaderText = "File Name",
                Width = 170
            });
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(FileHashRecord.FileRelativePath),
                HeaderText = "Relative Path",
                Width = 230
            });
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(FileHashRecord.Hash),
                HeaderText = "SHA-256 Hash",
                Width = 340
            });
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(FileHashRecord.Md5Hash),
                HeaderText = "MD5",
                Width = 200
            });
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(FileHashRecord.Sha1Hash),
                HeaderText = "SHA-1",
                Width = 220
            });
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(FileHashRecord.Sha512Hash),
                HeaderText = "SHA-512",
                Width = 260
            });
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(FileHashRecord.FileSizeDisplay),
                HeaderText = "File Size",
                Width = 90,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(FileHashRecord.FileSize),
                HeaderText = "Size (Bytes)",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(FileHashRecord.FileExtension),
                HeaderText = "Ext",
                Width = 65
            });
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(FileHashRecord.LastModifiedOn),
                HeaderText = "Modified On",
                Width = 140,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd HH:mm:ss" }
            });
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(FileHashRecord.CreatedOn),
                HeaderText = "Created On",
                Width = 140,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd HH:mm:ss" }
            });
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(FileHashRecord.MachineName),
                HeaderText = "Machine",
                Width = 110
            });
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(FileHashRecord.IpAddress),
                HeaderText = "IP Address",
                Width = 110
            });
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(FileHashRecord.MACAddress),
                HeaderText = "MAC Address",
                Width = 130
            });
            dgvResults.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(FileHashRecord.FileAbsolutePath),
                HeaderText = "Absolute Path",
                Width = 280
            });

            dgvResults.DataSource = _displayedRecords;
        }

        private void LoadConfig()
        {
            try
            {
                _connectionSettings = AppConfigManager.Load();
                UpdateDbSummaryLabel();
            }
            catch (Exception ex)
            {
                lblDbInfo.Text = "DB: Error loading appsettings.json";
                MessageBox.Show(this, $"Could not load configuration file:\n{AppConfigManager.ConfigFilePath}\n\n{ex.Message}",
                    "Configuration Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadProfiles()
        {
            try
            {
                _profiles = AppConfigManager.LoadFull().Profiles;
            }
            catch
            {
                _profiles = new List<ScanProfile>();
            }
            RefreshProfileCombo();
        }

        private void RefreshProfileCombo(string? selectName = null)
        {
            _suppressProfileChange = true;
            try
            {
                cboProfile.Items.Clear();
                cboProfile.Items.Add("(No profile selected)");

                int selectedIdx = 0;
                for (int i = 0; i < _profiles.Count; i++)
                {
                    cboProfile.Items.Add(_profiles[i]);
                    if (selectName != null && string.Equals(_profiles[i].Name, selectName, StringComparison.OrdinalIgnoreCase))
                    {
                        selectedIdx = i + 1;
                    }
                }
                cboProfile.SelectedIndex = selectedIdx;
            }
            finally
            {
                _suppressProfileChange = false;
            }
        }

        private void cboProfile_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_suppressProfileChange || cboProfile.SelectedItem is not ScanProfile profile)
            {
                return;
            }

            txtDirPath.Text = profile.DirectoryPath;
            txtExcludePatterns.Text = profile.ExcludePatterns;
            txtScanNotes.Text = profile.ScanNotes;
            chkMd5.Checked = profile.IncludeMd5;
            chkSha1.Checked = profile.IncludeSha1;
            chkSha512.Checked = profile.IncludeSha512;
            nudParallel.Value = Math.Clamp(profile.MaxParallelism, 1, 8);
            lblStatus.Text = $"Loaded profile '{profile.Name}'.";
        }

        private void btnSaveProfile_Click(object sender, EventArgs e)
        {
            string defaultName = cboProfile.SelectedItem is ScanProfile existing ? existing.Name : string.Empty;
            string? name = PromptTextDialog.Show(this, "Save Scan Profile", "Profile Name:", defaultName);
            if (string.IsNullOrWhiteSpace(name))
            {
                return;
            }

            name = name.Trim();
            var profile = new ScanProfile
            {
                Name = name,
                DirectoryPath = txtDirPath.Text.Trim(),
                ExcludePatterns = txtExcludePatterns.Text.Trim(),
                ScanNotes = txtScanNotes.Text.Trim(),
                IncludeMd5 = chkMd5.Checked,
                IncludeSha1 = chkSha1.Checked,
                IncludeSha512 = chkSha512.Checked,
                MaxParallelism = (int)nudParallel.Value
            };

            try
            {
                var full = AppConfigManager.LoadFull();
                int idx = full.Profiles.FindIndex(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));
                if (idx >= 0) full.Profiles[idx] = profile;
                else full.Profiles.Add(profile);
                full.Profiles = full.Profiles.OrderBy(p => p.Name, StringComparer.OrdinalIgnoreCase).ToList();

                AppConfigManager.SaveFull(full);
                _profiles = full.Profiles;
                RefreshProfileCombo(name);
                lblStatus.Text = $"Saved scan profile '{name}' to appsettings.json.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Could not save profile:\n\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteProfile_Click(object sender, EventArgs e)
        {
            if (cboProfile.SelectedItem is not ScanProfile profile)
            {
                return;
            }

            if (MessageBox.Show(this, $"Delete scan profile '{profile.Name}'?", "Delete Profile",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                var full = AppConfigManager.LoadFull();
                full.Profiles.RemoveAll(p => string.Equals(p.Name, profile.Name, StringComparison.OrdinalIgnoreCase));
                AppConfigManager.SaveFull(full);
                _profiles = full.Profiles;
                RefreshProfileCombo();
                lblStatus.Text = $"Deleted scan profile '{profile.Name}'.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Could not delete profile:\n\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateDbSummaryLabel()
        {
            try
            {
                lblDbInfo.Text = $"DB: {_connectionSettings.BuildSummary()}";
            }
            catch (Exception ex)
            {
                lblDbInfo.Text = $"DB: Invalid settings ({ex.Message})";
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using var dialog = new FolderBrowserDialog
            {
                Description = "Select folder to recursively generate SHA-256 hashes",
                UseDescriptionForTitle = true,
                ShowNewFolderButton = false
            };

            if (!string.IsNullOrWhiteSpace(txtDirPath.Text) && Directory.Exists(txtDirPath.Text))
            {
                dialog.InitialDirectory = txtDirPath.Text;
            }

            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                txtDirPath.Text = dialog.SelectedPath;
            }
        }

        private void btnDbSettings_Click(object sender, EventArgs e)
        {
            if (MdiParent is MainMdiForm mdi)
            {
                mdi.OpenOrActivateDbSettings();
                return;
            }

            using var form = new ConnectionSettingsForm(_connectionSettings);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                ApplyConnectionSettings(form.Settings);
            }
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            if (MdiParent is MainMdiForm mdi)
            {
                mdi.OpenScanHistory();
                return;
            }

            try
            {
                _connectionSettings.Validate();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Please configure valid database connection settings first:\n\n{ex.Message}",
                    "Database Settings Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnDbSettings_Click(sender, e);
                return;
            }

            using var historyForm = new ScanHistoryForm(_connectionSettings);
            historyForm.ShowDialog(this);
        }

        private async void btnGenerate_Click(object sender, EventArgs e)
        {
            string inputPath = txtDirPath.Text.Trim();
            if (string.IsNullOrWhiteSpace(inputPath) || !Directory.Exists(inputPath))
            {
                MessageBox.Show(this, "Please enter or browse to an existing directory path.",
                    "Invalid Directory", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDirPath.Focus();
                return;
            }

            try
            {
                _connectionSettings.Validate();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Please configure valid database connection settings first:\n\n{ex.Message}",
                    "Database Settings Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnDbSettings_Click(sender, e);
                return;
            }

            string rootFullPath = Path.GetFullPath(inputPath);
            var excludePatterns = FileHashService.ParseExcludePatterns(txtExcludePatterns.Text);
            string? scanNotes = string.IsNullOrWhiteSpace(txtScanNotes.Text) ? null : txtScanNotes.Text.Trim();
            int maxParallel = (int)nudParallel.Value;
            var algoOptions = new HashAlgorithmOptions
            {
                IncludeMd5 = chkMd5.Checked,
                IncludeSha1 = chkSha1.Checked,
                IncludeSha512 = chkSha512.Checked
            };

            _displayedRecords.Clear();
            _cts = new CancellationTokenSource();
            SetRunningState(true);
            progressBar.Style = ProgressBarStyle.Marquee;
            lblStatus.Text = "Connecting to database and verifying table...";

            int processed = 0;
            int failed = 0;
            long totalBytes = 0;
            var errors = new ConcurrentQueue<string>();
            var stopwatch = Stopwatch.StartNew();
            Guid? completedScanId = null;

            try
            {
                var dbService = new DatabaseService(_connectionSettings);
                var identity = SystemInfoHelper.GetMachineIdentity();
                _machineIdentity = identity;
                lblMachineInfo.Text = $"Machine: {identity.MachineName}   |   IP: {identity.IpAddress}   |   MAC: {identity.MacAddress}";

                Guid scanId = Guid.NewGuid();
                await using var connection = await dbService.OpenAndEnsureTableAsync(_cts.Token);

                var progress = new Progress<BatchProgress>(update =>
                {
                    if (update.Records.Count > 0 && _displayedRecords.Count < MaxDisplayedRows)
                    {
                        int remaining = MaxDisplayedRows - _displayedRecords.Count;
                        int toAdd = Math.Min(remaining, update.Records.Count);
                        for (int i = 0; i < toAdd; i++)
                        {
                            _displayedRecords.Add(update.Records[i]);
                        }
                    }

                    string displayNote = update.Processed > MaxDisplayedRows
                        ? $" (showing first {MaxDisplayedRows:N0} in grid)"
                        : string.Empty;

                    lblStatus.Text =
                        $"Saved: {update.Processed:N0} ({FormattingHelper.FormatFileSize(update.TotalBytes)}) | " +
                        $"Failed/Skipped: {update.Failed:N0} | Parallel: {maxParallel} | {update.CurrentFile}{displayNote}";
                });

                var dbBatch = new List<FileHashRecord>(BulkInsertBatchSize);
                var uiBatch = new List<FileHashRecord>(50);
                var batchLock = new object();
                var flushSemaphore = new SemaphoreSlim(1, 1);
                var lastUiFlush = Stopwatch.StartNew();

                await Task.Run(async () =>
                {
                    var parallelOptions = new ParallelOptions
                    {
                        MaxDegreeOfParallelism = maxParallel,
                        CancellationToken = _cts.Token
                    };

                    var files = FileHashService.EnumerateFilesRecursively(rootFullPath, excludePatterns);
                    await Parallel.ForEachAsync(files, parallelOptions, async (filePath, ct) =>
                    {
                        try
                        {
                            string fullFilePath = Path.GetFullPath(filePath);
                            var fileInfo = new FileInfo(fullFilePath);
                            var hashes = await FileHashService.ComputeHashesAsync(fullFilePath, algoOptions, ct);

                            var record = new FileHashRecord
                            {
                                ScanId = scanId,
                                ScanSource = "GUI",
                                ScanNotes = scanNotes,
                                MachineName = identity.MachineName,
                                IpAddress = identity.IpAddress,
                                MACAddress = identity.MacAddress,
                                DirectoryPath = rootFullPath,
                                FilePath = Path.GetDirectoryName(fullFilePath) ?? rootFullPath,
                                FileRelativePath = Path.GetRelativePath(rootFullPath, fullFilePath),
                                FileAbsolutePath = fullFilePath,
                                CreatedOn = DateTime.Now,
                                FileName = Path.GetFileName(fullFilePath),
                                Hash = hashes.Sha256,
                                Md5Hash = hashes.Md5,
                                Sha1Hash = hashes.Sha1,
                                Sha512Hash = hashes.Sha512,
                                FileSize = fileInfo.Length,
                                LastModifiedOn = fileInfo.LastWriteTime,
                                FileExtension = fileInfo.Extension.ToLowerInvariant()
                            };

                            List<FileHashRecord>? toBulkInsert = null;
                            List<FileHashRecord>? toReportUi = null;
                            int curProcessed;
                            int curFailed;
                            long curBytes;

                            lock (batchLock)
                            {
                                dbBatch.Add(record);
                                uiBatch.Add(record);
                                processed++;
                                totalBytes += fileInfo.Length;

                                curProcessed = processed;
                                curFailed = failed;
                                curBytes = totalBytes;

                                if (dbBatch.Count >= BulkInsertBatchSize)
                                {
                                    toBulkInsert = new List<FileHashRecord>(dbBatch);
                                    dbBatch.Clear();
                                }

                                if (uiBatch.Count >= 50 || lastUiFlush.ElapsedMilliseconds >= 150)
                                {
                                    toReportUi = new List<FileHashRecord>(uiBatch);
                                    uiBatch.Clear();
                                    lastUiFlush.Restart();
                                }
                            }

                            if (toBulkInsert != null)
                            {
                                await flushSemaphore.WaitAsync(ct);
                                try
                                {
                                    await dbService.BulkInsertRecordsAsync(connection, toBulkInsert, ct);
                                }
                                finally
                                {
                                    flushSemaphore.Release();
                                }
                            }

                            if (toReportUi != null)
                            {
                                ((IProgress<BatchProgress>)progress).Report(
                                    new BatchProgress(curProcessed, curFailed, curBytes, record.FileRelativePath, toReportUi));
                            }
                        }
                        catch (OperationCanceledException)
                        {
                            throw;
                        }
                        catch (Exception ex)
                        {
                            Interlocked.Increment(ref failed);
                            if (errors.Count < 25)
                            {
                                errors.Enqueue($"{filePath}: {ex.Message}");
                            }
                        }
                    });

                    // Final flush of remaining records to SQL Server via SqlBulkCopy.
                    List<FileHashRecord> remainingDb;
                    List<FileHashRecord> remainingUi;
                    lock (batchLock)
                    {
                        remainingDb = new List<FileHashRecord>(dbBatch);
                        dbBatch.Clear();
                        remainingUi = new List<FileHashRecord>(uiBatch);
                        uiBatch.Clear();
                    }

                    if (remainingDb.Count > 0)
                    {
                        await dbService.BulkInsertRecordsAsync(connection, remainingDb, _cts.Token);
                    }

                    if (remainingUi.Count > 0)
                    {
                        ((IProgress<BatchProgress>)progress).Report(
                            new BatchProgress(processed, failed, totalBytes, "Done", remainingUi));
                    }
                }, _cts.Token);

                stopwatch.Stop();
                string summary = $"Completed in {stopwatch.Elapsed:mm\\:ss}. Saved: {processed:N0} file(s) ({FormattingHelper.FormatFileSize(totalBytes)}). Failed/Skipped: {failed:N0}.";
                lblStatus.Text = summary;

                if (failed > 0)
                {
                    var errList = errors.ToList();
                    string errorDetails = string.Join(Environment.NewLine, errList);
                    if (failed > errList.Count)
                    {
                        errorDetails += $"{Environment.NewLine}... and {failed - errList.Count} more error(s).";
                    }

                    MessageBox.Show(this, $"{summary}{Environment.NewLine}{Environment.NewLine}Errors:{Environment.NewLine}{errorDetails}",
                        "Completed with Warnings", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else if (processed == 0)
                {
                    MessageBox.Show(this, summary, "Completed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                if (processed > 0)
                {
                    completedScanId = scanId;
                }
            }
            catch (OperationCanceledException)
            {
                stopwatch.Stop();
                lblStatus.Text = $"Cancelled after {stopwatch.Elapsed:mm\\:ss}. Saved: {processed:N0} | Failed/Skipped: {failed:N0}.";
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                lblStatus.Text = "Error occurred.";
                MessageBox.Show(this, $"Failed to generate/store hashes:\n\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                progressBar.Style = ProgressBarStyle.Blocks;
                progressBar.Value = 0;
                SetRunningState(false);
                _cts?.Dispose();
                _cts = null;
            }

            if (completedScanId.HasValue)
            {
                if (MdiParent is MainMdiForm mdi)
                {
                    mdi.OpenScanHistory(completedScanId.Value);
                }
                else
                {
                    using var reportForm = new ScanHistoryForm(_connectionSettings, completedScanId.Value);
                    reportForm.ShowDialog(this);
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            btnCancel.Enabled = false;
            lblStatus.Text = "Cancelling...";
            _cts?.Cancel();
        }

        private void SetRunningState(bool running)
        {
            txtDirPath.Enabled = !running;
            txtExcludePatterns.Enabled = !running;
            txtScanNotes.Enabled = !running;
            nudParallel.Enabled = !running;
            cboProfile.Enabled = !running;
            btnSaveProfile.Enabled = !running;
            btnDeleteProfile.Enabled = !running;
            btnBrowse.Enabled = !running;
            btnDbSettings.Enabled = !running;
            btnHistory.Enabled = !running;
            btnGenerate.Enabled = !running;
            chkMd5.Enabled = !running;
            chkSha1.Enabled = !running;
            chkSha512.Enabled = !running;
            btnCancel.Enabled = running;
        }

        private void GenerateHash_FormClosing(object sender, FormClosingEventArgs e)
        {
            _cts?.Cancel();
        }

        private sealed record BatchProgress(int Processed, int Failed, long TotalBytes, string CurrentFile, List<FileHashRecord> Records);
    }

    internal static class PromptTextDialog
    {
        public static string? Show(IWin32Window owner, string title, string prompt, string defaultValue = "")
        {
            using var form = new Form
            {
                Text = title,
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                ClientSize = new Size(380, 118),
                Icon = AppIcons.GenerateHash
            };

            var lbl = new Label { Left = 14, Top = 14, AutoSize = true, Text = prompt };
            var txt = new TextBox { Left = 14, Top = 36, Width = 352, Text = defaultValue };
            var ok = new Button { Text = "OK", Left = 200, Width = 80, Top = 74, DialogResult = DialogResult.OK };
            var cancel = new Button { Text = "Cancel", Left = 286, Width = 80, Top = 74, DialogResult = DialogResult.Cancel };

            form.Controls.AddRange(new Control[] { lbl, txt, ok, cancel });
            form.AcceptButton = ok;
            form.CancelButton = cancel;

            return form.ShowDialog(owner) == DialogResult.OK ? txt.Text : null;
        }
    }
}
