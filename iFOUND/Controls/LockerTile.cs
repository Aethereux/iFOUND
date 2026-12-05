using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using iFOUND.UI;

namespace iFOUND.Controls
{
    public enum LockerState
    {
        Empty,
        HasItems,
        Chosen
    }

    // One locker or drawer button on the "Choose a locker" grid.
    // Empty = dashed border, has items = gray with a box icon, chosen = blue with a check.
    public partial class LockerTile : UserControl
    {
        private LockerState state = LockerState.Empty;
        private string lockerCode = "L-01";

        public LockerTile()
        {
            InitializeComponent();
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        [Browsable(false)]
        public int LockerID { get; set; }

        // Locker or Drawer, like the LockerType column
        [Browsable(false)]
        public string LockerType { get; set; }

        [Category("iFOUND"), DefaultValue("L-01")]
        public string LockerCode
        {
            get { return lockerCode; }
            set { lockerCode = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(LockerState.Empty)]
        public LockerState State
        {
            get { return state; }
            set { state = value; Invalidate(); }
        }

        // Empty or HasItems, so the tile can go back to it when another locker is chosen
        [Browsable(false)]
        public LockerState NormalState { get; set; }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Theme.ThemeChanged += Theme_ThemeChanged;
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            Theme.ThemeChanged -= Theme_ThemeChanged;
            base.OnHandleDestroyed(e);
        }

        private void Theme_ThemeChanged(object sender, EventArgs e)
        {
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Painter.ParentBackground(this, e);
            Palette p = Theme.Current;
            Graphics g = e.Graphics;

            Color fill = Color.Transparent;
            Color border = p.Ctl;
            Color ink = p.Ink;
            if (state == LockerState.Chosen)
            {
                fill = p.Pri;
                border = p.Pri;
                ink = p.PriInk;
            }
            else if (state == LockerState.HasItems)
            {
                fill = p.Surface2;
            }
            Painter.Box(g, ClientRectangle, fill, border, 1.5f, 4, state == LockerState.Empty);

            FaIcon icon = FaIcon.None;
            float iconSize = 0;
            if (state == LockerState.Chosen)
            {
                icon = FaIcon.Check;
                iconSize = 11f;
            }
            else if (state == LockerState.HasItems)
            {
                icon = FaIcon.Box;
                iconSize = 10.5f;
            }

            TextFormatFlags flags = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;
            Size text = TextRenderer.MeasureText(g, lockerCode, Font, Size.Empty, flags);
            int iconWidth = icon == FaIcon.None ? 0 : (int)Math.Round(iconSize) + 5;
            int x = (Width - text.Width - iconWidth) / 2;
            if (icon != FaIcon.None)
                Painter.Icon(g, icon, false, iconSize, state == LockerState.Chosen ? ink : p.Ink2, new RectangleF(x, 0, (int)Math.Round(iconSize), Height));
            TextRenderer.DrawText(g, lockerCode, Font, new Rectangle(x + iconWidth, 0, text.Width + 2, Height), ink, flags | TextFormatFlags.VerticalCenter);

            if (Focused && ShowFocusCues)
            {
                Rectangle ring = ClientRectangle;
                ring.Inflate(-3, -3);
                Painter.Box(g, ring, Color.Transparent, state == LockerState.Chosen ? ink : p.Pri, 1.5f, 2, true);
            }
        }

        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter)
                OnClick(EventArgs.Empty);
        }
    }
}
