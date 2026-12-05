using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using iFOUND.UI;

namespace iFOUND.Controls
{
    // Filter chip / segmented option. Chips with the same GroupName in the same parent act like radio buttons.
    [DefaultEvent("SelectedChanged")]
    public class Chip : Control
    {
        private bool selected = false;
        private string countText = "";
        private FaIcon icon = FaIcon.None;
        private string groupName = "";
        private bool boldWhenSelected = false;
        private bool countInline = false;
        private bool countPill = false;
        private float iconSize = 13f;
        private int iconGap = 4;
        private ColorRole iconRole = ColorRole.Ink;
        private bool hover;

        public event EventHandler SelectedChanged;

        public Chip()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor | ControlStyles.Selectable, true);
            base.Font = new Font(AppFonts.RubikMedium, 13.5F, FontStyle.Regular, GraphicsUnit.Pixel);
            Size = new Size(110, 36);
            Cursor = Cursors.Hand;
            TabStop = true;
            Theme.ThemeChanged += Theme_ThemeChanged;
        }

        [Category("iFOUND"), DefaultValue(false)]
        public bool Selected
        {
            get { return selected; }
            set
            {
                if (selected == value)
                    return;
                selected = value;
                Invalidate();
                if (selected)
                    UnselectOthers();
                if (SelectedChanged != null)
                    SelectedChanged(this, EventArgs.Empty);
            }
        }

        [Category("iFOUND"), DefaultValue(""), Description("Small number shown after the text, like (48).")]
        public string CountText
        {
            get { return countText; }
            set { countText = value ?? ""; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(FaIcon.None)]
        public FaIcon Icon
        {
            get { return icon; }
            set { icon = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue("")]
        public string GroupName
        {
            get { return groupName; }
            set { groupName = value ?? ""; }
        }

        [Category("iFOUND"), DefaultValue(false), Description("Draw the text in Rubik SemiBold while selected.")]
        public bool BoldWhenSelected
        {
            get { return boldWhenSelected; }
            set { boldWhenSelected = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(false), Description("Show the count after the text in gray (All 195) instead of in brackets.")]
        public bool CountInline
        {
            get { return countInline; }
            set { countInline = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(false), Description("Show the count in a small box after the text instead of in brackets.")]
        public bool CountPill
        {
            get { return countPill; }
            set { countPill = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(13f), Description("Icon size in pixels, like CSS font-size.")]
        public float IconSize
        {
            get { return iconSize; }
            set { iconSize = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(4), Description("Space between the icon and the text.")]
        public int IconGap
        {
            get { return iconGap; }
            set { iconGap = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(ColorRole.Ink), Description("Icon color while the chip is not selected.")]
        public ColorRole IconRole
        {
            get { return iconRole; }
            set { iconRole = value; Invalidate(); }
        }

        private void UnselectOthers()
        {
            if (groupName.Length == 0 || Parent == null)
                return;
            foreach (Control c in Parent.Controls)
            {
                Chip other = c as Chip;
                if (other != null && other != this && other.GroupName == groupName)
                    other.Selected = false;
            }
        }

        private void Theme_ThemeChanged(object sender, EventArgs e)
        {
            Invalidate();
        }

        protected override void OnClick(EventArgs e)
        {
            if (groupName.Length > 0)
                Selected = true;
            else
                Selected = !Selected;
            Focus();
            base.OnClick(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter)
                OnClick(EventArgs.Empty);
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }

        public override Size GetPreferredSize(Size proposedSize)
        {
            if (countPill)
                return GetPillSize();
            Font font = selected && boldWhenSelected ? AppFonts.Get(AppFonts.RubikSemiBold, Font.Size) : Font;
            string text = countText.Length > 0 && !countInline ? Text + " (" + countText + ")" : Text;
            int width = Painter.MeasureText(text, font, Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix).Width;
            if (countInline && countText.Length > 0)
                width += 6 + Painter.MeasureText(countText, AppFonts.Get(AppFonts.RubikSemiBold, Font.Size), Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix).Width;
            if (icon != FaIcon.None)
                width += (int)Math.Round(iconSize) + 3 + iconGap;
            // + 2 for the border on each side
            return new Size(width + Padding.Horizontal + 2, Height);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Palette p = Theme.Current;
            Painter.ParentBackground(this, e);

            Color fill = selected ? p.ChipOn : p.Surface;
            Color ink = selected ? p.ChipOnInk : p.Ink;
            Color border = selected ? p.ChipOnLine : p.Ctl;
            if (hover && !selected)
                fill = Painter.Shade(fill, 0.05f);
            // The design's 1.5px border shows as 1px in the browser
            Painter.Box(e.Graphics, ClientRectangle, fill, border, 1f, 4, false);

            if (countPill)
            {
                PaintWithPill(e.Graphics, p, ink);
                return;
            }

            string text = countText.Length > 0 && !countInline ? Text + " (" + countText + ")" : Text;
            Font font = selected && boldWhenSelected ? AppFonts.Get(AppFonts.RubikSemiBold, Font.Size) : Font;
            Size size = TextRenderer.MeasureText(e.Graphics, text, font, Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            int iconBox = (int)Math.Round(iconSize) + 3;
            int iconW = icon == FaIcon.None ? 0 : iconBox + iconGap;
            int countW = 0;
            if (countInline && countText.Length > 0)
                countW = 6 + TextRenderer.MeasureText(e.Graphics, countText, AppFonts.Get(AppFonts.RubikSemiBold, Font.Size), Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix).Width;
            int x = (Width - size.Width - iconW - countW) / 2;
            if (icon != FaIcon.None)
                Painter.Icon(e.Graphics, icon, false, iconSize, selected ? ink : Theme.Get(iconRole), new RectangleF(x, 0, iconBox, Height));
            TextRenderer.DrawText(e.Graphics, text, font, new Rectangle(x + iconW, 0, size.Width + 2, Height), ink,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            if (countW > 0)
            {
                // The count is gray next to the text; on a selected chip it is the chip ink at 85%
                Color countInk = selected ? Palette.Blend(Color.FromArgb(217, ink), fill) : p.Ink2;
                TextRenderer.DrawText(e.Graphics, countText, AppFonts.Get(AppFonts.RubikSemiBold, Font.Size), new Rectangle(x + iconW + size.Width + 6, 0, countW, Height), countInk,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            }

            if (Focused && ShowFocusCues)
            {
                Rectangle ring = ClientRectangle;
                ring.Inflate(-3, -3);
                Painter.Box(e.Graphics, ring, Color.Transparent, selected ? p.ChipOnInk : p.Pri, 1.5f, 2, true);
            }
        }

        // Text, then the count in a small box; a chip with nothing in it is grayed
        private void PaintWithPill(Graphics g, Palette p, Color ink)
        {
            TextFormatFlags flags = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;
            Font textFont = selected && boldWhenSelected ? AppFonts.Get(AppFonts.RubikSemiBold, Font.Size) : Font;
            Font pillFont = AppFonts.Get(AppFonts.RubikSemiBold, 12f);
            Size textSize = TextRenderer.MeasureText(g, Text, textFont, Size.Empty, flags);
            Size pillText = TextRenderer.MeasureText(g, countText, pillFont, Size.Empty, flags);
            int pillW = pillText.Width + 12;
            int x = (Width - (textSize.Width + 8 + pillW)) / 2;

            Color textInk = !selected && countText == "0" ? p.Ink2 : ink;
            TextRenderer.DrawText(g, Text, textFont, new Rectangle(x, 0, textSize.Width + 2, Height), textInk,
                flags | TextFormatFlags.VerticalCenter | TextFormatFlags.Left);

            Rectangle pill = new Rectangle(x + textSize.Width + 8, (Height - pillText.Height) / 2, pillW, pillText.Height);
            Painter.Box(g, pill, selected ? p.ChipOnInk : p.Surface2, Color.Transparent, 0, 4, false);
            TextRenderer.DrawText(g, countText, pillFont, pill, selected ? p.ChipOn : p.Ink2,
                flags | TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);

            if (Focused && ShowFocusCues)
            {
                Rectangle ring = ClientRectangle;
                ring.Inflate(-3, -3);
                Painter.Box(g, ring, Color.Transparent, selected ? p.ChipOnInk : p.Pri, 1.5f, 2, true);
            }
        }

        // Width that fits the text and the count box, with 12px on each side like the design
        private Size GetPillSize()
        {
            TextFormatFlags flags = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;
            Font textFont = selected && boldWhenSelected ? AppFonts.Get(AppFonts.RubikSemiBold, Font.Size) : Font;
            int textW = Painter.MeasureText(Text, textFont, Size.Empty, flags).Width;
            int pillW = Painter.MeasureText(countText, AppFonts.Get(AppFonts.RubikSemiBold, 12f), Size.Empty, flags).Width + 12;
            return new Size(2 + 24 + textW + 8 + pillW, Height);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                Theme.ThemeChanged -= Theme_ThemeChanged;
            base.Dispose(disposing);
        }
    }
}
