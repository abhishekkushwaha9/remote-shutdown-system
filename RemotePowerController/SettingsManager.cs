using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace RemotePowerController
{
    public class SavedDevice
    {
        public string Name { get; set; }
        public string IpAddress { get; set; }
        public string Username { get; set; }
        public string EncryptedPassword { get; set; }
        public string Status { get; set; } = "Unknown";
    }

    public static class SettingsManager
    {
        private static readonly string AppDataFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "RemotePowerController");
        private static readonly string SettingsFile = Path.Combine(AppDataFolder, "devices.json");

        public static List<SavedDevice> LoadDevices()
        {
            if (!File.Exists(SettingsFile))
            {
                return new List<SavedDevice>();
            }

            try
            {
                string json = File.ReadAllText(SettingsFile);
                return JsonSerializer.Deserialize<List<SavedDevice>>(json) ?? new List<SavedDevice>();
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Failed to load saved devices: {ex.Message}\n\nYour devices file may be corrupted.", "Load Error", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
                return new List<SavedDevice>();
            }
        }

        public static void SaveDevices(List<SavedDevice> devices)
        {
            if (!Directory.Exists(AppDataFolder))
            {
                Directory.CreateDirectory(AppDataFolder);
            }

            string json = JsonSerializer.Serialize(devices, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(SettingsFile, json);
        }

        public static string EncryptPassword(string plainText)
        {
            if (string.IsNullOrEmpty(plainText)) return string.Empty;
            byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
            byte[] encryptedBytes = ProtectedData.Protect(plainBytes, null, DataProtectionScope.CurrentUser);
            return Convert.ToBase64String(encryptedBytes);
        }

        public static string DecryptPassword(string encryptedText)
        {
            if (string.IsNullOrEmpty(encryptedText)) return string.Empty;
            try
            {
                byte[] encryptedBytes = Convert.FromBase64String(encryptedText);
                byte[] plainBytes = ProtectedData.Unprotect(encryptedBytes, null, DataProtectionScope.CurrentUser);
                return Encoding.UTF8.GetString(plainBytes);
            }
            catch
            {
                return string.Empty;
            }
        }
    }
}
