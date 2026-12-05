using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using iFOUND.Controls;
using iFOUND.Data;

namespace iFOUND
{
    // Fixes the details of a logged item (typos, wrong category, moved to another locker).
    // The dialog saves the changes itself; DialogResult is OK when they were saved.
    public partial class EditItemDialog : DialogForm
    {
        private int itemID;
        private bool inOffice;

        public EditItemDialog()
        {
            InitializeComponent();
            txtBoxDescription.TextBox.ScrollBars = ScrollBars.None;
            txtBoxHidden.TextBox.ScrollBars = ScrollBars.None;
            PlaceHints();
        }

        public EditItemDialog(int itemID)
            : this()
        {
            LoadItem(itemID);
        }

        // Each gray hint sits right after its label, whatever the label's length
        private void PlaceHints()
        {
            lblItemNameHint.Left = lblItemName.Right + 2;
            lblKeptInHint.Left = lblKeptIn.Right + 2;
            lblDescriptionHint.Left = lblDescription.Right + 2;
            lblHiddenHint.Left = lblHidden.Right + 2;
            lblSerialHint.Left = lblSerial.Right + 2;
        }

        public void LoadItem(int itemID)
        {
            DataRow item = ItemRepository.GetItemForEdit(itemID);
            if (item == null)
                throw new InvalidInputException("This item is no longer in the list.");
            this.itemID = itemID;

            lblTitle.Text = "Edit " + item["ItemNumber"].ToString();
            Text = lblTitle.Text;

            cboCategory.DisplayMember = "CategoryName";
            cboCategory.ValueMember = "CategoryID";
            cboCategory.DataSource = LookupRepository.GetCategories();
            cboCategory.SelectedValue = item["CategoryID"];

            cboFoundAt.DisplayMember = "LocationName";
            cboFoundAt.ValueMember = "LocationID";
            cboFoundAt.DataSource = LookupRepository.GetLocations();
            cboFoundAt.SelectedValue = item["FoundLocationID"];

            cboKeptIn.DisplayMember = "LockerText";
            cboKeptIn.ValueMember = "LockerID";
            cboKeptIn.DataSource = ItemRepository.GetLockerChoices();
            if (item["LockerID"] == DBNull.Value)
                cboKeptIn.SelectedIndex = -1;
            else
                cboKeptIn.SelectedValue = item["LockerID"];

            // Given back and archived items have left the lockers, so there is nothing to move
            string status = item["Status"].ToString();
            inOffice = status == "InOffice" || status == "UnderReview" || status == "ReadyPickup";
            cboKeptIn.Enabled = inOffice;
            if (!inOffice)
            {
                lblKeptInHint.Text = status == "Archived" ? "(archived, not in a locker)" : "(given back, not in a locker)";
                cboKeptIn.Placeholder = "Not in a locker";
            }

            txtBoxItemName.Text = item["ItemName"].ToString();
            txtBoxDescription.Text = item["PublicDescription"].ToString();
            txtBoxHidden.Text = item["HiddenDetails"].ToString();
            txtBoxSerial.Text = item["SerialNumber"].ToString();
        }

        private void txtBox_TextChanged(object sender, EventArgs e)
        {
            ((InputBox)sender).HasError = false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            txtBoxItemName.HasError = txtBoxItemName.Text.Trim().Length == 0;
            if (txtBoxItemName.HasError)
            {
                txtBoxItemName.Focus();
                return;
            }
            if (cboCategory.SelectedValue == null || cboFoundAt.SelectedValue == null)
            {
                MessageBox.Show(this, "Choose a category and the place where it was found.", "iFOUND",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (inOffice && cboKeptIn.SelectedValue == null)
            {
                MessageBox.Show(this, "Choose the locker or drawer where the item is kept.", "iFOUND",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboKeptIn.Focus();
                return;
            }

            int? lockerID = null;
            if (inOffice)
                lockerID = Convert.ToInt32(cboKeptIn.SelectedValue);

            try
            {
                ItemRepository.UpdateItemDetails(itemID, txtBoxItemName.Text, Convert.ToInt32(cboCategory.SelectedValue),
                    Convert.ToInt32(cboFoundAt.SelectedValue), lockerID, txtBoxDescription.Text, txtBoxHidden.Text,
                    txtBoxSerial.Text, Session.CurrentUser.UserID);
                DialogResult = DialogResult.OK;
            }
            catch (InvalidInputException ex)
            {
                MessageBox.Show(this, ex.Message, "iFOUND", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "The changes could not be saved.\n\n" + ex.Message, "iFOUND",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
