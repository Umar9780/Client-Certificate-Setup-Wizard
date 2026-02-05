using System;
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using System.Text.Json;
using Microsoft.Win32;

namespace Client_Certificate_Setup_Wizard
{
    public partial class MainForm : Form
    {
        // Wizard state
        private int _currentPage = 0;
        private readonly Panel[] _pages = new Panel[6];
        private string? _logFilePath;
        private StreamWriter? _logWriter;

        // User inputs
        private string _targetUrlPattern = "https://20.83.30.84/*";
        private string _issuerCn = "test-daviddevmachine-CA";
        private string _clientPfxPath = "";
        private string _pfxPassword = "";

        // Installation results
        private bool _installationSuccessful = false;
        private readonly List<string> _installationErrors = new();

        public MainForm()
        {
            InitializeComponent();
            InitializeWizardPages();
            ShowPage(0);
        }

        #region Wizard Navigation

        private void InitializeWizardPages()
        {
            _pages[0] = panelWelcome;
            _pages[1] = panelInputs;
            _pages[2] = panelFileSelection;
            _pages[3] = panelReview;
            _pages[4] = panelInstall;
            _pages[5] = panelFinish;

            // Initial admin check
            UpdateWelcomePage();
        }

        private void ShowPage(int pageIndex)
        {
            _currentPage = pageIndex;

            for (int i = 0; i < _pages.Length; i++)
            {
                _pages[i].Visible = (i == pageIndex);
            }

            // Update navigation buttons
            btnBack.Enabled = pageIndex > 0 && pageIndex != 5;
            btnNext.Visible = pageIndex < 4;
            btnInstall.Visible = pageIndex == 4 && !_installationSuccessful;
            btnFinish.Visible = pageIndex == 5;

            // Page-specific setup
            switch (pageIndex)
            {
                case 0:
                    UpdateWelcomePage();
                    btnNext.Enabled = IsAdmin();
                    break;
                case 1:
                    txtUrlPattern.Text = _targetUrlPattern;
                    txtIssuerCn.Text = _issuerCn;
                    btnNext.Enabled = true;
                    break;
                case 2:
                    UpdateFileSelectionValidation();
                    break;
                case 3:
                    UpdateReviewPage();
                    btnNext.Enabled = true;
                    break;
                case 4:
                    txtLog.Clear();
                    btnInstall.Enabled = true;
                    btnBack.Enabled = true;
                    break;
                case 5:
                    UpdateFinishPage();
                    btnBack.Enabled = false;
                    break;
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            // Validate current page before moving
            if (!ValidateCurrentPage())
                return;

            // Save inputs from current page
            SaveCurrentPageInputs();

            // Special case: from Review page, go to Install page
            if (_currentPage == 3)
            {
                ShowPage(4);
                return;
            }

            if (_currentPage < 5)
            {
                ShowPage(_currentPage + 1);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (_currentPage > 0)
            {
                ShowPage(_currentPage - 1);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to cancel the wizard?",
                "Cancel Setup", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                CloseLogFile();
                Application.Exit();
            }
        }

        private void btnFinish_Click(object sender, EventArgs e)
        {
            CloseLogFile();
            Application.Exit();
        }

        private bool ValidateCurrentPage()
        {
            switch (_currentPage)
            {
                case 0:
                    if (!IsAdmin())
                    {
                        MessageBox.Show("Administrator privileges are required to continue.",
                            "Admin Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                    return true;

                case 1:
                    if (string.IsNullOrWhiteSpace(txtUrlPattern.Text))
                    {
                        MessageBox.Show("Please enter a target URL pattern.", "Validation Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                    if (string.IsNullOrWhiteSpace(txtIssuerCn.Text))
                    {
                        MessageBox.Show("Please enter an Issuer CN.", "Validation Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                    return true;

                case 2:
                    if (string.IsNullOrWhiteSpace(txtClientPfxPath.Text) || !File.Exists(txtClientPfxPath.Text))
                    {
                        MessageBox.Show("Please select a valid Client certificate file (.pfx).",
                            "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                    return true;

                default:
                    return true;
            }
        }

        private void SaveCurrentPageInputs()
        {
            switch (_currentPage)
            {
                case 1:
                    _targetUrlPattern = txtUrlPattern.Text.Trim();
                    _issuerCn = txtIssuerCn.Text.Trim();
                    break;
                case 2:
                    _clientPfxPath = txtClientPfxPath.Text.Trim();
                    _pfxPassword = txtPfxPassword.Text;
                    break;
            }
        }

        #endregion

        #region Page Updates

        private void UpdateWelcomePage()
        {
            bool isAdmin = IsAdmin();
            lblAdminStatus.Text = isAdmin
                ? "✓ Running as Administrator"
                : "✗ NOT running as Administrator";
            lblAdminStatus.ForeColor = isAdmin ? Color.Green : Color.Red;
            btnRestartAsAdmin.Visible = !isAdmin;
            btnNext.Enabled = isAdmin;
        }

        private void UpdateFileSelectionValidation()
        {
            bool pfxValid = !string.IsNullOrWhiteSpace(txtClientPfxPath.Text) && File.Exists(txtClientPfxPath.Text);
            btnNext.Enabled = pfxValid;
        }

        private void UpdateReviewPage()
        {
            txtReviewSummary.Text = $"""
                === Certificate Setup Summary ===

                Target URL Pattern: {_targetUrlPattern}
                Issuer CN: {_issuerCn}

                Client PFX Certificate: {_clientPfxPath}
                PFX Password: {"*".PadLeft(_pfxPassword.Length, '*')}

                === Actions to be performed ===

                1. Install Client Certificate into LocalMachine\My (Personal)
                2. Configure Chrome auto-select policy via Registry
                   HKLM\SOFTWARE\Policies\Google\Chrome\AutoSelectCertificateForUrls
                3. Configure Edge auto-select policy via Registry
                   HKLM\SOFTWARE\Policies\Microsoft\Edge\AutoSelectCertificateForUrls

                Policy JSON value:
                {BuildPolicyJson(_targetUrlPattern, _issuerCn)}
                """;
        }

        private void UpdateFinishPage()
        {
            if (_installationSuccessful)
            {
                lblFinishStatus.Text = "✓ Setup completed successfully!";
                lblFinishStatus.ForeColor = Color.Green;
                txtFinishDetails.Text = """
                    Client certificate has been installed and browser policies configured.

                    IMPORTANT: You must restart Chrome and/or Edge for the policy changes to take effect.

                    To verify the setup:
                    1. Open Chrome and navigate to chrome://policy
                    2. Open Edge and navigate to edge://policy
                    3. Look for 'AutoSelectCertificateForUrls' policy
                    4. Open certlm.msc to view installed certificates

                    If you encounter issues:
                    - Ensure the target URL matches the configured pattern
                    - Check that the certificate chain is valid
                    - Review the log file for any errors
                    """;
            }
            else
            {
                lblFinishStatus.Text = "✗ Setup completed with errors";
                lblFinishStatus.ForeColor = Color.Red;
                txtFinishDetails.Text = $"""
                    Some steps encountered errors:

                    {string.Join(Environment.NewLine, _installationErrors)}

                    Please review the log file for details and try again.
                    Log file: {_logFilePath}
                    """;
            }
        }

        #endregion

        #region File Browsing

        private void btnBrowseClientPfx_Click(object sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Select Client Certificate (PFX)",
                Filter = "PFX Files (*.pfx;*.p12)|*.pfx;*.p12|All Files (*.*)|*.*",
                FilterIndex = 1
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                txtClientPfxPath.Text = dialog.FileName;
                UpdateFileSelectionValidation();
            }
        }

        private void txtClientPfxPath_TextChanged(object sender, EventArgs e)
        {
            UpdateFileSelectionValidation();
        }

        #endregion

        #region Installation

        private async void btnInstall_Click(object sender, EventArgs e)
        {
            btnInstall.Enabled = false;
            btnBack.Enabled = false;
            btnCancel.Enabled = false;
            _installationErrors.Clear();
            _installationSuccessful = true;

            InitializeLogFile();

            await Task.Run(() =>
            {
                // Step 1: Install Client PFX
                Log("=== Step 1: Installing Client Certificate (PFX) ===");
                try
                {
                    InstallClientPfx(_clientPfxPath, _pfxPassword);
                    Log("✓ Client certificate installed successfully.");
                }
                catch (Exception ex)
                {
                    Log($"✗ ERROR installing Client PFX: {ex.Message}");
                    _installationErrors.Add($"Client PFX installation failed: {ex.Message}");
                    _installationSuccessful = false;
                }

                Log("");

                // Step 2: Configure Browser Policies
                Log("=== Step 2: Configuring Browser Policies ===");
                try
                {
                    string policyJson = BuildPolicyJson(_targetUrlPattern, _issuerCn);
                    Log($"Policy JSON: {policyJson}");
                    SetBrowserPolicies(policyJson);
                    Log("✓ Browser policies configured successfully.");
                }
                catch (Exception ex)
                {
                    Log($"✗ ERROR configuring browser policies: {ex.Message}");
                    _installationErrors.Add($"Browser policy configuration failed: {ex.Message}");
                    _installationSuccessful = false;
                }

                Log("");
                Log("=== Installation Complete ===");
                Log(_installationSuccessful
                    ? "All steps completed successfully!"
                    : "Some steps failed. Please review the errors above.");
            });

            btnCancel.Enabled = true;

            // Auto-advance to finish page
            ShowPage(5);
        }

        #endregion

        #region Helper Methods

        /// <summary>
        /// Checks if the application is running with administrator privileges.
        /// </summary>
        public static bool IsAdmin()
        {
            using var identity = WindowsIdentity.GetCurrent();
            var principal = new WindowsPrincipal(identity);
            return principal.IsInRole(WindowsBuiltInRole.Administrator);
        }

        /// <summary>
        /// Restarts the application with administrator privileges via UAC.
        /// </summary>
        private void btnRestartAsAdmin_Click(object sender, EventArgs e)
        {
            RestartAsAdmin();
        }

        public static void RestartAsAdmin()
        {
            try
            {
                var startInfo = new ProcessStartInfo
                {
                    FileName = Application.ExecutablePath,
                    UseShellExecute = true,
                    Verb = "runas"
                };
                Process.Start(startInfo);
                Application.Exit();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to restart as administrator: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Installs a client certificate (.pfx) into LocalMachine\My store.
        /// </summary>
        public void InstallClientPfx(string pfxPath, string password)
        {
            if (!File.Exists(pfxPath))
                throw new FileNotFoundException($"PFX file not found: {pfxPath}");

            Log($"Loading PFX from: {pfxPath}");

            X509Certificate2 cert;
            try
            {
                cert = new X509Certificate2(
                    pfxPath,
                    password,
                    X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.PersistKeySet | X509KeyStorageFlags.Exportable
                );
            }
            catch (System.Security.Cryptography.CryptographicException ex)
            {
                throw new Exception($"Failed to load PFX - wrong password or corrupted file: {ex.Message}");
            }

            Log($"Certificate Subject: {cert.Subject}");
            Log($"Certificate Thumbprint: {cert.Thumbprint}");
            Log($"Has Private Key: {cert.HasPrivateKey}");

            using var store = new X509Store(StoreName.My, StoreLocation.LocalMachine);
            store.Open(OpenFlags.ReadWrite);

            // Check for duplicate
            var existingCerts = store.Certificates.Find(X509FindType.FindByThumbprint, cert.Thumbprint, false);
            if (existingCerts.Count > 0)
            {
                Log("Certificate already exists in store (same thumbprint). Skipping installation.");
                store.Close();
                return;
            }

            store.Add(cert);
            Log("Certificate added to LocalMachine\\My store.");
            store.Close();
        }

        /// <summary>
        /// Builds the JSON object string for a single AutoSelectCertificateForUrls policy entry.
        /// </summary>
        public static string BuildPolicyJson(string pattern, string issuerCn)
        {
            var policyObject = new
            {
                pattern = pattern,
                filter = new
                {
                    ISSUER = new
                    {
                        CN = issuerCn
                    }
                }
            };

            return JsonSerializer.Serialize(policyObject, new JsonSerializerOptions
            {
                WriteIndented = false
            });
        }

        /// <summary>
        /// Sets browser policies for Chrome and Edge via Registry.
        /// Chrome/Edge expect AutoSelectCertificateForUrls as a subkey with numbered string values.
        /// </summary>
        public void SetBrowserPolicies(string policyJson)
        {
            // Chrome policy - stored as subkey with numbered values
            Log("Setting Chrome policy...");
            SetRegistryListPolicy(@"SOFTWARE\Policies\Google\Chrome\AutoSelectCertificateForUrls", policyJson);

            // Edge policy - stored as subkey with numbered values
            Log("Setting Edge policy...");
            SetRegistryListPolicy(@"SOFTWARE\Policies\Microsoft\Edge\AutoSelectCertificateForUrls", policyJson);
        }

        private void SetRegistryListPolicy(string keyPath, string value)
        {
            try
            {
                // Create the subkey for the list policy
                using var key = Registry.LocalMachine.CreateSubKey(keyPath, true);
                if (key == null)
                {
                    throw new Exception($"Failed to create/open registry key: HKLM\\{keyPath}");
                }

                // Clear any existing values first
                foreach (var existingValue in key.GetValueNames())
                {
                    key.DeleteValue(existingValue, false);
                }

                // Set value "1" as the first (and only) policy entry
                key.SetValue("1", value, RegistryValueKind.String);
                Log($"  Registry set: HKLM\\{keyPath}\\1");
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new Exception($"Access denied to registry key HKLM\\{keyPath}. " +
                    $"This may be due to Group Policy restrictions: {ex.Message}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to set registry value at HKLM\\{keyPath}: {ex.Message}");
            }
        }

        #endregion

        #region Logging

        private void InitializeLogFile()
        {
            try
            {
                string logDir = @"C:\ProgramData\CertDeployWizard\logs";
                Directory.CreateDirectory(logDir);
                _logFilePath = Path.Combine(logDir, $"deploy_{DateTime.Now:yyyyMMdd_HHmmss}.log");
                _logWriter = new StreamWriter(_logFilePath, false);
                Log($"Log file created: {_logFilePath}");
                Log($"Installation started at: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                Log("");
            }
            catch (Exception ex)
            {
                // If we can't create log file, continue anyway but warn user
                Invoke(() =>
                {
                    txtLog.AppendText($"Warning: Could not create log file: {ex.Message}\r\n");
                });
            }
        }

        private void CloseLogFile()
        {
            try
            {
                _logWriter?.Flush();
                _logWriter?.Close();
                _logWriter?.Dispose();
                _logWriter = null;
            }
            catch { }
        }

        /// <summary>
        /// Logs a message to both the UI and the log file.
        /// </summary>
        public void Log(string message)
        {
            string timestamp = DateTime.Now.ToString("HH:mm:ss");
            string logLine = $"[{timestamp}] {message}";

            // Write to file
            try
            {
                _logWriter?.WriteLine(logLine);
                _logWriter?.Flush();
            }
            catch { }

            // Write to UI (thread-safe)
            if (txtLog.InvokeRequired)
            {
                txtLog.Invoke(() => txtLog.AppendText(logLine + Environment.NewLine));
            }
            else
            {
                txtLog.AppendText(logLine + Environment.NewLine);
            }
        }

        #endregion

        #region Finish Page Actions

        private void btnOpenChromePolicy_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "chrome",
                    Arguments = "chrome://policy",
                    UseShellExecute = true
                });
            }
            catch
            {
                MessageBox.Show("Could not open Chrome. Please manually navigate to chrome://policy",
                    "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnOpenEdgePolicy_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "msedge",
                    Arguments = "edge://policy",
                    UseShellExecute = true
                });
            }
            catch
            {
                MessageBox.Show("Could not open Edge. Please manually navigate to edge://policy",
                    "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnOpenCertMgr_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "certlm.msc",
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not open Certificate Manager: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnOpenLogFile_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(_logFilePath) && File.Exists(_logFilePath))
            {
                try
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = "notepad.exe",
                        Arguments = _logFilePath,
                        UseShellExecute = true
                    });
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Could not open log file: {ex.Message}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Log file not available.", "Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        #endregion
    }
}
