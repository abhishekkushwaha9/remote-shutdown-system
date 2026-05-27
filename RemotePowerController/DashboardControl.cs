using System;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace RemotePowerController
{
    /// <summary>
    /// Represents the main dashboard view for testing connections and sending power commands.
    /// The UI is built entirely in code rather than using the Visual Studio drag-and-drop Designer.
    /// </summary>
    public class DashboardControl : UserControl
    {
        private MainForm parentForm;
        private bool isConnectionValidated = false;

        private Label lblIpAddress;
        private TextBox txtIpAddress;
        
        private Label lblUsername;
        private TextBox txtUsername;
        
        private Label lblPassword;
        private TextBox txtPassword;

        private Button btnTestConnection;
        private Button btnShutdown;
        private Button btnRestart;
        private Button btnSaveDevice;

        private ListBox lstLogs;
        private Label lblLogs;

        public DashboardControl(MainForm parent)
        {
            this.parentForm = parent;
            InitializeUI();
        }

        /// <summary>
        /// Initializes the UI components dynamically at runtime.
        /// This replaces the standard InitializeComponent() method used by the Visual Studio Designer.
        /// </summary>
        private void InitializeUI()
        {
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.ForeColor = Color.White;
            
            // Labels and TextBoxes
            int currentY = 30;
            
            lblIpAddress = CreateLabel("IP Address / Hostname:", 30, currentY);
            txtIpAddress = CreateTextBox(30, currentY + 25);
            currentY += 70;

            lblUsername = CreateLabel("Username (Admin):", 30, currentY);
            txtUsername = CreateTextBox(30, currentY + 25);
            currentY += 70;

            lblPassword = CreateLabel("Password:", 30, currentY);
            txtPassword = CreateTextBox(30, currentY + 25);
            txtPassword.PasswordChar = '•';
            currentY += 60;

            // Buttons
            btnTestConnection = CreateButton("Test Connection", 30, currentY, Color.FromArgb(0, 120, 215));
            btnTestConnection.Click += BtnTestConnection_Click;

            btnShutdown = CreateButton("Shutdown", 180, currentY, Color.FromArgb(220, 53, 69));
            btnShutdown.Enabled = false;
            btnShutdown.Click += BtnShutdown_Click;

            btnRestart = CreateButton("Restart", 330, currentY, Color.FromArgb(255, 193, 7));
            btnRestart.ForeColor = Color.Black;
            btnRestart.Enabled = false;
            btnRestart.Click += BtnRestart_Click;
            
            currentY += 50;

            btnSaveDevice = CreateButton("Save to Trusted Devices", 30, currentY, Color.FromArgb(40, 167, 69));
            btnSaveDevice.Width = 440;
            btnSaveDevice.Click += BtnSaveDevice_Click;
            
            currentY += 60;

            // Logs
            lblLogs = CreateLabel("Logs / Status:", 30, currentY);
            lstLogs = new ListBox
            {
                Top = currentY + 25,
                Left = 30,
                Width = 540,
                Height = 120,
                BackColor = Color.FromArgb(20, 20, 20),
                ForeColor = Color.LightGreen,
                Font = new Font("Consolas", 9),
                BorderStyle = BorderStyle.None
            };

            this.Controls.Add(lblIpAddress);
            this.Controls.Add(txtIpAddress);
            this.Controls.Add(lblUsername);
            this.Controls.Add(txtUsername);
            this.Controls.Add(lblPassword);
            this.Controls.Add(txtPassword);
            this.Controls.Add(btnTestConnection);
            this.Controls.Add(btnShutdown);
            this.Controls.Add(btnRestart);
            this.Controls.Add(btnSaveDevice);
            this.Controls.Add(lblLogs);
            this.Controls.Add(lstLogs);

            EventHandler invalidateConnection = (s, e) => { 
                isConnectionValidated = false; 
                btnShutdown.Enabled = false; 
                btnRestart.Enabled = false; 
            };
            txtIpAddress.TextChanged += invalidateConnection;
            txtUsername.TextChanged += invalidateConnection;
            txtPassword.TextChanged += invalidateConnection;
        }

        /// <summary>
        /// Loads a saved device's credentials into the dashboard text boxes.
        /// </summary>
        /// <param name="device">The saved device object containing connection details.</param>
        public void LoadDevice(SavedDevice device)
        {
            txtIpAddress.Text = device.IpAddress;
            txtUsername.Text = device.Username;
            txtPassword.Text = SettingsManager.DecryptPassword(device.EncryptedPassword);
            isConnectionValidated = false;
            btnShutdown.Enabled = false;
            btnRestart.Enabled = false;
            Log($"Loaded device: {device.Name} ({device.IpAddress})");
        }

        private Label CreateLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Left = x,
                Top = y,
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };
        }

        private TextBox CreateTextBox(int x, int y)
        {
            return new TextBox
            {
                Left = x,
                Top = y,
                Width = 440,
                BackColor = Color.FromArgb(45, 45, 45),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 11)
            };
        }

        private Button CreateButton(string text, int x, int y, Color backColor)
        {
            Button btn = new Button
            {
                Text = text,
                Left = x,
                Top = y,
                Width = 140,
                Height = 35,
                FlatStyle = FlatStyle.Flat,
                BackColor = backColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        public void Log(string message)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => Log(message)));
                return;
            }
            string time = DateTime.Now.ToString("HH:mm:ss");
            lstLogs.Items.Insert(0, $"[{time}] {message}");
        }

        private void SetControlsEnabled(bool enabled)
        {
            txtIpAddress.Enabled = enabled;
            txtUsername.Enabled = enabled;
            txtPassword.Enabled = enabled;
            btnTestConnection.Enabled = enabled;
            btnSaveDevice.Enabled = enabled;
            
            if (!enabled)
            {
                btnShutdown.Enabled = false;
                btnRestart.Enabled = false;
            }
            else
            {
                btnShutdown.Enabled = isConnectionValidated;
                btnRestart.Enabled = isConnectionValidated;
            }
        }

        /// <summary>
        /// Handles the Test Connection button click.
        /// Validates inputs, attempts a ping, authenticates via IPC$, and tests WMI access.
        /// </summary>
        private async void BtnTestConnection_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;
            string ip = txtIpAddress.Text;
            string user = txtUsername.Text;
            string pass = txtPassword.Text;

            isConnectionValidated = false;
            SetControlsEnabled(false);
            Log("Starting connection test...");

            try
            {
                Log($"Pinging {ip}...");
                bool pingSuccess = await NetworkManager.PingHostAsync(ip);
                if (!pingSuccess)
                {
                    Log($"Ping failed. Host unreachable.");
                    MessageBox.Show("Device Unreachable. Ping failed.", "Test Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                Log("Ping successful.");
                
                // As long as ping succeeds, enable Shutdown/Restart buttons
                isConnectionValidated = true;

                Log("Authenticating network session...");
                if (!NetworkManager.Authenticate(ip, user, pass, out string error))
                {
                    Log($"Network authentication failed: {error}");
                    MessageBox.Show($"Access Denied: {error}\n\nNote: Shutdown commands may still work if you have the correct permissions.", "Authentication Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    Log("Network session authenticated.");

                    Log("Testing WMI access...");
                    var (wmiSuccess, wmiMsg) = await NetworkManager.TestWmiConnectionAsync(ip, user, pass);
                    if (wmiSuccess)
                    {
                        Log($"WMI Success: {wmiMsg}");
                        Log("Target is fully accessible and ready for commands.");
                    }
                    else
                    {
                        Log($"WMI Error: {wmiMsg}");
                        Log("Warning: Remote execution might fail without WMI/RPC access.");
                    }

                    MessageBox.Show("Connection Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            finally
            {
                NetworkManager.Disconnect(ip);
                SetControlsEnabled(true);
            }
        }

        private async void BtnShutdown_Click(object sender, EventArgs e)
        {
            await ExecutePowerCommandAsync(isRestart: false);
        }

        private async void BtnRestart_Click(object sender, EventArgs e)
        {
            await ExecutePowerCommandAsync(isRestart: true);
        }

        /// <summary>
        /// Centralized method to execute power commands (Shutdown or Restart).
        /// Prompts the user for confirmation, authenticates, and issues the WMI command.
        /// </summary>
        /// <param name="isRestart">True to restart the machine, false to shut it down.</param>
        private async Task ExecutePowerCommandAsync(bool isRestart)
        {
            if (!ValidateInputs()) return;
            
            string cmdName = isRestart ? "RESTART" : "SHUTDOWN";
            var result = MessageBox.Show($"Are you sure you want to {cmdName} {txtIpAddress.Text}?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            
            if (result != DialogResult.Yes) return;

            string ip = txtIpAddress.Text;
            string user = txtUsername.Text;
            string pass = txtPassword.Text;

            SetControlsEnabled(false);
            Log($"Initiating {cmdName} on {ip}...");

            try
            {
                Log("Authenticating network session...");
                if (!NetworkManager.Authenticate(ip, user, pass, out string error))
                {
                    Log($"Network authentication failed: {error}");
                    return;
                }

                Log("Executing command...");
                var (success, cmdError) = await NetworkManager.ExecuteShutdownCommandAsync(ip, user, pass, isRestart);
                
                if (success)
                {
                    Log($"Command executed successfully! System should {cmdName} shortly.");
                }
                else
                {
                    Log($"Execution failed: {cmdError}");
                }
            }
            finally
            {
                NetworkManager.Disconnect(ip);
                SetControlsEnabled(true);
            }
        }

        /// <summary>
        /// Handles the Save Device button click.
        /// Prompts the user for a device name and saves the details to a JSON file securely.
        /// </summary>
        private void BtnSaveDevice_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            string name = ShowInputDialog("Enter a name for this device:", "Save Device", txtIpAddress.Text);
            if (string.IsNullOrWhiteSpace(name)) return;

            var devices = SettingsManager.LoadDevices();
            var existing = devices.Find(d => d.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (existing != null)
            {
                var result = MessageBox.Show($"A device with the name '{name}' already exists.\n\nDo you want to overwrite it?", "Device Exists", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result != DialogResult.Yes) return;
                
                existing.IpAddress = txtIpAddress.Text;
                existing.Username = txtUsername.Text;
                existing.EncryptedPassword = SettingsManager.EncryptPassword(txtPassword.Text);
                existing.Status = isConnectionValidated ? "Online" : "Unknown";
            }
            else
            {
                devices.Add(new SavedDevice
                {
                    Name = name,
                    IpAddress = txtIpAddress.Text,
                    Username = txtUsername.Text,
                    EncryptedPassword = SettingsManager.EncryptPassword(txtPassword.Text),
                    Status = isConnectionValidated ? "Online" : "Unknown"
                });
            }

            SettingsManager.SaveDevices(devices);
            Log($"Device '{name}' saved successfully.");
        }

        private string ShowInputDialog(string text, string caption, string defaultValue = "")
        {
            Form prompt = new Form()
            {
                Width = 400,
                Height = 180,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = caption,
                StartPosition = FormStartPosition.CenterScreen,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.White
            };

            Label textLabel = new Label() { Left = 20, Top = 20, Width = 340, Text = text, Font = new Font("Segoe UI", 10) };
            TextBox textBox = new TextBox() { Left = 20, Top = 50, Width = 340, Text = defaultValue, BackColor = Color.FromArgb(45, 45, 45), ForeColor = Color.White, Font = new Font("Segoe UI", 11) };
            Button confirmation = new Button() { Text = "OK", Left = 260, Width = 100, Top = 90, DialogResult = DialogResult.OK, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(0, 120, 215), ForeColor = Color.White };
            confirmation.FlatAppearance.BorderSize = 0;

            prompt.Controls.Add(textLabel);
            prompt.Controls.Add(textBox);
            prompt.Controls.Add(confirmation);
            prompt.AcceptButton = confirmation;

            return prompt.ShowDialog() == DialogResult.OK ? textBox.Text : string.Empty;
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtIpAddress.Text))
            {
                MessageBox.Show("Please enter an IP address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!System.Net.IPAddress.TryParse(txtIpAddress.Text, out _) && Uri.CheckHostName(txtIpAddress.Text) == UriHostNameType.Unknown)
            {
                MessageBox.Show("Invalid IP Address or Hostname format.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Please enter a username.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter a password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
    }
}
