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
            lblStackOverflow = new Label();
            lnkStackOverflow = new LinkLabel();
            lblLinkedIn = new Label();
            lnkLinkedIn = new LinkLabel();
            lblGitHubOrg = new Label();
            lnkGitHubOrg = new LinkLabel();
            lblGitHubPersonal = new Label();
            lnkGitHubPersonal = new LinkLabel();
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
            lblAppName.Size = new Size(146, 25);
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
            lblDescription.Size = new Size(444, 38);
            lblDescription.TabIndex = 3;
            lblDescription.Text = "Recursive file integrity hashing tool with SQL Server history tracking, scan comparison, duplicate detection, and multi-algorithm verification.";
            // 
            // grpDeveloper
            // 
            grpDeveloper.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpDeveloper.Controls.Add(lblStackOverflow);
            grpDeveloper.Controls.Add(lnkStackOverflow);
            grpDeveloper.Controls.Add(lblLinkedIn);
            grpDeveloper.Controls.Add(lnkLinkedIn);
            grpDeveloper.Controls.Add(lblGitHubOrg);
            grpDeveloper.Controls.Add(lnkGitHubOrg);
            grpDeveloper.Controls.Add(lblGitHubPersonal);
            grpDeveloper.Controls.Add(lnkGitHubPersonal);
            grpDeveloper.Controls.Add(lblWebsiteUrl);
            grpDeveloper.Controls.Add(lblTagline);
            grpDeveloper.Controls.Add(lnkCompany);
            grpDeveloper.Controls.Add(lblDeveloperName);
            grpDeveloper.Location = new Point(22, 134);
            grpDeveloper.Name = "grpDeveloper";
            grpDeveloper.Size = new Size(444, 224);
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
            // lblGitHubPersonal
            // 
            lblGitHubPersonal.AutoSize = true;
            lblGitHubPersonal.Location = new Point(16, 120);
            lblGitHubPersonal.Name = "lblGitHubPersonal";
            lblGitHubPersonal.Size = new Size(92, 15);
            lblGitHubPersonal.TabIndex = 4;
            lblGitHubPersonal.Text = "GitHub (Dev):";
            // 
            // lnkGitHubPersonal
            // 
            lnkGitHubPersonal.AutoSize = true;
            lnkGitHubPersonal.Location = new Point(116, 120);
            lnkGitHubPersonal.Name = "lnkGitHubPersonal";
            lnkGitHubPersonal.Size = new Size(165, 15);
            lnkGitHubPersonal.TabIndex = 5;
            lnkGitHubPersonal.TabStop = true;
            lnkGitHubPersonal.Text = "https://github.com/HirenPatelhv";
            lnkGitHubPersonal.LinkClicked += lnkGitHubPersonal_LinkClicked;
            // 
            // lblGitHubOrg
            // 
            lblGitHubOrg.AutoSize = true;
            lblGitHubOrg.Location = new Point(16, 144);
            lblGitHubOrg.Name = "lblGitHubOrg";
            lblGitHubOrg.Size = new Size(92, 15);
            lblGitHubOrg.TabIndex = 6;
            lblGitHubOrg.Text = "GitHub (Studio):";
            // 
            // lnkGitHubOrg
            // 
            lnkGitHubOrg.AutoSize = true;
            lnkGitHubOrg.Location = new Point(116, 144);
            lnkGitHubOrg.Name = "lnkGitHubOrg";
            lnkGitHubOrg.Size = new Size(190, 15);
            lnkGitHubOrg.TabIndex = 7;
            lnkGitHubOrg.TabStop = true;
            lnkGitHubOrg.Text = "https://github.com/TechVisionStudio";
            lnkGitHubOrg.LinkClicked += lnkGitHubOrg_LinkClicked;
            // 
            // lblLinkedIn
            // 
            lblLinkedIn.AutoSize = true;
            lblLinkedIn.Location = new Point(16, 168);
            lblLinkedIn.Name = "lblLinkedIn";
            lblLinkedIn.Size = new Size(57, 15);
            lblLinkedIn.TabIndex = 8;
            lblLinkedIn.Text = "LinkedIn:";
            // 
            // lnkLinkedIn
            // 
            lnkLinkedIn.AutoSize = true;
            lnkLinkedIn.Location = new Point(116, 168);
            lnkLinkedIn.Name = "lnkLinkedIn";
            lnkLinkedIn.Size = new Size(218, 15);
            lnkLinkedIn.TabIndex = 9;
            lnkLinkedIn.TabStop = true;
            lnkLinkedIn.Text = "https://www.linkedin.com/in/hirenpatelhv";
            lnkLinkedIn.LinkClicked += lnkLinkedIn_LinkClicked;
            // 
            // lblStackOverflow
            // 
            lblStackOverflow.AutoSize = true;
            lblStackOverflow.Location = new Point(16, 192);
            lblStackOverflow.Name = "lblStackOverflow";
            lblStackOverflow.Size = new Size(88, 15);
            lblStackOverflow.TabIndex = 10;
            lblStackOverflow.Text = "Stack Overflow:";
            // 
            // lnkStackOverflow
            // 
            lnkStackOverflow.AutoSize = true;
            lnkStackOverflow.Location = new Point(116, 192);
            lnkStackOverflow.Name = "lnkStackOverflow";
            lnkStackOverflow.Size = new Size(236, 15);
            lnkStackOverflow.TabIndex = 11;
            lnkStackOverflow.TabStop = true;
            lnkStackOverflow.Text = "https://stackoverflow.com/users/hirenpatelhv";
            lnkStackOverflow.LinkClicked += lnkStackOverflow_LinkClicked;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClose.Location = new Point(378, 372);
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
            ClientSize = new Size(488, 416);
            Controls.Add(btnClose);
            Controls.Add(grpDeveloper);
            Controls.Add(lblDescription);
            Controls.Add(lblVersion);
            Controls.Add(lblAppName);
            Controls.Add(pbIcon);
            MinimumSize = new Size(480, 440);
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
        private Label lblGitHubPersonal;
        private LinkLabel lnkGitHubPersonal;
        private Label lblGitHubOrg;
        private LinkLabel lnkGitHubOrg;
        private Label lblLinkedIn;
        private LinkLabel lnkLinkedIn;
        private Label lblStackOverflow;
        private LinkLabel lnkStackOverflow;
        private Button btnClose;
    }
}
