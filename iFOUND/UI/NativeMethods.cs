using System;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace iFOUND.UI
{
    internal static class NativeMethods
    {
        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        private static extern int SetWindowTheme(IntPtr hwnd, string appName, string idList);

        [DllImport("gdi32.dll", CharSet = CharSet.Unicode)]
        internal static extern int AddFontResource(string fileName);

        [DllImport("gdi32.dll", CharSet = CharSet.Unicode)]
        internal static extern bool RemoveFontResource(string fileName);

        public static void SetDarkTitleBar(IntPtr handle, bool dark)
        {
            int value = dark ? 1 : 0;
            // 20 on Windows 10 20H1 and later, 19 on older Windows 10 builds
            if (DwmSetWindowAttribute(handle, 20, ref value, 4) != 0)
                DwmSetWindowAttribute(handle, 19, ref value, 4);
        }

        public static void SetDarkScrollBars(IntPtr handle, bool dark)
        {
            SetWindowTheme(handle, dark ? "DarkMode_Explorer" : "Explorer", null);
        }

        public static bool WindowsUsesDarkApps()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                {
                    if (key == null)
                        return false;
                    object value = key.GetValue("AppsUseLightTheme");
                    return value != null && Convert.ToInt32(value) == 0;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
