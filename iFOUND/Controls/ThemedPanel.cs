using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using iFOUND.UI;

namespace iFOUND.Controls
{
    [Flags]
    public enum BorderSides
    {
        None = 0,
        Top = 1,
        Bottom = 2,
        Left = 4,
        Right = 8,
        All = Top | Bottom | Left | Right
    }

    // Cards, sections, bars and dividers. Rounded corners only when every side has a border or a fill.
    public class ThemedPanel : Panel
    {
        private ColorRole backRole = ColorRole.Surface;
        private ColorRole borderRole = ColorRole.Transparent;
        private BorderSides borderSides = BorderSides.All;
        private float borderWidth = 1f;
        private int cornerRadius = 0;
        private bool dashed = false;
        private string photo = "";

        public ThemedPanel()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
            Theme.ThemeChanged += Theme_ThemeChanged;
            ApplyTheme();
        }

        [Category("iFOUND"), DefaultValue(ColorRole.Surface)]
        public ColorRole BackRole
        {
            get { return backRole; }
            set { backRole = value; ApplyTheme(); }
        }

        [Category("iFOUND"), DefaultValue(ColorRole.Transparent)]
        public ColorRole BorderRole
        {
            get { return borderRole; }
            set { borderRole = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(BorderSides.All)]
        public BorderSides BorderSides
        {
            get { return borderSides; }
            set { borderSides = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(1f)]
        public float BorderWidth
        {
            get { return borderWidth; }
            set { borderWidth = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(0)]
        public int CornerRadius
        {
            get { return cornerRadius; }
            set { cornerRadius = value; ApplyTheme(); }
        }

        [Category("iFOUND"), DefaultValue(false)]
        public bool DashedBorder
        {
            get { return dashed; }
            set { dashed = value; Invalidate(); }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override Color BackColor
        {
            get { return base.BackColor; }
            set { base.BackColor = value; }
        }

        // A photo built in from the Images folder, e.g. "CampusPhoto.jpg". No .resx is needed,
        // so a copy of the project downloaded from the internet still builds.
        [Category("iFOUND"), DefaultValue("")]
        public string Photo
        {
            get { return photo; }
            set
            {
                photo = value ?? "";
                base.BackgroundImage = LoadPhoto(photo);
                Invalidate();
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override Image BackgroundImage
        {
            get { return base.BackgroundImage; }
            set { base.BackgroundImage = value; }
        }

        private static Image LoadPhoto(string fileName)
        {
            if (fileName.Length == 0)
                return null;
            using (System.IO.Stream stream = typeof(ThemedPanel).Assembly.GetManifestResourceStream("iFOUND.Images." + fileName))
            {
                if (stream == null)
                    return null;
                // Copy it so the image doesn't need the stream to stay open
                using (Image image = Image.FromStream(stream))
                    return new Bitmap(image);
            }
        }

        private void Theme_ThemeChanged(object sender, EventArgs e)
        {
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            Color back = backRole == ColorRole.Transparent ? Color.Transparent : Theme.Get(backRole);
            // Child labels with a transparent background take this color, so keep it solid
            if (back.A < 255 && back.A > 0 && Parent != null)
                back = Palette.Blend(back, Parent.BackColor);
            base.BackColor = back;
            Theme.ApplyScrollBars(this);
            Invalidate(true);
        }

        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);
            ApplyTheme();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Theme.ApplyScrollBars(this);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Color fill = backRole == ColorRole.Transparent ? Color.Transparent : Theme.Get(backRole);
            Color border = borderRole == ColorRole.Transparent ? Color.Transparent : Theme.Get(borderRole);

            if (cornerRadius > 0 || fill.A < 255)
                Painter.ParentBackground(this, e);

            if (borderSides == BorderSides.All || border.A == 0)
            {
                Painter.Box(e.Graphics, ClientRectangle, fill, borderSides == BorderSides.All ? border : Color.Transparent, borderWidth, cornerRadius, dashed);
                DrawCoverImage(e.Graphics);
                return;
            }

            using (SolidBrush brush = new SolidBrush(fill))
                e.Graphics.FillRectangle(brush, ClientRectangle);
            DrawCoverImage(e.Graphics);

            int w = (int)Math.Ceiling(borderWidth);
            using (SolidBrush brush = new SolidBrush(border))
            {
                if ((borderSides & BorderSides.Top) != 0) e.Graphics.FillRectangle(brush, 0, 0, Width, w);
                if ((borderSides & BorderSides.Bottom) != 0) e.Graphics.FillRectangle(brush, 0, Height - w, Width, w);
                if ((borderSides & BorderSides.Left) != 0) e.Graphics.FillRectangle(brush, 0, 0, w, Height);
                if ((borderSides & BorderSides.Right) != 0) e.Graphics.FillRectangle(brush, Width - w, 0, w, Height);
            }
        }

        // A background image fills the part of the panel not taken by docked top/bottom bars, at any size,
        // keeping its shape and cropping the edges that don't fit
        private void DrawCoverImage(Graphics g)
        {
            Image image = BackgroundImage;
            if (image == null)
                return;

            Rectangle area = ClientRectangle;
            foreach (Control child in Controls)
            {
                if (!child.Visible)
                    continue;
                if (child.Dock == DockStyle.Bottom)
                    area.Height -= child.Height;
                else if (child.Dock == DockStyle.Top)
                {
                    area.Y += child.Height;
                    area.Height -= child.Height;
                }
            }
            if (area.Width <= 0 || area.Height <= 0)
                return;

            float scale = Math.Max((float)area.Width / image.Width, (float)area.Height / image.Height);
            float w = image.Width * scale;
            float h = image.Height * scale;
            g.SetClip(area);
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            g.DrawImage(image, area.X + (area.Width - w) / 2f, area.Y + (area.Height - h) / 2f, w, h);
            g.ResetClip();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                Theme.ThemeChanged -= Theme_ThemeChanged;
            base.Dispose(disposing);
        }
    }
}
