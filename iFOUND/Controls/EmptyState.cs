using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using iFOUND.UI;

namespace iFOUND.Controls
{
    // "All caught up" / "No results" message shown in place of an empty list (see the States sheet).
    // Dock it inside the empty card; the icon, title, message and button stay centered.
    [DefaultEvent("ButtonClick")]
    public class EmptyState : UserControl
    {
        private IconBox iconBox;
        private ThemedLabel lblTitle;
        private ThemedLabel lblMessage;
        private ActionButton btnAction;
        private int textWidth = 360;

        public event EventHandler ButtonClick;

        public EmptyState()
        {
            iconBox = new IconBox();
            iconBox.Icon = FaIcon.CircleCheck;
            iconBox.IconSize = 44f;
            iconBox.ForeRole = ColorRole.Ok;

            lblTitle = new ThemedLabel();
            lblTitle.Font = new Font(AppFonts.RubikSemiBold, 18F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblTitle.TextAlign = ContentAlignment.TopCenter;
            lblTitle.Text = "All caught up";

            lblMessage = new ThemedLabel();
            lblMessage.ForeRole = ColorRole.Ink2;
            lblMessage.LineHeight = 20.3f;
            lblMessage.TextAlign = ContentAlignment.TopCenter;
            lblMessage.Text = "No claims are waiting for review. New claims will show up here.";

            btnAction = new ActionButton();
            btnAction.Kind = ButtonKind.Neutral;
            btnAction.Font = new Font(AppFonts.RubikMedium, 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            btnAction.TextAlign = ContentAlignment.MiddleLeft;
            btnAction.Visible = false;
            btnAction.Click += btnAction_Click;

            Controls.Add(iconBox);
            Controls.Add(lblTitle);
            Controls.Add(lblMessage);
            Controls.Add(btnAction);
            Size = new Size(420, 240);
            Theme.ThemeChanged += Theme_ThemeChanged;
            BackColor = Color.Transparent;
        }

        [Category("iFOUND"), DefaultValue(FaIcon.CircleCheck)]
        public FaIcon Icon
        {
            get { return iconBox.Icon; }
            set { iconBox.Icon = value; }
        }

        [Category("iFOUND"), DefaultValue(44f), Description("Icon size in pixels. The design uses 44 for a check and 40 for a magnifier.")]
        public float IconSize
        {
            get { return iconBox.IconSize; }
            set { iconBox.IconSize = value; PerformLayout(); }
        }

        [Category("iFOUND"), DefaultValue(ColorRole.Ok), Description("Ok for good news, Ink2 for no results.")]
        public ColorRole IconRole
        {
            get { return iconBox.ForeRole; }
            set { iconBox.ForeRole = value; }
        }

        [Category("iFOUND"), DefaultValue("All caught up")]
        public string Title
        {
            get { return lblTitle.Text; }
            set { lblTitle.Text = value; PerformLayout(); }
        }

        [Category("iFOUND"), DefaultValue("No claims are waiting for review. New claims will show up here.")]
        public string Message
        {
            get { return lblMessage.Text; }
            set { lblMessage.Text = value; PerformLayout(); }
        }

        [Category("iFOUND"), DefaultValue(360), Description("The message wraps at this width.")]
        public int TextWidth
        {
            get { return textWidth; }
            set { textWidth = value; PerformLayout(); }
        }

        [Category("iFOUND"), DefaultValue(""), Description("Leave empty for no button.")]
        public string ButtonText
        {
            get { return btnAction.Text; }
            set { btnAction.Text = value; btnAction.Visible = !string.IsNullOrEmpty(value); PerformLayout(); }
        }

        [Category("iFOUND"), DefaultValue(FaIcon.None)]
        public FaIcon ButtonIcon
        {
            get { return btnAction.Icon; }
            set { btnAction.Icon = value; PerformLayout(); }
        }

        private void btnAction_Click(object sender, EventArgs e)
        {
            if (ButtonClick != null)
                ButtonClick(this, e);
        }

        private void Theme_ThemeChanged(object sender, EventArgs e)
        {
            Invalidate(true);
        }

        // Font Awesome glyphs are narrower than the button's icon box, so measure the real glyph
        private float GlyphWidth(FaIcon icon, float size)
        {
            if (icon == FaIcon.None)
                return 0;
            using (Graphics g = CreateGraphics())
            {
                return g.MeasureString(((char)(int)icon).ToString(), AppFonts.Icon(size, false), PointF.Empty, StringFormat.GenericTypographic).Width;
            }
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            if (lblTitle == null)
                return;

            int textW = Math.Min(textWidth, Width);
            int msgHeight;
            using (Graphics g = CreateGraphics())
            {
                msgHeight = TextRenderer.MeasureText(g, lblMessage.Text, lblMessage.Font, new Size(textW, 0), TextFormatFlags.WordBreak | TextFormatFlags.NoPadding).Height;
            }
            int lines = Math.Max(1, (int)Math.Round(msgHeight / 19.1));

            // Same spacing as the design: icon, 12, title, 8, message (1.45 line height), 14, button
            float iconSize = iconBox.IconSize;
            float total = iconSize + 12 + 21.3f + 8 + lines * 20.3f;
            if (btnAction.Visible)
                total += 14 + 40;
            float top = (Height - total) / 2f;

            // The icon box is taller than the glyph so GDI+ never cuts off its top or bottom
            int iconW = (int)Math.Round(iconSize * 1.5f);
            iconBox.SetBounds((Width - iconW) / 2, (int)Math.Round(top + iconSize * 0.55f - iconW / 2f), iconW, iconW);

            float titleTop = top + iconSize + 12;
            lblTitle.SetBounds(0, (int)Math.Round(titleTop - 2.4f), Width, 27);

            float msgTop = titleTop + 21.3f + 8;
            lblMessage.SetBounds((Width - textW) / 2, (int)Math.Round(msgTop), textW, (int)Math.Ceiling(lines * 20.3f) + 4);

            if (btnAction.Visible)
            {
                float glyph = GlyphWidth(btnAction.Icon, btnAction.IconSize);
                float textSize;
                using (Graphics g = CreateGraphics())
                {
                    textSize = g.MeasureString(btnAction.Text, btnAction.Font, PointF.Empty, StringFormat.GenericTypographic).Width;
                }
                int w = (int)Math.Round(16 + (glyph > 0 ? glyph + 8 : 0) + textSize + 16);
                if (glyph > 0)
                {
                    btnAction.Padding = new Padding((int)Math.Round(16 + glyph / 2 - btnAction.IconSize * 0.625f), 0, 0, 0);
                    btnAction.IconGap = (int)Math.Round(glyph / 2 + 8 - btnAction.IconSize * 0.625f);
                }
                else
                {
                    btnAction.Padding = new Padding(16, 0, 0, 0);
                }
                btnAction.SetBounds((Width - w) / 2, (int)Math.Round(msgTop + lines * 20.3f + 14), w, 40);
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
