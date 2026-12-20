namespace CheckSumPro
{
    partial class ScanHistoryForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlTop = new Panel();
            btnDeleteScan = new Button();
            btnCleanup = new Button();
            btnExport = new Button();
            btnRefresh = new Button();
            cboDirectoryFilter = new ComboBox();
            lblDirectory = new Label();
            splitContainer = new SplitContainer();
            dgvScans = new DataGridView();
            lblScansHeader = new Label();
            dgvComparison = new DataGridView();
            pnlCompareHeader = new Panel();
            cboBaseline = new ComboBox();
            lblBaseline = new Label();
            cboExtensionFilter = new ComboBox();
            lblExtension = new Label();
            txtSearch = new TextBox();
            lblSearch = new Label();
            cboStatusFilter = new ComboBox();
            lblStatusFilter = new Label();
            lblCompareSummary = new Label();
            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
            splitContainer.Panel1.SuspendLayout();
            splitContainer.Panel2.SuspendLayout();
            splitContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvScans).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvComparison).BeginInit();
            pnlCompareHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.Controls.Add(btnDeleteScan);
            pnlTop.Controls.Add(btnCleanup);
            pnlTop.Controls.Add(btnExport);
            pnlTop.Controls.Add(btnRefresh);
            pnlTop.Controls.Add(cboDirectoryFilter);
            pnlTop.Controls.Add(lblDirectory);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1224, 44);
            pnlTop.TabIndex = 0;
            // 
            // lblDirectory
            // 
            lblDirectory.AutoSize = true;
            lblDirectory.Location = new Point(12, 14);
            lblDirectory.Name = "lblDirectory";
            lblDirectory.Size = new Size(57, 15);
            lblDirectory.TabIndex = 0;
            lblDirectory.Text = "Directory:";
            // 
            // cboDirectoryFilter
            // 
            cboDirectoryFilter.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboDirectoryFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDirectoryFilter.FormattingEnabled = true;
            cboDirectoryFilter.Location = new Point(75, 11);
            cboDirectoryFilter.Name = "cboDirectoryFilter";
            cboDirectoryFilter.Size = new Size(710, 23);
            cboDirectoryFilter.TabIndex = 1;
            cboDirectoryFilter.SelectedIndexChanged += cboDirectoryFilter_SelectedIndexChanged;
            // 
            // btnDeleteScan
            // 
            btnDeleteScan.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDeleteScan.Location = new Point(793, 9);
            btnDeleteScan.Name = "btnDeleteScan";
            btnDeleteScan.Size = new Size(94, 27);
            btnDeleteScan.TabIndex = 4;
            btnDeleteScan.Text = "Delete Scan";
            btnDeleteScan.UseVisualStyleBackColor = true;
            btnDeleteScan.Click += btnDeleteScan_Click;
            // 
            // btnCleanup
            // 
            btnCleanup.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCleanup.Location = new Point(893, 9);
            btnCleanup.Name = "btnCleanup";
            btnCleanup.Size = new Size(96, 27);
            btnCleanup.TabIndex = 5;
            btnCleanup.Text = "Cleanup...";
            btnCleanup.UseVisualStyleBackColor = true;
            btnCleanup.Click += btnCleanup_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefresh.Location = new Point(995, 9);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(88, 27);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnExport
            // 
            btnExport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExport.Enabled = false;
            btnExport.Location = new Point(1089, 9);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(123, 27);
            btnExport.TabIndex = 3;
            btnExport.Text = "Export Report...";
            btnExport.UseVisualStyleBackColor = true;
            btnExport.Click += btnExport_Click;
            // 
            // splitContainer
            // 
            splitContainer.Dock = DockStyle.Fill;
            splitContainer.Location = new Point(0, 44);
            splitContainer.Name = "splitContainer";
            splitContainer.Orientation = Orientation.Horizontal;
            // 
            // splitContainer.Panel1
            // 
            splitContainer.Panel1.Controls.Add(dgvScans);
            splitContainer.Panel1.Controls.Add(lblScansHeader);
            splitContainer.Panel1.Padding = new Padding(12, 4, 12, 6);
            // 
            // splitContainer.Panel2
            // 
            splitContainer.Panel2.Controls.Add(dgvComparison);
            splitContainer.Panel2.Controls.Add(pnlCompareHeader);
            splitContainer.Panel2.Padding = new Padding(12, 4, 12, 12);
            splitContainer.Size = new Size(1224, 657);
            splitContainer.SplitterDistance = 195;
            splitContainer.TabIndex = 1;
            // 
            // lblScansHeader
            // 
            lblScansHeader.Dock = DockStyle.Top;
            lblScansHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblScansHeader.Location = new Point(12, 4);
            lblScansHeader.Name = "lblScansHeader";
            lblScansHeader.Size = new Size(1200, 22);
            lblScansHeader.TabIndex = 0;
            lblScansHeader.Text = "Target Scans (select a scan below to compare against the previous scan or any custom baseline scan)";
            // 
            // dgvScans
            // 
            dgvScans.AllowUserToAddRows = false;
            dgvScans.AllowUserToDeleteRows = false;
            dgvScans.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvScans.Dock = DockStyle.Fill;
            dgvScans.Location = new Point(12, 26);
            dgvScans.MultiSelect = false;
            dgvScans.Name = "dgvScans";
            dgvScans.ReadOnly = true;
            dgvScans.RowHeadersVisible = false;
            dgvScans.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvScans.Size = new Size(1200, 163);
            dgvScans.TabIndex = 1;
            dgvScans.SelectionChanged += dgvScans_SelectionChanged;
            // 
            // pnlCompareHeader
            // 
            pnlCompareHeader.Controls.Add(cboBaseline);
            pnlCompareHeader.Controls.Add(lblBaseline);
            pnlCompareHeader.Controls.Add(cboExtensionFilter);
            pnlCompareHeader.Controls.Add(lblExtension);
            pnlCompareHeader.Controls.Add(txtSearch);
            pnlCompareHeader.Controls.Add(lblSearch);
            pnlCompareHeader.Controls.Add(cboStatusFilter);
            pnlCompareHeader.Controls.Add(lblStatusFilter);
            pnlCompareHeader.Controls.Add(lblCompareSummary);
            pnlCompareHeader.Dock = DockStyle.Top;
            pnlCompareHeader.Location = new Point(12, 4);
            pnlCompareHeader.Name = "pnlCompareHeader";
            pnlCompareHeader.Size = new Size(1200, 86);
            pnlCompareHeader.TabIndex = 0;
            // 
            // lblCompareSummary
            // 
            lblCompareSummary.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblCompareSummary.AutoEllipsis = true;
            lblCompareSummary.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCompareSummary.Location = new Point(0, 4);
            lblCompareSummary.Name = "lblCompareSummary";
            lblCompareSummary.Size = new Size(1200, 20);
            lblCompareSummary.TabIndex = 0;
            lblCompareSummary.Text = "Select a scan above to view comparison.";
            // 
            // lblBaseline
            // 
            lblBaseline.AutoSize = true;
            lblBaseline.Location = new Point(0, 31);
            lblBaseline.Name = "lblBaseline";
            lblBaseline.Size = new Size(53, 15);
            lblBaseline.TabIndex = 1;
            lblBaseline.Text = "Baseline:";
            // 
            // cboBaseline
            // 
            cboBaseline.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboBaseline.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBaseline.FormattingEnabled = true;
            cboBaseline.Location = new Point(59, 28);
            cboBaseline.Name = "cboBaseline";
            cboBaseline.Size = new Size(1141, 23);
            cboBaseline.TabIndex = 2;
            cboBaseline.SelectedIndexChanged += cboBaseline_SelectedIndexChanged;
            // 
            // lblStatusFilter
            // 
            lblStatusFilter.AutoSize = true;
            lblStatusFilter.Location = new Point(0, 61);
            lblStatusFilter.Name = "lblStatusFilter";
            lblStatusFilter.Size = new Size(42, 15);
            lblStatusFilter.TabIndex = 3;
            lblStatusFilter.Text = "Status:";
            // 
            // cboStatusFilter
            // 
            cboStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatusFilter.FormattingEnabled = true;
            cboStatusFilter.Location = new Point(48, 58);
            cboStatusFilter.Name = "cboStatusFilter";
            cboStatusFilter.Size = new Size(120, 23);
            cboStatusFilter.TabIndex = 4;
            cboStatusFilter.SelectedIndexChanged += cboStatusFilter_SelectedIndexChanged;
            // 
            // lblExtension
            // 
            lblExtension.AutoSize = true;
            lblExtension.Location = new Point(182, 61);
            lblExtension.Name = "lblExtension";
            lblExtension.Size = new Size(30, 15);
            lblExtension.TabIndex = 5;
            lblExtension.Text = "Ext.:";
            // 
            // cboExtensionFilter
            // 
            cboExtensionFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboExtensionFilter.FormattingEnabled = true;
            cboExtensionFilter.Location = new Point(216, 58);
            cboExtensionFilter.Name = "cboExtensionFilter";
            cboExtensionFilter.Size = new Size(105, 23);
            cboExtensionFilter.TabIndex = 6;
            cboExtensionFilter.SelectedIndexChanged += cboExtensionFilter_SelectedIndexChanged;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(338, 61);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(45, 15);
            lblSearch.TabIndex = 7;
            lblSearch.Text = "Search:";
            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSearch.Location = new Point(389, 58);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Filter by file name, path, hash, or details...";
            txtSearch.Size = new Size(811, 23);
            txtSearch.TabIndex = 8;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // dgvComparison
            // 
            dgvComparison.AllowUserToAddRows = false;
            dgvComparison.AllowUserToDeleteRows = false;
            dgvComparison.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvComparison.Dock = DockStyle.Fill;
            dgvComparison.Location = new Point(12, 90);
            dgvComparison.Name = "dgvComparison";
            dgvComparison.ReadOnly = true;
            dgvComparison.RowHeadersVisible = false;
            dgvComparison.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvComparison.Size = new Size(1200, 360);
            dgvComparison.TabIndex = 1;
            dgvComparison.CellFormatting += dgvComparison_CellFormatting;
            // 
            // ScanHistoryForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1224, 701);
            Controls.Add(splitContainer);
            Controls.Add(pnlTop);
            MinimumSize = new Size(860, 500);
            Name = "ScanHistoryForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Scan History & Hash Comparison";
            Load += ScanHistoryForm_Load;
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            splitContainer.Panel1.ResumeLayout(false);
            splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
            splitContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvScans).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvComparison).EndInit();
            pnlCompareHeader.ResumeLayout(false);
            pnlCompareHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop;
        private Label lblDirectory;
        private ComboBox cboDirectoryFilter;
        private Button btnRefresh;
        private Button btnDeleteScan;
        private Button btnCleanup;
        private Button btnExport;
        private SplitContainer splitContainer;
        private Label lblScansHeader;
        private DataGridView dgvScans;
        private Panel pnlCompareHeader;
        private Label lblCompareSummary;
        private Label lblBaseline;
        private ComboBox cboBaseline;
        private Label lblStatusFilter;
        private ComboBox cboStatusFilter;
        private Label lblExtension;
        private ComboBox cboExtensionFilter;
        private Label lblSearch;
        private TextBox txtSearch;
        private DataGridView dgvComparison;
    }
}
