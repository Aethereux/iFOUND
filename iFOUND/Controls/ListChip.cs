using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using iFOUND.UI;

namespace iFOUND.Controls
{
    // A name in an editable list (a category or a place) with an x button to remove it
    [DefaultEvent("RemoveClicked")]
    public partial class ListChip : UserControl
    {
        public event EventHandler RemoveClicked;

        public ListChip()
        {
            InitializeComponent();
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            Theme.ThemeChanged += Theme_ThemeChanged;
            Disposed += ListChip_Disposed;
            ApplyTheme();
        }

        [Category("iFOUND"), DefaultValue("Electronics")]
        public string ItemText
        {
            get { return lblText.Text; }
            set
            {
                lblText.Text = value;
                btnRemove.AccessibleName = "Remove " + value;
                FitToText();
            }
        }

        // The x button starts where the label ends. If they overlapped, the button would hide the last letter.
        private void FitToText()
        {
            btnRemove.Left = lblText.Left + lblText.PreferredWidth;
            Width = btnRemove.Right + 8;
        }

        private void ApplyTheme()
        {
            base.BackColor = Theme.Current.Surface2;
            Invalidate(true);
        }

        private void Theme_ThemeChanged(object sender, EventArgs e)
        {
            ApplyTheme();
        }

        private void ListChip_Disposed(object sender, EventArgs e)
        {
            Theme.ThemeChanged -= Theme_ThemeChanged;
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (RemoveClicked != null)
                RemoveClicked(this, EventArgs.Empty);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Painter.ParentBackground(this, e);
            Palette p = Theme.Current;
            Painter.Box(e.Graphics, ClientRectangle, p.Surface2, p.Ctl, 1.5f, 4, false);
        }
    }
}
