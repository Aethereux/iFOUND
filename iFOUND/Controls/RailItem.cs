using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using iFOUND.UI;

namespace iFOUND.Controls
{
    // One button on the left rail: icon over a short label, yellow when it is the open page
    public class RailItem : Control
    {
        private FaIcon icon = FaIcon.House;
        private bool active = false;
        private int badge = 0;
        private bool iconOnly = false;
        private float iconSize = 17f;
        private bool hover;

        public RailItem()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            base.Font = new Font(AppFonts.RubikMedium, 12.5F, FontStyle.Regular, GraphicsUnit.Pixel);
            Size = new Size(80, 52);
            Cursor = Cursors.Hand;
            TabStop = true;
            Theme.ThemeChanged += Theme_ThemeChanged;
        }

        [Category("iFOUND")]
        public string PageKey { get; set; }

        [Category("iFOUND"), DefaultValue(FaIcon.House)]
        public FaIcon Icon
        {
            get { return icon; }
            set { icon = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(false)]
        public bool Active
        {
            get { return active; }
            set { active = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(0)]
        public int Badge
        {
            get { return badge; }
            set { badge = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(false), Description("Small icon button (theme toggle, log out).")]
        public bool IconOnly
        {
            get { return iconOnly; }
            set { iconOnly = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(17f)]
        public float IconSize
        {
            get { return iconSize; }
            set { iconSize = value; Invalidate(); }
        }

        private void Theme_ThemeChanged(object sender, EventArgs e)
        {
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)
                OnClick(EventArgs.Empty);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Palette p = Theme.Current;
            Graphics g = e.Graphics;
            using (SolidBrush back = new SolidBrush(p.Nav))
                g.FillRectangle(back, ClientRectangle);

            Color ink = p.NavInk2;
            if (active)
            {
                Painter.Box(g, ClientRectangle, Palette.Yellow, Color.Transparent, 0, 4, false);
                ink = Palette.YellowInk;
            }
            else if (hover)
            {
                Painter.Box(g, ClientRectangle, p.NavLine, Color.Transparent, 0, 4, false);
            }

            if (iconOnly)
            {
                Painter.Icon(g, icon, false, iconSize, ink, ClientRectangle);
            }
            else
            {
                Painter.Icon(g, icon, false, iconSize, ink, new RectangleF(0, 8, Width, 17));
                Font font = active ? AppFonts.Get(AppFonts.RubikSemiBold, 12.5f) : Font;
                TextRenderer.DrawText(g, Text, font, new Rectangle(0, 27, Width, 16), ink,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
            }

            if (badge > 0)
            {
                Font badgeFont = AppFonts.Get(AppFonts.Rubik, 10.5f, FontStyle.Bold);
                string text = badge.ToString();
                Size size = TextRenderer.MeasureText(g, text, badgeFont, Size.Empty, TextFormatFlags.NoPadding);
                Rectangle r = new Rectangle(Width - 10 - (size.Width + 10), 3, size.Width + 10, 13);
                Painter.Box(g, r, active ? Palette.YellowInk : Palette.Yellow, Color.Transparent, 0, 4, false);
                TextRenderer.DrawText(g, text, badgeFont, r, active ? Palette.Yellow : Palette.YellowInk,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }

            if (Focused && ShowFocusCues)
            {
                Rectangle ring = ClientRectangle;
                ring.Inflate(-2, -2);
                Painter.Box(g, ring, Color.Transparent, active ? Palette.YellowInk : p.NavInk, 1.5f, 3, true);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                Theme.ThemeChanged -= Theme_ThemeChanged;
            base.Dispose(disposing);
        }
    }
}
