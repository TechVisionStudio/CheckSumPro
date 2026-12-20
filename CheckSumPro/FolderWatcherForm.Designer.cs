namespace CheckSumPro
{
    partial class FolderWatcherForm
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
            lblState = new Label();
            btnClearLog = new Button();
            btnStartStop = new Button();
            chkAutoStart = new CheckBox();
            txtExclude = new TextBox();
            lblExclude = new Label();
            btnRemoveFolder = new Button();
            btnAddFolder = new Button();
            lstFolders = new ListBox();
            lblFolders = new Label();
            dgvEvents = new DataGridView();
            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEvents).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.Controls.Add(lblState);
            pnlTop.Controls.Add(btnClearLog);
            pnlTop.Controls.Add(btnStartStop);
            pnlTop.Controls.Add(chkAutoStart);
            pnlTop.Controls.Add(txtExclude);
            pnlTop.Controls.Add(lblExclude);
            pnlTop.Controls.Add(btnRemoveFolder);
            pnlTop.Controls.Add(btnAddFolder);
            pnlTop.Controls.Add(lstFolders);
            pnlTop.Controls.Add(lblFolders);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1064, 198);
            pnlTop.TabIndex = 0;
            // 
            // lblFolders
            // 
            lblFolders.AutoSize = true;
            lblFolders.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFolders.Location = new Point(12, 10);
            lblFolders.Name = "lblFolders";
            lblFolders.Size = new Size(101, 15);
            lblFolders.TabIndex = 0;
            lblFolders.Text = "Watched Folders:";
            // 
            // lstFolders
            // 
            lstFolders.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lstFolders.FormattingEnabled = true;
            lstFolders.Location = new Point(12, 30);
            lstFolders.Name = "lstFolders";
            lstFolders.Size = new Size(920, 79);
            lstFolders.TabIndex = 1;
            // 
            // btnAddFolder
            // 
            btnAddFolder.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddFolder.Location = new Point(940, 30);
            btnAddFolder.Name = "btnAddFolder";
            btnAddFolder.Size = new Size(112, 28);
            btnAddFolder.TabIndex = 2;
            btnAddFolder.Text = "Add Folder...";
            btnAddFolder.UseVisualStyleBackColor = true;
            btnAddFolder.Click += btnAddFolder_Click;
            // 
            // btnRemoveFolder
            // 
            btnRemoveFolder.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRemoveFolder.Location = new Point(940, 64);
            btnRemoveFolder.Name = "btnRemoveFolder";
            btnRemoveFolder.Size = new Size(112, 28);
            btnRemoveFolder.TabIndex = 3;
            btnRemoveFolder.Text = "Remove";
            btnRemoveFolder.UseVisualStyleBackColor = true;
            btnRemoveFolder.Click += btnRemoveFolder_Click;
            // 
            // lblExclude
            // 
            lblExclude.AutoSize = true;
            lblExclude.Location = new Point(12, 120);
            lblExclude.Name = "lblExclude";
            lblExclude.Size = new Size(50, 15);
            lblExclude.TabIndex = 4;
            lblExclude.Text = "Exclude:";
            // 
            // txtExclude
            // 
            txtExclude.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtExclude.Location = new Point(68, 117);
            txtExclude.Name = "txtExclude";
            txtExclude.Size = new Size(710, 23);
            txtExclude.TabIndex = 5;
            // 
            // chkAutoStart
            // 
            chkAutoStart.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            chkAutoStart.AutoSize = true;
            chkAutoStart.Location = new Point(792, 119);
            chkAutoStart.Name = "chkAutoStart";
            chkAutoStart.Size = new Size(216, 19);
            chkAutoStart.TabIndex = 6;
            chkAutoStart.Text = "Auto-start watching on app launch";
            chkAutoStart.UseVisualStyleBackColor = true;
            chkAutoStart.CheckedChanged += chkAutoStart_CheckedChanged;
            // 
            // btnStartStop
            // 
            btnStartStop.Location = new Point(12, 152);
            btnStartStop.Name = "btnStartStop";
            btnStartStop.Size = new Size(130, 30);
            btnStartStop.TabIndex = 7;
            btnStartStop.Text = "Start Watching";
            btnStartStop.UseVisualStyleBackColor = true;
            btnStartStop.Click += btnStartStop_Click;
            // 
            // btnClearLog
            // 
            btnClearLog.Location = new Point(148, 152);
            btnClearLog.Name = "btnClearLog";
            btnClearLog.Size = new Size(98, 30);
            btnClearLog.TabIndex = 8;
            btnClearLog.Text = "Clear Log";
            btnClearLog.UseVisualStyleBackColor = true;
            btnClearLog.Click += btnClearLog_Click;
            // 
            // lblState
            // 
            lblState.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblState.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblState.Location = new Point(260, 158);
            lblState.Name = "lblState";
            lblState.Size = new Size(792, 20);
            lblState.TabIndex = 9;
            lblState.Text = "Stopped.";
            // 
            // dgvEvents
            // 
            dgvEvents.AllowUserToAddRows = false;
            dgvEvents.AllowUserToDeleteRows = false;
            dgvEvents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEvents.Dock = DockStyle.Fill;
            dgvEvents.Location = new Point(0, 198);
            dgvEvents.Name = "dgvEvents";
            dgvEvents.ReadOnly = true;
            dgvEvents.RowHeadersVisible = false;
            dgvEvents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEvents.Size = new Size(1064, 412);
            dgvEvents.TabIndex = 1;
            dgvEvents.CellFormatting += dgvEvents_CellFormatting;
            // 
            // FolderWatcherForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1064, 610);
            Controls.Add(dgvEvents);
            Controls.Add(pnlTop);
            MinimumSize = new Size(780, 440);
            Name = "FolderWatcherForm";
            Text = "Live Folder Watcher (Real-Time Tray Alerts)";
            FormClosing += FolderWatcherForm_FormClosing;
            Load += FolderWatcherForm_Load;
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEvents).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop;
        private Label lblFolders;
        private ListBox lstFolders;
        private Button btnAddFolder;
        private Button btnRemoveFolder;
        private Label lblExclude;
        private TextBox txtExclude;
        private CheckBox chkAutoStart;
        private Button btnStartStop;
        private Button btnClearLog;
        private Label lblState;
        private DataGridView dgvEvents;
    }
}
