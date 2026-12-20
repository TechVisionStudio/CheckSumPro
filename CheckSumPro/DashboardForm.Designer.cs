namespace CheckSumPro
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            btnRefresh = new Button();
            lblTitle = new Label();
            tblCards = new TableLayoutPanel();
            cardScans = new Panel();
            lblTotalScansSub = new Label();
            lblTotalScansValue = new Label();
            lblTotalScansTitle = new Label();
            cardFiles = new Panel();
            lblTrackedFilesSub = new Label();
            lblTrackedFilesValue = new Label();
            lblTrackedFilesTitle = new Label();
            cardSize = new Panel();
            lblTotalSizeSub = new Label();
            lblTotalSizeValue = new Label();
            lblTotalSizeTitle = new Label();
            cardChanges = new Panel();
            lblRecentChangesSub = new Label();
            lblRecentChangesValue = new Label();
            lblRecentChangesTitle = new Label();
            cardLastScan = new Panel();
            lblLastScanSub = new Label();
            lblLastScanValue = new Label();
            lblLastScanTitle = new Label();
            cardWatcher = new Panel();
            lblWatcherSub = new Label();
            lblWatcherValue = new Label();
            lblWatcherTitle = new Label();
            flpActions = new FlowLayoutPanel();
            btnOpenGenerate = new Button();
            btnOpenHistory = new Button();
            btnOpenCompare = new Button();
            btnOpenDuplicates = new Button();
            btnOpenVerifier = new Button();
            btnOpenWatcher = new Button();
            btnOpenDbSettings = new Button();
            btnOpenIntegration = new Button();
            lblRecentHeader = new Label();
            dgvRecentScans = new DataGridView();
            lblStatus = new Label();
            pnlHeader.SuspendLayout();
            tblCards.SuspendLayout();
            cardScans.SuspendLayout();
            cardFiles.SuspendLayout();
            cardSize.SuspendLayout();
            cardChanges.SuspendLayout();
            cardLastScan.SuspendLayout();
            cardWatcher.SuspendLayout();
            flpActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentScans).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(btnRefresh);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1164, 48);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitle.Location = new Point(14, 11);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(340, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "CheckSum Pro — Dashboard";
            // 
            // btnRefresh
            // 
            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefresh.Location = new Point(1054, 11);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(96, 28);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // tblCards
            // 
            tblCards.ColumnCount = 3;
            tblCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tblCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tblCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            tblCards.Controls.Add(cardScans, 0, 0);
            tblCards.Controls.Add(cardFiles, 1, 0);
            tblCards.Controls.Add(cardSize, 2, 0);
            tblCards.Controls.Add(cardChanges, 0, 1);
            tblCards.Controls.Add(cardLastScan, 1, 1);
            tblCards.Controls.Add(cardWatcher, 2, 1);
            tblCards.Dock = DockStyle.Top;
            tblCards.Location = new Point(0, 48);
            tblCards.Name = "tblCards";
            tblCards.Padding = new Padding(10, 4, 10, 4);
            tblCards.RowCount = 2;
            tblCards.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblCards.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblCards.Size = new Size(1164, 188);
            tblCards.TabIndex = 1;
            // 
            // cardScans
            // 
            cardScans.BackColor = Color.FromArgb(239, 246, 255);
            cardScans.BorderStyle = BorderStyle.FixedSingle;
            cardScans.Controls.Add(lblTotalScansSub);
            cardScans.Controls.Add(lblTotalScansValue);
            cardScans.Controls.Add(lblTotalScansTitle);
            cardScans.Dock = DockStyle.Fill;
            cardScans.Margin = new Padding(6);
            cardScans.Name = "cardScans";
            // 
            // lblTotalScansTitle
            // 
            lblTotalScansTitle.AutoSize = true;
            lblTotalScansTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblTotalScansTitle.ForeColor = Color.FromArgb(30, 64, 175);
            lblTotalScansTitle.Location = new Point(12, 8);
            lblTotalScansTitle.Text = "TOTAL SCANS";
            // 
            // lblTotalScansValue
            // 
            lblTotalScansValue.AutoSize = true;
            lblTotalScansValue.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTotalScansValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblTotalScansValue.Location = new Point(10, 26);
            lblTotalScansValue.Text = "—";
            // 
            // lblTotalScansSub
            // 
            lblTotalScansSub.AutoSize = true;
            lblTotalScansSub.ForeColor = Color.FromArgb(71, 85, 105);
            lblTotalScansSub.Location = new Point(12, 60);
            lblTotalScansSub.Text = "Loading...";
            // 
            // cardFiles
            // 
            cardFiles.BackColor = Color.FromArgb(240, 253, 244);
            cardFiles.BorderStyle = BorderStyle.FixedSingle;
            cardFiles.Controls.Add(lblTrackedFilesSub);
            cardFiles.Controls.Add(lblTrackedFilesValue);
            cardFiles.Controls.Add(lblTrackedFilesTitle);
            cardFiles.Dock = DockStyle.Fill;
            cardFiles.Margin = new Padding(6);
            cardFiles.Name = "cardFiles";
            // 
            // lblTrackedFilesTitle
            // 
            lblTrackedFilesTitle.AutoSize = true;
            lblTrackedFilesTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblTrackedFilesTitle.ForeColor = Color.FromArgb(22, 101, 52);
            lblTrackedFilesTitle.Location = new Point(12, 8);
            lblTrackedFilesTitle.Text = "TRACKED FILES";
            // 
            // lblTrackedFilesValue
            // 
            lblTrackedFilesValue.AutoSize = true;
            lblTrackedFilesValue.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTrackedFilesValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblTrackedFilesValue.Location = new Point(10, 26);
            lblTrackedFilesValue.Text = "—";
            // 
            // lblTrackedFilesSub
            // 
            lblTrackedFilesSub.AutoSize = true;
            lblTrackedFilesSub.ForeColor = Color.FromArgb(71, 85, 105);
            lblTrackedFilesSub.Location = new Point(12, 60);
            lblTrackedFilesSub.Text = "Latest snapshot";
            // 
            // cardSize
            // 
            cardSize.BackColor = Color.FromArgb(245, 243, 255);
            cardSize.BorderStyle = BorderStyle.FixedSingle;
            cardSize.Controls.Add(lblTotalSizeSub);
            cardSize.Controls.Add(lblTotalSizeValue);
            cardSize.Controls.Add(lblTotalSizeTitle);
            cardSize.Dock = DockStyle.Fill;
            cardSize.Margin = new Padding(6);
            cardSize.Name = "cardSize";
            // 
            // lblTotalSizeTitle
            // 
            lblTotalSizeTitle.AutoSize = true;
            lblTotalSizeTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblTotalSizeTitle.ForeColor = Color.FromArgb(91, 33, 182);
            lblTotalSizeTitle.Location = new Point(12, 8);
            lblTotalSizeTitle.Text = "TOTAL TRACKED SIZE";
            // 
            // lblTotalSizeValue
            // 
            lblTotalSizeValue.AutoSize = true;
            lblTotalSizeValue.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTotalSizeValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblTotalSizeValue.Location = new Point(10, 26);
            lblTotalSizeValue.Text = "—";
            // 
            // lblTotalSizeSub
            // 
            lblTotalSizeSub.AutoSize = true;
            lblTotalSizeSub.ForeColor = Color.FromArgb(71, 85, 105);
            lblTotalSizeSub.Location = new Point(12, 60);
            lblTotalSizeSub.Text = "Across tracked folders";
            // 
            // cardChanges
            // 
            cardChanges.BackColor = Color.FromArgb(254, 242, 242);
            cardChanges.BorderStyle = BorderStyle.FixedSingle;
            cardChanges.Controls.Add(lblRecentChangesSub);
            cardChanges.Controls.Add(lblRecentChangesValue);
            cardChanges.Controls.Add(lblRecentChangesTitle);
            cardChanges.Dock = DockStyle.Fill;
            cardChanges.Margin = new Padding(6);
            cardChanges.Name = "cardChanges";
            // 
            // lblRecentChangesTitle
            // 
            lblRecentChangesTitle.AutoSize = true;
            lblRecentChangesTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblRecentChangesTitle.ForeColor = Color.FromArgb(153, 27, 27);
            lblRecentChangesTitle.Location = new Point(12, 8);
            lblRecentChangesTitle.Text = "RECENT CHANGES (LATEST SCAN)";
            // 
            // lblRecentChangesValue
            // 
            lblRecentChangesValue.AutoSize = true;
            lblRecentChangesValue.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblRecentChangesValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblRecentChangesValue.Location = new Point(10, 26);
            lblRecentChangesValue.Text = "—";
            // 
            // lblRecentChangesSub
            // 
            lblRecentChangesSub.AutoSize = true;
            lblRecentChangesSub.ForeColor = Color.FromArgb(71, 85, 105);
            lblRecentChangesSub.Location = new Point(12, 60);
            lblRecentChangesSub.Text = "Comparing latest scan";
            // 
            // cardLastScan
            // 
            cardLastScan.BackColor = Color.FromArgb(240, 253, 250);
            cardLastScan.BorderStyle = BorderStyle.FixedSingle;
            cardLastScan.Controls.Add(lblLastScanSub);
            cardLastScan.Controls.Add(lblLastScanValue);
            cardLastScan.Controls.Add(lblLastScanTitle);
            cardLastScan.Dock = DockStyle.Fill;
            cardLastScan.Margin = new Padding(6);
            cardLastScan.Name = "cardLastScan";
            // 
            // lblLastScanTitle
            // 
            lblLastScanTitle.AutoSize = true;
            lblLastScanTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblLastScanTitle.ForeColor = Color.FromArgb(15, 118, 110);
            lblLastScanTitle.Location = new Point(12, 8);
            lblLastScanTitle.Text = "LAST SCAN SOURCE";
            // 
            // lblLastScanValue
            // 
            lblLastScanValue.AutoSize = true;
            lblLastScanValue.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblLastScanValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblLastScanValue.Location = new Point(10, 26);
            lblLastScanValue.Text = "—";
            // 
            // lblLastScanSub
            // 
            lblLastScanSub.AutoSize = true;
            lblLastScanSub.ForeColor = Color.FromArgb(71, 85, 105);
            lblLastScanSub.Location = new Point(12, 60);
            lblLastScanSub.Text = "No scan yet";
            // 
            // cardWatcher
            // 
            cardWatcher.BackColor = Color.FromArgb(255, 247, 237);
            cardWatcher.BorderStyle = BorderStyle.FixedSingle;
            cardWatcher.Controls.Add(lblWatcherSub);
            cardWatcher.Controls.Add(lblWatcherValue);
            cardWatcher.Controls.Add(lblWatcherTitle);
            cardWatcher.Dock = DockStyle.Fill;
            cardWatcher.Margin = new Padding(6);
            cardWatcher.Name = "cardWatcher";
            // 
            // lblWatcherTitle
            // 
            lblWatcherTitle.AutoSize = true;
            lblWatcherTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblWatcherTitle.ForeColor = Color.FromArgb(154, 52, 18);
            lblWatcherTitle.Location = new Point(12, 8);
            lblWatcherTitle.Text = "LIVE FOLDER WATCHER";
            // 
            // lblWatcherValue
            // 
            lblWatcherValue.AutoSize = true;
            lblWatcherValue.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblWatcherValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblWatcherValue.Location = new Point(10, 26);
            lblWatcherValue.Text = "Stopped";
            // 
            // lblWatcherSub
            // 
            lblWatcherSub.AutoSize = true;
            lblWatcherSub.ForeColor = Color.FromArgb(71, 85, 105);
            lblWatcherSub.Location = new Point(12, 60);
            lblWatcherSub.Text = "Click Live Watcher to enable";
            // 
            // flpActions
            // 
            flpActions.Controls.Add(btnOpenGenerate);
            flpActions.Controls.Add(btnOpenHistory);
            flpActions.Controls.Add(btnOpenCompare);
            flpActions.Controls.Add(btnOpenDuplicates);
            flpActions.Controls.Add(btnOpenVerifier);
            flpActions.Controls.Add(btnOpenWatcher);
            flpActions.Controls.Add(btnOpenDbSettings);
            flpActions.Controls.Add(btnOpenIntegration);
            flpActions.Dock = DockStyle.Top;
            flpActions.Location = new Point(0, 236);
            flpActions.Name = "flpActions";
            flpActions.Padding = new Padding(12, 8, 12, 8);
            flpActions.Size = new Size(1164, 52);
            flpActions.TabIndex = 2;
            // 
            // btnOpenGenerate
            // 
            btnOpenGenerate.Size = new Size(134, 34);
            btnOpenGenerate.Text = "Generate Hashes";
            btnOpenGenerate.UseVisualStyleBackColor = true;
            btnOpenGenerate.Click += btnOpenGenerate_Click;
            // 
            // btnOpenHistory
            // 
            btnOpenHistory.Size = new Size(124, 34);
            btnOpenHistory.Text = "Scan History";
            btnOpenHistory.UseVisualStyleBackColor = true;
            btnOpenHistory.Click += btnOpenHistory_Click;
            // 
            // btnOpenCompare
            // 
            btnOpenCompare.Size = new Size(136, 34);
            btnOpenCompare.Text = "Compare Folders";
            btnOpenCompare.UseVisualStyleBackColor = true;
            btnOpenCompare.Click += btnOpenCompare_Click;
            // 
            // btnOpenDuplicates
            // 
            btnOpenDuplicates.Size = new Size(132, 34);
            btnOpenDuplicates.Text = "Duplicate Finder";
            btnOpenDuplicates.UseVisualStyleBackColor = true;
            btnOpenDuplicates.Click += btnOpenDuplicates_Click;
            // 
            // btnOpenVerifier
            // 
            btnOpenVerifier.Size = new Size(124, 34);
            btnOpenVerifier.Text = "Quick Verifier";
            btnOpenVerifier.UseVisualStyleBackColor = true;
            btnOpenVerifier.Click += btnOpenVerifier_Click;
            // 
            // btnOpenWatcher
            // 
            btnOpenWatcher.Size = new Size(120, 34);
            btnOpenWatcher.Text = "Live Watcher";
            btnOpenWatcher.UseVisualStyleBackColor = true;
            btnOpenWatcher.Click += btnOpenWatcher_Click;
            // 
            // btnOpenDbSettings
            // 
            btnOpenDbSettings.Size = new Size(118, 34);
            btnOpenDbSettings.Text = "DB Settings";
            btnOpenDbSettings.UseVisualStyleBackColor = true;
            btnOpenDbSettings.Click += btnOpenDbSettings_Click;
            // 
            // btnOpenIntegration
            // 
            btnOpenIntegration.Size = new Size(146, 34);
            btnOpenIntegration.Text = "Windows Integration";
            btnOpenIntegration.UseVisualStyleBackColor = true;
            btnOpenIntegration.Click += btnOpenIntegration_Click;
            // 
            // lblRecentHeader
            // 
            lblRecentHeader.Dock = DockStyle.Top;
            lblRecentHeader.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRecentHeader.Location = new Point(0, 288);
            lblRecentHeader.Padding = new Padding(14, 4, 0, 2);
            lblRecentHeader.Size = new Size(1164, 26);
            lblRecentHeader.Text = "Recent Scans (double-click a row to open its full comparison report)";
            // 
            // dgvRecentScans
            // 
            dgvRecentScans.AllowUserToAddRows = false;
            dgvRecentScans.AllowUserToDeleteRows = false;
            dgvRecentScans.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRecentScans.Dock = DockStyle.Fill;
            dgvRecentScans.Location = new Point(0, 314);
            dgvRecentScans.MultiSelect = false;
            dgvRecentScans.Name = "dgvRecentScans";
            dgvRecentScans.ReadOnly = true;
            dgvRecentScans.RowHeadersVisible = false;
            dgvRecentScans.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecentScans.Size = new Size(1164, 300);
            dgvRecentScans.TabIndex = 3;
            dgvRecentScans.CellDoubleClick += dgvRecentScans_CellDoubleClick;
            // 
            // lblStatus
            // 
            lblStatus.Dock = DockStyle.Bottom;
            lblStatus.ForeColor = SystemColors.ControlDarkDark;
            lblStatus.Location = new Point(0, 614);
            lblStatus.Padding = new Padding(14, 4, 0, 4);
            lblStatus.Size = new Size(1164, 24);
            lblStatus.Text = "Ready.";
            // 
            // DashboardForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1164, 638);
            Controls.Add(dgvRecentScans);
            Controls.Add(lblStatus);
            Controls.Add(lblRecentHeader);
            Controls.Add(flpActions);
            Controls.Add(tblCards);
            Controls.Add(pnlHeader);
            MinimumSize = new Size(820, 500);
            Name = "DashboardForm";
            Text = "Dashboard";
            FormClosing += DashboardForm_FormClosing;
            Load += DashboardForm_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            tblCards.ResumeLayout(false);
            cardScans.ResumeLayout(false);
            cardScans.PerformLayout();
            cardFiles.ResumeLayout(false);
            cardFiles.PerformLayout();
            cardSize.ResumeLayout(false);
            cardSize.PerformLayout();
            cardChanges.ResumeLayout(false);
            cardChanges.PerformLayout();
            cardLastScan.ResumeLayout(false);
            cardLastScan.PerformLayout();
            cardWatcher.ResumeLayout(false);
            cardWatcher.PerformLayout();
            flpActions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRecentScans).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Button btnRefresh;
        private TableLayoutPanel tblCards;
        private Panel cardScans;
        private Label lblTotalScansTitle;
        private Label lblTotalScansValue;
        private Label lblTotalScansSub;
        private Panel cardFiles;
        private Label lblTrackedFilesTitle;
        private Label lblTrackedFilesValue;
        private Label lblTrackedFilesSub;
        private Panel cardSize;
        private Label lblTotalSizeTitle;
        private Label lblTotalSizeValue;
        private Label lblTotalSizeSub;
        private Panel cardChanges;
        private Label lblRecentChangesTitle;
        private Label lblRecentChangesValue;
        private Label lblRecentChangesSub;
        private Panel cardLastScan;
        private Label lblLastScanTitle;
        private Label lblLastScanValue;
        private Label lblLastScanSub;
        private Panel cardWatcher;
        private Label lblWatcherTitle;
        private Label lblWatcherValue;
        private Label lblWatcherSub;
        private FlowLayoutPanel flpActions;
        private Button btnOpenGenerate;
        private Button btnOpenHistory;
        private Button btnOpenCompare;
        private Button btnOpenDuplicates;
        private Button btnOpenVerifier;
        private Button btnOpenWatcher;
        private Button btnOpenDbSettings;
        private Button btnOpenIntegration;
        private Label lblRecentHeader;
        private DataGridView dgvRecentScans;
        private Label lblStatus;
    }
}
