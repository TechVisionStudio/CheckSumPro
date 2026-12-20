using System.ComponentModel;
using CheckSumPro.Configuration;
using CheckSumPro.Models;
using CheckSumPro.Services;

namespace CheckSumPro
{
    public partial class FolderWatcherForm : Form
    {
        private readonly FolderWatcherService _watcherService;
        private readonly BindingList<WatcherEventRecord> _events = new();

        public FolderWatcherForm(FolderWatcherService watcherService)
        {
            InitializeComponent();
            Icon = AppIcons.FolderWatcher;
            _watcherService = watcherService;
        }

        private void FolderWatcherForm_Load(object sender, EventArgs e)
        {
            ConfigureGrid();
            LoadConfig();

            foreach (var ev in _watcherService.GetRecentEvents())
            {
                _events.Add(ev);
            }
            dgvEvents.DataSource = _events;

            _watcherService.EventOccurred += OnWatcherEvent;
            _watcherService.RunningStateChanged += OnRunningStateChanged;
            UpdateStatusUi(_watcherService.IsRunning);
        }

        private void ConfigureGrid()
        {
            dgvEvents.AutoGenerateColumns = false;
            dgvEvents.Columns.Clear();
            dgvEvents.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(WatcherEventRecord.Timestamp),
                HeaderText = "Time",
                Width = 140,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd HH:mm:ss" }
            });
            dgvEvents.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(WatcherEventRecord.ChangeType),
                HeaderText = "Event",
                Width = 85
            });
            dgvEvents.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(WatcherEventRecord.Details),
                HeaderText = "Details",
                Width = 240
            });
            dgvEvents.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(WatcherEventRecord.FullPath),
                HeaderText = "File Path",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                MinimumWidth = 280
            });
        }

        private void LoadConfig()
        {
            try
            {
                var config = AppConfigManager.LoadFull();
                lstFolders.Items.Clear();
                foreach (string folder in config.WatchedFolders)
                {
                    lstFolders.Items.Add(folder);
                }
                txtExclude.Text = config.WatcherExcludePatterns;
                chkAutoStart.Checked = config.AutoStartWatcher;
            }
            catch { }
        }

        private void SaveConfig()
        {
            try
            {
                var config = AppConfigManager.LoadFull();
                config.WatchedFolders = lstFolders.Items.Cast<string>().ToList();
                config.WatcherExcludePatterns = txtExclude.Text.Trim();
                config.AutoStartWatcher = chkAutoStart.Checked;
                AppConfigManager.SaveFull(config);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Could not save watcher settings:\n\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OnWatcherEvent(WatcherEventRecord record)
        {
            if (IsDisposed || !IsHandleCreated) return;
            try
            {
                BeginInvoke(() =>
                {
                    if (IsDisposed) return;
                    _events.Insert(0, record);
                    while (_events.Count > 1000)
                    {
                        _events.RemoveAt(_events.Count - 1);
                    }
                });
            }
            catch (InvalidOperationException) { }
        }

        private void OnRunningStateChanged(bool running)
        {
            if (IsDisposed || !IsHandleCreated) return;
            try { BeginInvoke(() => { if (!IsDisposed) UpdateStatusUi(running); }); }
            catch (InvalidOperationException) { }
        }

        private void UpdateStatusUi(bool running)
        {
            btnStartStop.Text = running ? "Stop Watching" : "Start Watching";
            lblState.Text = running
                ? $"WATCHING {_watcherService.WatchedFolderCount} folder(s) — tray alerts active."
                : "Stopped — add folders and click Start Watching.";
            lblState.ForeColor = running ? Color.FromArgb(22, 101, 52) : SystemColors.ControlDarkDark;
        }

        private void btnAddFolder_Click(object sender, EventArgs e)
        {
            using var dialog = new FolderBrowserDialog
            {
                Description = "Select folder to monitor in real time",
                UseDescriptionForTitle = true,
                ShowNewFolderButton = false
            };

            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            string path = Path.GetFullPath(dialog.SelectedPath);

            if (!lstFolders.Items.Cast<string>().Any(p => string.Equals(p, path, StringComparison.OrdinalIgnoreCase)))
            {
                lstFolders.Items.Add(path);
                SaveConfig();
            }
        }

        private void btnRemoveFolder_Click(object sender, EventArgs e)
        {
            if (lstFolders.SelectedItem == null) return;
            lstFolders.Items.Remove(lstFolders.SelectedItem);
            SaveConfig();
        }

        private void btnStartStop_Click(object sender, EventArgs e)
        {
            if (_watcherService.IsRunning)
            {
                _watcherService.Stop();
                return;
            }

            var folders = lstFolders.Items.Cast<string>().ToList();
            if (folders.Count == 0)
            {
                MessageBox.Show(this, "Add at least one folder to watch first.", "No Folders",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SaveConfig();
            _watcherService.Start(folders, txtExclude.Text);
        }

        private void btnClearLog_Click(object sender, EventArgs e)
        {
            _watcherService.ClearEvents();
            _events.Clear();
        }

        private void chkAutoStart_CheckedChanged(object sender, EventArgs e)
        {
            SaveConfig();
        }

        private void dgvEvents_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.CellStyle == null || e.RowIndex < 0 || e.RowIndex >= dgvEvents.Rows.Count) return;
            if (dgvEvents.Rows[e.RowIndex].DataBoundItem is not WatcherEventRecord row) return;

            e.CellStyle.BackColor = row.ChangeType switch
            {
                "Created" => Color.FromArgb(227, 242, 253),
                "Modified" => Color.FromArgb(255, 248, 225),
                "Renamed" => Color.FromArgb(243, 229, 245),
                "Deleted" => Color.FromArgb(255, 235, 238),
                "Error" => Color.FromArgb(255, 205, 210),
                _ => SystemColors.Window
            };
        }

        private void FolderWatcherForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Keep background watcher alive even when closing the MDI window!
            _watcherService.EventOccurred -= OnWatcherEvent;
            _watcherService.RunningStateChanged -= OnRunningStateChanged;
        }
    }
}
