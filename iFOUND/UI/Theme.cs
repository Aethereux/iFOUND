using System;
using System.Drawing;
using System.Windows.Forms;

namespace iFOUND.UI
{
    public static class Theme
    {
        private static Palette current = Palette.CreateLight();

        // Every themed control listens to this and repaints itself (IT1811 01 - events)
        public static event EventHandler ThemeChanged;

        public static Palette Current
        {
            get { return current; }
        }

        public static bool IsDark
        {
            get { return current.IsDark; }
        }

        public static void SetDark(bool dark)
        {
            if (dark == current.IsDark)
                return;

            current = dark ? Palette.CreateDark() : Palette.CreateLight();

            if (ThemeChanged != null)
                ThemeChanged(null, EventArgs.Empty);
        }

        // Users.Theme is Light, Dark or System; System follows the Windows app setting
        public static void SetFromSetting(string themeSetting)
        {
            if (themeSetting == "Dark")
                SetDark(true);
            else if (themeSetting == "Light")
                SetDark(false);
            else
                SetDark(NativeMethods.WindowsUsesDarkApps());
        }

        public static Color Get(ColorRole role)
        {
            return current.Get(role);
        }

        // Dark title bar and dark scroll bars for a whole window
        public static void ApplyToWindow(Form form)
        {
            form.BackColor = current.Bg;
            if (form.IsHandleCreated)
                NativeMethods.SetDarkTitleBar(form.Handle, current.IsDark);
        }

        public static void ApplyScrollBars(Control control)
        {
            if (control.IsHandleCreated)
                NativeMethods.SetDarkScrollBars(control.Handle, current.IsDark);
        }
    }
}
