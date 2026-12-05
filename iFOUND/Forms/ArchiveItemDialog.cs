using System;
using System.Drawing;
using System.Windows.Forms;

namespace iFOUND
{
    // Confirms moving an item to the archive. DialogResult is OK when the user confirms.
    public partial class ArchiveItemDialog : DialogForm
    {
        public ArchiveItemDialog()
            : this("LF-0102", "Blue lunch box", "L-09", 54)
        {
        }

        public ArchiveItemDialog(string itemNumber, string itemName, string locker, int days)
        {
            InitializeComponent();

            int oldHeight = lblMessage.Height;
            lblMessage.Text = itemName + " (" + itemNumber + ") has been in the office for " + days + (days == 1 ? " day" : " days") +
                ". Archived items are hidden from students. You can bring it back later.";

            lblItemNumber.Text = itemNumber;
            using (Graphics g = lblItemNumber.CreateGraphics())
            {
                lblItemRest.Left = lblItemNumber.Left + TextRenderer.MeasureText(g, itemNumber, lblItemNumber.Font, Size.Empty, TextFormatFlags.NoPadding).Width;
            }
            lblItemRest.Text = " · " + itemName + " · " + locker;

            // A longer name can wrap to more lines, so move everything under the message down
            int delta = lblMessage.Height - oldHeight;
            if (delta != 0)
            {
                foreach (Control control in Controls)
                {
                    if (control.Top > lblMessage.Top)
                        control.Top += delta;
                }
                Height += delta;
            }
        }
    }
}
