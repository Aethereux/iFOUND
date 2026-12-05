using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace iFOUND.UI
{
    public static class Painter
    {
        public static GraphicsPath RoundedRect(RectangleF r, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            if (radius <= 0)
            {
                path.AddRectangle(r);
                return path;
            }
            float d = radius * 2;
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        // Fill + border like a CSS box with border-radius; the border is drawn inside the bounds
        public static void Box(Graphics g, Rectangle bounds, Color fill, Color border, float borderWidth, float radius, bool dashed)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            if (fill.A > 0)
            {
                using (GraphicsPath path = RoundedRect(new RectangleF(bounds.X, bounds.Y, bounds.Width, bounds.Height), radius))
                using (SolidBrush brush = new SolidBrush(fill))
                {
                    g.FillPath(brush, path);
                }
            }

            if (border.A > 0 && borderWidth > 0)
            {
                float half = borderWidth / 2f;
                RectangleF r = new RectangleF(bounds.X + half, bounds.Y + half, bounds.Width - borderWidth, bounds.Height - borderWidth);
                using (GraphicsPath path = RoundedRect(r, Math.Max(0, radius - half)))
                using (Pen pen = new Pen(border, borderWidth))
                {
                    if (dashed)
                        pen.DashPattern = new float[] { 3f, 2f };
                    g.DrawPath(pen, path);
                }
            }
            g.SmoothingMode = SmoothingMode.None;
        }

        public static void Icon(Graphics g, FaIcon icon, bool regular, float sizePx, Color color, RectangleF area)
        {
            if (icon == FaIcon.None)
                return;
            g.TextRenderingHint = TextRenderingHint.AntiAlias;
            using (StringFormat format = new StringFormat())
            using (SolidBrush brush = new SolidBrush(color))
            {
                format.Alignment = StringAlignment.Center;
                format.LineAlignment = StringAlignment.Center;
                format.FormatFlags = StringFormatFlags.NoWrap | StringFormatFlags.NoClip;
                g.DrawString(((char)(int)icon).ToString(), AppFonts.Icon(sizePx, regular), brush, area, format);
            }
            g.TextRenderingHint = TextRenderingHint.SystemDefault;
        }

        private static Bitmap measureBitmap;
        private static Graphics measureGraphics;

        // TextRenderer.MeasureText without a Graphics measures on the screen, which comes out about
        // 25% too wide on a scaled display. This measures the way the text is really drawn.
        public static Size MeasureText(string text, Font font, Size proposedSize, TextFormatFlags flags)
        {
            if (measureGraphics == null)
            {
                measureBitmap = new Bitmap(1, 1);
                measureGraphics = Graphics.FromImage(measureBitmap);
            }
            return TextRenderer.MeasureText(measureGraphics, text, font, proposedSize, flags);
        }

        // Width the icon takes up on a line, close to Font Awesome's fixed 1.25em box
        public static int IconWidth(float sizePx)
        {
            return (int)Math.Round(sizePx * 1.25f);
        }

        // Fills the area with whatever the parent shows behind this control (for rounded corners and see-through colors)
        public static void ParentBackground(Control control, PaintEventArgs e)
        {
            Control parent = control.Parent;
            if (parent == null)
                return;

            Color back = parent.BackColor;
            Control p = parent;
            while (back.A < 255 && p.Parent != null)
            {
                p = p.Parent;
                back = Palette.Blend(back, p.BackColor);
            }
            using (SolidBrush brush = new SolidBrush(back.A < 255 ? Color.FromArgb(255, back) : back))
            {
                e.Graphics.FillRectangle(brush, control.ClientRectangle);
            }
        }

        public static TextFormatFlags AlignFlags(ContentAlignment align)
        {
            TextFormatFlags flags = TextFormatFlags.NoPrefix;
            switch (align)
            {
                case ContentAlignment.TopLeft: flags |= TextFormatFlags.Top | TextFormatFlags.Left; break;
                case ContentAlignment.TopCenter: flags |= TextFormatFlags.Top | TextFormatFlags.HorizontalCenter; break;
                case ContentAlignment.TopRight: flags |= TextFormatFlags.Top | TextFormatFlags.Right; break;
                case ContentAlignment.MiddleLeft: flags |= TextFormatFlags.VerticalCenter | TextFormatFlags.Left; break;
                case ContentAlignment.MiddleCenter: flags |= TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter; break;
                case ContentAlignment.MiddleRight: flags |= TextFormatFlags.VerticalCenter | TextFormatFlags.Right; break;
                case ContentAlignment.BottomLeft: flags |= TextFormatFlags.Bottom | TextFormatFlags.Left; break;
                case ContentAlignment.BottomCenter: flags |= TextFormatFlags.Bottom | TextFormatFlags.HorizontalCenter; break;
                default: flags |= TextFormatFlags.Bottom | TextFormatFlags.Right; break;
            }
            return flags;
        }

        public static Color Darken(Color c, float amount)
        {
            return Color.FromArgb(c.A, (int)(c.R * (1 - amount)), (int)(c.G * (1 - amount)), (int)(c.B * (1 - amount)));
        }

        public static Color Lighten(Color c, float amount)
        {
            return Color.FromArgb(c.A, (int)(c.R + (255 - c.R) * amount), (int)(c.G + (255 - c.G) * amount), (int)(c.B + (255 - c.B) * amount));
        }

        // Hover/press feedback that works on both light and dark colors
        public static Color Shade(Color c, float amount)
        {
            float brightness = c.GetBrightness();
            return brightness > 0.5f ? Darken(c, amount) : Lighten(c, amount);
        }
    }
}
