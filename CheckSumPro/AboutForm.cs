using System.Diagnostics;

namespace CheckSumPro
{
    public partial class AboutForm : Form
    {
        private const string CompanyUrl = "https://techvisionstudio.in/";
        private const string GitHubPersonalUrl = "https://github.com/HirenPatelhv";
        private const string GitHubOrgUrl = "https://github.com/TechVisionStudio";
        private const string LinkedInUrl = "https://www.linkedin.com/in/hirenpatelhv";
        private const string StackOverflowUrl = "https://stackoverflow.com/users/hirenpatelhv";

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

        private void lnkCompany_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) => OpenCompanyWebsite();
        private void lnkGitHubPersonal_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) => OpenUrl(GitHubPersonalUrl);
        private void lnkGitHubOrg_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) => OpenUrl(GitHubOrgUrl);
        private void lnkLinkedIn_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) => OpenUrl(LinkedInUrl);
        private void lnkStackOverflow_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) => OpenUrl(StackOverflowUrl);

        public static void OpenCompanyWebsite() => OpenUrl(CompanyUrl);

        public static void OpenUrl(string url)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Could not open browser:\n{ex.Message}\n\nVisit: {url}",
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
