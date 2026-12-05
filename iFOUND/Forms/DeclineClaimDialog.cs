using System;
using System.Drawing;
using System.Windows.Forms;
using iFOUND.UI;

namespace iFOUND
{
    // Asks for the reason before a claim is declined. DialogResult is OK when the user confirms;
    // the caller then reads Reason and Note and calls ClaimRepository.DeclineClaim.
    public partial class DeclineClaimDialog : DialogForm
    {
        public DeclineClaimDialog()
            : this("CL-2026-0030", "Black JanSport backpack", "LF-0139", "Joel Ramos")
        {
            // The design shows the first reason already picked
            cboReason.SelectedIndex = 0;
        }

        public DeclineClaimDialog(string claimNumber, string itemName, string itemNumber, string claimantName)
        {
            InitializeComponent();

            // The design has no scroll bar; a long note still scrolls with the cursor
            txtBoxNote.TextBox.ScrollBars = ScrollBars.None;

            string firstName = claimantName.Split(' ')[0];
            lblMessage.Text = claimantName + " will see your reason.";
            lblNote.Text = "Note to " + firstName;
            lblNoteHint.Left = TextRight(lblNote) + 3;
            lblClaimNumber.Text = claimNumber;
            ShowClaimText(" · " + itemName + " (" + itemNumber + ")");
        }

        public string Reason { get; private set; }

        public string Note { get; private set; }

        // The claim number is bold, so the rest of its line is another label and the leftover words wrap below
        private void ShowClaimText(string text)
        {
            lblClaimRest1.Left = TextRight(lblClaimNumber);
            int room = lblClaimRest2.Left + lblClaimRest2.MaximumSize.Width - lblClaimRest1.Left;
            string[] words = text.Split(' ');
            string firstLine = "";
            int i = 0;
            using (Graphics g = lblClaimRest1.CreateGraphics())
            {
                while (i < words.Length)
                {
                    string test = i == 0 ? words[0] : firstLine + " " + words[i];
                    if (TextRenderer.MeasureText(g, test, lblClaimRest1.Font, Size.Empty, TextFormatFlags.NoPadding).Width > room)
                        break;
                    firstLine = test;
                    i++;
                }
            }
            lblClaimRest1.Text = firstLine;
            lblClaimRest2.Text = string.Join(" ", words, i, words.Length - i);

            // Make the grey box as tall as the text, and move everything under it
            int lines = 1;
            if (lblClaimRest2.Text.Length > 0)
                lines += (int)Math.Round((lblClaimRest2.Height - lblClaimRest2.Font.Height) / lblClaimRest2.LineHeight) + 1;
            int boxHeight = Math.Max(41, (int)Math.Round(lines * 18.4f + 21.8f));
            int delta = boxHeight - pnlClaim.Height;
            if (delta == 0)
                return;
            pnlClaim.Height = boxHeight;
            foreach (Control control in Controls)
            {
                if (control != pnlClaim && control.Top > pnlClaim.Top)
                    control.Top += delta;
            }
            Height += delta;
        }

        private int TextRight(Control label)
        {
            using (Graphics g = label.CreateGraphics())
            {
                return label.Left + TextRenderer.MeasureText(g, label.Text, label.Font, Size.Empty, TextFormatFlags.NoPadding).Width;
            }
        }

        private void cboReason_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblReasonHint.ForeRole = ColorRole.Ink2;
        }

        private void btnDecline_Click(object sender, EventArgs e)
        {
            if (cboReason.SelectedIndex < 0)
            {
                lblReasonHint.ForeRole = ColorRole.Bad;
                cboReason.Focus();
                cboReason.DroppedDown = true;
                return;
            }

            Reason = cboReason.Text;
            Note = txtBoxNote.Text.Trim();
            DialogResult = DialogResult.OK;
        }
    }
}
