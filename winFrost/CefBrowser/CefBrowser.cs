using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using WinFrostShared;

namespace CefBrowser
{
    public partial class Form1 : Form
    {
        private WebView2 webView; // field to hold the WebView2 control
        string Url;

        public Form1(string url)
        {
            Url = url;
            InitializeComponent();
            this.FormClosing += Form1_FormClosing;
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            // Create the WebView2 control and add it to the dock panel
            webView = new WebView2();
            webView.Dock = DockStyle.Fill;
            BrowserDock.Controls.Add(webView);

            // Wait for the WebView2 core to be initialized, then navigate.
            // Use a per-user writable data folder; the default resolves next to
            // the executable, which is read-only when installed to Program Files.
            var env = await CoreWebView2Environment.CreateAsync(
                null,
                Shared.DataPath,
                null);
            await webView.EnsureCoreWebView2Async(env);
            webView.Source = new Uri(Url);

            // Restore this window's previous size/location (keyed by URL)
            Rectangle bounds;
            bool maximized;
            if (Shared.LoadWindowGeometry(Url, out bounds, out maximized))
            {
                this.StartPosition = FormStartPosition.Manual;
                this.Bounds = bounds;
                if (maximized)
                {
                    this.WindowState = FormWindowState.Maximized;
                }
            }

            // Set the initial icon from cache or Google favicons (same logic as original CefSharp)
            try
            {
                string iconLocation = Shared.GetIconLocation(Url);
                if (File.Exists(iconLocation))
                {
                    this.Icon = Shared.GetUrlIcon(iconLocation);
                }
                else
                {
                    this.Icon = Shared.GetUrlIcon(string.Format("https://www.google.com/s2/favicons?domain={0}", Shared.GetBaseUrlName(Url)));
                }
            }
            catch (Exception)
            {
                // icon fetch failed; fall back to default form icon
            }

            // Wire up the navigation completed event (for icon extraction from page HTML)
            webView.NavigationCompleted += WebView2_NavigationCompleted;

            // DevTools on launch (optional) – use OpenDevToolsWindow
            if (Shared.DevToolsOn)
            {
                webView.CoreWebView2.OpenDevToolsWindow();
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            Rectangle bounds = (this.WindowState == FormWindowState.Normal) ? this.Bounds : this.RestoreBounds;
            Shared.SaveWindowGeometry(Url, bounds, this.WindowState == FormWindowState.Maximized);
        }

        // --------------------------------------------------------------
        //  Event handler for WebView2 navigation completed
        // --------------------------------------------------------------

        private async void WebView2_NavigationCompleted(object sender, Microsoft.Web.WebView2.Core.CoreWebView2NavigationCompletedEventArgs e)
        {
            try
            {
                // Extract the page source to look for shortcut / link icons
                string html = await webView.CoreWebView2.ExecuteScriptAsync("document.documentElement.outerHTML");
                // The result is a JSON array; strip the outer brackets and quotes for simplicity
                html = html.Trim().TrimStart('[').TrimEnd(']').Trim('"');
                // Remove escaped quotes to make the search easier
                html = html.Replace("\\\"", "\"");

                // Try to find favicon in the HTML
                string iconUrl = Shared.GetIconUrl(html, Url); // Use the URL as fallback

                // Set the form icon from the extracted favicon URL
                this.Icon = Shared.GetUrlIcon(iconUrl);

                // Set the form title from the page title
                this.Text = webView.CoreWebView2.DocumentTitle ?? Url;
            }
            catch (Exception)
            {
                // icon fetch failed; fall back to default form icon
            }
        }
    }
}