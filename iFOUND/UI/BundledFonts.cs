using System.Collections.Generic;
using System.IO;

namespace iFOUND.UI
{
    // Loads Rubik and Nunito Sans from the app's Fonts folder, so the app looks the same on a PC
    // that never installed them. Nothing is installed: the fonts are let go again when the app closes.
    public static class BundledFonts
    {
        private static readonly string[] FontFiles =
        {
            "Rubik.ttf", "NunitoSans-Regular.ttf", "NunitoSans-SemiBold.ttf", "NunitoSans-Bold.ttf"
        };

        private static List<string> loaded = new List<string>();

        // Must run before anything draws text. GDI+ reads the font list once, the first time it is used,
        // so a font added after that is not seen until the app starts again.
        public static void Load(string fontsFolder)
        {
            foreach (string file in FontFiles)
            {
                string path = Path.Combine(fontsFolder, file);
                // A missing or broken file is skipped and Windows uses a stand-in font for it
                if (File.Exists(path) && NativeMethods.AddFontResource(path) > 0)
                    loaded.Add(path);
            }
        }

        // Releases the font files so Visual Studio can overwrite them on the next build
        public static void Unload()
        {
            foreach (string path in loaded)
                NativeMethods.RemoveFontResource(path);
            loaded.Clear();
        }
    }
}
