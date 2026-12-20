namespace CheckSumPro
{
    partial class MainMdiForm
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
            components = new System.ComponentModel.Container();
            menuStrip = new MenuStrip();
            mnuFile = new ToolStripMenuItem();
            mnuDashboard = new ToolStripMenuItem();
            mnuGenerateHash = new ToolStripMenuItem();
            mnuScanHistory = new ToolStripMenuItem();
            mnuDbSettings = new ToolStripMenuItem();
            mnuFileSeparator = new ToolStripSeparator();
            mnuExit = new ToolStripMenuItem();
            mnuTools = new ToolStripMenuItem();
            mnuCompareFolders = new ToolStripMenuItem();
            mnuFolderWatcher = new ToolStripMenuItem();
            mnuDuplicateFinder = new ToolStripMenuItem();
            mnuQuickVerifier = new ToolStripMenuItem();
            mnuToolsSeparator = new ToolStripSeparator();
            mnuIntegration = new ToolStripMenuItem();
            mnuWindow = new ToolStripMenuItem();
            mnuCascade = new ToolStripMenuItem();
            mnuTileHorizontal = new ToolStripMenuItem();
            mnuTileVertical = new ToolStripMenuItem();
            mnuWindowSeparator = new ToolStripSeparator();
            mnuCloseActive = new ToolStripMenuItem();
            mnuCloseAll = new ToolStripMenuItem();
            mnuHelp = new ToolStripMenuItem();
            mnuGuide = new ToolStripMenuItem();
            mnuHelpSeparator = new ToolStripSeparator();
            mnuAbout = new ToolStripMenuItem();
            statusStrip = new StatusStrip();
            lblStatusDb = new ToolStripStatusLabel();
            lblStatusCreditPrefix = new ToolStripStatusLabel();
            lblStatusCreditLink = new ToolStripStatusLabel();
            trayMenu = new ContextMenuStrip(components);
            trayOpen = new ToolStripMenuItem();
            traySeparator1 = new ToolStripSeparator();
            trayGenerateHash = new ToolStripMenuItem();
            trayScanHistory = new ToolStripMenuItem();
            trayCompareFolders = new ToolStripMenuItem();
            trayFolderWatcher = new ToolStripMenuItem();
            trayDuplicateFinder = new ToolStripMenuItem();
            trayQuickVerifier = new ToolStripMenuItem();
            trayGuide = new ToolStripMenuItem();
            traySeparator2 = new ToolStripSeparator();
            trayExit = new ToolStripMenuItem();
            notifyIcon = new NotifyIcon(components);
            menuStrip.SuspendLayout();
            statusStrip.SuspendLayout();
            trayMenu.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.Items.AddRange(new ToolStripItem[] { mnuFile, mnuTools, mnuWindow, mnuHelp });
            menuStrip.Location = new Point(0, 0);
            menuStrip.MdiWindowListItem = mnuWindow;
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(1264, 24);
            menuStrip.TabIndex = 0;
            // 
            // mnuFile
            // 
            mnuFile.DropDownItems.AddRange(new ToolStripItem[] { mnuDashboard, mnuGenerateHash, mnuScanHistory, mnuDbSettings, mnuFileSeparator, mnuExit });
            mnuFile.Name = "mnuFile";
            mnuFile.Size = new Size(37, 20);
            mnuFile.Text = "&File";
            // 
            // mnuDashboard
            // 
            mnuDashboard.Name = "mnuDashboard";
            mnuDashboard.ShortcutKeys = Keys.Control | Keys.Shift | Keys.D;
            mnuDashboard.Size = new Size(224, 22);
            mnuDashboard.Text = "Dash&board";
            mnuDashboard.Click += mnuDashboard_Click;
            // 
            // mnuGenerateHash
            // 
            mnuGenerateHash.Name = "mnuGenerateHash";
            mnuGenerateHash.ShortcutKeys = Keys.Control | Keys.G;
            mnuGenerateHash.Size = new Size(224, 22);
            mnuGenerateHash.Text = "&Generate Hashes";
            mnuGenerateHash.Click += mnuGenerateHash_Click;
            // 
            // mnuScanHistory
            // 
            mnuScanHistory.Name = "mnuScanHistory";
            mnuScanHistory.ShortcutKeys = Keys.Control | Keys.H;
            mnuScanHistory.Size = new Size(224, 22);
            mnuScanHistory.Text = "Scan &History && Report";
            mnuScanHistory.Click += mnuScanHistory_Click;
            // 
            // mnuDbSettings
            // 
            mnuDbSettings.Name = "mnuDbSettings";
            mnuDbSettings.ShortcutKeys = Keys.Control | Keys.D;
            mnuDbSettings.Size = new Size(224, 22);
            mnuDbSettings.Text = "&Database Settings";
            mnuDbSettings.Click += mnuDbSettings_Click;
            // 
            // mnuFileSeparator
            // 
            mnuFileSeparator.Name = "mnuFileSeparator";
            mnuFileSeparator.Size = new Size(221, 6);
            // 
            // mnuExit
            // 
            mnuExit.Name = "mnuExit";
            mnuExit.Size = new Size(224, 22);
            mnuExit.Text = "E&xit";
            mnuExit.Click += mnuExit_Click;
            // 
            // mnuTools
            // 
            mnuTools.DropDownItems.AddRange(new ToolStripItem[] { mnuCompareFolders, mnuFolderWatcher, mnuDuplicateFinder, mnuQuickVerifier, mnuToolsSeparator, mnuIntegration });
            mnuTools.Name = "mnuTools";
            mnuTools.Size = new Size(46, 20);
            mnuTools.Text = "&Tools";
            // 
            // mnuCompareFolders
            // 
            mnuCompareFolders.Name = "mnuCompareFolders";
            mnuCompareFolders.ShortcutKeys = Keys.Control | Keys.B;
            mnuCompareFolders.Size = new Size(242, 22);
            mnuCompareFolders.Text = "&Compare Two Folders";
            mnuCompareFolders.Click += mnuCompareFolders_Click;
            // 
            // mnuFolderWatcher
            // 
            mnuFolderWatcher.Name = "mnuFolderWatcher";
            mnuFolderWatcher.ShortcutKeys = Keys.Control | Keys.W;
            mnuFolderWatcher.Size = new Size(242, 22);
            mnuFolderWatcher.Text = "&Live Folder Watcher";
            mnuFolderWatcher.Click += mnuFolderWatcher_Click;
            // 
            // mnuDuplicateFinder
            // 
            mnuDuplicateFinder.Name = "mnuDuplicateFinder";
            mnuDuplicateFinder.ShortcutKeys = Keys.Control | Keys.U;
            mnuDuplicateFinder.Size = new Size(242, 22);
            mnuDuplicateFinder.Text = "&Duplicate File Finder";
            mnuDuplicateFinder.Click += mnuDuplicateFinder_Click;
            // 
            // mnuQuickVerifier
            // 
            mnuQuickVerifier.Name = "mnuQuickVerifier";
            mnuQuickVerifier.ShortcutKeys = Keys.Control | Keys.Q;
            mnuQuickVerifier.Size = new Size(242, 22);
            mnuQuickVerifier.Text = "&Quick Hash Verifier";
            mnuQuickVerifier.Click += mnuQuickVerifier_Click;
            // 
            // mnuToolsSeparator
            // 
            mnuToolsSeparator.Name = "mnuToolsSeparator";
            mnuToolsSeparator.Size = new Size(239, 6);
            // 
            // mnuIntegration
            // 
            mnuIntegration.Name = "mnuIntegration";
            mnuIntegration.Size = new Size(242, 22);
            mnuIntegration.Text = "&Windows Integration...";
            mnuIntegration.Click += mnuIntegration_Click;
            // 
            // mnuWindow
            // 
            mnuWindow.DropDownItems.AddRange(new ToolStripItem[] { mnuCascade, mnuTileHorizontal, mnuTileVertical, mnuWindowSeparator, mnuCloseActive, mnuCloseAll });
            mnuWindow.Name = "mnuWindow";
            mnuWindow.Size = new Size(63, 20);
            mnuWindow.Text = "&Window";
            // 
            // mnuCascade
            // 
            mnuCascade.Name = "mnuCascade";
            mnuCascade.Size = new Size(165, 22);
            mnuCascade.Text = "&Cascade";
            mnuCascade.Click += mnuCascade_Click;
            // 
            // mnuTileHorizontal
            // 
            mnuTileHorizontal.Name = "mnuTileHorizontal";
            mnuTileHorizontal.Size = new Size(165, 22);
            mnuTileHorizontal.Text = "Tile &Horizontally";
            mnuTileHorizontal.Click += mnuTileHorizontal_Click;
            // 
            // mnuTileVertical
            // 
            mnuTileVertical.Name = "mnuTileVertical";
            mnuTileVertical.Size = new Size(165, 22);
            mnuTileVertical.Text = "Tile &Vertically";
            mnuTileVertical.Click += mnuTileVertical_Click;
            // 
            // mnuWindowSeparator
            // 
            mnuWindowSeparator.Name = "mnuWindowSeparator";
            mnuWindowSeparator.Size = new Size(162, 6);
            // 
            // mnuCloseActive
            // 
            mnuCloseActive.Name = "mnuCloseActive";
            mnuCloseActive.Size = new Size(165, 22);
            mnuCloseActive.Text = "Close &Active";
            mnuCloseActive.Click += mnuCloseActive_Click;
            // 
            // mnuCloseAll
            // 
            mnuCloseAll.Name = "mnuCloseAll";
            mnuCloseAll.Size = new Size(165, 22);
            mnuCloseAll.Text = "Close A&ll";
            mnuCloseAll.Click += mnuCloseAll_Click;
            // 
            // mnuHelp
            // 
            mnuHelp.DropDownItems.AddRange(new ToolStripItem[] { mnuGuide, mnuHelpSeparator, mnuAbout });
            mnuHelp.Name = "mnuHelp";
            mnuHelp.Size = new Size(44, 20);
            mnuHelp.Text = "&Help";
            // 
            // mnuGuide
            // 
            mnuGuide.Name = "mnuGuide";
            mnuGuide.ShortcutKeys = Keys.F1;
            mnuGuide.Size = new Size(210, 22);
            mnuGuide.Text = "&User Guide && How-To";
            mnuGuide.Click += mnuGuide_Click;
            // 
            // mnuHelpSeparator
            // 
            mnuHelpSeparator.Name = "mnuHelpSeparator";
            mnuHelpSeparator.Size = new Size(207, 6);
            // 
            // mnuAbout
            // 
            mnuAbout.Name = "mnuAbout";
            mnuAbout.Size = new Size(210, 22);
            mnuAbout.Text = "&About";
            mnuAbout.Click += mnuAbout_Click;
            // 
            // statusStrip
            // 
            statusStrip.Items.AddRange(new ToolStripItem[] { lblStatusDb, lblStatusCreditPrefix, lblStatusCreditLink });
            statusStrip.Location = new Point(0, 739);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(1264, 22);
            statusStrip.TabIndex = 1;
            // 
            // lblStatusDb
            // 
            lblStatusDb.Name = "lblStatusDb";
            lblStatusDb.Size = new Size(1024, 17);
            lblStatusDb.Spring = true;
            lblStatusDb.Text = "DB: Loading...";
            lblStatusDb.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblStatusCreditPrefix
            // 
            lblStatusCreditPrefix.ForeColor = SystemColors.ControlDarkDark;
            lblStatusCreditPrefix.Name = "lblStatusCreditPrefix";
            lblStatusCreditPrefix.Size = new Size(134, 17);
            lblStatusCreditPrefix.Text = "Developed by Hiren Patel |";
            // 
            // lblStatusCreditLink
            // 
            lblStatusCreditLink.IsLink = true;
            lblStatusCreditLink.LinkBehavior = LinkBehavior.HoverUnderline;
            lblStatusCreditLink.Name = "lblStatusCreditLink";
            lblStatusCreditLink.Size = new Size(101, 17);
            lblStatusCreditLink.Text = "Tech Vision Studio";
            lblStatusCreditLink.ToolTipText = "https://techvisionstudio.in/";
            lblStatusCreditLink.Click += lblStatusCredit_Click;
            // 
            // trayMenu
            // 
            trayMenu.Items.AddRange(new ToolStripItem[] { trayOpen, traySeparator1, trayGenerateHash, trayScanHistory, trayCompareFolders, trayFolderWatcher, trayDuplicateFinder, trayQuickVerifier, trayGuide, traySeparator2, trayExit });
            trayMenu.Name = "trayMenu";
            trayMenu.Size = new Size(216, 196);
            // 
            // trayOpen
            // 
            trayOpen.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            trayOpen.Name = "trayOpen";
            trayOpen.Size = new Size(215, 22);
            trayOpen.Text = "Open";
            trayOpen.Click += trayOpen_Click;
            // 
            // traySeparator1
            // 
            traySeparator1.Name = "traySeparator1";
            traySeparator1.Size = new Size(212, 6);
            // 
            // trayGenerateHash
            // 
            trayGenerateHash.Name = "trayGenerateHash";
            trayGenerateHash.Size = new Size(215, 22);
            trayGenerateHash.Text = "Generate Hashes";
            trayGenerateHash.Click += trayGenerateHash_Click;
            // 
            // trayScanHistory
            // 
            trayScanHistory.Name = "trayScanHistory";
            trayScanHistory.Size = new Size(215, 22);
            trayScanHistory.Text = "Scan History && Report";
            trayScanHistory.Click += trayScanHistory_Click;
            // 
            // trayCompareFolders
            // 
            trayCompareFolders.Name = "trayCompareFolders";
            trayCompareFolders.Size = new Size(215, 22);
            trayCompareFolders.Text = "Compare Two Folders";
            trayCompareFolders.Click += trayCompareFolders_Click;
            // 
            // trayFolderWatcher
            // 
            trayFolderWatcher.Name = "trayFolderWatcher";
            trayFolderWatcher.Size = new Size(215, 22);
            trayFolderWatcher.Text = "Live Folder Watcher";
            trayFolderWatcher.Click += trayFolderWatcher_Click;
            // 
            // trayDuplicateFinder
            // 
            trayDuplicateFinder.Name = "trayDuplicateFinder";
            trayDuplicateFinder.Size = new Size(215, 22);
            trayDuplicateFinder.Text = "Duplicate File Finder";
            trayDuplicateFinder.Click += trayDuplicateFinder_Click;
            // 
            // trayQuickVerifier
            // 
            trayQuickVerifier.Name = "trayQuickVerifier";
            trayQuickVerifier.Size = new Size(215, 22);
            trayQuickVerifier.Text = "Quick Hash Verifier";
            trayQuickVerifier.Click += trayQuickVerifier_Click;
            // 
            // trayGuide
            // 
            trayGuide.Name = "trayGuide";
            trayGuide.Size = new Size(215, 22);
            trayGuide.Text = "User Guide && How-To";
            trayGuide.Click += trayGuide_Click;
            // 
            // traySeparator2
            // 
            traySeparator2.Name = "traySeparator2";
            traySeparator2.Size = new Size(212, 6);
            // 
            // trayExit
            // 
            trayExit.Name = "trayExit";
            trayExit.Size = new Size(215, 22);
            trayExit.Text = "Exit";
            trayExit.Click += trayExit_Click;
            // 
            // notifyIcon
            // 
            notifyIcon.ContextMenuStrip = trayMenu;
            notifyIcon.Text = "CheckSum Pro";
            notifyIcon.Visible = true;
            notifyIcon.DoubleClick += notifyIcon_DoubleClick;
            // 
            // MainMdiForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1264, 761);
            Controls.Add(statusStrip);
            Controls.Add(menuStrip);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip;
            MinimumSize = new Size(900, 560);
            Name = "MainMdiForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CheckSum Pro — File Integrity & Hash Suite";
            WindowState = FormWindowState.Maximized;
            FormClosing += MainMdiForm_FormClosing;
            Load += MainMdiForm_Load;
            Resize += MainMdiForm_Resize;
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            trayMenu.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip;
        private ToolStripMenuItem mnuFile;
        private ToolStripMenuItem mnuDashboard;
        private ToolStripMenuItem mnuGenerateHash;
        private ToolStripMenuItem mnuScanHistory;
        private ToolStripMenuItem mnuDbSettings;
        private ToolStripSeparator mnuFileSeparator;
        private ToolStripMenuItem mnuExit;
        private ToolStripMenuItem mnuTools;
        private ToolStripMenuItem mnuCompareFolders;
        private ToolStripMenuItem mnuFolderWatcher;
        private ToolStripMenuItem mnuDuplicateFinder;
        private ToolStripMenuItem mnuQuickVerifier;
        private ToolStripSeparator mnuToolsSeparator;
        private ToolStripMenuItem mnuIntegration;
        private ToolStripMenuItem mnuWindow;
        private ToolStripMenuItem mnuCascade;
        private ToolStripMenuItem mnuTileHorizontal;
        private ToolStripMenuItem mnuTileVertical;
        private ToolStripSeparator mnuWindowSeparator;
        private ToolStripMenuItem mnuCloseActive;
        private ToolStripMenuItem mnuCloseAll;
        private ToolStripMenuItem mnuHelp;
        private ToolStripMenuItem mnuGuide;
        private ToolStripSeparator mnuHelpSeparator;
        private ToolStripMenuItem mnuAbout;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblStatusDb;
        private ToolStripStatusLabel lblStatusCreditPrefix;
        private ToolStripStatusLabel lblStatusCreditLink;
        private NotifyIcon notifyIcon;
        private ContextMenuStrip trayMenu;
        private ToolStripMenuItem trayOpen;
        private ToolStripSeparator traySeparator1;
        private ToolStripMenuItem trayGenerateHash;
        private ToolStripMenuItem trayScanHistory;
        private ToolStripMenuItem trayCompareFolders;
        private ToolStripMenuItem trayFolderWatcher;
        private ToolStripMenuItem trayDuplicateFinder;
        private ToolStripMenuItem trayQuickVerifier;
        private ToolStripMenuItem trayGuide;
        private ToolStripSeparator traySeparator2;
        private ToolStripMenuItem trayExit;
    }
}
