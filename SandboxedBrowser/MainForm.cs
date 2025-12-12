using System;
using System.IO;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using Timer = System.Windows.Forms.Timer;

namespace SandboxedBrowser
{
    public partial class MainForm : Form
    {
        private WebView2 webView = null!;
        private TextBox urlTextBox = null!;
        private Button launchButton = null!;
        private Label statusLabel = null!;
        private Label cookieCountLabel = null!;
        private string tempDataDir = null!;
        private int cookiesBlocked = 0;

        public MainForm()
        {
            InitializeComponent();
            SetupSandboxEnvironment();
        }

        private void InitializeComponent()
        {
            this.Text = "Sandboxed Browser";
            this.Size = new System.Drawing.Size(1200, 800);
            this.StartPosition = FormStartPosition.CenterScreen;

            var urlLabel = new Label
            {
                Text = "URL:",
                Location = new System.Drawing.Point(10, 15),
                Size = new System.Drawing.Size(40, 23)
            };

            urlTextBox = new TextBox
            {
                Location = new System.Drawing.Point(55, 12),
                Size = new System.Drawing.Size(400, 23),
                Text = "https://www.google.com"
            };

            launchButton = new Button
            {
                Text = "Launch Sandboxed Browser",
                Location = new System.Drawing.Point(465, 10),
                Size = new System.Drawing.Size(180, 27)
            };
            launchButton.Click += LaunchButton_Click;

            statusLabel = new Label
            {
                Text = "Status: Ready",
                Location = new System.Drawing.Point(10, 45),
                Size = new System.Drawing.Size(300, 23),
                ForeColor = System.Drawing.Color.Green
            };

            cookieCountLabel = new Label
            {
                Text = "Cookies Blocked: 0",
                Location = new System.Drawing.Point(320, 45),
                Size = new System.Drawing.Size(200, 23),
                ForeColor = System.Drawing.Color.Blue
            };

            webView = new WebView2
            {
                Location = new System.Drawing.Point(10, 75),
                Size = new System.Drawing.Size(1165, 680),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            this.Controls.AddRange(new Control[] { urlLabel, urlTextBox, launchButton, statusLabel, cookieCountLabel, webView });
        }

        private void SetupSandboxEnvironment()
        {
            tempDataDir = Path.Combine(Path.GetTempPath(), "SandboxedBrowser_" + Guid.NewGuid().ToString("N")[..8]);
            Directory.CreateDirectory(tempDataDir);
            statusLabel.Text = "Status: Sandbox Environment Created";
        }

        private async void LaunchButton_Click(object? sender, EventArgs e)
        {
            try
            {
                statusLabel.Text = "Status: Initializing Sandboxed Browser...";
                statusLabel.ForeColor = System.Drawing.Color.Orange;

                var environment = await CoreWebView2Environment.CreateAsync(
                    browserExecutableFolder: null,
                    userDataFolder: tempDataDir,
                    options: new CoreWebView2EnvironmentOptions
                    {
                        AdditionalBrowserArguments = "--disable-web-security --disable-features=VizDisplayCompositor --no-sandbox --disable-extensions --disable-plugins --incognito"
                    });

                await webView.EnsureCoreWebView2Async(environment);
                ConfigureSandboxSettings();
                webView.CoreWebView2.Navigate(urlTextBox.Text);

                statusLabel.Text = "Status: Sandboxed Browser Active";
                statusLabel.ForeColor = System.Drawing.Color.Green;
            }
            catch (Exception ex)
            {
                statusLabel.Text = $"Status: Error - {ex.Message}";
                statusLabel.ForeColor = System.Drawing.Color.Red;
                MessageBox.Show($"Failed to initialize: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureSandboxSettings()
        {
            var settings = webView.CoreWebView2.Settings;
            settings.IsScriptEnabled = true;
            settings.AreDefaultScriptDialogsEnabled = false;
            settings.AreDevToolsEnabled = false;
            settings.AreHostObjectsAllowed = false;
            settings.IsWebMessageEnabled = false;
            settings.IsGeneralAutofillEnabled = false;
            settings.IsPasswordAutosaveEnabled = false;

            var timer = new Timer { Interval = 3000 };
            timer.Tick += async (s, e) => await ClearAllCookies();
            timer.Start();
        }

        private async System.Threading.Tasks.Task ClearAllCookies()
        {
            try
            {
                var cookieManager = webView.CoreWebView2.CookieManager;
                var cookies = await cookieManager.GetCookiesAsync(null);
                
                foreach (var cookie in cookies)
                {
                    cookieManager.DeleteCookie(cookie);
                    cookiesBlocked++;
                }
                
                if (cookies.Count > 0)
                {
                    UpdateCookieCount();
                }
            }
            catch { }
        }

        private void UpdateCookieCount()
        {
            if (cookieCountLabel.InvokeRequired)
            {
                cookieCountLabel.Invoke(new Action(() => cookieCountLabel.Text = $"Cookies Blocked: {cookiesBlocked}"));
            }
            else
            {
                cookieCountLabel.Text = $"Cookies Blocked: {cookiesBlocked}";
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            CleanupSandbox();
            base.OnFormClosed(e);
        }

        private void CleanupSandbox()
        {
            try
            {
                webView?.Dispose();
                if (Directory.Exists(tempDataDir))
                {
                    Directory.Delete(tempDataDir, true);
                }
            }
            catch { }
        }
    }
}