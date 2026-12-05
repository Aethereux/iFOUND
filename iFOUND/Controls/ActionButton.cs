using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using iFOUND.UI;

namespace iFOUND.Controls
{
    // The button colors carry meaning (see Guide/ColorMeaning):
    // Primary = the one main next step, Approve = approve or give back, Decline = outline on screens,
    // DeclineFilled = final confirm inside a dialog only, Neutral = everything else,
    // OnYellow = white button on the yellow banner (same in light and dark).
    public enum ButtonKind
    {
        Primary,
        Approve,
        ApproveOutline,
        PrimaryOutline,
        Decline,
        DeclineFilled,
        Neutral,
        Ghost,
        Link,
        OnYellow
    }

    public class ActionButton : Button
    {
        private ButtonKind kind = ButtonKind.Primary;
        private FaIcon icon = FaIcon.None;
        private bool iconRegular = false;
        private bool iconAfterText = false;
        private float iconSize = 14f;
        private int iconGap = 8;
        private int cornerRadius = 4;
        private float borderWidth = 1.5f;
        private ColorRole outlineBackRole = ColorRole.Surface;
        private bool hover;
        private bool pressed;

        public ActionButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            base.Font = new Font(AppFonts.RubikSemiBold, 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            Cursor = Cursors.Hand;
            Size = new Size(120, 42);
            UseVisualStyleBackColor = false;
            Theme.ThemeChanged += Theme_ThemeChanged;
        }

        [Category("iFOUND"), DefaultValue(ButtonKind.Primary), Description("What the button means. This picks its colors.")]
        public ButtonKind Kind
        {
            get { return kind; }
            set { kind = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(FaIcon.None)]
        public FaIcon Icon
        {
            get { return icon; }
            set { icon = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(false), Description("Use the outlined (regular) icon style instead of solid.")]
        public bool IconRegular
        {
            get { return iconRegular; }
            set { iconRegular = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(false), Description("Put the icon after the text, like an arrow.")]
        public bool IconAfterText
        {
            get { return iconAfterText; }
            set { iconAfterText = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(14f)]
        public float IconSize
        {
            get { return iconSize; }
            set { iconSize = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(8)]
        public int IconGap
        {
            get { return iconGap; }
            set { iconGap = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(4)]
        public int CornerRadius
        {
            get { return cornerRadius; }
            set { cornerRadius = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(1.5f)]
        public float BorderWidth
        {
            get { return borderWidth; }
            set { borderWidth = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(ColorRole.Surface), Description("Fill behind outline buttons.")]
        public ColorRole OutlineBackRole
        {
            get { return outlineBackRole; }
            set { outlineBackRole = value; Invalidate(); }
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
            Invalidate();
        }

        public void GetColors(out Color fill, out Color ink, out Color border)
        {
            Palette p = Theme.Current;
            Color outlineBack = outlineBackRole == ColorRole.Transparent ? Color.Transparent : p.Get(outlineBackRole);
            switch (kind)
            {
                case ButtonKind.Approve: fill = p.Ok; ink = p.OkInk; border = p.Ok; break;
                case ButtonKind.ApproveOutline: fill = outlineBack; ink = p.OkText; border = p.Ok; break;
                case ButtonKind.PrimaryOutline: fill = outlineBack; ink = p.Link; border = p.Pri; break;
                case ButtonKind.Decline: fill = outlineBack; ink = p.Bad; border = p.Bad; break;
                case ButtonKind.DeclineFilled: fill = p.Bad; ink = p.BadInk; border = p.Bad; break;
                case ButtonKind.Neutral: fill = outlineBack; ink = p.Ink; border = p.Ctl; break;
                case ButtonKind.Ghost: fill = Color.Transparent; ink = p.Ink2; border = Color.Transparent; break;
                case ButtonKind.Link: fill = Color.Transparent; ink = p.Link; border = Color.Transparent; break;
                case ButtonKind.OnYellow: fill = Color.White; ink = Palette.YellowInk; border = Palette.YellowInk; break;
                default: fill = p.Pri; ink = p.PriInk; border = p.Pri; break;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Painter.ParentBackground(this, e);

            Color fill, ink, border;
            GetColors(out fill, out ink, out border);

            if (Enabled && (hover || pressed))
            {
                float amount = pressed ? 0.16f : 0.08f;
                if (fill.A == 0)
                    fill = Color.FromArgb(pressed ? 40 : 22, ink);
                else
                    fill = Painter.Shade(fill, amount);
            }

            // A disabled button is the whole button at 55% (like opacity: 0.55 in the design)
            if (!Enabled)
            {
                fill = Color.FromArgb(fill.A * 140 / 255, fill);
                border = Color.FromArgb(border.A * 140 / 255, border);
                if (kind == ButtonKind.Neutral)
                    ink = Theme.Current.Ink2;
            }

            Painter.Box(g, ClientRectangle, fill, border, border.A == 0 ? 0 : borderWidth, cornerRadius, false);

            Size textSize = TextRenderer.MeasureText(g, Text, Font, Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            int iconW = icon == FaIcon.None ? 0 : Painter.IconWidth(iconSize);
            int gap = (icon != FaIcon.None && Text.Length > 0) ? iconGap : 0;
            int contentW = textSize.Width + iconW + gap;

            int x;
            if (TextAlign == ContentAlignment.MiddleLeft || TextAlign == ContentAlignment.TopLeft || TextAlign == ContentAlignment.BottomLeft)
                x = Padding.Left;
            else if (TextAlign == ContentAlignment.MiddleRight || TextAlign == ContentAlignment.TopRight || TextAlign == ContentAlignment.BottomRight)
                x = Width - Padding.Right - contentW;
            else
                x = (Width - contentW) / 2;

            Color drawInk = Enabled ? ink : Color.FromArgb(140, ink);
            int iconX = iconAfterText ? x + textSize.Width + gap : x;
            int textX = iconAfterText ? x : x + iconW + gap;

            if (icon != FaIcon.None)
                Painter.Icon(g, icon, iconRegular, iconSize, drawInk, new RectangleF(iconX, 0, iconW, Height));

            Rectangle textRect = new Rectangle(textX, 0, textSize.Width + 2, Height);
            TextRenderer.DrawText(g, Text, Font, textRect, drawInk, TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);

            if (Focused && ShowFocusCues)
            {
                Color ring = kind == ButtonKind.Primary || kind == ButtonKind.Approve || kind == ButtonKind.DeclineFilled ? ink : Theme.Current.Pri;
                Rectangle focusRect = ClientRectangle;
                focusRect.Inflate(-3, -3);
                Painter.Box(g, focusRect, Color.Transparent, ring, 1.5f, Math.Max(0, cornerRadius - 2), true);
            }
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; pressed = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { pressed = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { pressed = false; Invalidate(); base.OnMouseUp(e); }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                Theme.ThemeChanged -= Theme_ThemeChanged;
            base.Dispose(disposing);
        }
    }
}
