using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;

namespace HideVolumeOSD
{
    /// <summary>
    /// Keeps the system tray icon showing the current volume as a number
    /// ("M" when muted). The background color tells whether the Windows
    /// volume OSD is hidden (blue) or shown (green).
    /// </summary>
    class TrayVolumeIcon : IDisposable
    {
        [DllImport("user32.dll")]
        private static extern bool DestroyIcon(IntPtr hIcon);

        // Light style: pastel background, dark digits.
        static readonly Color LightHidden = Color.FromArgb(0xAE, 0xC6, 0xF0); // pastel blue
        static readonly Color LightShown = Color.FromArgb(0xB5, 0xE2, 0xB5);  // pastel green
        static readonly Color LightText = Color.FromArgb(0x14, 0x23, 0x3C);   // dark navy

        // Dark style: deep background, white digits.
        static readonly Color DarkHidden = Color.FromArgb(0x1F, 0x4E, 0x99);  // deep blue
        static readonly Color DarkShown = Color.FromArgb(0x1E, 0x6B, 0x3A);   // deep green

        // Indexed by Settings.TrayDigitSize: small, medium, big.
        static readonly float[] DigitHeight = { 0.55f, 0.65f, 0.75f };
        static readonly int[] SideMargin = { 4, 3, 1 };

        // Indexed by Settings.TrayFontWeight: light, regular, semibold, bold.
        static readonly string[] FontNames = { "Segoe UI Light", "Segoe UI", "Segoe UI Semibold", "Segoe UI" };

        readonly NotifyIcon notifyIcon;
        readonly Volume volume = new Volume();
        readonly Timer timer = new Timer();
        readonly int iconSize = GetTrayIconSize();

        Icon currentIcon;
        string currentState;

        public TrayVolumeIcon(NotifyIcon notifyIcon)
        {
            this.notifyIcon = notifyIcon;

            // Polling also picks up changes made by other apps, the mixer
            // or by switching the default audio device.
            timer.Interval = 100;
            timer.Tick += (sender, e) => Update();
        }

        public void Start()
        {
            Update();
            timer.Start();
        }

        void Update()
        {
            float level;
            bool muted;
            string text;

            if (!volume.TryGetState(out level, out muted))
                text = "-"; // no audio device
            else if (muted)
                text = "M";
            else
                text = Volume.ToPercent(level).ToString();

            bool hidden = Settings.Default.HideOSD;

            // Redraw only when something visible has changed.
            string state = string.Join("|", text, hidden, Settings.Default.TrayDigitSize,
                Settings.Default.TrayDarkStyle, Settings.Default.TrayFontWeight);

            if (state == currentState)
                return;

            currentState = state;

            Icon previous = currentIcon;
            currentIcon = CreateIcon(text, hidden, iconSize);
            notifyIcon.Icon = currentIcon;

            if (previous != null)
                previous.Dispose();
        }

        static Icon CreateIcon(string text, bool hidden, int size)
        {
            using (Bitmap bitmap = Render(text, hidden, size))
            {
                // Icon.FromHandle does not own the handle, so clone and free it.
                IntPtr handle = bitmap.GetHicon();

                try
                {
                    using (Icon icon = Icon.FromHandle(handle))
                        return (Icon)icon.Clone();
                }
                finally
                {
                    DestroyIcon(handle);
                }
            }
        }

        /// <summary>
        /// Draws the icon image using the current settings.
        /// </summary>
        public static Bitmap Render(string text, bool hidden, int size)
        {
            bool dark = Settings.Default.TrayDarkStyle;
            int sizeIndex = Math.Max(0, Math.Min(Settings.Default.TrayDigitSize, DigitHeight.Length - 1));
            int weight = Math.Max(0, Math.Min(Settings.Default.TrayFontWeight, FontNames.Length - 1));
            FontStyle fontStyle = weight == 3 ? FontStyle.Bold : FontStyle.Regular;

            Color backColor = dark
                ? (hidden ? DarkHidden : DarkShown)
                : (hidden ? LightHidden : LightShown);

            Bitmap bitmap = new Bitmap(size, size);

            using (Graphics g = Graphics.FromImage(bitmap))
            using (GraphicsPath path = new GraphicsPath())
            using (FontFamily family = new FontFamily(FontNames[weight]))
            using (Brush brush = new SolidBrush(dark ? Color.White : LightText))
            {
                g.Clear(backColor);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;

                path.AddString(text, family, (int)fontStyle, 100f, PointF.Empty, StringFormat.GenericTypographic);

                // Scale the glyphs to fill the box. Wide text ("100") is
                // squeezed horizontally so it keeps the same height.
                RectangleF bounds = path.GetBounds();
                float height = size * DigitHeight[sizeIndex];
                float scale = height / bounds.Height;
                float width = Math.Min(bounds.Width * scale, size - SideMargin[sizeIndex]);

                // "-" is flat and must not be stretched to full height.
                if (text == "-")
                {
                    width = size / 2f;
                    height = size / 8f;
                }

                RectangleF target = new RectangleF((size - width) / 2, (size - height) / 2, width, height);
                PointF[] corners =
                {
                    new PointF(target.Left, target.Top),
                    new PointF(target.Right, target.Top),
                    new PointF(target.Left, target.Bottom)
                };

                using (Matrix matrix = new Matrix(bounds, corners))
                    path.Transform(matrix);

                g.FillPath(brush, path);
            }

            return bitmap;
        }

        public static int GetTrayIconSize()
        {
            // The app is not DPI aware, so Windows would report 16px on a
            // scaled display and then stretch the icon. Read the real DPI.
            object dpi = Registry.GetValue(@"HKEY_CURRENT_USER\Control Panel\Desktop\WindowMetrics", "AppliedDPI", 96);

            return dpi is int ? 16 * (int)dpi / 96 : 16;
        }

        public void Dispose()
        {
            timer.Dispose();

            if (currentIcon != null)
                currentIcon.Dispose();
        }
    }
}
