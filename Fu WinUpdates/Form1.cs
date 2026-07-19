using Microsoft.Win32;
using System.Diagnostics;

namespace Fu_WinUpdates
{
    public partial class Form1 : Form
    {
        private RegistryKey LocalMachine = Registry.LocalMachine;
        private RegistryKey? Step1;
        private bool AppStarted = false;

        public Form1()
        {
            InitializeComponent();
            // Check If Drivers are excluded from windows updates
            CheckupRoutine();
            AppStarted = true;
        }

        /*
         * Registry Paths
         * HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\Windows\WindowsUpdate\ExcludeWUDriversInQualityUpdate
         */

        private void CheckupRoutine()
        {
            Step1 = LocalMachine.OpenSubKey(@"SOFTWARE\Policies\Microsoft\Windows\WindowsUpdate", true);
            // Check Registry for Windows Update settings & Reflect the settings in the UI
            if (Step1 != null)
                foreverToggle1.Checked = Step1.GetValue("ExcludeWUDriversInQualityUpdate")?.ToString() == "1";
        }

        // Info button
        private void foreverButton2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This is a simple app for toggling Windows Update driver exclusion. \r\n\r\n" +
                            "When ON (enabled), it excludes driver updates from Windows Updates. \r\n" +
                            "When OFF (disabled), it allows driver updates through Windows Updates. \r\n\r\n" +
                            "Reboot after making changes. It is recommended to use DDU and clearing old stored drivers " +
                            "to avoid getting greeted by conflicting drivers. Could be useful for those without GPEditor.");
        }

        // Graceful reboot button
        private void foreverButton1_Click(object sender, EventArgs e) =>
            Process.Start(new ProcessStartInfo("shutdown.exe", "/r /t 5")
            {
                UseShellExecute = true
            });

        // Toggle for disabling driver updates
        private void foreverToggle1_CheckedChanged(object sender)
        {
            if (!AppStarted) return;
            Step1?.SetValue("ExcludeWUDriversInQualityUpdate", foreverToggle1.Checked ? 1 : 0, RegistryValueKind.DWord);
            foreverButton1.Enabled = true;
            foreverButton1.BaseColor = Color.FromArgb(35, 168, 109);
            foreverButton1.Refresh();
        }

        // Kill app on form closed
        private void spaceClose1_Click(object sender, FormClosedEventArgs e)
        {
            Step1?.Dispose();
            Step1 = null;
        }
    }
}
