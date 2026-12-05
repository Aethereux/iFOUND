using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;

namespace iFOUND.UI
{
    // Design weights map to these Windows font names:
    // Rubik 400 = "Rubik", 500 = "Rubik Medium", 600 = "Rubik SemiBold", 700 = "Rubik" Bold, 800 = "Rubik ExtraBold"
    // Nunito Sans 400 = "Nunito Sans", 600 = "Nunito Sans SemiBold", 700 = "Nunito Sans" Bold
    // Sizes are in pixels (GraphicsUnit.Pixel) so they match the CSS px values in the design.
    public static class AppFonts
    {
        public const string Rubik = "Rubik";
        public const string RubikMedium = "Rubik Medium";
        public const string RubikSemiBold = "Rubik SemiBold";
        public const string RubikExtraBold = "Rubik ExtraBold";
        public const string Nunito = "Nunito Sans";
        public const string NunitoSemiBold = "Nunito Sans SemiBold";

        private static Dictionary<string, Font> cache = new Dictionary<string, Font>();
        private static PrivateFontCollection iconFonts;

        public static Font Get(string family, float sizePx)
        {
            return Get(family, sizePx, FontStyle.Regular);
        }

        public static Font Get(string family, float sizePx, FontStyle style)
        {
            string key = family + "|" + sizePx.ToString() + "|" + style.ToString();
            Font font;
            if (!cache.TryGetValue(key, out font))
            {
                font = new Font(family, sizePx, style, GraphicsUnit.Pixel);
                cache.Add(key, font);
            }
            return font;
        }

        public static Font Icon(float sizePx, bool regular)
        {
            string key = "icon|" + sizePx.ToString() + "|" + regular.ToString();
            Font font;
            if (!cache.TryGetValue(key, out font))
            {
                LoadIconFonts();
                FontFamily family = FindIconFamily(regular ? "Font Awesome 6 Free Regular" : "Font Awesome 6 Free Solid");
                FontStyle style = FontStyle.Regular;
                if (!family.IsStyleAvailable(FontStyle.Regular))
                    style = FontStyle.Bold;
                font = new Font(family, sizePx, style, GraphicsUnit.Pixel);
                cache.Add(key, font);
            }
            return font;
        }

        private static FontFamily FindIconFamily(string name)
        {
            foreach (FontFamily family in iconFonts.Families)
            {
                if (family.Name == name)
                    return family;
            }
            return iconFonts.Families[0];
        }

        // The icon fonts are embedded in the .exe so they also work inside the Visual Studio designer
        private static void LoadIconFonts()
        {
            if (iconFonts != null)
                return;

            iconFonts = new PrivateFontCollection();
            Assembly assembly = typeof(AppFonts).Assembly;
            foreach (string resource in new string[] { "iFOUND.Fonts.fa-solid-900.ttf", "iFOUND.Fonts.fa-regular-400.ttf" })
            {
                using (Stream stream = assembly.GetManifestResourceStream(resource))
                {
                    if (stream == null)
                        continue;
                    byte[] data = new byte[stream.Length];
                    stream.Read(data, 0, data.Length);

                    // GDI+ reads the font from this memory for as long as the app runs, so it is never freed
                    IntPtr memory = Marshal.AllocCoTaskMem(data.Length);
                    Marshal.Copy(data, 0, memory, data.Length);
                    iconFonts.AddMemoryFont(memory, data.Length);
                }
            }
        }
    }
}
