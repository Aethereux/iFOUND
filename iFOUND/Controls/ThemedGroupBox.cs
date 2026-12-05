using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using iFOUND.UI;

namespace iFOUND.Controls
{
    // GroupBox drawn like an HTML fieldset: a card whose top border goes behind the title (legend).
    // The card starts at the middle of the title, so the space above it shows the parent's color.
    public class ThemedGroupBox : GroupBox
    {
        private ColorRole backRole = ColorRole.Surface;
        private ColorRole borderRole = ColorRole.Line;
        private int cornerRadius = 4;
        private int legendLeft = 17;
        private int legendPadding = 6;

        public ThemedGroupBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            base.Font = new Font(AppFonts.RubikSemiBold, 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            Theme.ThemeChanged += Theme_ThemeChanged;
            ApplyTheme();
        }

        [Category("iFOUND"), DefaultValue(ColorRole.Surface)]
        public ColorRole BackRole
        {
            get { return backRole; }
            set { backRole = value; ApplyTheme(); }
        }

        [Category("iFOUND"), DefaultValue(ColorRole.Line)]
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

        [Category("iFOUND"), DefaultValue(17), Description("Where the title's gap in the border starts.")]
        public int LegendLeft
        {
            get { return legendLeft; }
            set { legendLeft = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(6), Description("Space left and right of the title inside the gap.")]
        public int LegendPadding
        {
            get { return legendPadding; }
            set { legendPadding = value; Invalidate(); }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override Color BackColor
        {
            get { return base.BackColor; }
            set { base.BackColor = value; }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override Color ForeColor
        {
            get { return base.ForeColor; }
            set { base.ForeColor = value; }
        }

        private void Theme_ThemeChanged(object sender, EventArgs e)
        {
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            // Child labels and check boxes take this color behind them
            base.BackColor = Theme.Get(backRole);
            base.ForeColor = Theme.Current.Ink;
            Invalidate(true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Painter.ParentBackground(this, e);

            Size legend = TextRenderer.MeasureText(e.Graphics, Text, Font, Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            int top = Text.Length > 0 ? legend.Height / 2 : 0;
            Rectangle card = new Rectangle(0, top, Width, Height - top);
            Painter.Box(e.Graphics, card, Theme.Get(backRole), Theme.Get(borderRole), 1f, cornerRadius, false);

            if (Text.Length == 0)
                return;

            // GDI draws the title 1px lower than the browser, so it starts at -1
            // Cover the border behind the title with the card color, like a fieldset legend
            Rectangle gap = new Rectangle(legendLeft, top, legend.Width + legendPadding * 2, 2);
            using (SolidBrush brush = new SolidBrush(Theme.Get(backRole)))
                e.Graphics.FillRectangle(brush, gap);
            TextRenderer.DrawText(e.Graphics, Text, Font, new Point(legendLeft + legendPadding, -1), Theme.Current.Ink,
                TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                Theme.ThemeChanged -= Theme_ThemeChanged;
            base.Dispose(disposing);
        }
    }
}
