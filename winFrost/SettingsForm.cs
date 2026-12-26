using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

namespace winFrost
{
    public partial class SettingsForm : Form
    {
        winFrostInterface.WinFrostBrowserInterface Main;

        public SettingsForm(winFrostInterface.WinFrostBrowserInterface MainI)
        {
            Main = MainI;
            InitializeComponent();
            this.FormClosing += SettingsForm_FormClosing;
        }

        private Icon ActiveBitmap;

        private void exitToolStripMenuItem2_Click(object sender, EventArgs e) { this.Close();}

        private void SettingsForm_Load(object sender, EventArgs e)
        {
            this.Text = "WinFrost -" + Main.Name;
            // miBrowserSettings / Browser Settings menu items removed (legacy CefSharp toggles)
            SetCacheDisplay(global::WinFrostShared.Shared.CacheEnabled);

            // Restore saved window geometry (if any)
            Rectangle bounds;
            bool maximized;
            if (global::WinFrostShared.Shared.LoadWindowGeometry("__settings__", out bounds, out maximized))
            {
                this.StartPosition = FormStartPosition.Manual;
                this.Bounds = bounds;
                if (maximized)
                {
                    this.WindowState = FormWindowState.Maximized;
                }
            }
        }

        private void SettingsForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Rectangle bounds = (this.WindowState == FormWindowState.Normal) ? this.Bounds : this.RestoreBounds;
            global::WinFrostShared.Shared.SaveWindowGeometry("__settings__", bounds, this.WindowState == FormWindowState.Maximized);
        }

        private void ResetForm()
        {
            textBox1.Clear();
            textBox2.Clear();
            pictureBox1.Image = null;
            ActiveBitmap = null;
            checkBox1.Checked = false;
            checkBox2.Checked = false;
        }

        private void SetCacheDisplay(Boolean Active)
        {
            enableToolStripMenuItem1.Checked = Active;
            disableToolStripMenuItem1.Checked = !Active;
            locationToolStripMenuItem.Enabled = Active;
        }

        private void enableToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            global::WinFrostShared.Shared.CacheEnabled = true;
            SetCacheDisplay(true);
        }

        private void locationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                DialogResult result = fbd.ShowDialog();

                if (result == DialogResult.OK && !string.IsNullOrWhiteSpace(fbd.SelectedPath))
                {
                    global::WinFrostShared.Shared.CacheLocation = fbd.SelectedPath;
                }
            }
        }

        private void disableToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            global::WinFrostShared.Shared.CacheEnabled = false;
            SetCacheDisplay(false);
        }

        private void Auto_Click(object sender, EventArgs e)
        {
            AutoPull();
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            AutoPull();
        }

        private void AutoPull()
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text)) return;

            try
            {
                using (var client = new System.Net.WebClient())
                {
                    client.Headers.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/125.0.0.0 Safari/537.36");
                    string response = client.DownloadString(textBox1.Text);
                    string iconUrl = global::WinFrostShared.Shared.GetIconUrl(response, textBox1.Text);
                    string title = global::WinFrostShared.Shared.GetTitle(response);

                    ActiveBitmap = global::WinFrostShared.Shared.GetUrlIcon(iconUrl);
                    pictureBox1.Image = ActiveBitmap.ToBitmap();
                    textBox2.Text = title;
                }
            }
            catch (Exception x)
            {
                MessageBox.Show(x.Message);
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            // Only pick a file when the "Custom Icon" checkbox is being checked;
            // unchecking (e.g. during a form reset) must not open a dialog.
            if (!checkBox1.Checked) { return; }

            using (OpenFileDialog openFileDialog = new OpenFileDialog()
            {
                InitialDirectory = "c:\\",
                Filter = "jpeg file (*.jpg)|*.jpg|Portable Network Graphics (*.png)|*.png",
                RestoreDirectory = true
            })
            {
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ActiveBitmap = Icon.FromHandle((new Bitmap(openFileDialog.FileName)).GetHicon());
                    pictureBox1.Image = ActiveBitmap.ToBitmap();
                }

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox2.Text) || string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Warning: not all values were filled out, please complete form and submit again.");
                return;
            }

            // Persist the icon next to the app (unless "Auto Load Icon" is checked)
            if (ActiveBitmap != null && !checkBox2.Checked)
            {
                using (FileStream s = new FileStream(global::WinFrostShared.Shared.GetIconLocation(textBox1.Text), FileMode.OpenOrCreate, FileAccess.Write))
                {
                    ActiveBitmap.Save(s);
                }
            }
            string ILocation = (System.IO.File.Exists(global::WinFrostShared.Shared.GetIconLocation(textBox1.Text))) ? global::WinFrostShared.Shared.GetIconLocation(textBox1.Text) : string.Empty;
            CreateIcon(textBox1.Text, textBox2.Text, ILocation);

            // Notify the user and reset the form for the next shortcut.
            MessageBox.Show(string.Format("Shortcut \"{0}\" was added to your desktop.", textBox2.Text),
                "WinFrost", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ResetForm();
        }

        private void CreateIcon(string url, string name, string Iconlocation) 
        {            
            Type shellType = Type.GetTypeFromProgID("WScript.Shell");
            dynamic shell = Activator.CreateInstance(shellType);

            var shortCutLinkFilePath = string.Concat(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), string.Format(@"\{0}.lnk", name));
            dynamic windowsApplicationShortcut = shell.CreateShortcut(shortCutLinkFilePath);
            //windowsApplicationShortcut.Description = "How to create short for application example";
            windowsApplicationShortcut.WorkingDirectory = Application.StartupPath;
            windowsApplicationShortcut.TargetPath = Application.ExecutablePath;
            windowsApplicationShortcut.Arguments = url;
            if (!string.IsNullOrWhiteSpace(Iconlocation)) { windowsApplicationShortcut.IconLocation = Iconlocation; }
            windowsApplicationShortcut.Save();
        }

        private void licenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(Properties.Resources.license);
        }

    }
}