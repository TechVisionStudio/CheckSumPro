using CheckSumPro.Services;

namespace CheckSumPro
{
    public partial class SystemIntegrationForm : Form
    {
        public SystemIntegrationForm()
        {
            InitializeComponent();
            Icon = AppIcons.Integration;
        }

        private void SystemIntegrationForm_Load(object sender, EventArgs e)
        {
            try
            {
                chkStartWithWindows.Checked = WindowsIntegrationService.IsStartWithWindowsEnabled();
                chkExplorerScan.Checked = WindowsIntegrationService.IsExplorerScanMenuEnabled();
                chkExplorerVerify.Checked = WindowsIntegrationService.IsExplorerVerifyMenuEnabled();
                lblExePath.Text = $"Executable: {Application.ExecutablePath}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Could not read Windows settings:\n\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            try
            {
                WindowsIntegrationService.SetStartWithWindows(chkStartWithWindows.Checked);
                WindowsIntegrationService.SetExplorerScanMenu(chkExplorerScan.Checked);
                WindowsIntegrationService.SetExplorerVerifyMenu(chkExplorerVerify.Checked);

                MessageBox.Show(this,
                    "Windows integration settings updated (current user — no Administrator rights required).",
                    "Settings Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Could not update Windows settings:\n\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e) => Close();
    }
}
