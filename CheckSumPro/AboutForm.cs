using System.Diagnostics;

namespace CheckSumPro
{
    public partial class AboutForm : Form
    {
        private const string CompanyUrl = "https://techvisionstudio.in/";

        public AboutForm()
        {
            InitializeComponent();
            Icon = AppIcons.About;
        }

        private void AboutForm_Load(object sender, EventArgs e)
        {
            string version = typeof(AboutForm).Assembly.GetName().Version?.ToString(3) ?? "1.0.0";
            lblVersion.Text = $"Version {version}";
            pbIcon.Image = AppIcons.AppShield.ToBitmap();
        }

        private void lnkCompany_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OpenCompanyWebsite();
        }

        public static void OpenCompanyWebsite()
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = CompanyUrl,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Could not open browser:\n{ex.Message}\n\nVisit: {CompanyUrl}",
                    "Open Link",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
