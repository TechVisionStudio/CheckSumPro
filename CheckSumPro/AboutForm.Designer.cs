namespace CheckSumPro
{
    partial class AboutForm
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
            pbIcon = new PictureBox();
            lblAppName = new Label();
            lblVersion = new Label();
            lblDescription = new Label();
            grpDeveloper = new GroupBox();
            lblWebsiteUrl = new Label();
            lblTagline = new Label();
            lnkCompany = new LinkLabel();
            lblDeveloperName = new Label();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)pbIcon).BeginInit();
            grpDeveloper.SuspendLayout();
            SuspendLayout();
            // 
            // pbIcon
            // 
            pbIcon.Location = new Point(22, 22);
            pbIcon.Name = "pbIcon";
            pbIcon.Size = new Size(48, 48);
            pbIcon.SizeMode = PictureBoxSizeMode.StretchImage;
            pbIcon.TabIndex = 0;
            pbIcon.TabStop = false;
            // 
            // lblAppName
            // 
            lblAppName.AutoSize = true;
            lblAppName.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblAppName.Location = new Point(82, 20);
            lblAppName.Name = "lblAppName";
            lblAppName.Size = new Size(243, 25);
            lblAppName.TabIndex = 1;
            lblAppName.Text = "CheckSum Pro";
            // 
            // lblVersion
            // 
            lblVersion.AutoSize = true;
            lblVersion.ForeColor = SystemColors.ControlDarkDark;
            lblVersion.Location = new Point(84, 49);
            lblVersion.Name = "lblVersion";
            lblVersion.Size = new Size(73, 15);
            lblVersion.TabIndex = 2;
            lblVersion.Text = "Version 1.0.0";
            // 
            // lblDescription
            // 
            lblDescription.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblDescription.Location = new Point(22, 86);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(424, 38);
            lblDescription.TabIndex = 3;
            lblDescription.Text = "Recursive file integrity hashing tool with SQL Server history tracking, scan comparison, duplicate detection, and multi-algorithm verification.";
            // 
            // grpDeveloper
            // 
            grpDeveloper.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpDeveloper.Controls.Add(lblWebsiteUrl);
            grpDeveloper.Controls.Add(lblTagline);
            grpDeveloper.Controls.Add(lnkCompany);
            grpDeveloper.Controls.Add(lblDeveloperName);
            grpDeveloper.Location = new Point(22, 134);
            grpDeveloper.Name = "grpDeveloper";
            grpDeveloper.Size = new Size(424, 114);
            grpDeveloper.TabIndex = 4;
            grpDeveloper.TabStop = false;
            grpDeveloper.Text = "Developed By";
            // 
            // lblDeveloperName
            // 
            lblDeveloperName.AutoSize = true;
            lblDeveloperName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDeveloperName.Location = new Point(16, 25);
            lblDeveloperName.Name = "lblDeveloperName";
            lblDeveloperName.Size = new Size(85, 19);
            lblDeveloperName.TabIndex = 0;
            lblDeveloperName.Text = "Hiren Patel";
            // 
            // lnkCompany
            // 
            lnkCompany.AutoSize = true;
            lnkCompany.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lnkCompany.Location = new Point(16, 49);
            lnkCompany.Name = "lnkCompany";
            lnkCompany.Size = new Size(127, 17);
            lnkCompany.TabIndex = 1;
            lnkCompany.TabStop = true;
            lnkCompany.Text = "Tech Vision Studio";
            lnkCompany.LinkClicked += lnkCompany_LinkClicked;
            // 
            // lblTagline
            // 
            lblTagline.AutoSize = true;
            lblTagline.ForeColor = SystemColors.ControlDarkDark;
            lblTagline.Location = new Point(16, 70);
            lblTagline.Name = "lblTagline";
            lblTagline.Size = new Size(277, 15);
            lblTagline.TabIndex = 2;
            lblTagline.Text = "Web & Mobile App Development Company in Surat, India";
            // 
            // lblWebsiteUrl
            // 
            lblWebsiteUrl.AutoSize = true;
            lblWebsiteUrl.ForeColor = SystemColors.GrayText;
            lblWebsiteUrl.Location = new Point(16, 89);
            lblWebsiteUrl.Name = "lblWebsiteUrl";
            lblWebsiteUrl.Size = new Size(154, 15);
            lblWebsiteUrl.TabIndex = 3;
            lblWebsiteUrl.Text = "https://techvisionstudio.in/";
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClose.Location = new Point(358, 262);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(88, 28);
            btnClose.TabIndex = 5;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // AboutForm
            // 
            AcceptButton = btnClose;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnClose;
            ClientSize = new Size(468, 306);
            Controls.Add(btnClose);
            Controls.Add(grpDeveloper);
            Controls.Add(lblDescription);
            Controls.Add(lblVersion);
            Controls.Add(lblAppName);
            Controls.Add(pbIcon);
            MinimumSize = new Size(460, 320);
            Name = "AboutForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "About CheckSum Pro";
            Load += AboutForm_Load;
            ((System.ComponentModel.ISupportInitialize)pbIcon).EndInit();
            grpDeveloper.ResumeLayout(false);
            grpDeveloper.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbIcon;
        private Label lblAppName;
        private Label lblVersion;
        private Label lblDescription;
        private GroupBox grpDeveloper;
        private Label lblDeveloperName;
        private LinkLabel lnkCompany;
        private Label lblTagline;
        private Label lblWebsiteUrl;
        private Button btnClose;
    }
}
