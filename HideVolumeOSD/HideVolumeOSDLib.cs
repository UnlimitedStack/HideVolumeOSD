
using HideVolumeOSD.Properties;
using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace HideVolumeOSD
{
	public class HideVolumeOSDLib
	{
		[DllImport("user32.dll")]
		private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, int dwExtraInfo);

		[DllImport("user32.dll", SetLastError = true)]
		private static extern IntPtr FindWindowEx(IntPtr hwndParent, IntPtr hwndChildAfter, string lpszClass, string lpszWindow);

		[DllImport("user32.dll", SetLastError = true)]
		private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

		[DllImport("user32.dll")]
		private static extern bool IsWindow(IntPtr hWnd);

		[DllImport("user32.dll")]
		private static extern IntPtr SendMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);


		const int WM_APPCOMMAND = 0x319;

		const int APPCOMMAND_VOLUME_MUTE = 0x80000;
		const int APPCOMMAND_VOLUME_DOWN = 0x90000;
		const int APPCOMMAND_VOLUME_UP = 0xA0000;


		NotifyIcon notifyIcon;

		IntPtr hWndInject = IntPtr.Zero;

		public HideVolumeOSDLib(NotifyIcon ni)
		{
			if (ni != null)
			{
				this.notifyIcon = ni;
			}
		}

		public void Init()
		{
			hWndInject = FindOSDWindow(true);

			int count = 1;

			while (hWndInject == IntPtr.Zero && count < 9)
			{
				internalShowOSD(true);

				hWndInject = FindOSDWindow(true);

				// Quadratic backoff if the window is not found
				System.Threading.Thread.Sleep(1000*(count^2));
				count++;		
			}

			// final try

			hWndInject = FindOSDWindow(false);

			if (hWndInject == IntPtr.Zero)
			{
				Program.InitFailed = true;
				return;
			}

			Application.ApplicationExit += Application_ApplicationExit;

			if (notifyIcon != null)
			{
				if (Settings.Default.HideOSD)                                                                                                                                                                                                                       
					HideOSD();
				else
					ShowOSD();				

			}
		}

        private IntPtr FindOSDWindow(bool bSilent)
		{
			IntPtr hwndOSD = IntPtr.Zero;

			String build = RuntimeInformation.OSDescription.Substring(RuntimeInformation.OSDescription.LastIndexOf('.') + 1);
			int buildNumber = int.Parse(build);

			if (buildNumber >= 22000)
            {
				hwndOSD = internalFind(bSilent, "XamlExplorerHostIslandWindow", "", "Windows.UI.Composition.DesktopWindowContentBridge", "DesktopWindowXamlSource"); 
			}
            else 
			{
				hwndOSD = internalFind(bSilent, "NativeHWNDHost", "", "DirectUIHWND", "");
			}
			
			// if no window found yet, there is no OSD window at all

			if (hwndOSD == IntPtr.Zero && !bSilent)
			{
				ShowMessage("Sorry, the OSD window could not be found! Application is closed...", ToolTipIcon.Error);
			}

			return hwndOSD;
		}

		private IntPtr internalFind(bool bSilent, String outerClass, String outerName, String innerClass, String innerName)
        {
			IntPtr hwndFound = IntPtr.Zero;
			IntPtr hwndOSD = IntPtr.Zero;

			int pairCount = 0;

			// search for all windows with with outClass and outerName

			while ((hwndFound = FindWindowEx(IntPtr.Zero, hwndFound, outerClass, outerName)) != IntPtr.Zero)
			{
				// search for all child windows with with innerClass and innerName

				if (FindWindowEx(hwndFound, IntPtr.Zero, innerClass, innerName) != IntPtr.Zero)
				{
					// if this is the only pair we are sure

					if (pairCount == 0)
					{
						hwndOSD = hwndFound;
					}

					pairCount++;

					// if there are more pairs the criteria has failed...

					if (pairCount > 1)
					{
						//ShowMessage("OSD window not clearly found,\nmultiple pairs exist!\nApplication is closed...", ToolTipIcon.Error);
						//return IntPtr.Zero;
					}
				}
			}

			return hwndOSD;
		}

		private void Application_ApplicationExit(object sender, EventArgs e)
		{
			ShowOSD();
		}

		public void HideOSD()
		{
            if (!IsWindow(hWndInject))
            {
                Init();
            }

			ShowWindow(hWndInject, 6); // SW_MINIMIZE
		}

		private void internalShowOSD(bool init = false)
        {
			float volume = new Volume().GetMasterVolume();

			if (volume == 1)
			{
				if (init)
				{
					keybd_event((byte)Keys.VolumeUp, 0, 0, 0);
				}
				else
				{
					SendMessage(IntPtr.Zero, WM_APPCOMMAND, IntPtr.Zero, (IntPtr)APPCOMMAND_VOLUME_UP);
				}
			}
			else
			{
				if (init)
				{
					keybd_event((byte)Keys.VolumeUp, 0, 0, 0);
					keybd_event((byte)Keys.VolumeDown, 0, 0, 0);
				}
				else
				{
					SendMessage(IntPtr.Zero, WM_APPCOMMAND, IntPtr.Zero, (IntPtr)APPCOMMAND_VOLUME_UP);
					SendMessage(IntPtr.Zero, WM_APPCOMMAND, IntPtr.Zero, (IntPtr)APPCOMMAND_VOLUME_DOWN);
				}
			}
		}

		public void ShowOSD()
		{
            if (!IsWindow(hWndInject))
            {
                Init();
            }

			ShowWindow(hWndInject, 9); // SW_RESTORE

			// show window on the screen

			internalShowOSD();
		}

		public void ShowMessage(String message, ToolTipIcon icon)
        {
			notifyIcon.ShowBalloonTip(5000, "HideVolumeOSD", message, icon);

			long tickCountEnd = Environment.TickCount + 5000;
			
			while (Environment.TickCount < tickCountEnd)
			{
				Application.DoEvents();
			}
		}
	}
}
