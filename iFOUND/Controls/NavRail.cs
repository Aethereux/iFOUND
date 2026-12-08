using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using iFOUND.UI;

namespace iFOUND.Controls
{
    public enum RailRole
    {
        Admin,
        Faculty,
        Student
    }

    // The 96px blue rail on the left. Its buttons depend on the role of the signed-in user.
    public class NavRail : UserControl
    {
        private RailRole role = RailRole.Admin;
        private string activeKey = "";
        private string userInitials = "RV";
        private List<RailItem> items = new List<RailItem>();
        private RailItem btnTheme;
        private RailItem btnSignOut;
        private ToolTip toolTip;
        private Rectangle avatarRect;

        public event PageNavigateEventHandler NavigateRequested;
        public event EventHandler ThemeToggleClicked;
        public event EventHandler SignOutClicked;

        public NavRail()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Width = 96;
            toolTip = new ToolTip();

            btnTheme = new RailItem();
            btnTheme.IconOnly = true;
            btnTheme.IconSize = 16f;
            btnTheme.Size = new Size(44, 40);
            btnTheme.Click += btnTheme_Click;
            Controls.Add(btnTheme);

            btnSignOut = new RailItem();
            btnSignOut.IconOnly = true;
            btnSignOut.IconSize = 15f;
            btnSignOut.Icon = FaIcon.RightFromBracket;
            btnSignOut.Size = new Size(44, 40);
            btnSignOut.AccessibleName = "Log out";
            toolTip.SetToolTip(btnSignOut, "Log out");
            btnSignOut.Click += btnSignOut_Click;
            Controls.Add(btnSignOut);

            Theme.ThemeChanged += Theme_ThemeChanged;
            BuildItems();
            UpdateThemeButton();
        }

        [Category("iFOUND"), DefaultValue(RailRole.Admin)]
        public RailRole Role
        {
            get { return role; }
            set { role = value; BuildItems(); }
        }

        [Category("iFOUND"), DefaultValue(""), Description("Page key of the open page, e.g. AdminHome.")]
        public string ActiveKey
        {
            get { return activeKey; }
            set
            {
                activeKey = value ?? "";
                foreach (RailItem item in items)
                    item.Active = item.PageKey == activeKey;
            }
        }

        [Category("iFOUND"), DefaultValue("RV")]
        public string UserInitials
        {
            get { return userInitials; }
            set { userInitials = value ?? ""; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue("")]
        public string UserTitle { get; set; }

        public void SetBadge(string pageKey, int count)
        {
            foreach (RailItem item in items)
            {
                if (item.PageKey == pageKey)
                    item.Badge = count;
            }
        }

        public bool HasPage(string pageKey)
        {
            foreach (RailItem item in items)
            {
                if (item.PageKey == pageKey)
                    return true;
            }
            return false;
        }

        private void BuildItems()
        {
            foreach (RailItem item in items)
            {
                Controls.Remove(item);
                item.Dispose();
            }
            items.Clear();

            if (role == RailRole.Admin)
            {
                AddItem("AdminHome", "Home", FaIcon.House);
                AddItem("ReviewClaims", "Claims", FaIcon.UserCheck);
                AddItem("AllItems", "Items", FaIcon.BoxesStacked);
                AddItem("StudentReports", "Reports", FaIcon.FileLines);
                AddItem("Accounts", "Accounts", FaIcon.Users);
                AddItem("ActivityLog", "Activity", FaIcon.ClockRotateLeft);
                AddItem("Statistics", "Statistics", FaIcon.ChartColumn);
                AddItem("Settings", "Settings", FaIcon.Gear);
            }
            else if (role == RailRole.Faculty)
            {
                AddItem("DeskHome", "Home", FaIcon.House);
                AddItem("LogItem", "Log item", FaIcon.BoxOpen);
                AddItem("GiveBack", "Give back", FaIcon.HandHoldingHeart);
                AddItem("ReviewClaims", "Claims", FaIcon.UserCheck);
                AddItem("AllItems", "Items", FaIcon.BoxesStacked);
                AddItem("StudentReports", "Reports", FaIcon.FileLines);
                AddItem("ActivityLog", "My activity", FaIcon.ClockRotateLeft);
            }
            else
            {
                AddItem("StudentHome", "Home", FaIcon.House);
                AddItem("ReportForm", "Report", FaIcon.PenToSquare);
                AddItem("MyTickets", "My claims", FaIcon.Ticket);
                AddItem("MyReports", "My reports", FaIcon.ListCheck);
                AddItem("AccountSettings", "Account", FaIcon.UserGear);
            }
            ActiveKey = activeKey;
            PerformLayout();
        }

        private void AddItem(string pageKey, string label, FaIcon icon)
        {
            RailItem item = new RailItem();
            item.PageKey = pageKey;
            item.Text = label;
            item.Icon = icon;
            item.AccessibleName = label;
            item.Click += item_Click;
            items.Add(item);
            Controls.Add(item);
        }

        private void item_Click(object sender, EventArgs e)
        {
            RailItem item = (RailItem)sender;
            if (NavigateRequested != null)
                NavigateRequested(this, new PageNavigateEventArgs(item.PageKey, null));
        }

        private void btnTheme_Click(object sender, EventArgs e)
        {
            if (ThemeToggleClicked != null)
                ThemeToggleClicked(this, EventArgs.Empty);
        }

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            if (SignOutClicked != null)
                SignOutClicked(this, EventArgs.Empty);
        }

