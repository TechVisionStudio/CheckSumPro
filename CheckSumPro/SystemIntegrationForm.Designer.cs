namespace CheckSumPro
{
    partial class SystemIntegrationForm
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
            chkStartWithWindows = new CheckBox();
            chkExplorerScan = new CheckBox();
            chkExplorerVerify = new CheckBox();
            lblNote = new Label();
            lblExePath = new Label();
            btnApply = new Button();
            btnClose = new Button();
            SuspendLayout();
            // 
            // chkStartWithWindows
            // 
            chkStartWithWindows.AutoSize = true;
            chkStartWithWindows.Font = new Font("Segoe UI", 9.5F);
            chkStartWithWindows.Location = new Point(22, 24);
            chkStartWithWindows.Name = "chkStartWithWindows";
            chkStartWithWindows.Size = new Size(288, 21);
            chkStartWithWindows.TabIndex = 0;
            chkStartWithWindows.Text = "Start with Windows (minimized to system tray)";
            chkStartWithWindows.UseVisualStyleBackColor = true;
            // 
            // chkExplorerScan
            // 
            chkExplorerScan.AutoSize = true;
            chkExplorerScan.Font = new Font("Segoe UI", 9.5F);
            chkExplorerScan.Location = new Point(22, 62);
            chkExplorerScan.Name = "chkExplorerScan";
            chkExplorerScan.Size = new Size(340, 21);
            chkExplorerScan.TabIndex = 1;
            chkExplorerScan.Text = "Add \"Scan with CheckSum Pro\" to folder right-click menu";
            chkExplorerScan.UseVisualStyleBackColor = true;
            // 
            // chkExplorerVerify
            // 
            chkExplorerVerify.AutoSize = true;
            chkExplorerVerify.Font = new Font("Segoe UI", 9.5F);
            chkExplorerVerify.Location = new Point(22, 100);
            chkExplorerVerify.Name = "chkExplorerVerify";
            chkExplorerVerify.Size = new Size(364, 21);
            chkExplorerVerify.TabIndex = 2;
            chkExplorerVerify.Text = "Add \"Verify Hash with CheckSum Pro\" to file right-click menu";
            chkExplorerVerify.UseVisualStyleBackColor = true;
            // 
            // lblNote
            // 
            lblNote.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblNote.ForeColor = SystemColors.ControlDarkDark;
            lblNote.Location = new Point(22, 138);
            lblNote.Name = "lblNote";
            lblNote.Size = new Size(440, 38);
            lblNote.TabIndex = 3;
            lblNote.Text = "All entries are registered under HKCU (current user only — no Administrator rights required) and can be disabled here anytime.";
            // 
            // lblExePath
            // 
            lblExePath.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblExePath.AutoEllipsis = true;
            lblExePath.ForeColor = SystemColors.GrayText;
            lblExePath.Location = new Point(22, 184);
            lblExePath.Name = "lblExePath";
            lblExePath.Size = new Size(440, 18);
            lblExePath.TabIndex = 4;
            // 
            // btnApply
            // 
            btnApply.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnApply.Location = new Point(276, 218);
            btnApply.Name = "btnApply";
            btnApply.Size = new Size(92, 28);
            btnApply.TabIndex = 5;
            btnApply.Text = "Apply";
            btnApply.UseVisualStyleBackColor = true;
            btnApply.Click += btnApply_Click;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClose.Location = new Point(374, 218);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(88, 28);
            btnClose.TabIndex = 6;
            btnClose.Text = "Cancel";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // SystemIntegrationForm
            // 
            AcceptButton = btnApply;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnClose;
            ClientSize = new Size(484, 260);
            Controls.Add(btnClose);
            Controls.Add(btnApply);
            Controls.Add(lblExePath);
            Controls.Add(lblNote);
            Controls.Add(chkExplorerVerify);
            Controls.Add(chkExplorerScan);
            Controls.Add(chkStartWithWindows);
            MinimumSize = new Size(460, 290);
            Name = "SystemIntegrationForm";
            Text = "Windows Integration Settings";
            Load += SystemIntegrationForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox chkStartWithWindows;
        private CheckBox chkExplorerScan;
        private CheckBox chkExplorerVerify;
        private Label lblNote;
        private Label lblExePath;
        private Button btnApply;
        private Button btnClose;
    }
}
