using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using iFOUND.UI;

namespace iFOUND.Controls
{
    // Drop-down list drawn like the design's select box. Height = ItemHeight + 6 (36 gives 42px).
    public class ThemedComboBox : ComboBox
    {
        private const int WM_PAINT = 0x000F;
        private const int WM_PRINT = 0x0317;
        private string placeholder = "";

        public ThemedComboBox()
        {
            DropDownStyle = ComboBoxStyle.DropDownList;
            DrawMode = DrawMode.OwnerDrawFixed;
            FlatStyle = FlatStyle.Flat;
            IntegralHeight = false;
            ItemHeight = 36;
            MaxDropDownItems = 10;
            base.Font = new Font(AppFonts.NunitoSemiBold, 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            Cursor = Cursors.Hand;
            Theme.ThemeChanged += Theme_ThemeChanged;
            ApplyTheme();
        }

        [Category("iFOUND"), DefaultValue(""), Description("Shown while nothing is picked.")]
        public string Placeholder
        {
            get { return placeholder; }
            set { placeholder = value ?? ""; Invalidate(); }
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
            base.BackColor = Theme.Current.InputBg;
            base.ForeColor = Theme.Current.Ink;
            Invalidate();
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (e.Index < 0)
                return;
            Palette p = Theme.Current;
            bool selected = (e.State & DrawItemState.Selected) != 0 && (e.State & DrawItemState.ComboBoxEdit) == 0;
            using (SolidBrush brush = new SolidBrush(selected ? p.Sel : p.Surface))
                e.Graphics.FillRectangle(brush, e.Bounds);
            Rectangle text = new Rectangle(e.Bounds.X + 12, e.Bounds.Y, e.Bounds.Width - 16, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, GetItemText(Items[e.Index]), Font, text, p.Ink,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (m.Msg == WM_PAINT)
            {
                using (Graphics g = Graphics.FromHwnd(Handle))
                    PaintBox(g);
            }
            else if (m.Msg == WM_PRINT)
            {
                using (Graphics g = Graphics.FromHdc(m.WParam))
                    PaintBox(g);
            }
        }

        private void PaintBox(Graphics g)
        {
            Palette p = Theme.Current;
            Rectangle r = ClientRectangle;
            Color outside = Parent != null ? Parent.BackColor : p.Bg;
            using (SolidBrush brush = new SolidBrush(outside.A < 255 ? p.Surface : outside))
                g.FillRectangle(brush, r);
            string text = SelectedIndex >= 0 ? GetItemText(SelectedItem) : placeholder;
            Color ink = SelectedIndex >= 0 ? p.Ink : p.Ph;
            if (Enabled)
            {
                Painter.Box(g, r, p.InputBg, Focused || DroppedDown ? p.Pri : p.Ctl, Focused || DroppedDown ? 2f : 1.5f, 4, false);
            }
            else
            {
                // Grayed out like the design's faded fields
                Painter.Box(g, r, p.Surface2, Palette.Blend(Color.FromArgb(184, p.Ctl), p.Surface), 1.5f, 4, false);
                ink = Palette.Blend(Color.FromArgb(184, p.Ink2), p.Surface2);
            }
            Rectangle textRect = new Rectangle(12, 0, Width - 44, Height);
            TextRenderer.DrawText(g, text, Font, textRect, ink,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
            Painter.Icon(g, FaIcon.ChevronDown, false, 12f, Enabled ? p.Ink2 : p.Ph, new RectangleF(Width - 34, 0, 22, Height));
        }

        protected override void OnSelectedIndexChanged(EventArgs e)
        {
            base.OnSelectedIndexChanged(e);
            Invalidate();
        }

        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }
        protected override void OnDropDownClosed(EventArgs e) { base.OnDropDownClosed(e); Invalidate(); }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                Theme.ThemeChanged -= Theme_ThemeChanged;
            base.Dispose(disposing);
        }
    }
}
