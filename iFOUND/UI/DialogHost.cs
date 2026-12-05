using System;
using System.Drawing;
using System.Windows.Forms;

namespace iFOUND.UI
{
    public static class DialogHost
    {
        // Dims the window behind the dialog like the design's scrim, then shows the dialog on top
        public static DialogResult ShowModal(Control owner, Form dialog)
        {
            Form ownerForm = owner.FindForm();
            while (ownerForm != null && !ownerForm.TopLevel && ownerForm.Parent != null)
                ownerForm = ownerForm.Parent.FindForm();

            if (ownerForm == null)
                return dialog.ShowDialog();

            Color scrim = Theme.Current.Scrim;
            using (Form shade = new Form())
            {
                shade.FormBorderStyle = FormBorderStyle.None;
                shade.ShowInTaskbar = false;
                shade.StartPosition = FormStartPosition.Manual;
                shade.BackColor = Color.FromArgb(scrim.R, scrim.G, scrim.B);
                shade.Opacity = scrim.A / 255.0;
                shade.Bounds = ownerForm.RectangleToScreen(ownerForm.ClientRectangle);
                shade.Show(ownerForm);

                dialog.StartPosition = FormStartPosition.Manual;
                dialog.Location = new Point(
                    shade.Left + (shade.Width - dialog.Width) / 2,
                    shade.Top + (shade.Height - dialog.Height) / 2);
                DialogResult result = dialog.ShowDialog(shade);
                shade.Close();
                return result;
            }
        }
    }
}
