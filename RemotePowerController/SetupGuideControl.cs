using System;
using System.Drawing;
using System.Windows.Forms;

namespace RemotePowerController
{
    public class SetupGuideControl : UserControl
    {
        private Label lblTitle;
        private RichTextBox rtfGuide;

        public SetupGuideControl()
        {
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.ForeColor = Color.White;

            lblTitle = new Label
            {
                Text = "Target PC Setup Guide",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 150, 255),
                Top = 20,
                Left = 30,
                AutoSize = true
            };
            this.Controls.Add(lblTitle);

            string guideText = 
                "Required ONE-TIME setup instructions on TARGET PC (System 2):\n\n" +
                "1. Enable Network Discovery & File/Printer Sharing\n" +
                "   Control Panel -> Network and Sharing Center -> Advanced Sharing Settings\n" +
                "   Turn ON: Network Discovery, File and Printer Sharing\n\n" +
                "2. Enable Remote Shutdown Permissions\n" +
                "   Run: secpol.msc\n" +
                "   Go: Local Policies -> User Rights Assignment -> Force shutdown from a remote system\n" +
                "   Add: Administrators group (or the specific local/domain user)\n\n" +
                "3. Enable Required Windows Defender Firewall Rules\n" +
                "   Run: wf.msc (Inbound Rules)\n" +
                "   Enable ALL rules for:\n" +
                "   - Windows Management Instrumentation (WMI) (TCP 135)\n" +
                "   - File and Printer Sharing (TCP 139, 445)\n" +
                "   - Remote Shutdown\n\n" +
                "4. Start Required Services\n" +
                "   Run: services.msc\n" +
                "   Enable (Startup Type: Automatic) for:\n" +
                "   - Remote Registry\n" +
                "   - Windows Management Instrumentation\n" +
                "   - Server & Workstation\n\n" +
                "5. UAC Local Account Restrictions (CRITICAL for Local Admin Accounts)\n" +
                "   If you are using a local admin account instead of a Domain Admin:\n" +
                "   Run: cmd (As Administrator)\n" +
                "   Execute: reg add HKLM\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\System /v LocalAccountTokenFilterPolicy /t REG_DWORD /d 1 /f\n\n" +
                "6. Network Connectivity\n" +
                "   Ensure both systems are on the SAME network (Private/Domain, NOT Public) and can ping each other.";

            rtfGuide = new RichTextBox
            {
                Top = 70,
                Left = 30,
                Width = 540,
                Height = 400,
                BackColor = Color.FromArgb(45, 45, 45),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.None,
                ReadOnly = true,
                Text = guideText
            };
            this.Controls.Add(rtfGuide);
        }
    }
}
