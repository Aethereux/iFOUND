using System;
using System.ComponentModel;
using System.Windows.Forms;
using iFOUND.UI;

namespace iFOUND.Controls
{
    // One line of the activity log: when, who, and what happened
    public partial class ActivityRow : UserControl
    {
        private bool isOverride = false;

        public ActivityRow()
        {
            InitializeComponent();
        }

        [Category("iFOUND"), DefaultValue("Dec 2")]
        public string Day
        {
            get { return lblDay.Text; }
            set { lblDay.Text = value; }
        }

        [Category("iFOUND"), DefaultValue("1:30 PM")]
        public string Time
        {
            get { return lblTime.Text; }
            set { lblTime.Text = value; }
        }

        [Category("iFOUND"), DefaultValue("MS")]
        public string Initials
        {
            get { return lblInitials.Text; }
            set { lblInitials.Text = value; }
        }

        [Category("iFOUND"), DefaultValue("M. Santos")]
        public string WhoName
        {
            get { return lblWho.Text; }
            set { lblWho.Text = value; }
        }

        [Category("iFOUND"), DefaultValue("Faculty")]
        public string WhoRole
        {
            get { return lblRole.Text; }
            set { lblRole.Text = value; }
        }

        [Category("iFOUND"), DefaultValue("Logged Silver house keys (LF-0143) into Drawer D-03")]
        public string What
        {
            get { return lblWhat.Text; }
            set { lblWhat.Text = value; FitHeight(); }
        }

        [Category("iFOUND"), DefaultValue("")]
        public string Detail
        {
            get { return lblDetail.Text; }
            set
            {
                lblDetail.Text = value;
                lblDetail.Visible = value.Length > 0;
                FitHeight();
            }
        }

        // Overrides get a red tag and a shaded row so they stand out
        [Category("iFOUND"), DefaultValue(false)]
        public bool IsOverride
        {
            get { return isOverride; }
            set
            {
                isOverride = value;
                pnlOverride.Visible = value;
                pnlRow.BackRole = value ? ColorRole.Surface2 : ColorRole.Surface;
                lblWhat.Left = value ? pnlOverride.Right + 8 : pnlOverride.Left;
                FitHeight();
            }
        }

        // The row grows when the text wraps or there is a detail line
        private void FitHeight()
        {
            lblWhat.MaximumSize = new System.Drawing.Size(pnlRow.Width - lblWhat.Left - 14, 0);
            lblDetail.MaximumSize = new System.Drawing.Size(pnlRow.Width - lblDetail.Left - 14, 0);

            // Next to the tag the text moves down a little so both line up
            lblWhat.Top = isOverride ? pnlOverride.Top : lblDay.Top;
            int bottom = Math.Max(lblWhat.Bottom, isOverride ? pnlOverride.Bottom : 0);
            lblDetail.Top = bottom + 2;
            if (lblDetail.Visible)
                bottom = lblDetail.Bottom;

            int left = Math.Max(lblTime.Bottom, lblRole.Bottom);
            Height = Math.Max(left, bottom) + 7 + pnlLine.Height;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (lblWhat != null)
                FitHeight();
        }
    }
}
