using System;
using Xunit;
using WinFrostShared;

namespace WinFrost.Tests
{
    public class SharedTests
    {
        [Theory]
        [InlineData("<html><title>My Page</title></html>", "My Page")]
        [InlineData("plain text", "")]
        [InlineData("<html></html>", "")]
        public void GetTitle_ExtractsTitle(string html, string expected)
        {
            Assert.Equal(expected, Shared.GetTitle(html));
        }

        [Theory]
        [InlineData("http://example.com/path/to/page", "example.com")]
        [InlineData("https://sub.domain.com/a/b", "sub.domain.com")]
        [InlineData("ftp://files.com/file.txt", "files.com")]
        [InlineData("/relative/path", "relative")]
        [InlineData("no.scheme", "no.scheme")]
        public void GetBaseUrlName_ReturnsCorrectHost(string url, string expected)
        {
            Assert.Equal(expected, Shared.GetBaseUrlName(url));
        }

        [Theory]
        [InlineData(@"<html><head><link rel=""shortcut icon"" href=""http://example.com/icon.ico"" /></head></html>", "http://example.com/icon.ico")]
        [InlineData(@"<html><head><link rel=""icon"" href=""https://example.org/favicon.png"" /></head></html>", "https://example.org/favicon.png")]
        [InlineData("plain html", "https://www.google.com/s2/favicons?domain=example.com")]
        public void GetIconUrl_ParsesHtmlCorrectly(string html, string expectedUrl)
        {
            Assert.Equal(expectedUrl, Shared.GetIconUrl(html, "http://example.com"));
        }
    }
}