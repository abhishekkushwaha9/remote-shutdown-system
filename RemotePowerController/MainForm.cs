using System;
using System.Drawing;
using System.Windows.Forms;

namespace RemotePowerController
{
    public partial class MainForm : Form
    {
        private Panel sidebar;
        private Panel mainContent;
        private Button btnDashboard;
        private Button btnSavedDevices;
        private Button btnSetupGuide;
        private Label lblTitle;

        private UserControl currentControl;
        public DashboardControl Dashboard { get; private set; }
        public SavedDevicesControl SavedDevices { get; private set; }
        public SetupGuideControl SetupGuide { get; private set; }

        public MainForm()
        {
            InitializeComponent();
            SetupUI();
            InitializeControls();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new Size(800, 500);
            this.Name = "MainForm";
            this.Text = "Remote Power Controller";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.ResumeLayout(false);
        }

        private void SetupUI()
        {
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.ForeColor = Color.White;

            sidebar = new Panel
            {
                Width = 200,
                Dock = DockStyle.Left,
                BackColor = Color.FromArgb(20, 20, 20)
            };

            lblTitle = new Label
            {
                Text = "Remote Power\nController",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 150, 255),
                Dock = DockStyle.Top,
                Height = 80,
                TextAlign = ContentAlignment.MiddleCenter
            };
            sidebar.Controls.Add(lblTitle);

            btnDashboard = CreateNavButton("Dashboard", 80);
            btnDashboard.Click += (s, e) => NavigateTo(Dashboard);
            sidebar.Controls.Add(btnDashboard);

            btnSavedDevices = CreateNavButton("Saved Devices", 130);
            btnSavedDevices.Click += (s, e) => {
                SavedDevices.LoadDevices();
                NavigateTo(SavedDevices);
            };
            sidebar.Controls.Add(btnSavedDevices);

            btnSetupGuide = CreateNavButton("Setup Guide", 180);
            btnSetupGuide.Click += (s, e) => NavigateTo(SetupGuide);
            sidebar.Controls.Add(btnSetupGuide);

            mainContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(30, 30, 30)
            };

            this.Controls.Add(mainContent);
            this.Controls.Add(sidebar);
        }

        private Button CreateNavButton(string text, int top)
        {
            Button btn = new Button
            {
                Text = text,
                Top = top,
                Left = 0,
                Width = 200,
                Height = 50,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(20, 20, 20),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 0, 0)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 40, 40);
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(60, 60, 60);
            return btn;
        }

        private void InitializeControls()
        {
            Dashboard = new DashboardControl(this);
            SavedDevices = new SavedDevicesControl(this);
            SetupGuide = new SetupGuideControl();

            NavigateTo(Dashboard);
        }

        public void NavigateTo(UserControl control)
        {
            if (currentControl != null)
            {
                mainContent.Controls.Remove(currentControl);
            }

            control.Dock = DockStyle.Fill;
            mainContent.Controls.Add(control);
            currentControl = control;
        }
    }
}
