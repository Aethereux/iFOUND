using System;
using System.Windows.Forms;
using iFOUND.Controls;

namespace iFOUND
{
    // Special give-back with no claim (for example a teacher returning an item in class).
    // DialogResult is OK when all three fields are filled in; the caller then calls ReleaseRepository.GiveBackOverride.
    public partial class GiveBackOverrideDialog : DialogForm
    {
        public GiveBackOverrideDialog()
            : this("LF-0142", "Blue Aquaflask 32oz")
        {
        }

        public GiveBackOverrideDialog(string itemNumber, string itemName)
        {
            InitializeComponent();
            Text = "Give back " + itemName + " (" + itemNumber + ") without a claim";
            txtBoxReason.TextBox.ScrollBars = ScrollBars.None;
        }

        public string GivenTo { get; private set; }

        public string IDNumber { get; private set; }

        public string Reason { get; private set; }

        private void txtBox_TextChanged(object sender, EventArgs e)
        {
            ((InputBox)sender).HasError = false;
        }

        private void btnGiveBack_Click(object sender, EventArgs e)
        {
            txtBoxGivenTo.HasError = txtBoxGivenTo.Text.Trim().Length == 0;
            txtBoxIDNumber.HasError = txtBoxIDNumber.Text.Trim().Length == 0;
            txtBoxReason.HasError = txtBoxReason.Text.Trim().Length == 0;

            // Put the cursor in the first field that still needs filling in
            if (txtBoxGivenTo.HasError)
                txtBoxGivenTo.Focus();
            else if (txtBoxIDNumber.HasError)
                txtBoxIDNumber.Focus();
            else if (txtBoxReason.HasError)
                txtBoxReason.Focus();
            else
            {
                GivenTo = txtBoxGivenTo.Text.Trim();
                IDNumber = txtBoxIDNumber.Text.Trim();
                Reason = txtBoxReason.Text.Trim();
                DialogResult = DialogResult.OK;
            }
        }
    }
}
