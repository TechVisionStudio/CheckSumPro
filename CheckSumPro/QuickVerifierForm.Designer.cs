namespace CheckSumPro
{
    partial class QuickVerifierForm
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
            lblDbStatus = new Label();
            btnLookupDb = new Button();
            lblVerifyResult = new Label();
            txtExpectedHash = new TextBox();
            lblExpected = new Label();
            btnCopySha512 = new Button();
            txtSha512 = new TextBox();
            lblSha512 = new Label();
            btnCopySha1 = new Button();
            txtSha1 = new TextBox();
            lblSha1 = new Label();
            btnCopyMd5 = new Button();
            txtMd5 = new TextBox();
            lblMd5 = new Label();
            btnCopySha256 = new Button();
            txtSha256 = new TextBox();
            lblSha256 = new Label();
            lblMetadata = new Label();
            btnCompute = new Button();
            btnBrowse = new Button();
            txtFilePath = new TextBox();
            lblFile = new Label();
            dgvMatches = new DataGridView();
            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMatches).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.Controls.Add(lblDbStatus);
            pnlTop.Controls.Add(btnLookupDb);
            pnlTop.Controls.Add(lblVerifyResult);
            pnlTop.Controls.Add(txtExpectedHash);
            pnlTop.Controls.Add(lblExpected);
            pnlTop.Controls.Add(btnCopySha512);
            pnlTop.Controls.Add(txtSha512);
            pnlTop.Controls.Add(lblSha512);
            pnlTop.Controls.Add(btnCopySha1);
            pnlTop.Controls.Add(txtSha1);
            pnlTop.Controls.Add(lblSha1);
            pnlTop.Controls.Add(btnCopyMd5);
            pnlTop.Controls.Add(txtMd5);
            pnlTop.Controls.Add(lblMd5);
            pnlTop.Controls.Add(btnCopySha256);
            pnlTop.Controls.Add(txtSha256);
            pnlTop.Controls.Add(lblSha256);
            pnlTop.Controls.Add(lblMetadata);
            pnlTop.Controls.Add(btnCompute);
            pnlTop.Controls.Add(btnBrowse);
            pnlTop.Controls.Add(txtFilePath);
            pnlTop.Controls.Add(lblFile);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1024, 304);
            pnlTop.TabIndex = 0;
            // 
            // lblFile
            // 
            lblFile.AutoSize = true;
            lblFile.Location = new Point(14, 18);
            lblFile.Name = "lblFile";
            lblFile.Size = new Size(28, 15);
            lblFile.TabIndex = 0;
            lblFile.Text = "File:";
            // 
            // txtFilePath
            // 
            txtFilePath.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtFilePath.Location = new Point(98, 15);
            txtFilePath.Name = "txtFilePath";
            txtFilePath.PlaceholderText = "Select or drag-and-drop a file here...";
            txtFilePath.Size = new Size(718, 23);
            txtFilePath.TabIndex = 1;
            // 
            // btnBrowse
            // 
            btnBrowse.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBrowse.Location = new Point(822, 13);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(85, 26);
            btnBrowse.TabIndex = 2;
            btnBrowse.Text = "Browse...";
            btnBrowse.UseVisualStyleBackColor = true;
            btnBrowse.Click += btnBrowse_Click;
            // 
            // btnCompute
            // 
            btnCompute.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCompute.Location = new Point(913, 13);
            btnCompute.Name = "btnCompute";
            btnCompute.Size = new Size(97, 26);
            btnCompute.TabIndex = 3;
            btnCompute.Text = "Compute";
            btnCompute.UseVisualStyleBackColor = true;
            btnCompute.Click += btnCompute_Click;
            // 
            // lblMetadata
            // 
            lblMetadata.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblMetadata.ForeColor = SystemColors.ControlDarkDark;
            lblMetadata.Location = new Point(98, 43);
            lblMetadata.Name = "lblMetadata";
            lblMetadata.Size = new Size(912, 18);
            lblMetadata.TabIndex = 4;
            lblMetadata.Text = "Size: -   |   Modified: -   |   Extension: -";
            // 
            // lblSha256
            // 
            lblSha256.AutoSize = true;
            lblSha256.Location = new Point(14, 71);
            lblSha256.Name = "lblSha256";
            lblSha256.Size = new Size(53, 15);
            lblSha256.TabIndex = 5;
            lblSha256.Text = "SHA-256:";
            // 
            // txtSha256
            // 
            txtSha256.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSha256.Font = new Font("Consolas", 9F);
            txtSha256.Location = new Point(98, 68);
            txtSha256.Name = "txtSha256";
            txtSha256.ReadOnly = true;
            txtSha256.Size = new Size(832, 22);
            txtSha256.TabIndex = 6;
            // 
            // btnCopySha256
            // 
            btnCopySha256.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCopySha256.Location = new Point(936, 67);
            btnCopySha256.Name = "btnCopySha256";
            btnCopySha256.Size = new Size(74, 24);
            btnCopySha256.TabIndex = 7;
            btnCopySha256.Text = "Copy";
            btnCopySha256.UseVisualStyleBackColor = true;
            btnCopySha256.Click += btnCopySha256_Click;
            // 
            // lblMd5
            // 
            lblMd5.AutoSize = true;
            lblMd5.Location = new Point(14, 100);
            lblMd5.Name = "lblMd5";
            lblMd5.Size = new Size(36, 15);
            lblMd5.TabIndex = 8;
            lblMd5.Text = "MD5:";
            // 
            // txtMd5
            // 
            txtMd5.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtMd5.Font = new Font("Consolas", 9F);
            txtMd5.Location = new Point(98, 97);
            txtMd5.Name = "txtMd5";
            txtMd5.ReadOnly = true;
            txtMd5.Size = new Size(832, 22);
            txtMd5.TabIndex = 9;
            // 
            // btnCopyMd5
            // 
            btnCopyMd5.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCopyMd5.Location = new Point(936, 96);
            btnCopyMd5.Name = "btnCopyMd5";
            btnCopyMd5.Size = new Size(74, 24);
            btnCopyMd5.TabIndex = 10;
            btnCopyMd5.Text = "Copy";
            btnCopyMd5.UseVisualStyleBackColor = true;
            btnCopyMd5.Click += btnCopyMd5_Click;
            // 
            // lblSha1
            // 
            lblSha1.AutoSize = true;
            lblSha1.Location = new Point(14, 129);
            lblSha1.Name = "lblSha1";
            lblSha1.Size = new Size(41, 15);
            lblSha1.TabIndex = 11;
            lblSha1.Text = "SHA-1:";
            // 
            // txtSha1
            // 
            txtSha1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSha1.Font = new Font("Consolas", 9F);
            txtSha1.Location = new Point(98, 126);
            txtSha1.Name = "txtSha1";
            txtSha1.ReadOnly = true;
            txtSha1.Size = new Size(832, 22);
            txtSha1.TabIndex = 12;
            // 
            // btnCopySha1
            // 
            btnCopySha1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCopySha1.Location = new Point(936, 125);
            btnCopySha1.Name = "btnCopySha1";
            btnCopySha1.Size = new Size(74, 24);
            btnCopySha1.TabIndex = 13;
            btnCopySha1.Text = "Copy";
            btnCopySha1.UseVisualStyleBackColor = true;
            btnCopySha1.Click += btnCopySha1_Click;
            // 
            // lblSha512
            // 
            lblSha512.AutoSize = true;
            lblSha512.Location = new Point(14, 158);
            lblSha512.Name = "lblSha512";
            lblSha512.Size = new Size(53, 15);
            lblSha512.TabIndex = 14;
            lblSha512.Text = "SHA-512:";
            // 
            // txtSha512
            // 
            txtSha512.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSha512.Font = new Font("Consolas", 9F);
            txtSha512.Location = new Point(98, 155);
            txtSha512.Name = "txtSha512";
            txtSha512.ReadOnly = true;
            txtSha512.Size = new Size(832, 22);
            txtSha512.TabIndex = 15;
            // 
            // btnCopySha512
            // 
            btnCopySha512.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCopySha512.Location = new Point(936, 154);
            btnCopySha512.Name = "btnCopySha512";
            btnCopySha512.Size = new Size(74, 24);
            btnCopySha512.TabIndex = 16;
            btnCopySha512.Text = "Copy";
            btnCopySha512.UseVisualStyleBackColor = true;
            btnCopySha512.Click += btnCopySha512_Click;
            // 
            // lblExpected
            // 
            lblExpected.AutoSize = true;
            lblExpected.Location = new Point(14, 194);
            lblExpected.Name = "lblExpected";
            lblExpected.Size = new Size(82, 15);
            lblExpected.TabIndex = 17;
            lblExpected.Text = "Expected Hash:";
            // 
            // txtExpectedHash
            // 
            txtExpectedHash.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtExpectedHash.Font = new Font("Consolas", 9F);
            txtExpectedHash.Location = new Point(98, 191);
            txtExpectedHash.Name = "txtExpectedHash";
            txtExpectedHash.PlaceholderText = "Paste MD5, SHA-1, SHA-256, or SHA-512 hash to compare (auto-detected by length)...";
            txtExpectedHash.Size = new Size(912, 22);
            txtExpectedHash.TabIndex = 18;
            txtExpectedHash.TextChanged += txtExpectedHash_TextChanged;
            // 
            // lblVerifyResult
            // 
            lblVerifyResult.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblVerifyResult.BorderStyle = BorderStyle.FixedSingle;
            lblVerifyResult.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblVerifyResult.Location = new Point(14, 224);
            lblVerifyResult.Name = "lblVerifyResult";
            lblVerifyResult.Size = new Size(996, 34);
            lblVerifyResult.TabIndex = 19;
            lblVerifyResult.Text = "Select or drag-and-drop a file to compute MD5, SHA-1, SHA-256, and SHA-512.";
            lblVerifyResult.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnLookupDb
            // 
            btnLookupDb.Location = new Point(14, 267);
            btnLookupDb.Name = "btnLookupDb";
            btnLookupDb.Size = new Size(155, 28);
            btnLookupDb.TabIndex = 20;
            btnLookupDb.Text = "Lookup in Database";
            btnLookupDb.UseVisualStyleBackColor = true;
            btnLookupDb.Click += btnLookupDb_Click;
            // 
            // lblDbStatus
            // 
            lblDbStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblDbStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDbStatus.Location = new Point(180, 272);
            lblDbStatus.Name = "lblDbStatus";
            lblDbStatus.Size = new Size(830, 18);
            lblDbStatus.TabIndex = 21;
            lblDbStatus.Text = "Database matches will appear below.";
            // 
            // dgvMatches
            // 
            dgvMatches.AllowUserToAddRows = false;
            dgvMatches.AllowUserToDeleteRows = false;
            dgvMatches.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMatches.Dock = DockStyle.Fill;
            dgvMatches.Location = new Point(0, 304);
            dgvMatches.Name = "dgvMatches";
            dgvMatches.ReadOnly = true;
            dgvMatches.RowHeadersVisible = false;
            dgvMatches.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMatches.Size = new Size(1024, 297);
            dgvMatches.TabIndex = 1;
            // 
            // QuickVerifierForm
            // 
            AllowDrop = true;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1024, 601);
            Controls.Add(dgvMatches);
            Controls.Add(pnlTop);
            MinimumSize = new Size(760, 480);
            Name = "QuickVerifierForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quick Hash Verifier";
            DragDrop += QuickVerifierForm_DragDrop;
            DragEnter += QuickVerifierForm_DragEnter;
            Load += QuickVerifierForm_Load;
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMatches).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop;
        private Label lblFile;
        private TextBox txtFilePath;
        private Button btnBrowse;
        private Button btnCompute;
        private Label lblMetadata;
        private Label lblSha256;
        private TextBox txtSha256;
        private Button btnCopySha256;
        private Label lblMd5;
        private TextBox txtMd5;
        private Button btnCopyMd5;
        private Label lblSha1;
        private TextBox txtSha1;
        private Button btnCopySha1;
        private Label lblSha512;
        private TextBox txtSha512;
        private Button btnCopySha512;
        private Label lblExpected;
        private TextBox txtExpectedHash;
        private Label lblVerifyResult;
        private Button btnLookupDb;
        private Label lblDbStatus;
        private DataGridView dgvMatches;
    }
}
