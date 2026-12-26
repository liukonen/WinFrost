using System;
using System.Linq;
using Xunit;
using System.Windows.Forms;
using winFrost.winFrostInterface;

namespace WinFrost.Tests
{
    public class CefBrowserTests
    {
        [Fact]
        public void CefBrowser_Properties_AreSet()
        {
            var browser = new global::CefBrowser.CefBrowser();

            Assert.False(string.IsNullOrWhiteSpace(browser.License));
            Assert.Matches(@"WebView2 \d+", browser.Name);
            Assert.Equal("WebView2", browser.version);
        }

        [Fact]
        public void CefBrowser_BrowserSettings_ContainsMenuItems()
        {
            winFrost.winFrostInterface.WinFrostBrowserInterface browser = new global::CefBrowser.CefBrowser();

            // BrowserSettings is an explicit interface member – access via the interface
            var settings = browser.BrowserSettings;
            Assert.NotNull(settings);
            Assert.True(settings.Length > 0);
        }

        [Fact]
        public void CefBrowser_Browser_ReturnsFormInstance()
        {
            winFrost.winFrostInterface.WinFrostBrowserInterface browser = new global::CefBrowser.CefBrowser();
            browser.LoadUrl = "https://example.com";

            var form = browser.Browser;   // returns new Form1(url)
            Assert.NotNull(form);
            Assert.IsType<Form>(form);
        }
    }
}