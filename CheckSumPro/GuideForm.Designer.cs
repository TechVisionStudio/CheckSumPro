namespace CheckSumPro
{
    partial class GuideForm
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
            tabControl = new TabControl();
            tabOverview = new TabPage();
            rtbOverview = new RichTextBox();
            tabHowTo = new TabPage();
            rtbHowTo = new RichTextBox();
            tabCli = new TabPage();
            rtbCli = new RichTextBox();
            tabDatabase = new TabPage();
            rtbDatabase = new RichTextBox();
            pnlBottom = new Panel();
            btnOpenWebsite = new Button();
            btnClose = new Button();
            tabControl.SuspendLayout();
            tabOverview.SuspendLayout();
            tabHowTo.SuspendLayout();
            tabCli.SuspendLayout();
            tabDatabase.SuspendLayout();
            pnlBottom.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl
            // 
            tabControl.Controls.Add(tabOverview);
            tabControl.Controls.Add(tabHowTo);
            tabControl.Controls.Add(tabCli);
            tabControl.Controls.Add(tabDatabase);
            tabControl.Dock = DockStyle.Fill;
            tabControl.Font = new Font("Segoe UI", 9.5F);
            tabControl.Location = new Point(0, 0);
            tabControl.Name = "tabControl";
            tabControl.Padding = new Point(12, 6);
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(920, 560);
            tabControl.TabIndex = 0;
            // 
            // tabOverview
            // 
            tabOverview.Controls.Add(rtbOverview);
            tabOverview.Location = new Point(4, 30);
            tabOverview.Name = "tabOverview";
            tabOverview.Padding = new Padding(8);
            tabOverview.Size = new Size(912, 526);
            tabOverview.TabIndex = 0;
            tabOverview.Text = "Overview && Info";
            tabOverview.UseVisualStyleBackColor = true;
            // 
            // rtbOverview
            // 
            rtbOverview.BackColor = Color.White;
            rtbOverview.BorderStyle = BorderStyle.None;
            rtbOverview.Dock = DockStyle.Fill;
            rtbOverview.Location = new Point(8, 8);
            rtbOverview.Name = "rtbOverview";
            rtbOverview.ReadOnly = true;
            rtbOverview.Size = new Size(896, 510);
            rtbOverview.TabIndex = 0;
            rtbOverview.Text = "";
            // 
            // tabHowTo
            // 
            tabHowTo.Controls.Add(rtbHowTo);
            tabHowTo.Location = new Point(4, 30);
            tabHowTo.Name = "tabHowTo";
            tabHowTo.Padding = new Padding(8);
            tabHowTo.Size = new Size(912, 526);
            tabHowTo.TabIndex = 1;
            tabHowTo.Text = "How-To Guide";
            tabHowTo.UseVisualStyleBackColor = true;
            // 
            // rtbHowTo
            // 
            rtbHowTo.BackColor = Color.White;
            rtbHowTo.BorderStyle = BorderStyle.None;
            rtbHowTo.Dock = DockStyle.Fill;
            rtbHowTo.Location = new Point(8, 8);
            rtbHowTo.Name = "rtbHowTo";
            rtbHowTo.ReadOnly = true;
            rtbHowTo.Size = new Size(896, 510);
            rtbHowTo.TabIndex = 0;
            rtbHowTo.Text = "";
            // 
            // tabCli
            // 
            tabCli.Controls.Add(rtbCli);
            tabCli.Location = new Point(4, 30);
            tabCli.Name = "tabCli";
            tabCli.Padding = new Padding(8);
            tabCli.Size = new Size(912, 526);
            tabCli.TabIndex = 2;
            tabCli.Text = "CLI && Scheduling";
            tabCli.UseVisualStyleBackColor = true;
            // 
            // rtbCli
            // 
            rtbCli.BackColor = Color.White;
            rtbCli.BorderStyle = BorderStyle.None;
            rtbCli.Dock = DockStyle.Fill;
            rtbCli.Location = new Point(8, 8);
            rtbCli.Name = "rtbCli";
            rtbCli.ReadOnly = true;
            rtbCli.Size = new Size(896, 510);
            rtbCli.TabIndex = 0;
            rtbCli.Text = "";
            // 
            // tabDatabase
            // 
            tabDatabase.Controls.Add(rtbDatabase);
            tabDatabase.Location = new Point(4, 30);
            tabDatabase.Name = "tabDatabase";
            tabDatabase.Padding = new Padding(8);
            tabDatabase.Size = new Size(912, 526);
            tabDatabase.TabIndex = 3;
            tabDatabase.Text = "Database && Troubleshooting";
            tabDatabase.UseVisualStyleBackColor = true;
            // 
            // rtbDatabase
            // 
            rtbDatabase.BackColor = Color.White;
            rtbDatabase.BorderStyle = BorderStyle.None;
            rtbDatabase.Dock = DockStyle.Fill;
            rtbDatabase.Location = new Point(8, 8);
            rtbDatabase.Name = "rtbDatabase";
            rtbDatabase.ReadOnly = true;
            rtbDatabase.Size = new Size(896, 510);
            rtbDatabase.TabIndex = 0;
            rtbDatabase.Text = "";
            // 
            // pnlBottom
            // 
            pnlBottom.Controls.Add(btnOpenWebsite);
            pnlBottom.Controls.Add(btnClose);
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Location = new Point(0, 560);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Size = new Size(920, 44);
            pnlBottom.TabIndex = 1;
            // 
            // btnOpenWebsite
            // 
            btnOpenWebsite.Location = new Point(12, 8);
            btnOpenWebsite.Name = "btnOpenWebsite";
            btnOpenWebsite.Size = new Size(210, 28);
            btnOpenWebsite.TabIndex = 0;
            btnOpenWebsite.Text = "Visit Tech Vision Studio Website";
            btnOpenWebsite.UseVisualStyleBackColor = true;
            btnOpenWebsite.Click += btnOpenWebsite_Click;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.Location = new Point(820, 8);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(88, 28);
            btnClose.TabIndex = 1;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // GuideForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnClose;
            ClientSize = new Size(920, 604);
            Controls.Add(tabControl);
            Controls.Add(pnlBottom);
            MinimumSize = new Size(700, 460);
            Name = "GuideForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "User Guide & How-To — CheckSum Pro";
            Load += GuideForm_Load;
            tabControl.ResumeLayout(false);
            tabOverview.ResumeLayout(false);
            tabHowTo.ResumeLayout(false);
            tabCli.ResumeLayout(false);
            tabDatabase.ResumeLayout(false);
            pnlBottom.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl;
        private TabPage tabOverview;
        private RichTextBox rtbOverview;
        private TabPage tabHowTo;
        private RichTextBox rtbHowTo;
        private TabPage tabCli;
        private RichTextBox rtbCli;
        private TabPage tabDatabase;
        private RichTextBox rtbDatabase;
        private Panel pnlBottom;
        private Button btnOpenWebsite;
        private Button btnClose;
    }
}
