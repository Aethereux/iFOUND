using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using iFOUND.UI;

namespace iFOUND.Controls
{
    // A Font Awesome icon, optionally on a colored square (like the icon tiles on the home screens)
    public class IconBox : Control
    {
        private FaIcon icon = FaIcon.CircleInfo;
        private bool iconRegular = false;
        private float iconSize = 16f;
        private ColorRole foreRole = ColorRole.Ink2;
        private ColorRole backRole = ColorRole.Transparent;
        private ColorRole borderRole = ColorRole.Transparent;
        private int cornerRadius = 4;

        public IconBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            Size = new Size(20, 20);
            TabStop = false;
            Theme.ThemeChanged += Theme_ThemeChanged;
        }

        [Category("iFOUND"), DefaultValue(FaIcon.CircleInfo)]
        public FaIcon Icon
        {
            get { return icon; }
            set { icon = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(false)]
        public bool IconRegular
        {
            get { return iconRegular; }
            set { iconRegular = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(16f), Description("Icon size in pixels, like CSS font-size.")]
        public float IconSize
        {
            get { return iconSize; }
            set { iconSize = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(ColorRole.Ink2)]
        public ColorRole ForeRole
        {
            get { return foreRole; }
            set { foreRole = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(ColorRole.Transparent)]
        public ColorRole BackRole
        {
            get { return backRole; }
            set { backRole = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(ColorRole.Transparent)]
        public ColorRole BorderRole
        {
            get { return borderRole; }
            set { borderRole = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(4)]
        public int CornerRadius
        {
            get { return cornerRadius; }
            set { cornerRadius = value; Invalidate(); }
        }

        private void Theme_ThemeChanged(object sender, EventArgs e)
        {
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Painter.ParentBackground(this, e);
            Color back = backRole == ColorRole.Transparent ? Color.Transparent : Theme.Get(backRole);
            Color border = borderRole == ColorRole.Transparent ? Color.Transparent : Theme.Get(borderRole);
            if (back.A > 0 || border.A > 0)
                Painter.Box(e.Graphics, ClientRectangle, back, border, 1.5f, cornerRadius, false);
            Painter.Icon(e.Graphics, icon, iconRegular, iconSize, Theme.Get(foreRole), ClientRectangle);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                Theme.ThemeChanged -= Theme_ThemeChanged;
            base.Dispose(disposing);
        }
    }
}
