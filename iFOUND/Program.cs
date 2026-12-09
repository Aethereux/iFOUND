using System;
using System.IO;
using System.Windows.Forms;
using iFOUND.Data;
using iFOUND.UI;

namespace iFOUND
{
    static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            BundledFonts.Load(Path.Combine(Application.StartupPath, "Fonts"));
            try
            {
                Run(args);
            }
            finally
            {
                BundledFonts.Unload();
            }
        }

        private static void Run(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            if (args.Length > 0 && args[0] == "--shot")
            {
                try
                {
                    Screenshot.Run(args);
                }
                catch (Exception ex)
                {
                    // The error goes next to the picture so a failed run can be read without a debugger
                    File.WriteAllText(args[4] + ".error.txt", ex.ToString());
                    Environment.ExitCode = 1;
                }
                return;
            }

            Theme.SetFromSetting("System");

            string error;
            while (!DbHelper.TestConnection(out error))
            {
                using (Form dbError = Pages.CreateForm("DatabaseErrorForm"))
                {
                    if (dbError.ShowDialog() != DialogResult.Retry)
                        return;
                }
            }

            while (true)
            {
                Session.CurrentUser = null;
                using (Form signIn = Pages.CreateForm("SignInForm"))
                {
                    if (signIn.ShowDialog() != DialogResult.OK)
                        return;
                }

                if (Session.CurrentUser.MustChangePassword)
                {
                    using (Form firstLogin = Pages.CreateForm("FirstLoginForm"))
                    {
                        if (firstLogin.ShowDialog() != DialogResult.OK)
                            continue;
                    }
                }

                Theme.SetFromSetting(Session.CurrentUser.Theme);
                try
                {
                    LookupRepository.RunMaintenance();
                }
                catch (Exception)
                {
                    // Expired tickets are caught again at the next login
                }

                MainForm mainForm = new MainForm();
                mainForm.ShowLoginMessage = true;
                Application.Run(mainForm);
                if (!mainForm.SignedOut)
                    return;
            }
        }
    }
}
