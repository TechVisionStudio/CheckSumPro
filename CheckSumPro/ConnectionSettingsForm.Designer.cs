namespace CheckSumPro
{
    partial class ConnectionSettingsForm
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
            lblServer = new Label();
            txtServer = new TextBox();
            lblDatabase = new Label();
            txtDatabase = new TextBox();
            lblTableName = new Label();
            txtTableName = new TextBox();
            chkWindowsAuth = new CheckBox();
            lblUserId = new Label();
            txtUserId = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            chkTrustCert = new CheckBox();
            btnTest = new Button();
            btnSave = new Button();
            btnCancel = new Button();
            lblStatus = new Label();
            lblConfigPath = new Label();
            SuspendLayout();
            // 
            // lblServer
            // 
            lblServer.AutoSize = true;
            lblServer.Location = new Point(16, 20);
            lblServer.Name = "lblServer";
            lblServer.Size = new Size(42, 15);
            lblServer.TabIndex = 0;
            lblServer.Text = "Server:";
            // 
            // txtServer
            // 
            txtServer.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtServer.Location = new Point(115, 17);
            txtServer.Name = "txtServer";
            txtServer.Size = new Size(345, 23);
            txtServer.TabIndex = 1;
            // 
            // lblDatabase
            // 
            lblDatabase.AutoSize = true;
            lblDatabase.Location = new Point(16, 52);
            lblDatabase.Name = "lblDatabase";
            lblDatabase.Size = new Size(58, 15);
            lblDatabase.TabIndex = 2;
            lblDatabase.Text = "Database:";
            // 
            // txtDatabase
            // 
            txtDatabase.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDatabase.Location = new Point(115, 49);
            txtDatabase.Name = "txtDatabase";
            txtDatabase.Size = new Size(345, 23);
            txtDatabase.TabIndex = 3;
            // 
            // lblTableName
            // 
            lblTableName.AutoSize = true;
            lblTableName.Location = new Point(16, 84);
            lblTableName.Name = "lblTableName";
            lblTableName.Size = new Size(72, 15);
            lblTableName.TabIndex = 4;
            lblTableName.Text = "Table Name:";
            // 
            // txtTableName
            // 
            txtTableName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTableName.Location = new Point(115, 81);
            txtTableName.Name = "txtTableName";
            txtTableName.Size = new Size(345, 23);
            txtTableName.TabIndex = 5;
            // 
            // chkWindowsAuth
            // 
            chkWindowsAuth.AutoSize = true;
            chkWindowsAuth.Checked = true;
            chkWindowsAuth.CheckState = CheckState.Checked;
            chkWindowsAuth.Location = new Point(115, 114);
            chkWindowsAuth.Name = "chkWindowsAuth";
            chkWindowsAuth.Size = new Size(192, 19);
            chkWindowsAuth.TabIndex = 6;
            chkWindowsAuth.Text = "Use Windows Authentication";
            chkWindowsAuth.UseVisualStyleBackColor = true;
            chkWindowsAuth.CheckedChanged += chkWindowsAuth_CheckedChanged;
            // 
            // lblUserId
            // 
            lblUserId.AutoSize = true;
            lblUserId.Location = new Point(16, 146);
            lblUserId.Name = "lblUserId";
            lblUserId.Size = new Size(47, 15);
            lblUserId.TabIndex = 7;
            lblUserId.Text = "User ID:";
            // 
            // txtUserId
            // 
            txtUserId.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtUserId.Location = new Point(115, 143);
            txtUserId.Name = "txtUserId";
            txtUserId.Size = new Size(345, 23);
            txtUserId.TabIndex = 8;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(16, 178);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(60, 15);
            lblPassword.TabIndex = 9;
            lblPassword.Text = "Password:";
            // 
            // txtPassword
            // 
            txtPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPassword.Location = new Point(115, 175);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(345, 23);
            txtPassword.TabIndex = 10;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // chkTrustCert
            // 
            chkTrustCert.AutoSize = true;
            chkTrustCert.Checked = true;
            chkTrustCert.CheckState = CheckState.Checked;
            chkTrustCert.Location = new Point(115, 208);
            chkTrustCert.Name = "chkTrustCert";
            chkTrustCert.Size = new Size(164, 19);
            chkTrustCert.TabIndex = 11;
            chkTrustCert.Text = "Trust Server Certificate";
            chkTrustCert.UseVisualStyleBackColor = true;
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblStatus.ForeColor = SystemColors.ControlDarkDark;
            lblStatus.Location = new Point(16, 238);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(444, 34);
            lblStatus.TabIndex = 12;
            lblStatus.Text = "Table will be created automatically if it does not exist.";
            // 
            // lblConfigPath
            // 
            lblConfigPath.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblConfigPath.AutoEllipsis = true;
            lblConfigPath.ForeColor = SystemColors.GrayText;
            lblConfigPath.Location = new Point(16, 276);
            lblConfigPath.Name = "lblConfigPath";
            lblConfigPath.Size = new Size(444, 18);
            lblConfigPath.TabIndex = 13;
            // 
            // btnTest
            // 
            btnTest.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnTest.Location = new Point(16, 304);
            btnTest.Name = "btnTest";
            btnTest.Size = new Size(120, 28);
            btnTest.TabIndex = 14;
            btnTest.Text = "Test Connection";
            btnTest.UseVisualStyleBackColor = true;
            btnTest.Click += btnTest_Click;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSave.Location = new Point(294, 304);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(80, 28);
            btnSave.TabIndex = 15;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(380, 304);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(80, 28);
            btnCancel.TabIndex = 16;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // ConnectionSettingsForm
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(476, 346);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(btnTest);
            Controls.Add(lblConfigPath);
            Controls.Add(lblStatus);
            Controls.Add(chkTrustCert);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(txtUserId);
            Controls.Add(lblUserId);
            Controls.Add(chkWindowsAuth);
            Controls.Add(txtTableName);
            Controls.Add(lblTableName);
            Controls.Add(txtDatabase);
            Controls.Add(lblDatabase);
            Controls.Add(txtServer);
            Controls.Add(lblServer);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = true;
            MinimumSize = new Size(460, 385);
            Name = "ConnectionSettingsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Database Connection Settings";
            Load += ConnectionSettingsForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblServer;
        private TextBox txtServer;
        private Label lblDatabase;
        private TextBox txtDatabase;
        private Label lblTableName;
        private TextBox txtTableName;
        private CheckBox chkWindowsAuth;
        private Label lblUserId;
        private TextBox txtUserId;
        private Label lblPassword;
        private TextBox txtPassword;
        private CheckBox chkTrustCert;
        private Button btnTest;
        private Button btnSave;
        private Button btnCancel;
        private Label lblStatus;
        private Label lblConfigPath;
    }
}
