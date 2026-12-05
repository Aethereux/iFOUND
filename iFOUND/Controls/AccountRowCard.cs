using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using iFOUND.Data;
using iFOUND.UI;

namespace iFOUND.Controls
{
    // One account in the Accounts list: initials, name, number and course, and a role tag
    public partial class AccountRowCard : UserControl
    {
        private int userID;
        private bool selected;
        private bool active = true;

        public AccountRowCard()
        {
            InitializeComponent();
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw, true);
            Theme.ThemeChanged += Theme_ThemeChanged;
            Disposed += AccountRowCard_Disposed;
            ApplyTheme();
        }

        public int UserID
        {
            get { return userID; }
        }

        public bool Selected
        {
            get { return selected; }
            set { selected = value; ApplyTheme(); }
        }

        public void SetAccount(DataRow row)
        {
            userID = Convert.ToInt32(row["UserID"]);
            active = Convert.ToBoolean(row["IsActive"]);

            User user = new User();
            user.FullName = row["FullName"].ToString();
            lblAvatar.Text = user.Initials;
            lblName.Text = user.FullName;

            string sub = row["IDNumber"].ToString();
            if (row["CourseOrDept"] != DBNull.Value && row["CourseOrDept"].ToString().Length > 0)
                sub += " · " + row["CourseOrDept"].ToString();
            lblSub.Text = sub;

            // A turned-off account shows "Deactivated" instead of its role
            if (active)
            {
                lblTag.Text = row["Role"].ToString();
                lblTag.BackRole = ColorRole.Transparent;
                lblTag.BorderRole = ColorRole.Line;
                lblTag.ForeRole = ColorRole.Ink2;
            }
            else
            {
                lblTag.Text = "Deactivated";
                lblTag.BackRole = ColorRole.DoneBg;
                lblTag.BorderRole = ColorRole.Transparent;
                lblTag.ForeRole = ColorRole.DoneInk;
            }
            lblTag.Width = TextRenderer.MeasureText(lblTag.Text, lblTag.Font, Size.Empty, TextFormatFlags.NoPadding).Width + 6;
            ApplyTheme();
            LayoutParts();
        }

        private void LayoutParts()
        {
            lblTag.Left = Width - 16 - lblTag.Width;
            lblName.Width = lblTag.Left - 12 - lblName.Left;
            lblSub.Width = lblTag.Left - 12 - lblSub.Left;
        }

        private void ApplyTheme()
        {
            base.BackColor = Theme.Get(selected ? ColorRole.Sel : ColorRole.Surface);
            lblAvatar.BackRole = selected ? ColorRole.Pri : ColorRole.Photo;
            lblAvatar.ForeRole = selected ? ColorRole.PriInk : ColorRole.Ink2;
            lblName.ForeRole = active ? ColorRole.Ink : ColorRole.Ink2;
            Invalidate(true);
        }

        private void Theme_ThemeChanged(object sender, EventArgs e)
        {
            ApplyTheme();
        }

        private void AccountRowCard_Disposed(object sender, EventArgs e)
        {
            Theme.ThemeChanged -= Theme_ThemeChanged;
        }

        private void lblPart_Click(object sender, EventArgs e)
        {
            OnClick(e);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (lblTag != null)
                LayoutParts();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Palette p = Theme.Current;
            using (SolidBrush brush = new SolidBrush(selected ? p.Sel : p.Surface))
                e.Graphics.FillRectangle(brush, ClientRectangle);

            if (selected)
            {
                Painter.Box(e.Graphics, ClientRectangle, Color.Transparent, p.SelLine, 1.5f, 0, false);
            }
            else
            {
                using (SolidBrush brush = new SolidBrush(p.Line))
                    e.Graphics.FillRectangle(brush, 0, Height - 1, Width, 1);
            }
        }
    }
}
