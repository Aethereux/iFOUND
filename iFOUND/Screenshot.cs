using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using iFOUND.Data;
using iFOUND.UI;

namespace iFOUND
{
    // Saves a picture of one screen so it can be compared with the design:
    //   iFOUND.exe --shot AdminHome light admin out.png
    //   iFOUND.exe --shot SignInForm dark - out.png
    //   iFOUND.exe --shot DeclineClaimDialog light faculty out.png
    // Role is admin, faculty or student (signs in as R. Villanueva, M. Santos or Ana Lopez).
    // An optional 6th value is passed to the page as its data.
    internal static class Screenshot
    {
        public static void Run(string[] args)
        {
            string target = args[1];
            bool dark = args[2] == "dark";
            string role = args[3];
            string outFile = args[4];
            object data = args.Length > 5 ? args[5] : null;

            // The design screens are drawn at 2:15 PM on the day the sample data starts from
            AppClock.Fix(DateTime.Today.AddHours(14).AddMinutes(15));
            Theme.SetDark(dark);
            if (role != "-")
                Session.CurrentUser = FindUser(role);

            Bitmap bitmap;
            if (Pages.Exists(target))
            {
                MainForm main = new MainForm();
                main.KeepSize = true;
                main.FormBorderStyle = FormBorderStyle.None;
                main.StartPosition = FormStartPosition.Manual;
                main.ShowInTaskbar = false;
                main.Location = new Point(-4000, 0);
                main.ClientSize = ShotSize();
                main.StartPage = target;
                main.StartData = data;
                // IFOUND_SHOT_LOGIN=1 includes the "Logged in successfully" message
                main.ShowLoginMessage = Environment.GetEnvironmentVariable("IFOUND_SHOT_LOGIN") == "1";
                PlaceForCapture(main);
                main.Show();
                Settle(2000);
                bitmap = Capture(main);
                main.Close();
            }
            else
            {
                Form form = Pages.CreateForm(target);
                EditItemDialog edit = form as EditItemDialog;
                if (edit != null && data != null)
                    edit.LoadItem(Convert.ToInt32(ItemRepository.GetItemDetail((string)data)["ItemID"]));
                // Only the inside of the window is in the design, not the Windows title bar
                form.FormBorderStyle = FormBorderStyle.None;
                form.StartPosition = FormStartPosition.Manual;
                form.ShowInTaskbar = false;
                form.Location = new Point(-4000, 0);
                PlaceForCapture(form);
                form.Show();
                Settle(1500);
                bitmap = Capture(form);
                form.Close();
            }

            bitmap.Save(outFile, ImageFormat.Png);
            bitmap.Dispose();
        }

        // IFOUND_SHOT_SIZE=1920x1009 captures the window at another size, like a maximized one
        private static Size ShotSize()
        {
            string size = Environment.GetEnvironmentVariable("IFOUND_SHOT_SIZE");
            if (string.IsNullOrEmpty(size))
                return new Size(1366, 768);
            string[] parts = size.Split('x');
            return new Size(Convert.ToInt32(parts[0]), Convert.ToInt32(parts[1]));
        }

        private static User FindUser(string role)
        {
            string idNumber = role == "admin" ? "EMP-0201" : role == "faculty" ? "EMP-0214" : "02000187654";
            object userID = DbHelper.ExecuteScalar("SELECT UserID FROM Users WHERE IDNumber = @IDNumber",
                new SqlParameter("@IDNumber", idNumber));
            return UserRepository.GetUser(Convert.ToInt32(userID));
        }

        private static void Settle(int milliseconds)
        {
            DateTime until = DateTime.Now.AddMilliseconds(milliseconds);
            while (DateTime.Now < until)
            {
                Application.DoEvents();
                System.Threading.Thread.Sleep(20);
            }
        }

        // DrawToBitmap draws each control on its own, so it misses controls covering each other.
        // Set IFOUND_SHOT_SCREEN=1 to copy the real window from the screen instead.
        private static bool FromScreen
        {
            get { return Environment.GetEnvironmentVariable("IFOUND_SHOT_SCREEN") == "1"; }
        }

        private static void PlaceForCapture(Form form)
        {
            if (FromScreen)
            {
                form.Location = new Point(0, 0);
                form.TopMost = true;
            }
        }

        private static Bitmap Capture(Form form)
        {
            Bitmap bitmap = new Bitmap(form.Width, form.Height);
            if (FromScreen)
            {
                using (Graphics g = Graphics.FromImage(bitmap))
                    g.CopyFromScreen(form.Location, Point.Empty, form.Size);
            }
            else
                form.DrawToBitmap(bitmap, new Rectangle(0, 0, form.Width, form.Height));
            return bitmap;
        }
    }
}
