using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using iFOUND.UI;

namespace iFOUND.Controls
{
    // A label where parts of the text can be bold, written like **Locker L-06**.
    // Long text wraps at the label's width like a normal paragraph.
    public class MarkupLabel : ThemedLabel
    {
        private int lineSpacing = 0;
        private FaIcon leadingIcon = FaIcon.None;
        private float leadingIconSize = 13f;
        private int leadingIconGap = 4;

        public MarkupLabel()
        {
            AutoSize = false;
        }

        [Category("iFOUND"), DefaultValue(0), Description("Extra pixels between wrapped lines.")]
        public int LineSpacing
        {
            get { return lineSpacing; }
            set { lineSpacing = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(FaIcon.None), Description("Icon drawn in front of the first word, like an inline icon.")]
        public FaIcon LeadingIcon
        {
            get { return leadingIcon; }
            set { leadingIcon = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(13f)]
        public float LeadingIconSize
        {
            get { return leadingIconSize; }
            set { leadingIconSize = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(4)]
        public int LeadingIconGap
        {
            get { return leadingIconGap; }
            set { leadingIconGap = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Color ink = Enabled ? ForeColor : Theme.Current.Ink2;
            LayoutWords(e.Graphics, Width - Padding.Horizontal, true, ink);
        }

        public override Size GetPreferredSize(Size proposedSize)
        {
            int width = MaximumSize.Width > 0 ? MaximumSize.Width : (proposedSize.Width > 0 && proposedSize.Width < 10000 ? proposedSize.Width : Width);
            using (Graphics g = CreateGraphics())
            {
                int height = LayoutWords(g, width - Padding.Horizontal, false, ForeColor);
                return new Size(width, height + Padding.Vertical);
            }
        }

        // Places each word; returns the height used. Draws only when draw is true.
        private int LayoutWords(Graphics g, int maxWidth, bool draw, Color ink)
        {
            TextFormatFlags flags = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;
            Font bold = new Font(Font.FontFamily, Font.Size, FontStyle.Bold, Font.Unit);
            int lineHeight = TextRenderer.MeasureText(g, "Ag", Font, Size.Empty, flags).Height + lineSpacing;
            int x = 0;
            int y = 0;
            if (leadingIcon != FaIcon.None)
            {
                int iconWidth = (int)Math.Round(leadingIconSize);
                if (draw)
                    Painter.Icon(g, leadingIcon, false, leadingIconSize, ink, new RectangleF(Padding.Left, Padding.Top, iconWidth, lineHeight - lineSpacing));
                x = iconWidth + leadingIconGap;
            }

            string[] parts = Text.Split(new string[] { "**" }, StringSplitOptions.None);
            for (int i = 0; i < parts.Length; i++)
            {
                Font font = i % 2 == 1 ? bold : Font;
                int space = TextRenderer.MeasureText(g, "a a", font, Size.Empty, flags).Width - TextRenderer.MeasureText(g, "aa", font, Size.Empty, flags).Width;
                List<string> words = SplitWords(parts[i]);
                foreach (string word in words)
                {
                    if (word == " ")
                    {
                        if (x > 0)
                            x += space;
                        continue;
                    }
                    int w = TextRenderer.MeasureText(g, word, font, Size.Empty, flags).Width;
                    if (x > 0 && x + w > maxWidth)
                    {
                        x = 0;
                        y += lineHeight;
                    }
                    if (draw)
                        TextRenderer.DrawText(g, word, font, new Point(Padding.Left + x, Padding.Top + y), ink, flags);
                    x += w;
                }
            }
            bold.Dispose();
            return y + lineHeight - lineSpacing;
        }

        private static List<string> SplitWords(string text)
        {
            List<string> words = new List<string>();
            string current = "";
            foreach (char c in text)
            {
                if (c == ' ')
                {
                    if (current.Length > 0)
                        words.Add(current);
                    words.Add(" ");
                    current = "";
                }
                else
                {
                    current += c;
                }
            }
            if (current.Length > 0)
                words.Add(current);
            return words;
        }
    }
}
