using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Microsoft.Win32;

namespace HideVolumeOSD
{
    public partial class UserSettings : Form
    {
        const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
        const string RunValue = "HideVolumeOSD";

        readonly bool loading = true;

        public UserSettings()
        {
            InitializeComponent();

            RadioButton[] sizes = { radioButtonSmall, radioButtonMedium, radioButtonBig };
            sizes[Math.Max(0, Math.Min(Settings.Default.TrayDigitSize, 2))].Checked = true;

            radioButtonLight.Checked = !Settings.Default.TrayDarkStyle;
            radioButtonDark.Checked = Settings.Default.TrayDarkStyle;
            comboBoxWeight.SelectedIndex = Math.Max(0, Math.Min(Settings.Default.TrayFontWeight, 3));
            checkBoxStartup.Checked = IsStartupEnabled();

            loading = false;
            UpdatePreview();
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);

            if (Visible)
            {
                Rectangle rect = Screen.FromHandle(this.Handle).Bounds;
                Location = new Point(rect.Width - this.Width - 64, rect.Height - this.Height - 96);
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            Settings.Default.Save();
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        // The tray icon picks up changed settings by itself; this keeps the
        // preview in the window in step with it.
        private void appearance_Changed(object sender, EventArgs e)
        {
            if (loading)
                return;

            Settings.Default.TrayDigitSize = radioButtonBig.Checked ? 2 : radioButtonMedium.Checked ? 1 : 0;
            Settings.Default.TrayDarkStyle = radioButtonDark.Checked;
            Settings.Default.TrayFontWeight = comboBoxWeight.SelectedIndex;

            UpdatePreview();
        }

        private void UpdatePreview()
        {
            SetPreview(pictureBoxHidden, "45", true);
            SetPreview(pictureBoxShown, "100", false);
        }

        private static void SetPreview(PictureBox box, string text, bool hidden)
        {
            Bitmap preview = new Bitmap(box.Width, box.Height);

            using (Bitmap icon = TrayVolumeIcon.Render(text, hidden, TrayVolumeIcon.GetTrayIconSize()))
            using (Graphics g = Graphics.FromImage(preview))
            {
                // Enlarge without smoothing so it looks like the real icon.
                g.InterpolationMode = InterpolationMode.NearestNeighbor;
                g.PixelOffsetMode = PixelOffsetMode.Half;
                g.DrawImage(icon, 0, 0, preview.Width, preview.Height);
            }

            Image previous = box.Image;
            box.Image = preview;

            if (previous != null)
                previous.Dispose();
        }

        private static string StartupCommand
        {
            get { return "\"" + Application.ExecutablePath + "\""; }
        }

        private static bool IsStartupEnabled()
        {
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RunKey))
            {
                string command = key == null ? null : key.GetValue(RunValue) as string;

                // Unchecked if the entry points to a different copy of the app.
                return string.Equals(command, StartupCommand, StringComparison.OrdinalIgnoreCase);
            }
        }

        private void checkBoxStartup_CheckedChanged(object sender, EventArgs e)
        {
            if (loading)
                return;

            using (RegistryKey key = Registry.CurrentUser.CreateSubKey(RunKey))
            {
                if (checkBoxStartup.Checked)
                    key.SetValue(RunValue, StartupCommand);
                else
                    key.DeleteValue(RunValue, false);
            }
        }
    }
}
