using System;
using System.Diagnostics;
using System.Management;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace RemotePowerController
{
    public class NetworkManager
    {
        [StructLayout(LayoutKind.Sequential)]
        public struct NETRESOURCE
        {
            public int dwScope;
            public int dwType;
            public int dwDisplayType;
            public int dwUsage;
            public string LocalName;
            public string RemoteName;
            public string Comment;
            public string Provider;
        }

        [DllImport("mpr.dll")]
        private static extern int WNetAddConnection2(ref NETRESOURCE netResource, string password, string username, int flags);

        [DllImport("mpr.dll")]
        private static extern int WNetCancelConnection2(string name, int flags, bool force);

        private const int RESOURCETYPE_ANY = 0x0;
        private const int CONNECT_INTERACTIVE = 0x00000008;
        private const int CONNECT_PROMPT = 0x00000010;

        /// <summary>
        /// Pings the target IP address to check if it's reachable.
        /// </summary>
        public static async Task<bool> PingHostAsync(string ipAddress)
        {
            try
            {
                using (Ping pingSender = new Ping())
                {
                    PingReply reply = await pingSender.SendPingAsync(ipAddress, 2000);
                    return reply.Status == IPStatus.Success;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Authenticates with the target machine using WNetAddConnection2
        /// </summary>
        public static bool Authenticate(string ipAddress, string username, string password, out string error)
        {
            error = string.Empty;
            string networkPath = $@"\\{ipAddress}\IPC$";
            
            // Format username if not already domain formatted
            string formattedUsername = username.Contains("\\") ? username : $@"{ipAddress}\{username}";

            NETRESOURCE nr = new NETRESOURCE
            {
                dwType = RESOURCETYPE_ANY,
                RemoteName = networkPath
            };

            // Call the underlying Windows API (mpr.dll) to authenticate the network session via IPC$
            int result = WNetAddConnection2(ref nr, password, formattedUsername, 0);

            if (result == 0 || result == 1219) // 0 = Success, 1219 = Multiple connections by same user
            {
                return true;
            }
            
            error = result switch
            {
                5 => "Access Denied (Error 5): Check Username/Password and ensure LocalAccountTokenFilterPolicy is set to 1.",
                53 => "Network Path Not Found (Error 53): Target PC is offline or File and Printer Sharing is blocked in Firewall.",
                67 => "Network Name Not Found (Error 67): The IPC$ share is not available.",
                86 => "Invalid Password (Error 86): The provided credentials are incorrect.",
                1326 => "Logon Failure (Error 1326): Unknown user name or bad password.",
                1909 => "Account Locked Out (Error 1909): The referenced account is currently locked out.",
                _ => $"Authentication failed with Windows error code: {result}"
            };
            return false;
        }

        /// <summary>
        /// Disconnects the authenticated session
        /// </summary>
        public static void Disconnect(string ipAddress)
        {
            string networkPath = $@"\\{ipAddress}\IPC$";
            WNetCancelConnection2(networkPath, 0, true);
        }

        /// <summary>
        /// Tests WMI connectivity which requires proper admin rights and firewall rules.
        /// </summary>
        public static async Task<(bool Success, string Message)> TestWmiConnectionAsync(string ipAddress, string username, string password)
        {
            return await Task.Run(() =>
            {
                try
                {
                    // Set up WMI connection options including Impersonation and PacketPrivacy (required for remote WMI)
                    ConnectionOptions options = new ConnectionOptions();
                    options.Username = username.Contains("\\") ? username : $@"{ipAddress}\{username}";
                    options.Password = password;
                    options.Impersonation = ImpersonationLevel.Impersonate;
                    options.Authentication = AuthenticationLevel.PacketPrivacy;

                    // Connect to the CIMV2 namespace on the target machine
                    ManagementScope scope = new ManagementScope($@"\\{ipAddress}\root\cimv2", options);
                    scope.Connect();

                    // Query basic OS information just to verify that we have read access
                    ObjectQuery query = new ObjectQuery("SELECT * FROM Win32_OperatingSystem");
                    using (ManagementObjectSearcher searcher = new ManagementObjectSearcher(scope, query))
                    {
                        foreach (ManagementObject os in searcher.Get())
                        {
                            return (true, $"Successfully connected to {os["Caption"]}");
                        }
                    }

                    return (false, "Connected but could not read OS info.");
                }
                catch (UnauthorizedAccessException)
                {
                    return (false, "Access Denied. Check credentials and user rights.");
                }
                catch (COMException ex)
                {
                    return (false, $"WMI RPC error. Firewall might be blocking WMI. ({ex.Message})");
                }
                catch (Exception ex)
                {
                    return (false, $"Connection error: {ex.Message}");
                }
            });
        }

        /// <summary>
        /// Executes the shutdown command against the remote machine using WMI.
        /// </summary>
        public static async Task<(bool Success, string Error)> ExecuteShutdownCommandAsync(string ipAddress, string username, string password, bool isRestart)
        {
            return await Task.Run(() =>
            {
                try
                {
                    // Set up WMI connection with EnablePrivileges set to true, which is mandatory to execute shutdown/reboot actions
                    ConnectionOptions options = new ConnectionOptions();
                    options.Username = username.Contains("\\") ? username : $@"{ipAddress}\{username}";
                    options.Password = password;
                    options.Impersonation = ImpersonationLevel.Impersonate;
                    options.Authentication = AuthenticationLevel.PacketPrivacy;
                    options.EnablePrivileges = true;

                    // Connect to the CIMV2 namespace on the target machine
                    ManagementScope scope = new ManagementScope($@"\\{ipAddress}\root\cimv2", options);
                    scope.Connect();

                    ObjectQuery query = new ObjectQuery("SELECT * FROM Win32_OperatingSystem");
                    using (ManagementObjectSearcher searcher = new ManagementObjectSearcher(scope, query))
                    {
                        foreach (ManagementObject os in searcher.Get())
                        {
                            // Retrieve the parameters for the Win32Shutdown method
                            ManagementBaseObject inParams = os.GetMethodParameters("Win32Shutdown");
                            inParams["Flags"] = isRestart ? 6 : 5; // 5 = Forced Shutdown, 6 = Forced Reboot
                            inParams["Reserved"] = 0;
                            
                            // Execute the shutdown/reboot command
                            os.InvokeMethod("Win32Shutdown", inParams, null);
                            return (true, string.Empty);
                        }
                    }
                    return (false, "Could not find OS information to initiate shutdown.");
                }
                catch (UnauthorizedAccessException)
                {
                    return (false, "Access Denied. Check credentials and user rights.");
                }
                catch (COMException ex)
                {
                    return (false, $"WMI RPC error. Firewall might be blocking WMI. ({ex.Message})");
                }
                catch (Exception ex)
                {
                    return (false, ex.Message);
                }
            });
        }
    }
}
