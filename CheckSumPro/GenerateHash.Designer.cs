namespace CheckSumPro
{
    partial class GenerateHash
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
            panel1 = new Panel();
            lblStatus = new Label();
            progressBar = new ProgressBar();
            dgvResults = new DataGridView();
            lblMachineInfo = new Label();
            nudParallel = new NumericUpDown();
            lblParallel = new Label();
            lblAlgorithms = new Label();
            chkSha256 = new CheckBox();
            chkMd5 = new CheckBox();
            chkSha1 = new CheckBox();
            chkSha512 = new CheckBox();
            txtScanNotes = new TextBox();
            lblNotes = new Label();
            txtExcludePatterns = new TextBox();
            lblExclude = new Label();
            lblDbInfo = new Label();
            btnCancel = new Button();
            btnHistory = new Button();
            btnDbSettings = new Button();
            btnGenerate = new Button();
            btnBrowse = new Button();
            txtDirPath = new TextBox();
            label1 = new Label();
            btnDeleteProfile = new Button();
            btnSaveProfile = new Button();
            cboProfile = new ComboBox();
            lblProfile = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResults).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudParallel).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(lblStatus);
            panel1.Controls.Add(progressBar);
            panel1.Controls.Add(dgvResults);
            panel1.Controls.Add(lblMachineInfo);
            panel1.Controls.Add(nudParallel);
            panel1.Controls.Add(lblParallel);
            panel1.Controls.Add(lblAlgorithms);
            panel1.Controls.Add(chkSha256);
            panel1.Controls.Add(chkMd5);
            panel1.Controls.Add(chkSha1);
            panel1.Controls.Add(chkSha512);
            panel1.Controls.Add(txtScanNotes);
            panel1.Controls.Add(lblNotes);
            panel1.Controls.Add(txtExcludePatterns);
            panel1.Controls.Add(lblExclude);
            panel1.Controls.Add(lblDbInfo);
            panel1.Controls.Add(btnCancel);
            panel1.Controls.Add(btnHistory);
            panel1.Controls.Add(btnDbSettings);
            panel1.Controls.Add(btnGenerate);
            panel1.Controls.Add(btnBrowse);
            panel1.Controls.Add(txtDirPath);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnDeleteProfile);
            panel1.Controls.Add(btnSaveProfile);
            panel1.Controls.Add(cboProfile);
            panel1.Controls.Add(lblProfile);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1060, 610);
            panel1.TabIndex = 0;
            // 
            // lblProfile
            // 
            lblProfile.AutoSize = true;
            lblProfile.Location = new Point(14, 15);
            lblProfile.Name = "lblProfile";
            lblProfile.Size = new Size(44, 15);
            lblProfile.TabIndex = 0;
            lblProfile.Text = "Profile:";
            // 
            // cboProfile
            // 
            cboProfile.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboProfile.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProfile.FormattingEnabled = true;
            cboProfile.Location = new Point(75, 12);
            cboProfile.Name = "cboProfile";
            cboProfile.Size = new Size(765, 23);
            cboProfile.TabIndex = 1;
            cboProfile.SelectedIndexChanged += cboProfile_SelectedIndexChanged;
            // 
            // btnSaveProfile
            // 
            btnSaveProfile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSaveProfile.Location = new Point(846, 11);
            btnSaveProfile.Name = "btnSaveProfile";
            btnSaveProfile.Size = new Size(98, 25);
            btnSaveProfile.TabIndex = 2;
            btnSaveProfile.Text = "Save Profile";
            btnSaveProfile.UseVisualStyleBackColor = true;
            btnSaveProfile.Click += btnSaveProfile_Click;
            // 
            // btnDeleteProfile
            // 
            btnDeleteProfile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDeleteProfile.Location = new Point(950, 11);
            btnDeleteProfile.Name = "btnDeleteProfile";
            btnDeleteProfile.Size = new Size(96, 25);
            btnDeleteProfile.TabIndex = 3;
            btnDeleteProfile.Text = "Delete Profile";
            btnDeleteProfile.UseVisualStyleBackColor = true;
            btnDeleteProfile.Click += btnDeleteProfile_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 46);
            label1.Name = "label1";
            label1.Size = new Size(55, 15);
            label1.TabIndex = 4;
            label1.Text = "Dir. Path:";
            // 
            // txtDirPath
            // 
            txtDirPath.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDirPath.Location = new Point(75, 43);
            txtDirPath.Name = "txtDirPath";
            txtDirPath.Size = new Size(869, 23);
            txtDirPath.TabIndex = 5;
            // 
            // btnBrowse
            // 
            btnBrowse.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBrowse.Location = new Point(950, 42);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(96, 25);
            btnBrowse.TabIndex = 6;
            btnBrowse.Text = "Browse...";
            btnBrowse.UseVisualStyleBackColor = true;
            btnBrowse.Click += btnBrowse_Click;
            // 
            // lblExclude
            // 
            lblExclude.AutoSize = true;
            lblExclude.Location = new Point(14, 76);
            lblExclude.Name = "lblExclude";
            lblExclude.Size = new Size(50, 15);
            lblExclude.TabIndex = 7;
            lblExclude.Text = "Exclude:";
            // 
            // txtExcludePatterns
            // 
            txtExcludePatterns.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtExcludePatterns.Location = new Point(75, 73);
            txtExcludePatterns.Name = "txtExcludePatterns";
            txtExcludePatterns.PlaceholderText = "e.g. .git; bin; obj; node_modules; *.tmp; *.log";
            txtExcludePatterns.Size = new Size(540, 23);
            txtExcludePatterns.TabIndex = 8;
            // 
            // lblNotes
            // 
            lblNotes.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblNotes.AutoSize = true;
            lblNotes.Location = new Point(625, 76);
            lblNotes.Name = "lblNotes";
            lblNotes.Size = new Size(41, 15);
            lblNotes.TabIndex = 9;
            lblNotes.Text = "Notes:";
            // 
            // txtScanNotes
            // 
            txtScanNotes.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtScanNotes.Location = new Point(672, 73);
            txtScanNotes.Name = "txtScanNotes";
            txtScanNotes.PlaceholderText = "Optional scan note (e.g. Baseline)...";
            txtScanNotes.Size = new Size(374, 23);
            txtScanNotes.TabIndex = 10;
            // 
            // lblAlgorithms
            // 
            lblAlgorithms.AutoSize = true;
            lblAlgorithms.Location = new Point(14, 108);
            lblAlgorithms.Name = "lblAlgorithms";
            lblAlgorithms.Size = new Size(69, 15);
            lblAlgorithms.TabIndex = 11;
            lblAlgorithms.Text = "Algorithms:";
            // 
            // chkSha256
            // 
            chkSha256.AutoSize = true;
            chkSha256.Checked = true;
            chkSha256.CheckState = CheckState.Checked;
            chkSha256.Enabled = false;
            chkSha256.Location = new Point(88, 106);
            chkSha256.Name = "chkSha256";
            chkSha256.Size = new Size(118, 19);
            chkSha256.TabIndex = 12;
            chkSha256.Text = "SHA-256 (default)";
            chkSha256.UseVisualStyleBackColor = true;
            // 
            // chkMd5
            // 
            chkMd5.AutoSize = true;
            chkMd5.Location = new Point(216, 106);
            chkMd5.Name = "chkMd5";
            chkMd5.Size = new Size(51, 19);
            chkMd5.TabIndex = 13;
            chkMd5.Text = "MD5";
            chkMd5.UseVisualStyleBackColor = true;
            // 
            // chkSha1
            // 
            chkSha1.AutoSize = true;
            chkSha1.Location = new Point(276, 106);
            chkSha1.Name = "chkSha1";
            chkSha1.Size = new Size(59, 19);
            chkSha1.TabIndex = 14;
            chkSha1.Text = "SHA-1";
            chkSha1.UseVisualStyleBackColor = true;
            // 
            // chkSha512
            // 
            chkSha512.AutoSize = true;
            chkSha512.Location = new Point(344, 106);
            chkSha512.Name = "chkSha512";
            chkSha512.Size = new Size(71, 19);
            chkSha512.TabIndex = 15;
            chkSha512.Text = "SHA-512";
            chkSha512.UseVisualStyleBackColor = true;
            // 
            // lblParallel
            // 
            lblParallel.AutoSize = true;
            lblParallel.Location = new Point(440, 108);
            lblParallel.Name = "lblParallel";
            lblParallel.Size = new Size(92, 15);
            lblParallel.TabIndex = 16;
            lblParallel.Text = "Parallel Threads:";
            // 
            // nudParallel
            // 
            nudParallel.Location = new Point(538, 105);
            nudParallel.Maximum = new decimal(new int[] { 8, 0, 0, 0 });
            nudParallel.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudParallel.Name = "nudParallel";
            nudParallel.Size = new Size(56, 23);
            nudParallel.TabIndex = 17;
            nudParallel.Value = new decimal(new int[] { 4, 0, 0, 0 });
            // 
            // btnGenerate
            // 
            btnGenerate.Location = new Point(14, 136);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(115, 28);
            btnGenerate.TabIndex = 18;
            btnGenerate.Text = "Generate";
            btnGenerate.UseVisualStyleBackColor = true;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // btnCancel
            // 
            btnCancel.Enabled = false;
            btnCancel.Location = new Point(135, 136);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(85, 28);
            btnCancel.TabIndex = 19;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // lblDbInfo
            // 
            lblDbInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblDbInfo.AutoEllipsis = true;
            lblDbInfo.ForeColor = SystemColors.ControlDarkDark;
            lblDbInfo.Location = new Point(234, 142);
            lblDbInfo.Name = "lblDbInfo";
            lblDbInfo.Size = new Size(565, 18);
            lblDbInfo.TabIndex = 20;
            lblDbInfo.Text = "DB: Loading...";
            // 
            // btnHistory
            // 
            btnHistory.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnHistory.Location = new Point(805, 136);
            btnHistory.Name = "btnHistory";
            btnHistory.Size = new Size(120, 28);
            btnHistory.TabIndex = 21;
            btnHistory.Text = "Scan History...";
            btnHistory.UseVisualStyleBackColor = true;
            btnHistory.Click += btnHistory_Click;
            // 
            // btnDbSettings
            // 
            btnDbSettings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDbSettings.Location = new Point(931, 136);
            btnDbSettings.Name = "btnDbSettings";
            btnDbSettings.Size = new Size(115, 28);
            btnDbSettings.TabIndex = 22;
            btnDbSettings.Text = "DB Settings...";
            btnDbSettings.UseVisualStyleBackColor = true;
            btnDbSettings.Click += btnDbSettings_Click;
            // 
            // lblMachineInfo
            // 
            lblMachineInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblMachineInfo.AutoEllipsis = true;
            lblMachineInfo.ForeColor = SystemColors.ControlDarkDark;
            lblMachineInfo.Location = new Point(14, 172);
            lblMachineInfo.Name = "lblMachineInfo";
            lblMachineInfo.Size = new Size(1032, 18);
            lblMachineInfo.TabIndex = 23;
            lblMachineInfo.Text = "Machine: -   |   IP: -   |   MAC: -";
            // 
            // dgvResults
            // 
            dgvResults.AllowUserToAddRows = false;
            dgvResults.AllowUserToDeleteRows = false;
            dgvResults.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResults.Location = new Point(14, 196);
            dgvResults.Name = "dgvResults";
            dgvResults.ReadOnly = true;
            dgvResults.RowHeadersVisible = false;
            dgvResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResults.Size = new Size(1032, 359);
            dgvResults.TabIndex = 24;
            // 
            // progressBar
            // 
            progressBar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            progressBar.Location = new Point(14, 563);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(1032, 16);
            progressBar.TabIndex = 25;
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblStatus.AutoEllipsis = true;
            lblStatus.Location = new Point(14, 584);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(1032, 18);
            lblStatus.TabIndex = 26;
            lblStatus.Text = "Ready.";
            // 
            // GenerateHash
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1060, 610);
            Controls.Add(panel1);
            MinimumSize = new Size(760, 440);
            Name = "GenerateHash";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Generate Hashes — CheckSum Pro";
            FormClosing += GenerateHash_FormClosing;
            Load += GenerateHash_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResults).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudParallel).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lblProfile;
        private ComboBox cboProfile;
        private Button btnSaveProfile;
        private Button btnDeleteProfile;
        private Button btnGenerate;
        private TextBox txtDirPath;
        private Label label1;
        private Button btnBrowse;
        private Label lblExclude;
        private TextBox txtExcludePatterns;
        private Label lblNotes;
        private TextBox txtScanNotes;
        private Button btnDbSettings;
        private Button btnHistory;
        private Button btnCancel;
        private Label lblDbInfo;
        private Label lblAlgorithms;
        private CheckBox chkSha256;
        private CheckBox chkMd5;
        private CheckBox chkSha1;
        private CheckBox chkSha512;
        private Label lblParallel;
        private NumericUpDown nudParallel;
        private Label lblMachineInfo;
        private DataGridView dgvResults;
        private ProgressBar progressBar;
        private Label lblStatus;
    }
}
