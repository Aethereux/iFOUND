using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using iFOUND.UI;

namespace iFOUND.Controls
{
    // Item photo cropped to fill the box (like CSS object-fit: cover), or a gray tile with an icon when there is none
    public class PhotoBox : Control
    {
        private Image image;
        private FaIcon placeholderIcon = FaIcon.Image;
        private bool iconRegular = false;
        private float iconSize = 22f;
        private int cornerRadius = 4;

        public PhotoBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            Size = new Size(64, 64);
            TabStop = false;
            Theme.ThemeChanged += Theme_ThemeChanged;
        }

        [Category("iFOUND"), DefaultValue(null)]
        public Image Image
        {
            get { return image; }
            set { image = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(FaIcon.Image)]
        public FaIcon PlaceholderIcon
        {
            get { return placeholderIcon; }
            set { placeholderIcon = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(false), Description("Use the outlined (regular) icon style instead of solid.")]
        public bool IconRegular
        {
            get { return iconRegular; }
            set { iconRegular = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(22f)]
        public float IconSize
        {
            get { return iconSize; }
            set { iconSize = value; Invalidate(); }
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
            Graphics g = e.Graphics;
            if (image == null)
            {
                Painter.Box(g, ClientRectangle, Theme.Current.Photo, Color.Transparent, 0, cornerRadius, false);
                Painter.Icon(g, placeholderIcon, iconRegular, iconSize, Theme.Current.Ink2, ClientRectangle);
                return;
            }

            float scale = Math.Max((float)Width / image.Width, (float)Height / image.Height);
            float w = image.Width * scale;
            float h = image.Height * scale;
            RectangleF dest = new RectangleF((Width - w) / 2f, (Height - h) / 2f, w, h);

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            using (GraphicsPath clip = Painter.RoundedRect(new RectangleF(0, 0, Width, Height), cornerRadius))
            {
                g.SetClip(clip);
                g.DrawImage(image, dest);
                g.ResetClip();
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
