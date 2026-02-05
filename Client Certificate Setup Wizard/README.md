# Client Certificate Setup Wizard

A Windows Forms (.NET 8) wizard application that simplifies the deployment of client certificates and browser auto-selection policies for Chrome and Edge.

## Overview

This tool automates the process of:
- Installing client certificates (PFX/P12) into the Windows certificate store
- Configuring Chrome and Edge browser policies for automatic certificate selection

Designed for IT administrators and enterprise deployments where client certificate authentication (mTLS) is required.

## Features

- **Wizard-based UI** - Step-by-step guided setup process
- **Administrator check** - Validates admin privileges with UAC elevation option
- **Certificate installation** - Installs PFX certificates to LocalMachine\My (Personal) store
- **Browser policy configuration** - Sets `AutoSelectCertificateForUrls` policy for Chrome and Edge
- **Duplicate detection** - Skips installation if certificate already exists (by thumbprint)
- **Detailed logging** - Logs all operations to `C:\ProgramData\CertDeployWizard\logs\`
- **Single EXE deployment** - Self-contained executable with no dependencies

## Requirements

- Windows 10/11
- Administrator privileges
- .NET 8.0 Runtime (included in self-contained build)

## Installation

### Option 1: Download Release
Download the latest `ClientCertSetupWizard.exe` from the Releases page.

### Option 2: Build from Source
```bash
git clone https://github.com/your-org/client-certificate-setup-wizard.git
cd client-certificate-setup-wizard
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

Output: `bin\Release\net8.0-windows\win-x64\publish\ClientCertSetupWizard.exe`

## Usage

1. **Run as Administrator** - Right-click → Run as administrator (or the app will prompt for elevation)

2. **Configure Policy Settings**
   - Target URL Pattern: The URL pattern for auto-certificate selection (e.g., `https://myserver.com/*`)
   - Issuer CN: Common Name of the certificate issuer

3. **Select Certificate File**
   - Browse for your client certificate (.pfx or .p12 file)
   - Enter the PFX password (if applicable)

4. **Review & Install**
   - Review the configuration summary
   - Click Install to apply changes

5. **Restart Browser**
   - Restart Chrome/Edge for policy changes to take effect
   - Verify at `chrome://policy` or `edge://policy`

## What It Does

### Certificate Installation
Installs the client certificate to:
```
Certificate Store: LocalMachine\My (Personal)
Key Storage Flags: MachineKeySet | PersistKeySet | Exportable
```

### Browser Policy Configuration
Creates registry entries at:
```
HKLM\SOFTWARE\Policies\Google\Chrome\AutoSelectCertificateForUrls\
    "1" = "{"pattern":"<url>","filter":{"ISSUER":{"CN":"<issuer>"}}}"

HKLM\SOFTWARE\Policies\Microsoft\Edge\AutoSelectCertificateForUrls\
    "1" = "{"pattern":"<url>","filter":{"ISSUER":{"CN":"<issuer>"}}}"
```

## Logging

All operations are logged to:
```
C:\ProgramData\CertDeployWizard\logs\deploy_YYYYMMDD_HHMMSS.log
```

## Project Structure

```
├── Program.cs              # Application entry point
├── MainForm.cs             # Wizard logic and helper methods
├── MainForm.Designer.cs    # UI layout (6 wizard pages)
├── app.manifest            # UAC elevation manifest
└── Client Certificate Setup Wizard.csproj
```

## Build Configuration

The project is configured for:
- Single-file publishing
- Self-contained deployment (includes .NET runtime)
- Windows x64 target
- Administrator manifest (requires elevation)

## Security Considerations

- **Code Signing**: Sign the executable before distribution to avoid SmartScreen warnings
- **Certificate Handling**: PFX passwords are not stored; certificates are installed with machine-level keys
- **Registry Access**: Requires HKLM write access (admin privileges)

## Troubleshooting

### Browser won't open after running the wizard
If Chrome/Edge fails to start, the policy may be malformed. Remove it manually:
```cmd
reg delete "HKLM\SOFTWARE\Policies\Microsoft\Edge\AutoSelectCertificateForUrls" /f
reg delete "HKLM\SOFTWARE\Policies\Google\Chrome\AutoSelectCertificateForUrls" /f
```

### Certificate not appearing
- Verify the PFX password is correct
- Check the log file for errors
- Open `certlm.msc` to view the LocalMachine certificate stores

### Policy not taking effect
- Restart the browser completely (check Task Manager for background processes)
- Verify policy at `chrome://policy` or `edge://policy`
- Click "Reload policies" on the policy page

## License

MIT License

## Contributing

Contributions are welcome! Please open an issue or submit a pull request.
