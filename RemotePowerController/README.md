# Remote Power Controller

A professional C# Windows Forms application that allows you to remotely shut down or restart another Windows computer connected on the same Wi-Fi/LAN network, **without** installing any client software on the target system.

## Features
- **Remote Shutdown & Restart**: Triggers clean shutdown or reboot commands on target Windows machines.
- **WMI & IPC$ Authentication**: Seamlessly authenticates network sessions before executing commands.
- **Test Connection**: Pings the host and validates WMI/Administrative access before sending commands.
- **Trusted Devices**: Securely save your trusted devices and credentials locally using Windows Data Protection API (DPAPI) encryption.
- **Modern Dark UI**: Professional, responsive, and asynchronous interface that never freezes.

## Requirements
- **Controller PC**: Windows 10/11 with .NET 8.0 Desktop Runtime.
- **Target PC**: Windows 10/11.

## Setup Instructions

### Controller PC Setup
1. Ensure you have the [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) installed to build the project.
2. Open a terminal in this directory and run:
   ```bash
   dotnet run
   ```
3. Alternatively, compile a release build:
   ```bash
   dotnet build -c Release
   ```
   The `.exe` will be located in the `bin/Release/net8.0-windows/` folder. Run it as Administrator.

### Target PC Setup
To allow the Controller PC to send commands to the Target PC, you must perform these steps **on the Target PC**:

1. **Enable Network Discovery**
   - Control Panel -> Network and Sharing Center -> Advanced Sharing Settings
   - Turn ON: Network Discovery, File and Printer Sharing

2. **Enable Remote Shutdown Permission**
   - Run: `secpol.msc`
   - Go: Local Policies -> User Rights Assignment -> Force shutdown from a remote system
   - Add: `Administrator` (or the specific local user you plan to authenticate as)

3. **Enable Required Firewall Rules**
   - Run: `wf.msc`
   - Enable Inbound Rules for:
     - Windows Management Instrumentation (WMI)
     - Remote Shutdown
     - File and Printer Sharing

4. **Start Remote Registry Service**
   - Run: `services.msc`
   - Enable: Remote Registry
   - Set Startup Type to: Automatic

5. **Local Account Restrictions (UAC)**
   - If using a local non-builtin-administrator account, Windows UAC might block remote WMI. 
   - Open Registry Editor (`regedit`) and navigate to:
     `HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System`
   - Add a `DWORD (32-bit)` named `LocalAccountTokenFilterPolicy` and set its value to `1`.

6. **Network Connectivity**
   - Ensure both systems are connected to the same Wi-Fi/LAN and are on the same subnet.

## Troubleshooting

- **Access Denied (WMI / Authentication)**: Double-check the username and password. Ensure the user is an Administrator on the target PC. If it's a local account, ensure step 5 (LocalAccountTokenFilterPolicy) is applied.
- **Host Unreachable**: Ensure both computers are on the same network profile (Private, not Public). Check if the Target PC responds to Pings.
- **Command failed with exit code: 53**: The network path was not found. The Target PC might be offline or File and Printer Sharing is blocked by its firewall.
