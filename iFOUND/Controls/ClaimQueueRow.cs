using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using iFOUND.UI;

namespace iFOUND.Controls
{
    // One claim in the "Claims to review" list: initials, who, how long it has waited and which item
    public partial class ClaimQueueRow : UserControl
    {
        private bool selected = false;
        private string claimNumber = "";

        public ClaimQueueRow()
        {
            InitializeComponent();
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            Theme.ThemeChanged += Theme_ThemeChanged;
            Disposed += ClaimQueueRow_Disposed;
            ApplyTheme();
        }

        [Browsable(false)]
        public string ClaimNumber
        {
            get { return claimNumber; }
        }

        [Category("iFOUND"), DefaultValue(false)]
        public bool Selected
        {
            get { return selected; }
            set { selected = value; ApplyTheme(); }
        }

        // late = waiting more than a day, shown on a yellow tag
        public void ShowClaim(string number, string initials, string claimantName, string itemText, string age, bool late, int claimsOnItem)
        {
            claimNumber = number;
            lblInitials.Text = initials;
            lblName.Text = claimantName;
            lblItem.Text = itemText;
            lblAge.Text = age;

            if (late)
            {
                lblAge.BackRole = ColorRole.Yellow;
                lblAge.ForeRole = ColorRole.YellowInk;
                lblAge.CornerRadius = 4;
                lblAge.Font = AppFonts.Get(AppFonts.RubikSemiBold, 12f);
            }
            else
            {
                lblAge.BackRole = ColorRole.Transparent;
                lblAge.ForeRole = ColorRole.Ink2;
                lblAge.CornerRadius = 0;
                lblAge.Font = AppFonts.Get(AppFonts.RubikMedium, 12f);
            }
            // The yellow tag has 7px on each side of the text
            int textWidth = Painter.MeasureText(age, lblAge.Font, Size.Empty, TextFormatFlags.NoPadding).Width;
            lblAge.Width = textWidth + (late ? 14 : 0);
            lblAge.Left = Width - 16 - lblAge.Width;

            bool shared = claimsOnItem > 1;
            icoShared.Visible = shared;
            lblShared.Visible = shared;
            lblShared.Text = claimsOnItem.ToString() + " claims on this item";

            // Rows without the "claims on this item" line are shorter
            Height = shared ? 82 : 62;
            lblInitials.Top = shared ? 23 : 13;
        }

        private void Theme_ThemeChanged(object sender, EventArgs e)
        {
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            BackColor = selected ? Theme.Current.Sel : Theme.Current.Surface;
            Invalidate(true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Palette p = Theme.Current;
            if (selected)
            {
                using (Pen pen = new Pen(p.SelLine, 2f))
                    e.Graphics.DrawRectangle(pen, 1, 1, Width - 2, Height - 2);
            }
            else
            {
                using (SolidBrush brush = new SolidBrush(p.Line))
                    e.Graphics.FillRectangle(brush, 0, Height - 1, Width, 1);
            }
        }

        private void Part_Click(object sender, EventArgs e)
        {
            OnClick(e);
        }

        private void ClaimQueueRow_Disposed(object sender, EventArgs e)
        {
            Theme.ThemeChanged -= Theme_ThemeChanged;
        }
    }
}
