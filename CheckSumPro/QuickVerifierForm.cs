using CheckSumPro.Configuration;
using CheckSumPro.Models;
using CheckSumPro.Services;

namespace CheckSumPro
{
    public partial class QuickVerifierForm : Form
    {
        private DbConnectionSettings _settings;
        private ComputedFileHashes? _lastHashes;

        public QuickVerifierForm(DbConnectionSettings settings)
        {
            InitializeComponent();
            Icon = AppIcons.QuickVerifier;
            _settings = settings;
        }

        public void ApplyConnectionSettings(DbConnectionSettings settings)
        {
            _settings = settings;
        }

        public async Task VerifyFileAsync(string filePath)
        {
            if (File.Exists(filePath))
            {
                txtFilePath.Text = Path.GetFullPath(filePath);
                await ComputeFileHashesAsync();
            }
        }

        private void QuickVerifierForm_Load(object sender, EventArgs e)
        {
            ConfigureGrid();
        }

        private void ConfigureGrid()
        {
            dgvMatches.AutoGenerateColumns = false;
            dgvMatches.Columns.Clear();
            dgvMatches.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(FileHashRecord.CreatedOn),
                HeaderText = "Scanned On",
                Width = 140,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd HH:mm:ss" }
            });
            dgvMatches.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(FileHashRecord.ScanSourceDisplay),
                HeaderText = "Source",
                Width = 95
            });
            dgvMatches.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(FileHashRecord.MachineName),
                HeaderText = "Machine",
                Width = 115
            });
            dgvMatches.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(FileHashRecord.IpAddress),
                HeaderText = "IP Address",
                Width = 110
            });
            dgvMatches.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(FileHashRecord.MACAddress),
                HeaderText = "MAC Address",
                Width = 130
            });
            dgvMatches.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(FileHashRecord.FileName),
                HeaderText = "File Name",
                Width = 175
            });
            dgvMatches.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(FileHashRecord.FileSizeDisplay),
                HeaderText = "File Size",
                Width = 90,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvMatches.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(FileHashRecord.FileRelativePath),
                HeaderText = "Relative Path",
                Width = 220
            });
            dgvMatches.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(FileHashRecord.DirectoryPath),
                HeaderText = "Directory Path",
                Width = 210
            });
            dgvMatches.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(FileHashRecord.FileAbsolutePath),
                HeaderText = "Absolute Path",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                MinimumWidth = 220
            });
        }

        private void QuickVerifierForm_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data?.GetDataPresent(DataFormats.FileDrop) == true)
            {
                e.Effect = DragDropEffects.Copy;
            }
        }

        private async void QuickVerifierForm_DragDrop(object sender, DragEventArgs e)
        {
            if (e.Data?.GetData(DataFormats.FileDrop) is string[] files && files.Length > 0 && File.Exists(files[0]))
            {
                txtFilePath.Text = files[0];
                await ComputeFileHashesAsync();
            }
        }

        private async void btnBrowse_Click(object sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Select a file to hash and verify",
                Filter = "All Files (*.*)|*.*"
            };

            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                txtFilePath.Text = dialog.FileName;
                await ComputeFileHashesAsync();
            }
        }

        private async void btnCompute_Click(object sender, EventArgs e)
        {
            await ComputeFileHashesAsync();
        }

        private async Task ComputeFileHashesAsync()
        {
            string path = txtFilePath.Text.Trim();
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                MessageBox.Show(this, "Please select or drop an existing file.", "Invalid File",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SetBusy(true);
            lblVerifyResult.Text = "Computing MD5, SHA-1, SHA-256, and SHA-512...";
            lblVerifyResult.BackColor = SystemColors.Control;
            lblVerifyResult.ForeColor = SystemColors.ControlText;

            try
            {
                var fileInfo = new FileInfo(path);
                lblMetadata.Text =
                    $"Size: {FormattingHelper.FormatFileSize(fileInfo.Length)} ({fileInfo.Length:N0} bytes)   |   " +
                    $"Modified: {fileInfo.LastWriteTime:yyyy-MM-dd HH:mm:ss}   |   " +
                    $"Extension: {(string.IsNullOrEmpty(fileInfo.Extension) ? "(none)" : fileInfo.Extension.ToLowerInvariant())}";

                var options = new HashAlgorithmOptions
                {
                    IncludeMd5 = true,
                    IncludeSha1 = true,
                    IncludeSha512 = true
                };

                _lastHashes = await Task.Run(() => FileHashService.ComputeHashesAsync(path, options, CancellationToken.None));

                txtSha256.Text = _lastHashes.Sha256;
                txtMd5.Text = _lastHashes.Md5 ?? string.Empty;
                txtSha1.Text = _lastHashes.Sha1 ?? string.Empty;
                txtSha512.Text = _lastHashes.Sha512 ?? string.Empty;

                EvaluateExpectedHash();
            }
            catch (Exception ex)
            {
                lblVerifyResult.Text = $"Error computing hashes: {ex.Message}";
                lblVerifyResult.BackColor = Color.FromArgb(255, 235, 238);
                lblVerifyResult.ForeColor = Color.FromArgb(183, 28, 28);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void txtExpectedHash_TextChanged(object sender, EventArgs e)
        {
            EvaluateExpectedHash();
        }

        private void EvaluateExpectedHash()
        {
            string expected = FileHashService.NormalizeHashString(txtExpectedHash.Text);
            if (string.IsNullOrEmpty(expected))
            {
                lblVerifyResult.Text = _lastHashes != null
                    ? "Hashes computed. Paste an expected hash to verify, or click Lookup in Database."
                    : "Select or drag-and-drop a file to compute MD5, SHA-1, SHA-256, and SHA-512.";
                lblVerifyResult.BackColor = SystemColors.Control;
                lblVerifyResult.ForeColor = SystemColors.ControlText;
                return;
            }

            if (_lastHashes == null)
            {
                lblVerifyResult.Text = "Select a file and click Compute Hashes to compare against the expected checksum.";
                lblVerifyResult.BackColor = Color.FromArgb(255, 248, 225);
                lblVerifyResult.ForeColor = Color.FromArgb(130, 80, 0);
                return;
            }

            (string? actual, string algo) = expected.Length switch
            {
                32 => (_lastHashes.Md5, "MD5"),
                40 => (_lastHashes.Sha1, "SHA-1"),
                64 => (_lastHashes.Sha256, "SHA-256"),
                128 => (_lastHashes.Sha512, "SHA-512"),
                _ => (null, "Unknown")
            };

            if (actual == null)
            {
                lblVerifyResult.Text = $"Unrecognized hash length ({expected.Length} hex chars). Expected 32 (MD5), 40 (SHA-1), 64 (SHA-256), or 128 (SHA-512).";
                lblVerifyResult.BackColor = Color.FromArgb(255, 248, 225);
                lblVerifyResult.ForeColor = Color.FromArgb(130, 80, 0);
                return;
            }

            if (string.Equals(actual, expected, StringComparison.OrdinalIgnoreCase))
            {
                lblVerifyResult.Text = $"MATCH ({algo}): File checksum matches the expected hash.";
                lblVerifyResult.BackColor = Color.FromArgb(232, 245, 233);
                lblVerifyResult.ForeColor = Color.FromArgb(27, 94, 32);
            }
            else
            {
                lblVerifyResult.Text = $"MISMATCH ({algo}): File checksum does NOT match the expected hash!";
                lblVerifyResult.BackColor = Color.FromArgb(255, 235, 238);
                lblVerifyResult.ForeColor = Color.FromArgb(183, 28, 28);
            }
        }

        private async void btnLookupDb_Click(object sender, EventArgs e)
        {
            string queryHash = !string.IsNullOrWhiteSpace(txtExpectedHash.Text)
                ? txtExpectedHash.Text
                : txtSha256.Text;

            if (string.IsNullOrWhiteSpace(queryHash))
            {
                MessageBox.Show(this, "Compute hashes for a file or paste a hash into Expected Hash first.",
                    "Hash Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SetBusy(true);
            lblDbStatus.Text = "Searching database...";
            dgvMatches.DataSource = null;

            try
            {
                var db = new DatabaseService(_settings);
                var matches = await db.LookupByHashAsync(queryHash);
                dgvMatches.DataSource = matches;
                lblDbStatus.Text = matches.Count == 0
                    ? "No matching records found in the database."
                    : $"Found {matches.Count:N0} matching record(s) in the database (up to 500 shown).";
            }
            catch (Exception ex)
            {
                lblDbStatus.Text = "Database lookup failed.";
                MessageBox.Show(this, $"Could not search database:\n\n{ex.Message}",
                    "Lookup Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void btnCopySha256_Click(object sender, EventArgs e) => CopyHash(txtSha256.Text, "SHA-256");
        private void btnCopyMd5_Click(object sender, EventArgs e) => CopyHash(txtMd5.Text, "MD5");
        private void btnCopySha1_Click(object sender, EventArgs e) => CopyHash(txtSha1.Text, "SHA-1");
        private void btnCopySha512_Click(object sender, EventArgs e) => CopyHash(txtSha512.Text, "SHA-512");

        private void CopyHash(string value, string name)
        {
            if (string.IsNullOrWhiteSpace(value)) return;
            Clipboard.SetText(value);
            lblDbStatus.Text = $"Copied {name} hash to clipboard.";
        }

        private void SetBusy(bool busy)
        {
            btnBrowse.Enabled = !busy;
            btnCompute.Enabled = !busy;
            btnLookupDb.Enabled = !busy;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        }
    }
}
