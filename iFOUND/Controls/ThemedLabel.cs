using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using iFOUND.UI;

namespace iFOUND.Controls
{
    // A Label whose colors come from the theme. With BackRole, BorderRole and CornerRadius
    // it also works as a pill, badge, key hint or avatar square.
    public class ThemedLabel : Label
    {
        private ColorRole foreRole = ColorRole.Ink;
        private ColorRole backRole = ColorRole.Transparent;
        private ColorRole borderRole = ColorRole.Transparent;
        private float borderWidth = 1f;
        private int cornerRadius = 0;
        private float lineHeight = 0f;

        public ThemedLabel()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            base.Font = new Font(AppFonts.Nunito, 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            UseMnemonic = false;
            Theme.ThemeChanged += Theme_ThemeChanged;
            ApplyTheme();
        }

        [Category("iFOUND"), DefaultValue(ColorRole.Ink), Description("Text color from the theme.")]
        public ColorRole ForeRole
        {
            get { return foreRole; }
            set { foreRole = value; ApplyTheme(); }
        }

        [Category("iFOUND"), DefaultValue(ColorRole.Transparent), Description("Background color from the theme.")]
        public ColorRole BackRole
        {
            get { return backRole; }
            set { backRole = value; ApplyTheme(); }
        }

        [Category("iFOUND"), DefaultValue(ColorRole.Transparent), Description("Border color from the theme.")]
        public ColorRole BorderRole
        {
            get { return borderRole; }
            set { borderRole = value; Invalidate(); }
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
            set { cornerRadius = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(0f), Description("Distance between wrapped lines in pixels, like CSS line-height. 0 uses the font's own spacing.")]
        public float LineHeight
        {
            get { return lineHeight; }
            set { lineHeight = value; Invalidate(); }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override Color ForeColor
        {
            get { return base.ForeColor; }
            set { base.ForeColor = value; }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override Color BackColor
        {
            get { return base.BackColor; }
            set { base.BackColor = value; }
        }

        private void Theme_ThemeChanged(object sender, EventArgs e)
        {
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            base.ForeColor = Theme.Get(foreRole);
            base.BackColor = backRole == ColorRole.Transparent || cornerRadius > 0 ? Color.Transparent : Theme.Get(backRole);
            Invalidate();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (cornerRadius > 0 || borderRole != ColorRole.Transparent)
            {
                if (backRole == ColorRole.Transparent || cornerRadius > 0)
                    base.OnPaintBackground(e);
                Color fill = backRole == ColorRole.Transparent ? Color.Transparent : Theme.Get(backRole);
                Color border = borderRole == ColorRole.Transparent ? Color.Transparent : Theme.Get(borderRole);
                Painter.Box(e.Graphics, ClientRectangle, fill, border, borderWidth, cornerRadius, false);
            }
            else
            {
                base.OnPaintBackground(e);
            }
        }

        // The normal Label leaves a few pixels of space before the text. The design has none,
        // so the text is drawn here starting right at the label's edge (plus its Padding).
        protected override void OnPaint(PaintEventArgs e)
        {
            TextFormatFlags flags = Painter.AlignFlags(TextAlign) | TextFormatFlags.NoPadding;
            if (AutoSize && MaximumSize.Width == 0)
                flags |= TextFormatFlags.SingleLine;
            else if (AutoEllipsis && Height < Font.Height * 2)
                flags |= TextFormatFlags.SingleLine;
            else
                flags |= TextFormatFlags.WordBreak;
            if (AutoEllipsis)
                flags |= TextFormatFlags.EndEllipsis;

            Rectangle area = new Rectangle(Padding.Left, Padding.Top, Width - Padding.Horizontal, Height - Padding.Vertical);
            Color color = Enabled ? ForeColor : Theme.Current.Ink2;
            if (lineHeight > 0 && (flags & TextFormatFlags.SingleLine) == 0)
            {
                // GDI can't space lines itself, so each wrapped line is drawn on its own
                List<string> lines = WrapLines(e.Graphics, Text, area.Width);
                flags &= ~(TextFormatFlags.WordBreak | TextFormatFlags.Bottom | TextFormatFlags.VerticalCenter);
                for (int i = 0; i < lines.Count; i++)
                {
                    Rectangle lineArea = new Rectangle(area.X, area.Y + (int)Math.Round(i * lineHeight), area.Width, (int)Math.Ceiling(lineHeight) + Font.Height);
                    TextRenderer.DrawText(e.Graphics, lines[i], Font, lineArea, color, flags | TextFormatFlags.SingleLine);
                }
                return;
            }
            TextRenderer.DrawText(e.Graphics, Text, Font, area, color, flags);
        }

        private List<string> WrapLines(IDeviceContext dc, string text, int width)
        {
            List<string> lines = new List<string>();
            foreach (string paragraph in text.Replace("\r\n", "\n").Split('\n'))
            {
                string line = "";
                foreach (string word in paragraph.Split(' '))
                {
                    string test = line.Length == 0 ? word : line + " " + word;
                    if (line.Length > 0 && TextRenderer.MeasureText(dc, test, Font, Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix).Width > width)
                    {
                        lines.Add(line);
                        line = word;
                    }
                    else
                    {
                        line = test;
                    }
                }
                lines.Add(line);
            }
            return lines;
        }

        public override Size GetPreferredSize(Size proposedSize)
        {
            TextFormatFlags flags = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;
            Size limit = Size.Empty;
            if (MaximumSize.Width > 0)
            {
                flags |= TextFormatFlags.WordBreak;
                limit = new Size(MaximumSize.Width - Padding.Horizontal, int.MaxValue);
            }
            string text = Text.Length == 0 ? " " : Text;
            Size size = Painter.MeasureText(text, Font, limit, flags);
            if (lineHeight > 0 && limit.Width > 0)
            {
                int count;
                using (Graphics g = CreateGraphics())
                {
                    count = WrapLines(g, text, limit.Width).Count;
                }
                size.Height = (int)Math.Round((count - 1) * lineHeight) + Font.Height;
            }
            if (Text.Length == 0)
                size.Width = 0;
            return new Size(size.Width + Padding.Horizontal, size.Height + Padding.Vertical);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                Theme.ThemeChanged -= Theme_ThemeChanged;
            base.Dispose(disposing);
        }
    }
}
