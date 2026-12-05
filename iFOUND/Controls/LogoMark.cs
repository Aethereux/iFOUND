using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using iFOUND.UI;

namespace iFOUND.Controls
{
    public enum LogoStyle
    {
        Rail,
        Tile,
        PrintBlack
    }

    // The iFOUND mark (magnifier + check), drawn from the same 100x100 shapes as the SVG in the design
    public class LogoMark : Control
    {
        private LogoStyle logoStyle = LogoStyle.Rail;

        public LogoMark()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            Size = new Size(42, 42);
            TabStop = false;
        }

        [Category("iFOUND"), DefaultValue(LogoStyle.Rail)]
        public LogoStyle LogoStyle
        {
            get { return logoStyle; }
            set { logoStyle = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Painter.ParentBackground(this, e);
            Draw(e.Graphics, ClientRectangle, logoStyle);
        }

        public static void Draw(Graphics g, Rectangle bounds, LogoStyle style)
        {
            GraphicsState state = g.Save();
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TranslateTransform(bounds.X, bounds.Y);
            g.ScaleTransform(bounds.Width / 100f, bounds.Height / 100f);

            Color blue = Palette.Hex("#0070BC");
            Color yellow = Palette.Hex("#FFF200");

            if (style == LogoStyle.PrintBlack)
            {
                using (Pen ring = new Pen(Color.Black, 9))
                    g.DrawEllipse(ring, 42 - 24, 42 - 24, 48, 48);
                using (Pen handle = RoundPen(Color.Black, 12))
                    g.DrawLine(handle, 60, 60, 80, 80);
                using (Pen check = RoundPen(Color.Black, 8))
                    g.DrawLines(check, new PointF[] { new PointF(30, 43), new PointF(39, 52), new PointF(55, 35) });
                g.Restore(state);
                return;
            }

            RectangleF tile = style == LogoStyle.Rail ? new RectangleF(2, 2, 96, 96) : new RectangleF(0, 0, 100, 100);
            using (GraphicsPath path = Painter.RoundedRect(tile, 22))
            {
                using (SolidBrush brush = new SolidBrush(blue))
                    g.FillPath(brush, path);
                if (style == LogoStyle.Rail)
                {
                    using (Pen edge = new Pen(Color.FromArgb(128, 255, 255, 255), 4))
                        g.DrawPath(edge, path);
                }
            }
            using (Pen ring = new Pen(Color.White, 9))
                g.DrawEllipse(ring, 42 - 22, 42 - 22, 44, 44);
            using (Pen handle = RoundPen(Color.White, 11))
                g.DrawLine(handle, 58, 58, 76, 76);
            using (Pen check = RoundPen(yellow, 8))
                g.DrawLines(check, new PointF[] { new PointF(31, 43), new PointF(39, 51), new PointF(53, 36) });
            g.Restore(state);
        }

        private static Pen RoundPen(Color color, float width)
        {
            Pen pen = new Pen(color, width);
            pen.StartCap = LineCap.Round;
            pen.EndCap = LineCap.Round;
            pen.LineJoin = LineJoin.Round;
            return pen;
        }
    }
}
