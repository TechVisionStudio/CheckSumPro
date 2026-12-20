namespace CheckSumPro
{
    partial class CompareFoldersForm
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
            pnlTop = new Panel();
            lblSummary = new Label();
            txtSearch = new TextBox();
            lblSearch = new Label();
            cboStatusFilter = new ComboBox();
            lblStatus = new Label();
            btnExport = new Button();
            btnCancel = new Button();
            btnCompare = new Button();
            txtExclude = new TextBox();
            lblExclude = new Label();
            btnBrowseB = new Button();
            txtFolderB = new TextBox();
            lblFolderB = new Label();
            btnBrowseA = new Button();
            txtFolderA = new TextBox();
            lblFolderA = new Label();
            dgvResults = new DataGridView();
            progressBar = new ProgressBar();
            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResults).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.Controls.Add(lblSummary);
            pnlTop.Controls.Add(txtSearch);
            pnlTop.Controls.Add(lblSearch);
            pnlTop.Controls.Add(cboStatusFilter);
            pnlTop.Controls.Add(lblStatus);
            pnlTop.Controls.Add(btnExport);
            pnlTop.Controls.Add(btnCancel);
            pnlTop.Controls.Add(btnCompare);
            pnlTop.Controls.Add(txtExclude);
            pnlTop.Controls.Add(lblExclude);
            pnlTop.Controls.Add(btnBrowseB);
            pnlTop.Controls.Add(txtFolderB);
            pnlTop.Controls.Add(lblFolderB);
            pnlTop.Controls.Add(btnBrowseA);
            pnlTop.Controls.Add(txtFolderA);
            pnlTop.Controls.Add(lblFolderA);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1164, 158);
            pnlTop.TabIndex = 0;
            // 
            // lblFolderA
            // 
            lblFolderA.AutoSize = true;
            lblFolderA.Location = new Point(12, 16);
            lblFolderA.Name = "lblFolderA";
            lblFolderA.Size = new Size(111, 15);
            lblFolderA.TabIndex = 0;
            lblFolderA.Text = "Folder A (Baseline):";
            // 
            // txtFolderA
            // 
            txtFolderA.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtFolderA.Location = new Point(130, 13);
            txtFolderA.Name = "txtFolderA";
            txtFolderA.Size = new Size(926, 23);
            txtFolderA.TabIndex = 1;
            // 
            // btnBrowseA
            // 
            btnBrowseA.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBrowseA.Location = new Point(1062, 12);
            btnBrowseA.Name = "btnBrowseA";
            btnBrowseA.Size = new Size(90, 25);
            btnBrowseA.TabIndex = 2;
            btnBrowseA.Text = "Browse...";
            btnBrowseA.UseVisualStyleBackColor = true;
            btnBrowseA.Click += btnBrowseA_Click;
            // 
            // lblFolderB
            // 
            lblFolderB.AutoSize = true;
            lblFolderB.Location = new Point(12, 46);
            lblFolderB.Name = "lblFolderB";
            lblFolderB.Size = new Size(105, 15);
            lblFolderB.TabIndex = 3;
            lblFolderB.Text = "Folder B (Backup):";
            // 
            // txtFolderB
            // 
            txtFolderB.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtFolderB.Location = new Point(130, 43);
            txtFolderB.Name = "txtFolderB";
            txtFolderB.Size = new Size(926, 23);
            txtFolderB.TabIndex = 4;
            // 
            // btnBrowseB
            // 
            btnBrowseB.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBrowseB.Location = new Point(1062, 42);
            btnBrowseB.Name = "btnBrowseB";
            btnBrowseB.Size = new Size(90, 25);
            btnBrowseB.TabIndex = 5;
            btnBrowseB.Text = "Browse...";
            btnBrowseB.UseVisualStyleBackColor = true;
            btnBrowseB.Click += btnBrowseB_Click;
            // 
            // lblExclude
            // 
            lblExclude.AutoSize = true;
            lblExclude.Location = new Point(12, 76);
            lblExclude.Name = "lblExclude";
            lblExclude.Size = new Size(50, 15);
            lblExclude.TabIndex = 6;
            lblExclude.Text = "Exclude:";
            // 
            // txtExclude
            // 
            txtExclude.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtExclude.Location = new Point(130, 73);
            txtExclude.Name = "txtExclude";
            txtExclude.PlaceholderText = "e.g. .git; bin; obj; node_modules; *.tmp; *.log";
            txtExclude.Size = new Size(680, 23);
            txtExclude.TabIndex = 7;
            // 
            // btnCompare
            // 
            btnCompare.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCompare.Location = new Point(822, 71);
            btnCompare.Name = "btnCompare";
            btnCompare.Size = new Size(110, 27);
            btnCompare.TabIndex = 8;
            btnCompare.Text = "Compare";
            btnCompare.UseVisualStyleBackColor = true;
            btnCompare.Click += btnCompare_Click;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancel.Enabled = false;
            btnCancel.Location = new Point(938, 71);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(88, 27);
            btnCancel.TabIndex = 9;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnExport
            // 
            btnExport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExport.Enabled = false;
            btnExport.Location = new Point(1032, 71);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(120, 27);
            btnExport.TabIndex = 10;
            btnExport.Text = "Export Report...";
            btnExport.UseVisualStyleBackColor = true;
            btnExport.Click += btnExport_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(12, 108);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(42, 15);
            lblStatus.TabIndex = 11;
            lblStatus.Text = "Status:";
            // 
            // cboStatusFilter
            // 
            cboStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatusFilter.Location = new Point(130, 105);
            cboStatusFilter.Name = "cboStatusFilter";
            cboStatusFilter.Size = new Size(130, 23);
            cboStatusFilter.TabIndex = 12;
            cboStatusFilter.SelectedIndexChanged += cboStatusFilter_SelectedIndexChanged;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(280, 108);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(45, 15);
            lblSearch.TabIndex = 13;
            lblSearch.Text = "Search:";
            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSearch.Location = new Point(332, 105);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Filter by file name, path, hash, or details...";
            txtSearch.Size = new Size(820, 23);
            txtSearch.TabIndex = 14;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblSummary
            // 
            lblSummary.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSummary.AutoEllipsis = true;
            lblSummary.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSummary.Location = new Point(12, 134);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(1140, 20);
            lblSummary.TabIndex = 15;
            lblSummary.Text = "Select two folders and click Compare (no database required).";
            // 
            // dgvResults
            // 
            dgvResults.AllowUserToAddRows = false;
            dgvResults.AllowUserToDeleteRows = false;
            dgvResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResults.Dock = DockStyle.Fill;
            dgvResults.Location = new Point(0, 158);
            dgvResults.Name = "dgvResults";
            dgvResults.ReadOnly = true;
            dgvResults.RowHeadersVisible = false;
            dgvResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResults.Size = new Size(1164, 480);
            dgvResults.TabIndex = 1;
            dgvResults.CellFormatting += dgvResults_CellFormatting;
            // 
            // progressBar
            // 
            progressBar.Dock = DockStyle.Bottom;
            progressBar.Location = new Point(0, 638);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(1164, 16);
            progressBar.TabIndex = 2;
            // 
            // CompareFoldersForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1164, 654);
            Controls.Add(dgvResults);
            Controls.Add(progressBar);
            Controls.Add(pnlTop);
            MinimumSize = new Size(820, 480);
            Name = "CompareFoldersForm";
            Text = "Compare Two Folders (Backup Verifier)";
            FormClosing += CompareFoldersForm_FormClosing;
            Load += CompareFoldersForm_Load;
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResults).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop;
        private Label lblFolderA;
        private TextBox txtFolderA;
        private Button btnBrowseA;
        private Label lblFolderB;
        private TextBox txtFolderB;
        private Button btnBrowseB;
        private Label lblExclude;
        private TextBox txtExclude;
        private Button btnCompare;
        private Button btnCancel;
        private Button btnExport;
        private Label lblStatus;
        private ComboBox cboStatusFilter;
        private Label lblSearch;
        private TextBox txtSearch;
        private Label lblSummary;
        private DataGridView dgvResults;
        private ProgressBar progressBar;
    }
}
