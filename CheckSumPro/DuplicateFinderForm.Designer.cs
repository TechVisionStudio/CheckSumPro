namespace CheckSumPro
{
    partial class DuplicateFinderForm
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
            btnExport = new Button();
            btnFind = new Button();
            cboTarget = new ComboBox();
            lblTarget = new Label();
            cboScope = new ComboBox();
            lblScope = new Label();
            txtSearch = new TextBox();
            lblSearch = new Label();
            lblSummary = new Label();
            dgvDuplicates = new DataGridView();
            pnlBottom = new Panel();
            btnCopyHash = new Button();
            btnOpenFolder = new Button();
            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDuplicates).BeginInit();
            pnlBottom.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.Controls.Add(lblSummary);
            pnlTop.Controls.Add(txtSearch);
            pnlTop.Controls.Add(lblSearch);
            pnlTop.Controls.Add(btnExport);
            pnlTop.Controls.Add(btnFind);
            pnlTop.Controls.Add(cboTarget);
            pnlTop.Controls.Add(lblTarget);
            pnlTop.Controls.Add(cboScope);
            pnlTop.Controls.Add(lblScope);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1184, 98);
            pnlTop.TabIndex = 0;
            // 
            // lblScope
            // 
            lblScope.AutoSize = true;
            lblScope.Location = new Point(12, 15);
            lblScope.Name = "lblScope";
            lblScope.Size = new Size(42, 15);
            lblScope.TabIndex = 0;
            lblScope.Text = "Scope:";
            // 
            // cboScope
            // 
            cboScope.DropDownStyle = ComboBoxStyle.DropDownList;
            cboScope.FormattingEnabled = true;
            cboScope.Location = new Point(60, 12);
            cboScope.Name = "cboScope";
            cboScope.Size = new Size(320, 23);
            cboScope.TabIndex = 1;
            cboScope.SelectedIndexChanged += cboScope_SelectedIndexChanged;
            // 
            // lblTarget
            // 
            lblTarget.AutoSize = true;
            lblTarget.Location = new Point(394, 15);
            lblTarget.Name = "lblTarget";
            lblTarget.Size = new Size(42, 15);
            lblTarget.TabIndex = 2;
            lblTarget.Text = "Target:";
            // 
            // cboTarget
            // 
            cboTarget.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboTarget.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTarget.FormattingEnabled = true;
            cboTarget.Location = new Point(442, 12);
            cboTarget.Name = "cboTarget";
            cboTarget.Size = new Size(502, 23);
            cboTarget.TabIndex = 3;
            // 
            // btnFind
            // 
            btnFind.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnFind.Location = new Point(952, 10);
            btnFind.Name = "btnFind";
            btnFind.Size = new Size(105, 27);
            btnFind.TabIndex = 4;
            btnFind.Text = "Find Duplicates";
            btnFind.UseVisualStyleBackColor = true;
            btnFind.Click += btnFind_Click;
            // 
            // btnExport
            // 
            btnExport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExport.Enabled = false;
            btnExport.Location = new Point(1063, 10);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(109, 27);
            btnExport.TabIndex = 5;
            btnExport.Text = "Export Report...";
            btnExport.UseVisualStyleBackColor = true;
            btnExport.Click += btnExport_Click;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(12, 46);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(45, 15);
            lblSearch.TabIndex = 6;
            lblSearch.Text = "Search:";
            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSearch.Location = new Point(60, 43);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Filter by file name, extension, path, machine, or SHA-256 hash...";
            txtSearch.Size = new Size(1112, 23);
            txtSearch.TabIndex = 7;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblSummary
            // 
            lblSummary.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSummary.AutoEllipsis = true;
            lblSummary.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSummary.Location = new Point(12, 72);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(1160, 20);
            lblSummary.TabIndex = 8;
            lblSummary.Text = "Ready.";
            // 
            // dgvDuplicates
            // 
            dgvDuplicates.AllowUserToAddRows = false;
            dgvDuplicates.AllowUserToDeleteRows = false;
            dgvDuplicates.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDuplicates.Dock = DockStyle.Fill;
            dgvDuplicates.Location = new Point(0, 98);
            dgvDuplicates.MultiSelect = false;
            dgvDuplicates.Name = "dgvDuplicates";
            dgvDuplicates.ReadOnly = true;
            dgvDuplicates.RowHeadersVisible = false;
            dgvDuplicates.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDuplicates.Size = new Size(1184, 513);
            dgvDuplicates.TabIndex = 1;
            dgvDuplicates.CellFormatting += dgvDuplicates_CellFormatting;
            // 
            // pnlBottom
            // 
            pnlBottom.Controls.Add(btnCopyHash);
            pnlBottom.Controls.Add(btnOpenFolder);
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Location = new Point(0, 611);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Size = new Size(1184, 42);
            pnlBottom.TabIndex = 2;
            // 
            // btnOpenFolder
            // 
            btnOpenFolder.Location = new Point(12, 7);
            btnOpenFolder.Name = "btnOpenFolder";
            btnOpenFolder.Size = new Size(150, 27);
            btnOpenFolder.TabIndex = 0;
            btnOpenFolder.Text = "Open Containing Folder";
            btnOpenFolder.UseVisualStyleBackColor = true;
            btnOpenFolder.Click += btnOpenFolder_Click;
            // 
            // btnCopyHash
            // 
            btnCopyHash.Location = new Point(168, 7);
            btnCopyHash.Name = "btnCopyHash";
            btnCopyHash.Size = new Size(105, 27);
            btnCopyHash.TabIndex = 1;
            btnCopyHash.Text = "Copy Hash";
            btnCopyHash.UseVisualStyleBackColor = true;
            btnCopyHash.Click += btnCopyHash_Click;
            // 
            // DuplicateFinderForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1184, 653);
            Controls.Add(dgvDuplicates);
            Controls.Add(pnlBottom);
            Controls.Add(pnlTop);
            MinimumSize = new Size(800, 460);
            Name = "DuplicateFinderForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Duplicate File Finder";
            Load += DuplicateFinderForm_Load;
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDuplicates).EndInit();
            pnlBottom.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop;
        private Label lblScope;
        private ComboBox cboScope;
        private Label lblTarget;
        private ComboBox cboTarget;
        private Button btnFind;
        private Button btnExport;
        private Label lblSearch;
        private TextBox txtSearch;
        private Label lblSummary;
        private DataGridView dgvDuplicates;
        private Panel pnlBottom;
        private Button btnOpenFolder;
        private Button btnCopyHash;
    }
}
