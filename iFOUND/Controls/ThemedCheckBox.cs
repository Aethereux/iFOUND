using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using iFOUND.UI;

namespace iFOUND.Controls
{
    public class ThemedCheckBox : CheckBox
    {
        private int boxSize = 18;
        private int textGap = 10;
        private ColorRole foreRole = ColorRole.Ink;
        private ColorRole checkedRole = ColorRole.Pri;
        private ColorRole checkInkRole = ColorRole.PriInk;

        public ThemedCheckBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            base.Font = new Font(AppFonts.Nunito, 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            Cursor = Cursors.Hand;
            Theme.ThemeChanged += Theme_ThemeChanged;
        }

        [Category("iFOUND"), DefaultValue(18)]
        public int BoxSize
        {
            get { return boxSize; }
            set { boxSize = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(10), Description("Space between the box and the text.")]
        public int TextGap
        {
            get { return textGap; }
            set { textGap = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(ColorRole.Ink)]
        public ColorRole ForeRole
        {
            get { return foreRole; }
            set { foreRole = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(ColorRole.Pri), Description("Box color when checked.")]
        public ColorRole CheckedRole
        {
            get { return checkedRole; }
            set { checkedRole = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(ColorRole.PriInk), Description("Check mark color.")]
        public ColorRole CheckInkRole
        {
            get { return checkInkRole; }
            set { checkInkRole = value; Invalidate(); }
        }

        private void Theme_ThemeChanged(object sender, EventArgs e)
        {
            Invalidate();
        }

        public override Size GetPreferredSize(Size proposedSize)
        {
            Size text = Painter.MeasureText(Text, Font, Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            return new Size(boxSize + (Text.Length > 0 ? textGap + text.Width : 0) + 2, Math.Max(boxSize, text.Height) + 4);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Palette p = Theme.Current;
            Painter.ParentBackground(this, e);
            int top = (Height - boxSize) / 2;
            Rectangle box = new Rectangle(0, top, boxSize, boxSize);
            if (Checked)
            {
                Painter.Box(e.Graphics, box, Theme.Get(checkedRole), Theme.Get(checkedRole), 1.5f, 4, false);
                Painter.Icon(e.Graphics, FaIcon.Check, false, boxSize * 0.62f, Theme.Get(checkInkRole), box);
            }
            else
            {
                Painter.Box(e.Graphics, box, p.InputBg, p.Ctl, 1.5f, 4, false);
            }

            if (Focused && ShowFocusCues)
            {
                Rectangle ring = box;
                ring.Inflate(3, 3);
                Painter.Box(e.Graphics, ring, Color.Transparent, p.Pri, 1.5f, 6, false);
            }

            Rectangle textRect = new Rectangle(boxSize + textGap, 0, Width - boxSize - textGap, Height);
            TextRenderer.DrawText(e.Graphics, Text, Font, textRect, Enabled ? Theme.Get(foreRole) : p.Ph,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPrefix | TextFormatFlags.WordBreak);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                Theme.ThemeChanged -= Theme_ThemeChanged;
            base.Dispose(disposing);
        }
    }
}
