using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using iFOUND.UI;

namespace iFOUND
{
    // Base class for confirm dialogs: a white (or dark) card with a thin border, shown over a dimmed window.
    // Show it with DialogHost.ShowModal(this, dialog).
    public class DialogForm : Form
    {
        public DialogForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            AutoScaleMode = AutoScaleMode.None;
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            KeyPreview = true;
            ClientSize = new Size(520, 400);
            base.Font = new Font(AppFonts.Nunito, 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            base.BackColor = Theme.Current.Surface;
            Theme.ThemeChanged += Theme_ThemeChanged;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override Color BackColor
        {
            get { return base.BackColor; }
            set { base.BackColor = value; }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Escape)
            {
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (Pen pen = new Pen(Theme.Current.Line))
                e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
        }

        private void Theme_ThemeChanged(object sender, EventArgs e)
        {
            base.BackColor = Theme.Current.Surface;
            Invalidate(true);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                Theme.ThemeChanged -= Theme_ThemeChanged;
            base.Dispose(disposing);
        }
    }
}
