using System;
using System.Windows.Forms;

namespace iFOUND.Controls
{
    // One column of "Today at the desk": the time and what happened
    public partial class DeskActivityCell : UserControl
    {
        public DeskActivityCell()
        {
            InitializeComponent();
        }

        // The first column has no line on its left, so its text starts at the edge
        public bool ShowDivider
        {
            get { return pnlDivider.Visible; }
            set
            {
                pnlDivider.Visible = value;
                int left = value ? 13 : 0;
                lblTime.Left = left;
                lblText.SetBounds(left, lblText.Top, Width - left, lblText.Height);
            }
        }

        public void SetActivity(string time, string text)
        {
            lblTime.Text = time;
            lblText.Text = text;
        }
    }
}
