using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using iFOUND.UI;

namespace iFOUND.Controls
{
    // Text field drawn like the design: 4px corners, 1.5px control border, blue border while typing.
    // The real TextBox sits inside; use TextBox to reach it (KeyDown, SelectAll, ...).
    [DefaultEvent("TextChanged")]
    public class InputBox : UserControl
    {
        private CueTextBox txtBox;
        private FaIcon icon = FaIcon.None;
        private bool showEyeButton = false;
        private bool passwordVisible = false;
        private bool hasError = false;
        private ColorRole fillRole = ColorRole.InputBg;
        private Rectangle eyeRect;

        public InputBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            txtBox = new CueTextBox();
            txtBox.TextChanged += txtBox_TextChanged;
            txtBox.GotFocus += txtBox_FocusChanged;
            txtBox.LostFocus += txtBox_FocusChanged;
            Controls.Add(txtBox);
            base.Font = new Font(AppFonts.NunitoSemiBold, 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            Padding = new Padding(12, 0, 12, 0);
            Size = new Size(280, 42);
            Cursor = Cursors.IBeam;
            Theme.ThemeChanged += Theme_ThemeChanged;
        }

        [Browsable(false)]
        public CueTextBox TextBox
        {
            get { return txtBox; }
        }

        [Browsable(true), EditorBrowsable(EditorBrowsableState.Always), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public override string Text
        {
            get { return txtBox.Text; }
            set { txtBox.Text = value; }
        }

        [Category("iFOUND"), DefaultValue("")]
        public string Placeholder
        {
            get { return txtBox.Placeholder; }
            set { txtBox.Placeholder = value; }
        }

        [Category("iFOUND"), DefaultValue(false)]
        public bool UseSystemPasswordChar
        {
            get { return txtBox.UseSystemPasswordChar; }
            set { txtBox.UseSystemPasswordChar = value; }
        }

        [Category("iFOUND"), DefaultValue(false)]
        public bool Multiline
        {
            get { return txtBox.Multiline; }
            set { txtBox.Multiline = value; txtBox.ScrollBars = value ? ScrollBars.Vertical : ScrollBars.None; LayoutTextBox(); }
        }

        [Category("iFOUND"), DefaultValue(false)]
        public bool ReadOnly
        {
            get { return txtBox.ReadOnly; }
            set { txtBox.ReadOnly = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(HorizontalAlignment.Left), Description("Center it for short number fields.")]
        public HorizontalAlignment TextAlign
        {
            get { return txtBox.TextAlign; }
            set { txtBox.TextAlign = value; }
        }

        [Category("iFOUND"), DefaultValue(32767)]
        public int MaxLength
        {
            get { return txtBox.MaxLength; }
            set { txtBox.MaxLength = value; }
        }

        [Category("iFOUND"), DefaultValue(FaIcon.None), Description("Icon shown at the start of the field.")]
        public FaIcon Icon
        {
            get { return icon; }
            set { icon = value; LayoutTextBox(); Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(false), Description("Adds an eye button that shows or hides the password.")]
        public bool ShowEyeButton
        {
            get { return showEyeButton; }
            set { showEyeButton = value; LayoutTextBox(); Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(false), Description("Red border for a field that needs fixing.")]
        public bool HasError
        {
            get { return hasError; }
            set { hasError = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(ColorRole.InputBg), Description("Color inside the field.")]
        public ColorRole FillRole
        {
            get { return fillRole; }
            set { fillRole = value; txtBox.FillRole = value; Invalidate(); }
        }

        public override Font Font
        {
            get { return base.Font; }
            set { base.Font = value; if (txtBox != null) { txtBox.Font = value; LayoutTextBox(); } }
        }

        public void SelectAll()
        {
            txtBox.SelectAll();
        }

        public new void Focus()
        {
            txtBox.Focus();
        }

        private void txtBox_TextChanged(object sender, EventArgs e)
        {
            OnTextChanged(e);
        }

        private void txtBox_FocusChanged(object sender, EventArgs e)
        {
            Invalidate();
        }

        private void Theme_ThemeChanged(object sender, EventArgs e)
        {
            Invalidate();
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            txtBox.Focus();
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (showEyeButton && eyeRect.Contains(e.Location))
            {
                passwordVisible = !passwordVisible;
                txtBox.UseSystemPasswordChar = !passwordVisible;
                Invalidate();
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            Cursor = showEyeButton && eyeRect.Contains(e.Location) ? Cursors.Hand : Cursors.IBeam;
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            LayoutTextBox();
        }

        private void LayoutTextBox()
        {
            if (txtBox == null)
                return;
            int left = Padding.Left + (icon == FaIcon.None ? 0 : 24);
            int right = Padding.Right + (showEyeButton ? 30 : 0);
            eyeRect = new Rectangle(Width - Padding.Right - 26, 0, 30, Height);
            if (txtBox.Multiline)
            {
                txtBox.SetBounds(left, 10, Math.Max(10, Width - left - right), Math.Max(10, Height - 20));
            }
            else
            {
                int h = txtBox.PreferredHeight;
                txtBox.SetBounds(left, (Height - h) / 2, Math.Max(10, Width - left - right), h);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Painter.ParentBackground(this, e);
            Palette p = Theme.Current;
            Color border = hasError ? p.Bad : (txtBox.Focused ? p.Pri : p.Ctl);
            float width = txtBox.Focused || hasError ? 2f : 1.5f;
            Color fill = Theme.Get(fillRole);
            // A disabled field is grayed out like the design's faded fields
            if (!Enabled)
            {
                fill = p.Surface2;
                border = Palette.Blend(Color.FromArgb(184, p.Ctl), p.Surface);
            }
            Painter.Box(e.Graphics, ClientRectangle, fill, border, width, 4, false);

            if (icon != FaIcon.None)
                Painter.Icon(e.Graphics, icon, false, 15f, p.Ink2, new RectangleF(Padding.Left - 2, txtBox.Multiline ? 0 : 0, 20, txtBox.Multiline ? 40 : Height));

            if (showEyeButton)
                Painter.Icon(e.Graphics, passwordVisible ? FaIcon.EyeSlash : FaIcon.Eye, true, 15f, p.Ink2, eyeRect);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                Theme.ThemeChanged -= Theme_ThemeChanged;
            base.Dispose(disposing);
        }
    }
}
