using System;
using System.Drawing;
using System.Windows.Forms;

namespace iFOUND
{
    // Shown by Program.cs when the database can't be opened.
    // Try again returns Retry, Close returns Cancel.
    public partial class DatabaseErrorForm : DialogForm
    {
        private Point dragStart;

        public DatabaseErrorForm()
        {
            InitializeComponent();
        }

        // The window has no Windows title bar, so the top strip is used to move it
        private void pnlTitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
                dragStart = e.Location;
        }

        private void pnlTitleBar_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
                Location = new Point(Left + e.X - dragStart.X, Top + e.Y - dragStart.Y);
        }
    }
}
