using CheckSumPro.Configuration;
using CheckSumPro.Services;

namespace CheckSumPro
{
    public partial class ConnectionSettingsForm : Form
    {
        public DbConnectionSettings Settings { get; private set; }

        public ConnectionSettingsForm(DbConnectionSettings currentSettings)
        {
            InitializeComponent();
            Icon = AppIcons.DbSettings;
            Settings = new DbConnectionSettings
            {
                Server = currentSettings.Server,
                Database = currentSettings.Database,
                UseWindowsAuth = currentSettings.UseWindowsAuth,
                UserId = currentSettings.UserId,
                Password = currentSettings.Password,
                TrustServerCertificate = currentSettings.TrustServerCertificate,
                TableName = currentSettings.TableName
            };
        }

        private void ConnectionSettingsForm_Load(object sender, EventArgs e)
        {
            txtServer.Text = Settings.Server;
            txtDatabase.Text = Settings.Database;
            txtTableName.Text = Settings.TableName;
            chkWindowsAuth.Checked = Settings.UseWindowsAuth;
            txtUserId.Text = Settings.UserId;
            txtPassword.Text = Settings.Password;
            chkTrustCert.Checked = Settings.TrustServerCertificate;
            lblConfigPath.Text = $"Config file: {AppConfigManager.ConfigFilePath}";
            UpdateAuthControls();
        }

        private void chkWindowsAuth_CheckedChanged(object sender, EventArgs e)
        {
            UpdateAuthControls();
        }

        private void UpdateAuthControls()
        {
            bool sqlAuth = !chkWindowsAuth.Checked;
            lblUserId.Enabled = sqlAuth;
            txtUserId.Enabled = sqlAuth;
            lblPassword.Enabled = sqlAuth;
            txtPassword.Enabled = sqlAuth;
        }

        private DbConnectionSettings BuildSettingsFromInputs()
        {
            return new DbConnectionSettings
            {
                Server = txtServer.Text.Trim(),
                Database = txtDatabase.Text.Trim(),
                TableName = txtTableName.Text.Trim(),
                UseWindowsAuth = chkWindowsAuth.Checked,
                UserId = txtUserId.Text.Trim(),
                Password = txtPassword.Text,
                TrustServerCertificate = chkTrustCert.Checked
            };
        }

        private async void btnTest_Click(object sender, EventArgs e)
        {
            DbConnectionSettings candidate;
            try
            {
                candidate = BuildSettingsFromInputs();
                candidate.Validate();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Invalid Settings", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SetBusy(true);
            lblStatus.Text = "Testing connection...";
            try
            {
                var db = new DatabaseService(candidate);
                var (_, message) = await db.TestConnectionAsync();
                lblStatus.Text = message;
                MessageBox.Show(this, message, "Connection Test", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Connection failed.";
                MessageBox.Show(this, $"Could not connect to SQL Server:\n\n{ex.Message}", "Connection Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                var updated = BuildSettingsFromInputs();
                AppConfigManager.Save(updated);
                Settings = updated;
                if (MdiParent is MainMdiForm mdi)
                {
                    mdi.NotifySettingsUpdated(updated);
                }
                else
                {
                    DialogResult = DialogResult.OK;
                }
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Save Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (MdiParent == null)
            {
                DialogResult = DialogResult.Cancel;
            }
            Close();
        }

        private void SetBusy(bool busy)
        {
            btnTest.Enabled = !busy;
            btnSave.Enabled = !busy;
            btnCancel.Enabled = !busy;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        }
    }
}
