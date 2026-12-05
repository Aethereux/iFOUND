using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using iFOUND.UI;

namespace iFOUND.Controls
{
    // TextBox with a placeholder in the theme's placeholder color (.NET Framework has no PlaceholderText)
    public class CueTextBox : TextBox
    {
        private const int WM_PAINT = 0x000F;
        private const int WM_PRINT = 0x0317;
        private string placeholder = "";
        private ColorRole fillRole = ColorRole.InputBg;

        public CueTextBox()
        {
            BorderStyle = BorderStyle.None;
            base.Font = new Font(AppFonts.NunitoSemiBold, 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            Theme.ThemeChanged += Theme_ThemeChanged;
            ApplyTheme();
        }

        [Category("iFOUND"), DefaultValue("")]
        public string Placeholder
        {
            get { return placeholder; }
            set { placeholder = value ?? ""; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(ColorRole.InputBg), Description("Background color role.")]
        public ColorRole FillRole
        {
            get { return fillRole; }
            set { fillRole = value; ApplyTheme(); }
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
            base.BackColor = Enabled ? Theme.Get(fillRole) : Theme.Current.Surface2;
            base.ForeColor = Theme.Current.Ink;
            if (IsHandleCreated)
                Theme.ApplyScrollBars(this);
            Invalidate();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Theme.ApplyScrollBars(this);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            ApplyTheme();
        }

        protected override void OnReadOnlyChanged(EventArgs e)
        {
            base.OnReadOnlyChanged(e);
            ApplyTheme();
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            // WM_PRINT comes from DrawToBitmap; its device context is in WParam
            if ((m.Msg == WM_PAINT || m.Msg == WM_PRINT) && Text.Length == 0 && placeholder.Length > 0)
            {
                using (Graphics g = m.Msg == WM_PRINT ? Graphics.FromHdc(m.WParam) : CreateGraphics())
                {
                    TextFormatFlags flags = TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;
                    flags |= Multiline ? TextFormatFlags.WordBreak : TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis;
                    Rectangle area = new Rectangle(1, Multiline ? 0 : 0, Width - 2, Height);
                    Color ink = Enabled ? Theme.Current.Ph : Palette.Blend(Color.FromArgb(184, Theme.Current.Ph), BackColor);
                    TextRenderer.DrawText(g, placeholder, Font, area, ink, BackColor, flags);
                }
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
