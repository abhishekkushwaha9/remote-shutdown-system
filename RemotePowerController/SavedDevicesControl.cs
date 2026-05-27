using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

namespace RemotePowerController
{
    public class SavedDevicesControl : UserControl
    {
        private MainForm parentForm;
        private DataGridView gridDevices;
        private Button btnLoad;
        private Button btnDelete;
        private Label lblTitle;
        private List<SavedDevice> devices;

        public SavedDevicesControl(MainForm parent)
        {
            this.parentForm = parent;
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.ForeColor = Color.White;

            lblTitle = new Label
            {
                Text = "Trusted Devices",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 150, 255),
                Top = 30,
                Left = 30,
                AutoSize = true
            };
            this.Controls.Add(lblTitle);

            gridDevices = new DataGridView
            {
                Top = 80,
                Left = 30,
                Width = 540,
                Height = 250,
                BackgroundColor = Color.FromArgb(45, 45, 45),
                ForeColor = Color.Black,
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToResizeRows = false
            };
            gridDevices.Columns.Add("Name", "Device Name");
            gridDevices.Columns.Add("IpAddress", "IP Address");
            gridDevices.Columns.Add("Status", "Status");

            gridDevices.DoubleClick += BtnLoad_Click;
            this.Controls.Add(gridDevices);

            btnLoad = new Button
            {
                Text = "Load Selected",
                Top = 350,
                Left = 30,
                Width = 140,
                Height = 35,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLoad.FlatAppearance.BorderSize = 0;
            btnLoad.Click += BtnLoad_Click;
            this.Controls.Add(btnLoad);

            btnDelete = new Button
            {
                Text = "Delete Selected",
                Top = 350,
                Left = 190,
                Width = 140,
                Height = 35,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Click += BtnDelete_Click;
            this.Controls.Add(btnDelete);
        }

        public void LoadDevices()
        {
            gridDevices.Rows.Clear();
            devices = SettingsManager.LoadDevices();
            foreach (var d in devices)
            {
                gridDevices.Rows.Add(d.Name, d.IpAddress, d.Status);
            }
        }

        private void BtnLoad_Click(object sender, EventArgs e)
        {
            if (gridDevices.SelectedRows.Count == 0) return;
            int idx = gridDevices.SelectedRows[0].Index;
            var device = devices[idx];
            parentForm.Dashboard.LoadDevice(device);
            parentForm.NavigateTo(parentForm.Dashboard);
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (gridDevices.SelectedRows.Count == 0) return;
            int idx = gridDevices.SelectedRows[0].Index;
            
            var device = devices[idx];
            var result = MessageBox.Show($"Delete {device.Name}?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            
            if (result == DialogResult.Yes)
            {
                devices.RemoveAt(idx);
                SettingsManager.SaveDevices(devices);
                LoadDevices();
            }
        }
    }
}
