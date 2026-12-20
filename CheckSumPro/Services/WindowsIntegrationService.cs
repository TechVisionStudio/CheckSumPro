using Microsoft.Win32;

namespace CheckSumPro.Services
{
    public static class WindowsIntegrationService
    {
        private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string RunValueName = "CheckSumPro";

        private const string DirMenuKeyPath = @"Software\Classes\Directory\shell\CheckSumProScan";
        private const string FileMenuKeyPath = @"Software\Classes\*\shell\CheckSumProVerify";

        private static string ExePath => Application.ExecutablePath;

        public static bool IsStartWithWindowsEnabled()
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: false);
            return key?.GetValue(RunValueName) is string val && !string.IsNullOrWhiteSpace(val);
        }

        public static void SetStartWithWindows(bool enabled)
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: true)
                            ?? Registry.CurrentUser.CreateSubKey(RunKeyPath);

            if (enabled)
            {
                key.SetValue(RunValueName, $"\"{ExePath}\" --minimized");
            }
            else
            {
                key.DeleteValue(RunValueName, throwOnMissingValue: false);
            }
        }

        public static bool IsExplorerScanMenuEnabled()
        {
            using var key = Registry.CurrentUser.OpenSubKey(DirMenuKeyPath, writable: false);
            return key != null;
        }

        public static void SetExplorerScanMenu(bool enabled)
        {
            if (enabled)
            {
                using var menuKey = Registry.CurrentUser.CreateSubKey(DirMenuKeyPath);
                menuKey.SetValue(null, "Scan with CheckSum Pro");
                menuKey.SetValue("Icon", $"\"{ExePath}\",0");

                using var cmdKey = Registry.CurrentUser.CreateSubKey(DirMenuKeyPath + @"\command");
                cmdKey.SetValue(null, $"\"{ExePath}\" --open-scan \"%V\"");
            }
            else
            {
                Registry.CurrentUser.DeleteSubKeyTree(DirMenuKeyPath, throwOnMissingSubKey: false);
            }
        }

        public static bool IsExplorerVerifyMenuEnabled()
        {
            using var key = Registry.CurrentUser.OpenSubKey(FileMenuKeyPath, writable: false);
            return key != null;
        }

        public static void SetExplorerVerifyMenu(bool enabled)
        {
            if (enabled)
            {
                using var menuKey = Registry.CurrentUser.CreateSubKey(FileMenuKeyPath);
                menuKey.SetValue(null, "Verify Hash with CheckSum Pro");
                menuKey.SetValue("Icon", $"\"{ExePath}\",0");

                using var cmdKey = Registry.CurrentUser.CreateSubKey(FileMenuKeyPath + @"\command");
                cmdKey.SetValue(null, $"\"{ExePath}\" --verify \"%1\"");
            }
            else
            {
                Registry.CurrentUser.DeleteSubKeyTree(FileMenuKeyPath, throwOnMissingSubKey: false);
            }
        }
    }
}
