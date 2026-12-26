using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.IO;
using System.Net;
using System.Web;
using System.Text.RegularExpressions;
using System.Drawing;
using System.Windows.Forms;

namespace WinFrostShared
{
    public static class Shared
    {
        // Per-user settings/config storage so the app never writes next to its
        // executable (read-only when installed to Program Files).
        private static readonly string UserConfigPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "winFrost", "WinFrost.settings.config");
        public static string GetTitle(string html)
        {
            if (html.IndexOf("<title>", 0, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                html = html.Substring(html.IndexOf("<title>", 0, StringComparison.OrdinalIgnoreCase) + 7);
                html = html.Substring(0, html.IndexOf("<", StringComparison.OrdinalIgnoreCase));
                return html;
            }
            return string.Empty;
        }

        public static string GetIconLocation(string url)
        {
            return IconPath + "\\" + GetBaseUrlName(url) + ".ico";
        }

        public static string GetBaseUrlName(string url)
        {
            string Base = url.Trim();
            // strip any scheme prefix (http://, https://, ftp://, .)
            if (Base.Contains("://"))
            {
                Base = Base.Substring(Base.IndexOf("://") + 3);
            }
            else if (Base.StartsWith("//"))
            {
                Base = Base.Substring(2);
            }
            // trim leading slashes for relative paths like "/relative/path"
            Base = Base.TrimStart('/');

            if (Base.Contains("/"))
            {
                Base = Base.Substring(0, Base.IndexOf("/"));
            }
            return Base;
        }

        public static string GetIconUrl(string html, string fallbackUrl)
        {
            const string TestShortcut = @"<link rel=""shortcut icon"" href="""; 
            const string TestShortcutOld = @"""shortcut icon"" href="""; 
            const string TestIcon = @"<link rel=""icon"" href="""; 
            const string TestIconOld = @"link rel=""icon"" href="""; 

            string first = null;
            string iconUrl = null;

            // Try shortcut icon (newer format)
            if (html.IndexOf(TestShortcut, StringComparison.OrdinalIgnoreCase) > 0)
            {
                int index = html.IndexOf(TestShortcut, StringComparison.OrdinalIgnoreCase);
                first = html.Substring(index + TestShortcut.Length);
            }
            // Try shortcut icon (older format)
            else if (html.IndexOf(TestShortcutOld, StringComparison.OrdinalIgnoreCase) > 0)
            {
                int index = html.IndexOf(TestShortcutOld, StringComparison.OrdinalIgnoreCase);
                first = html.Substring(index + TestShortcutOld.Length);
            }
            // Try icon (newer format)
            else if (html.IndexOf(TestIcon, StringComparison.OrdinalIgnoreCase) > 0)
            {
                int index = html.IndexOf(TestIcon, StringComparison.OrdinalIgnoreCase);
                first = html.Substring(index + TestIcon.Length);
            }
            // Try icon (older format)
            else if (html.IndexOf(TestIconOld, StringComparison.OrdinalIgnoreCase) > 0)
            {
                int index = html.IndexOf(TestIconOld, StringComparison.OrdinalIgnoreCase);
                first = html.Substring(index + TestIconOld.Length);
            }

            if (first != null && first.Length > 0)
            {
                // Find the closing quote after the href value
                int endQuote = first.IndexOf('"');
                if (endQuote > 0)
                {
                    iconUrl = first.Substring(0, endQuote);
                }
            }

            // Resolve relative URLs using fallbackUrl if needed
            if (!string.IsNullOrWhiteSpace(iconUrl) && !iconUrl.StartsWith("http://") && !iconUrl.StartsWith("https://") && !iconUrl.StartsWith("//"))
            {
                // If iconUrl is relative (starts with /), make it absolute from the domain
                if (iconUrl.StartsWith("/"))
                {
                    // Extract domain from fallbackUrl
                    string domain = "";
                    if (fallbackUrl.StartsWith("http://") || fallbackUrl.StartsWith("https://"))
                    {
                        domain = fallbackUrl.Split('/')[2];
                    }
                    else if (fallbackUrl.StartsWith("//"))
                    {
                        domain = fallbackUrl.Substring(2).Split('/')[0];
                    }
                    else
                    {
                        // For relative URLs without scheme (like "example.com/favicon.ico")
                        domain = fallbackUrl.Split('/')[0];
                    }
                    
                    if (!string.IsNullOrEmpty(domain))
                    {
                        iconUrl = "https://" + domain + iconUrl;
                    }
                }
                // Otherwise, it's already absolute (has scheme)
            }

            if (string.IsNullOrWhiteSpace(iconUrl) && !string.IsNullOrWhiteSpace(fallbackUrl))
            {
                // Fall back on Google's FavIcon cache
                string Base = GetBaseUrlName(fallbackUrl);
                return string.Format("https://www.google.com/s2/favicons?domain={0}", Base);
            }

            return iconUrl;
        }

        public static Icon GetUrlIcon(string IconLocation)
        {
            if (File.Exists(IconLocation))
            {
                return new Icon(IconLocation);
            }
            if (IconLocation.StartsWith(@"//"))
            {
                IconLocation = "https:" + IconLocation;
            }
            try
            {
                return Icon.FromHandle(GetBitmapIcon(IconLocation).GetHicon());
            }
            catch (Exception)
            {
                // icon fetch failed; fall back to default form icon
                return SystemIcons.Application;
            }
        }

        public static Bitmap GetBitmapIcon(string IconLocation)
        {
            if (File.Exists(IconLocation))
            {
                return new Bitmap(Image.FromFile(IconLocation));
            }
            if (IconLocation.StartsWith(@"//"))
            {
                IconLocation = "https:" + IconLocation;
            }
            using (var wc = new WebClient())
            {
                wc.Headers.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/125.0.0.0 Safari/537.36");
                try
                {
                    return new Bitmap(Image.FromStream(new MemoryStream(wc.DownloadData(IconLocation))));
                }
                catch (Exception)
                {
                    return null;
                }
            }
        }

        public static string BrowserDll { get { return ReadSetting("browser"); } }

        public static string ReadAppSetting(string setting)
        {
            return ReadSetting(setting);
        }

        public static void WriteAppSeting(string setting, string value)
        {
            AddUpdateAppSettings(setting, value);
        }

        public static Boolean CacheEnabled
        {
            get
            {
                string Item = ReadSetting("CacheEnabled");
                if (!string.IsNullOrWhiteSpace(Item)) { return Boolean.Parse(Item); }
                return false;
            }
            set { AddUpdateAppSettings("CacheEnabled", value.ToString()); }
        }

        public static Boolean DevToolsOn
        {
            get
            {
                string Item = ReadSetting("DevToolsEnabled");
                if (!string.IsNullOrWhiteSpace(Item)) { return Boolean.Parse(Item); }
                return false;
            }
            set { AddUpdateAppSettings("DevToolsEnabled", value.ToString()); }
        }

        public static Boolean PluginsAllowed
        {
            get
            {
                string Item = ReadSetting("PluginsAllowed");
                if (!string.IsNullOrWhiteSpace(Item)) { return Boolean.Parse(Item); }
                return true; //by default, enabled
            }
            set { AddUpdateAppSettings("PluginsAllowed", value.ToString()); }
        }

        public static string CacheLocation
        {
            get
            {
                string Item = ReadSetting("CacheLocation");
                if (string.IsNullOrWhiteSpace(Item)) { return Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + @"\winFrost"; }
                return Item;
            }
            set { AddUpdateAppSettings("CacheLocation", value.ToString()); }
        }

        public static string DataPath
        {
            get
            {
                if (!System.IO.Directory.Exists(CacheLocation + @"\Data"))
                {
                    System.IO.Directory.CreateDirectory(CacheLocation + @"\Icons");
                }
                return CacheLocation + @"\Data";
            }
        }

        public static string IconPath
        {
            get
            {
                if (!System.IO.Directory.Exists(CacheLocation + @"\Icons"))
                {
                    System.IO.Directory.CreateDirectory(CacheLocation + @"\Icons");
                }
                return CacheLocation + @"\Icons";
            }
        }

        // -----------------------------------------------------------------
        // Window geometry persistence (keyed per window identity)
        // Stored as "x,y,width,height,maximized" in the app settings so
        // each site-specific window remembers its own size/position across
        // launches. A saved position that no longer intersects any connected
        // monitor (e.g. a screen was removed) is ignored so the window
        // never opens off-screen.
        // -----------------------------------------------------------------

        private static string GeometrySettingKey(string key)
        {
            string normalized = string.IsNullOrWhiteSpace(key) ? "__default__" : key.Trim();
            return "WindowGeometry:" + normalized.ToLowerInvariant();
        }

        public static void SaveWindowGeometry(string key, Rectangle bounds, bool maximized)
        {
            AddUpdateAppSettings(GeometrySettingKey(key),
                string.Format("{0},{1},{2},{3},{4}", bounds.X, bounds.Y, bounds.Width, bounds.Height, maximized ? 1 : 0));
        }

        public static bool LoadWindowGeometry(string key, out Rectangle bounds, out bool maximized)
        {
            bounds = Rectangle.Empty;
            maximized = false;

            string raw = ReadSetting(GeometrySettingKey(key));
            if (string.IsNullOrWhiteSpace(raw)) return false;

            string[] parts = raw.Split(',');
            if (parts.Length != 5) return false;

            int x, y, w, h, max;
            if (!int.TryParse(parts[0], out x) || !int.TryParse(parts[1], out y) ||
                !int.TryParse(parts[2], out w) || !int.TryParse(parts[3], out h) ||
                !int.TryParse(parts[4], out max))
            {
                return false;
            }

            if (w <= 0 || h <= 0) return false;

            Rectangle candidate = new Rectangle(x, y, w, h);

            // Safety: ignore geometry that no longer intersects any connected screen.
            bool onScreen = false;
            foreach (Screen screen in Screen.AllScreens)
            {
                if (screen.WorkingArea.IntersectsWith(candidate))
                {
                    onScreen = true;
                    break;
                }
            }
            if (!onScreen) return false;

            bounds = candidate;
            maximized = max == 1;
            return true;
        }

        private static void AddUpdateAppSettings(string key, string value)
        {
            try
            {
                var configFile = ConfigurationManager.OpenMappedExeConfiguration(
                    new ExeConfigurationFileMap { ExeConfigFilename = UserConfigPath }, ConfigurationUserLevel.None);
                var settings = configFile.AppSettings.Settings;
                if (settings[key] == null) { settings.Add(key, value); }
                else { settings[key].Value = value; }
                configFile.Save(ConfigurationSaveMode.Modified);
                ConfigurationManager.RefreshSection(configFile.AppSettings.SectionInformation.Name);
            }
            catch (Exception)
            {
                // Swallow – the user-config folder (%LOCALAPPDATA%) is always writable.
            }
        }

        private static void RemoveAppSetting(string key)
        {
            try
            {
                var configFile = ConfigurationManager.OpenMappedExeConfiguration(
                    new ExeConfigurationFileMap { ExeConfigFilename = UserConfigPath }, ConfigurationUserLevel.None);
                var settings = configFile.AppSettings.Settings;
                if (settings[key] != null)
                {
                    settings.Remove(key);
                    configFile.Save(ConfigurationSaveMode.Modified);
                    ConfigurationManager.RefreshSection(configFile.AppSettings.SectionInformation.Name);
                }
            }
            catch (Exception) { }
        }

        private static string ReadSetting(string key)
        {
            try
            {
                // Try user config first (per-app data folder, writable for standard users)
                var userCfg = ConfigurationManager.OpenMappedExeConfiguration(
                    new ExeConfigurationFileMap { ExeConfigFilename = UserConfigPath }, ConfigurationUserLevel.None);
                string value = userCfg.AppSettings.Settings[key] as string;
                if (!string.IsNullOrEmpty(value)) { return value; }
                return ConfigurationManager.AppSettings[key];
            }
            catch (Exception)
            {
                return null;
            }
        }

        private static string FetchPageHtml(string url)
        {
            if (string.IsNullOrWhiteSpace(url)) return string.Empty;

            try
            {
                using (var client = new WebClient())
                {
                    client.Headers.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/125.0.0.0 Safari/537.36");
                    var data = client.DownloadData(url);
                    return Encoding.UTF8.GetString(data);
                }
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }
    }
}