        private void Theme_ThemeChanged(object sender, EventArgs e)
        {
            UpdateThemeButton();
            Invalidate();
        }

        private void UpdateThemeButton()
        {
            btnTheme.Icon = Theme.IsDark ? FaIcon.Sun : FaIcon.Moon;
            btnTheme.AccessibleName = Theme.IsDark ? "Switch to light mode" : "Switch to dark mode";
            toolTip.SetToolTip(btnTheme, btnTheme.AccessibleName);
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            // Layout can run from the constructor before the buttons exist
            if (btnSignOut == null)
                return;
            int y = 84;
            foreach (RailItem item in items)
            {
                item.SetBounds(8, y, 80, 52);
                y += 54;
            }
            btnSignOut.SetBounds(26, Height - 12 - 40, 44, 40);
            avatarRect = new Rectangle(30, btnSignOut.Top - 2 - 36, 36, 36);
            btnTheme.SetBounds(26, avatarRect.Top - 2 - 40, 44, 40);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            string tip = avatarRect.Contains(e.Location) ? UserTitle : null;
            if (toolTip.GetToolTip(this) != (tip ?? ""))
                toolTip.SetToolTip(this, tip);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Palette p = Theme.Current;
            Graphics g = e.Graphics;
            using (SolidBrush back = new SolidBrush(p.Nav))
                g.FillRectangle(back, ClientRectangle);
            using (SolidBrush edge = new SolidBrush(p.NavEdge))
                g.FillRectangle(edge, Width - 1, 0, 1, Height);

            LogoMark.Draw(g, new Rectangle(27, 12, 42, 42), LogoStyle.Rail);

            Font word = AppFonts.Get(AppFonts.RubikExtraBold, 13f);
            Size iSize = TextRenderer.MeasureText(g, "i", word, Size.Empty, TextFormatFlags.NoPadding);
            Size restSize = TextRenderer.MeasureText(g, "FOUND", word, Size.Empty, TextFormatFlags.NoPadding);
            int x = (Width - 1 - iSize.Width - restSize.Width) / 2;
            TextRenderer.DrawText(g, "i", word, new Point(x, 55), Palette.Yellow, TextFormatFlags.NoPadding);
            TextRenderer.DrawText(g, "FOUND", word, new Point(x + iSize.Width, 55), Color.White, TextFormatFlags.NoPadding);

            Painter.Box(g, avatarRect, p.NavLine, Color.Transparent, 0, 4, false);
            Rectangle initialsRect = avatarRect;
            initialsRect.Offset(0, 1);
            TextRenderer.DrawText(g, userInitials, AppFonts.Get(AppFonts.RubikSemiBold, 13f), initialsRect, p.NavInk,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                Theme.ThemeChanged -= Theme_ThemeChanged;
                toolTip.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
