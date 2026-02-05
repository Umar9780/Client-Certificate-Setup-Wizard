namespace Client_Certificate_Setup_Wizard
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            // Navigation Panel (Bottom)
            panelNavigation = new Panel();
            btnCancel = new Button();
            btnBack = new Button();
            btnNext = new Button();
            btnInstall = new Button();
            btnFinish = new Button();

            // Page 0: Welcome
            panelWelcome = new Panel();
            lblWelcomeTitle = new Label();
            lblWelcomeDescription = new Label();
            lblAdminStatus = new Label();
            btnRestartAsAdmin = new Button();

            // Page 1: Inputs
            panelInputs = new Panel();
            lblInputsTitle = new Label();
            lblUrlPattern = new Label();
            txtUrlPattern = new TextBox();
            lblIssuerCn = new Label();
            txtIssuerCn = new TextBox();

            // Page 2: File Selection (Client PFX only)
            panelFileSelection = new Panel();
            lblFileSelectionTitle = new Label();
            lblClientPfxPath = new Label();
            txtClientPfxPath = new TextBox();
            btnBrowseClientPfx = new Button();
            lblPfxPassword = new Label();
            txtPfxPassword = new TextBox();

            // Page 3: Review
            panelReview = new Panel();
            lblReviewTitle = new Label();
            txtReviewSummary = new TextBox();

            // Page 4: Install
            panelInstall = new Panel();
            lblInstallTitle = new Label();
            txtLog = new TextBox();

            // Page 5: Finish
            panelFinish = new Panel();
            lblFinishTitle = new Label();
            lblFinishStatus = new Label();
            txtFinishDetails = new TextBox();
            panelFinishButtons = new Panel();
            btnOpenChromePolicy = new Button();
            btnOpenEdgePolicy = new Button();
            btnOpenCertMgr = new Button();
            btnOpenLogFile = new Button();

            // Suspend layout
            panelNavigation.SuspendLayout();
            panelWelcome.SuspendLayout();
            panelInputs.SuspendLayout();
            panelFileSelection.SuspendLayout();
            panelReview.SuspendLayout();
            panelInstall.SuspendLayout();
            panelFinish.SuspendLayout();
            panelFinishButtons.SuspendLayout();
            SuspendLayout();

            // ========================================
            // Navigation Panel
            // ========================================
            panelNavigation.Controls.Add(btnFinish);
            panelNavigation.Controls.Add(btnInstall);
            panelNavigation.Controls.Add(btnNext);
            panelNavigation.Controls.Add(btnBack);
            panelNavigation.Controls.Add(btnCancel);
            panelNavigation.Dock = DockStyle.Bottom;
            panelNavigation.Location = new Point(0, 470);
            panelNavigation.Name = "panelNavigation";
            panelNavigation.Padding = new Padding(10);
            panelNavigation.Size = new Size(784, 60);

            btnCancel.Anchor = AnchorStyles.Right;
            btnCancel.Location = new Point(687, 15);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(85, 30);
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;

            btnBack.Anchor = AnchorStyles.Right;
            btnBack.Location = new Point(500, 15);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(85, 30);
            btnBack.Text = "< Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;

            btnNext.Anchor = AnchorStyles.Right;
            btnNext.Location = new Point(591, 15);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(85, 30);
            btnNext.Text = "Next >";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;

            btnInstall.Anchor = AnchorStyles.Right;
            btnInstall.Location = new Point(591, 15);
            btnInstall.Name = "btnInstall";
            btnInstall.Size = new Size(85, 30);
            btnInstall.Text = "Install";
            btnInstall.UseVisualStyleBackColor = true;
            btnInstall.Visible = false;
            btnInstall.Click += btnInstall_Click;

            btnFinish.Anchor = AnchorStyles.Right;
            btnFinish.Location = new Point(591, 15);
            btnFinish.Name = "btnFinish";
            btnFinish.Size = new Size(85, 30);
            btnFinish.Text = "Finish";
            btnFinish.UseVisualStyleBackColor = true;
            btnFinish.Visible = false;
            btnFinish.Click += btnFinish_Click;

            // ========================================
            // Page 0: Welcome Panel
            // ========================================
            panelWelcome.Controls.Add(btnRestartAsAdmin);
            panelWelcome.Controls.Add(lblAdminStatus);
            panelWelcome.Controls.Add(lblWelcomeDescription);
            panelWelcome.Controls.Add(lblWelcomeTitle);
            panelWelcome.Dock = DockStyle.Fill;
            panelWelcome.Location = new Point(0, 0);
            panelWelcome.Name = "panelWelcome";
            panelWelcome.Padding = new Padding(30);
            panelWelcome.Size = new Size(784, 470);

            lblWelcomeTitle.AutoSize = true;
            lblWelcomeTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblWelcomeTitle.Location = new Point(30, 30);
            lblWelcomeTitle.Name = "lblWelcomeTitle";
            lblWelcomeTitle.Size = new Size(400, 32);
            lblWelcomeTitle.Text = "Client Certificate Setup Wizard";

            lblWelcomeDescription.Location = new Point(30, 80);
            lblWelcomeDescription.Name = "lblWelcomeDescription";
            lblWelcomeDescription.Size = new Size(700, 120);
            lblWelcomeDescription.Text = "This wizard will help you install the client certificate and configure browser policies " +
                "for automatic client certificate selection.\r\n\r\n" +
                "The wizard will perform the following actions:\r\n" +
                "• Install Client certificate into Personal certificate store (LocalMachine\\My)\r\n" +
                "• Configure Chrome and Edge auto-select certificate policies\r\n\r\n" +
                "This application requires Administrator privileges to modify certificate stores and registry.";

            lblAdminStatus.AutoSize = true;
            lblAdminStatus.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblAdminStatus.Location = new Point(30, 220);
            lblAdminStatus.Name = "lblAdminStatus";
            lblAdminStatus.Size = new Size(200, 20);
            lblAdminStatus.Text = "Checking administrator status...";

            btnRestartAsAdmin.Location = new Point(30, 260);
            btnRestartAsAdmin.Name = "btnRestartAsAdmin";
            btnRestartAsAdmin.Size = new Size(180, 35);
            btnRestartAsAdmin.Text = "Restart as Administrator";
            btnRestartAsAdmin.UseVisualStyleBackColor = true;
            btnRestartAsAdmin.Visible = false;
            btnRestartAsAdmin.Click += btnRestartAsAdmin_Click;

            // ========================================
            // Page 1: Inputs Panel
            // ========================================
            panelInputs.Controls.Add(txtIssuerCn);
            panelInputs.Controls.Add(lblIssuerCn);
            panelInputs.Controls.Add(txtUrlPattern);
            panelInputs.Controls.Add(lblUrlPattern);
            panelInputs.Controls.Add(lblInputsTitle);
            panelInputs.Dock = DockStyle.Fill;
            panelInputs.Location = new Point(0, 0);
            panelInputs.Name = "panelInputs";
            panelInputs.Padding = new Padding(30);
            panelInputs.Size = new Size(784, 470);
            panelInputs.Visible = false;

            lblInputsTitle.AutoSize = true;
            lblInputsTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblInputsTitle.Location = new Point(30, 30);
            lblInputsTitle.Name = "lblInputsTitle";
            lblInputsTitle.Size = new Size(250, 25);
            lblInputsTitle.Text = "Certificate Policy Configuration";

            lblUrlPattern.AutoSize = true;
            lblUrlPattern.Location = new Point(30, 90);
            lblUrlPattern.Name = "lblUrlPattern";
            lblUrlPattern.Size = new Size(250, 15);
            lblUrlPattern.Text = "Target URL Pattern (for certificate auto-selection):";

            txtUrlPattern.Location = new Point(30, 115);
            txtUrlPattern.Name = "txtUrlPattern";
            txtUrlPattern.Size = new Size(450, 23);
            txtUrlPattern.Text = "https://20.83.30.84/*";

            lblIssuerCn.AutoSize = true;
            lblIssuerCn.Location = new Point(30, 160);
            lblIssuerCn.Name = "lblIssuerCn";
            lblIssuerCn.Size = new Size(280, 15);
            lblIssuerCn.Text = "Issuer CN (Common Name of the certificate issuer):";

            txtIssuerCn.Location = new Point(30, 185);
            txtIssuerCn.Name = "txtIssuerCn";
            txtIssuerCn.Size = new Size(450, 23);
            txtIssuerCn.Text = "test-daviddevmachine-CA";

            // ========================================
            // Page 2: File Selection Panel (Client PFX only)
            // ========================================
            panelFileSelection.Controls.Add(txtPfxPassword);
            panelFileSelection.Controls.Add(lblPfxPassword);
            panelFileSelection.Controls.Add(btnBrowseClientPfx);
            panelFileSelection.Controls.Add(txtClientPfxPath);
            panelFileSelection.Controls.Add(lblClientPfxPath);
            panelFileSelection.Controls.Add(lblFileSelectionTitle);
            panelFileSelection.Dock = DockStyle.Fill;
            panelFileSelection.Location = new Point(0, 0);
            panelFileSelection.Name = "panelFileSelection";
            panelFileSelection.Padding = new Padding(30);
            panelFileSelection.Size = new Size(784, 470);
            panelFileSelection.Visible = false;

            lblFileSelectionTitle.AutoSize = true;
            lblFileSelectionTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblFileSelectionTitle.Location = new Point(30, 30);
            lblFileSelectionTitle.Name = "lblFileSelectionTitle";
            lblFileSelectionTitle.Size = new Size(200, 25);
            lblFileSelectionTitle.Text = "Select Client Certificate";

            lblClientPfxPath.AutoSize = true;
            lblClientPfxPath.Location = new Point(30, 90);
            lblClientPfxPath.Name = "lblClientPfxPath";
            lblClientPfxPath.Size = new Size(230, 15);
            lblClientPfxPath.Text = "Client Certificate (.pfx or .p12 file):";

            txtClientPfxPath.Location = new Point(30, 115);
            txtClientPfxPath.Name = "txtClientPfxPath";
            txtClientPfxPath.Size = new Size(550, 23);
            txtClientPfxPath.TextChanged += txtClientPfxPath_TextChanged;

            btnBrowseClientPfx.Location = new Point(590, 114);
            btnBrowseClientPfx.Name = "btnBrowseClientPfx";
            btnBrowseClientPfx.Size = new Size(100, 25);
            btnBrowseClientPfx.Text = "Browse...";
            btnBrowseClientPfx.UseVisualStyleBackColor = true;
            btnBrowseClientPfx.Click += btnBrowseClientPfx_Click;

            lblPfxPassword.AutoSize = true;
            lblPfxPassword.Location = new Point(30, 165);
            lblPfxPassword.Name = "lblPfxPassword";
            lblPfxPassword.Size = new Size(200, 15);
            lblPfxPassword.Text = "PFX Password (leave blank if none):";

            txtPfxPassword.Location = new Point(30, 190);
            txtPfxPassword.Name = "txtPfxPassword";
            txtPfxPassword.PasswordChar = '•';
            txtPfxPassword.Size = new Size(300, 23);

            // ========================================
            // Page 3: Review Panel
            // ========================================
            panelReview.Controls.Add(txtReviewSummary);
            panelReview.Controls.Add(lblReviewTitle);
            panelReview.Dock = DockStyle.Fill;
            panelReview.Location = new Point(0, 0);
            panelReview.Name = "panelReview";
            panelReview.Padding = new Padding(30);
            panelReview.Size = new Size(784, 470);
            panelReview.Visible = false;

            lblReviewTitle.AutoSize = true;
            lblReviewTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblReviewTitle.Location = new Point(30, 30);
            lblReviewTitle.Name = "lblReviewTitle";
            lblReviewTitle.Size = new Size(200, 25);
            lblReviewTitle.Text = "Review Your Selections";

            txtReviewSummary.Location = new Point(30, 70);
            txtReviewSummary.Multiline = true;
            txtReviewSummary.Name = "txtReviewSummary";
            txtReviewSummary.ReadOnly = true;
            txtReviewSummary.ScrollBars = ScrollBars.Vertical;
            txtReviewSummary.Size = new Size(700, 350);
            txtReviewSummary.Font = new Font("Consolas", 9.5F);
            txtReviewSummary.BackColor = SystemColors.Window;

            // ========================================
            // Page 4: Install Panel
            // ========================================
            panelInstall.Controls.Add(txtLog);
            panelInstall.Controls.Add(lblInstallTitle);
            panelInstall.Dock = DockStyle.Fill;
            panelInstall.Location = new Point(0, 0);
            panelInstall.Name = "panelInstall";
            panelInstall.Padding = new Padding(30);
            panelInstall.Size = new Size(784, 470);
            panelInstall.Visible = false;

            lblInstallTitle.AutoSize = true;
            lblInstallTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblInstallTitle.Location = new Point(30, 30);
            lblInstallTitle.Name = "lblInstallTitle";
            lblInstallTitle.Size = new Size(200, 25);
            lblInstallTitle.Text = "Installation Progress";

            txtLog.Location = new Point(30, 70);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = ScrollBars.Both;
            txtLog.Size = new Size(700, 350);
            txtLog.Font = new Font("Consolas", 9F);
            txtLog.BackColor = Color.Black;
            txtLog.ForeColor = Color.LightGreen;
            txtLog.WordWrap = false;

            // ========================================
            // Page 5: Finish Panel
            // ========================================
            panelFinish.Controls.Add(panelFinishButtons);
            panelFinish.Controls.Add(txtFinishDetails);
            panelFinish.Controls.Add(lblFinishStatus);
            panelFinish.Controls.Add(lblFinishTitle);
            panelFinish.Dock = DockStyle.Fill;
            panelFinish.Location = new Point(0, 0);
            panelFinish.Name = "panelFinish";
            panelFinish.Padding = new Padding(30);
            panelFinish.Size = new Size(784, 470);
            panelFinish.Visible = false;

            lblFinishTitle.AutoSize = true;
            lblFinishTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblFinishTitle.Location = new Point(30, 30);
            lblFinishTitle.Name = "lblFinishTitle";
            lblFinishTitle.Size = new Size(150, 25);
            lblFinishTitle.Text = "Setup Complete";

            lblFinishStatus.AutoSize = true;
            lblFinishStatus.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblFinishStatus.Location = new Point(30, 70);
            lblFinishStatus.Name = "lblFinishStatus";
            lblFinishStatus.Size = new Size(200, 21);
            lblFinishStatus.Text = "Status";

            txtFinishDetails.Location = new Point(30, 100);
            txtFinishDetails.Multiline = true;
            txtFinishDetails.Name = "txtFinishDetails";
            txtFinishDetails.ReadOnly = true;
            txtFinishDetails.ScrollBars = ScrollBars.Vertical;
            txtFinishDetails.Size = new Size(700, 200);
            txtFinishDetails.Font = new Font("Segoe UI", 9.5F);
            txtFinishDetails.BackColor = SystemColors.Window;

            // Finish Buttons Panel
            panelFinishButtons.Location = new Point(30, 320);
            panelFinishButtons.Name = "panelFinishButtons";
            panelFinishButtons.Size = new Size(700, 100);

            panelFinishButtons.Controls.Add(btnOpenChromePolicy);
            panelFinishButtons.Controls.Add(btnOpenEdgePolicy);
            panelFinishButtons.Controls.Add(btnOpenCertMgr);
            panelFinishButtons.Controls.Add(btnOpenLogFile);

            btnOpenChromePolicy.Location = new Point(0, 10);
            btnOpenChromePolicy.Name = "btnOpenChromePolicy";
            btnOpenChromePolicy.Size = new Size(160, 35);
            btnOpenChromePolicy.Text = "Open Chrome Policy";
            btnOpenChromePolicy.UseVisualStyleBackColor = true;
            btnOpenChromePolicy.Click += btnOpenChromePolicy_Click;

            btnOpenEdgePolicy.Location = new Point(170, 10);
            btnOpenEdgePolicy.Name = "btnOpenEdgePolicy";
            btnOpenEdgePolicy.Size = new Size(160, 35);
            btnOpenEdgePolicy.Text = "Open Edge Policy";
            btnOpenEdgePolicy.UseVisualStyleBackColor = true;
            btnOpenEdgePolicy.Click += btnOpenEdgePolicy_Click;

            btnOpenCertMgr.Location = new Point(340, 10);
            btnOpenCertMgr.Name = "btnOpenCertMgr";
            btnOpenCertMgr.Size = new Size(160, 35);
            btnOpenCertMgr.Text = "Open certlm.msc";
            btnOpenCertMgr.UseVisualStyleBackColor = true;
            btnOpenCertMgr.Click += btnOpenCertMgr_Click;

            btnOpenLogFile.Location = new Point(510, 10);
            btnOpenLogFile.Name = "btnOpenLogFile";
            btnOpenLogFile.Size = new Size(160, 35);
            btnOpenLogFile.Text = "View Log File";
            btnOpenLogFile.UseVisualStyleBackColor = true;
            btnOpenLogFile.Click += btnOpenLogFile_Click;

            // ========================================
            // MainForm
            // ========================================
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 530);
            Controls.Add(panelWelcome);
            Controls.Add(panelInputs);
            Controls.Add(panelFileSelection);
            Controls.Add(panelReview);
            Controls.Add(panelInstall);
            Controls.Add(panelFinish);
            Controls.Add(panelNavigation);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Client Certificate Setup Wizard";

            panelNavigation.ResumeLayout(false);
            panelWelcome.ResumeLayout(false);
            panelWelcome.PerformLayout();
            panelInputs.ResumeLayout(false);
            panelInputs.PerformLayout();
            panelFileSelection.ResumeLayout(false);
            panelFileSelection.PerformLayout();
            panelReview.ResumeLayout(false);
            panelReview.PerformLayout();
            panelInstall.ResumeLayout(false);
            panelInstall.PerformLayout();
            panelFinish.ResumeLayout(false);
            panelFinish.PerformLayout();
            panelFinishButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        // Navigation
        private Panel panelNavigation;
        private Button btnCancel;
        private Button btnBack;
        private Button btnNext;
        private Button btnInstall;
        private Button btnFinish;

        // Page 0: Welcome
        private Panel panelWelcome;
        private Label lblWelcomeTitle;
        private Label lblWelcomeDescription;
        private Label lblAdminStatus;
        private Button btnRestartAsAdmin;

        // Page 1: Inputs
        private Panel panelInputs;
        private Label lblInputsTitle;
        private Label lblUrlPattern;
        private TextBox txtUrlPattern;
        private Label lblIssuerCn;
        private TextBox txtIssuerCn;

        // Page 2: File Selection (Client PFX only)
        private Panel panelFileSelection;
        private Label lblFileSelectionTitle;
        private Label lblClientPfxPath;
        private TextBox txtClientPfxPath;
        private Button btnBrowseClientPfx;
        private Label lblPfxPassword;
        private TextBox txtPfxPassword;

        // Page 3: Review
        private Panel panelReview;
        private Label lblReviewTitle;
        private TextBox txtReviewSummary;

        // Page 4: Install
        private Panel panelInstall;
        private Label lblInstallTitle;
        private TextBox txtLog;

        // Page 5: Finish
        private Panel panelFinish;
        private Label lblFinishTitle;
        private Label lblFinishStatus;
        private TextBox txtFinishDetails;
        private Panel panelFinishButtons;
        private Button btnOpenChromePolicy;
        private Button btnOpenEdgePolicy;
        private Button btnOpenCertMgr;
        private Button btnOpenLogFile;
    }
}
