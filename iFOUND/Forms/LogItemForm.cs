using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;
using iFOUND.Controls;
using iFOUND.Data;
using iFOUND.UI;

namespace iFOUND
{
    public partial class LogItemForm : PageForm
    {
        private const int MaxPhotoBytes = 2 * 1024 * 1024;
        private const int LockerGap = 6;

        private int? reportID;
        private byte[] photoBytes;
        private LockerTile chosenTile;
        private bool lockerPickedByHand;
        private string nextItemNumber = "";

        // What the printed tag shows after saving
        private string tagItemNumber;
        private string tagItemName;
        private string tagLocker;
        private DateTime tagDateFound;

        // Designer places used when the page is wider or taller than it was drawn
        private readonly int designHeight;
        private readonly int footerLineTop;
        private readonly int footerButtonTop;
        private readonly int cancelGap;
        private readonly int chosenSwatchLeft;
        private readonly int chosenLegendLeft;
        private readonly int hiddenLockOffset;
        private readonly int hiddenLabelOffset;
        private readonly int hiddenNoteOffset;
        private readonly int fieldGap;

        public LogItemForm()
        {
            InitializeComponent();
            designHeight = ClientSize.Height;
            footerLineTop = pnlFooterLine.Top;
            footerButtonTop = btnSave.Top;
            cancelGap = btnSave.Left - btnCancel.Right;
            chosenSwatchLeft = pnlSwatchChosen.Left;
            chosenLegendLeft = lblLegendChosen.Left;
            hiddenLockOffset = iconHiddenLock.Left - txtBoxHidden.Left;
            hiddenLabelOffset = lblHidden.Left - txtBoxHidden.Left;
            hiddenNoteOffset = lblHiddenNote.Left - txtBoxHidden.Left;
            fieldGap = txtBoxTurnedInBy.Left - txtBoxSerial.Right;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            // PageForm sets its size before InitializeComponent makes the controls
            if (pnlLockerGrid == null)
                return;

            // The footer stays at the bottom, with Cancel right beside Save
            int extraHeight = Math.Max(ClientSize.Height - designHeight, 0);
            pnlFooterLine.Top = footerLineTop + extraHeight;
            btnSave.Top = footerButtonTop + extraHeight;
            btnCancel.Top = btnSave.Top;
            btnCancel.Left = btnSave.Left - cancelGap - btnCancel.Width;

            // The legend reads left to right
            pnlSwatchChosen.Left = chosenSwatchLeft;
            lblLegendChosen.Left = chosenLegendLeft;

            // The lock icon and the "only staff" note stay with their label above the box
            iconHiddenLock.Left = txtBoxHidden.Left + hiddenLockOffset;
            lblHidden.Left = txtBoxHidden.Left + hiddenLabelOffset;
            lblHiddenNote.Left = txtBoxHidden.Left + hiddenNoteOffset;

            // Serial, turned in by and their number share the row in three equal boxes
            int rowLeft = txtBoxSerial.Left;
            int rowRight = cboCategory.Right;
            int boxWidth = (rowRight - rowLeft - 2 * fieldGap) / 3;
            txtBoxSerial.Width = boxWidth;
            txtBoxTurnedInBy.SetBounds(rowLeft + boxWidth + fieldGap, txtBoxTurnedInBy.Top, boxWidth, txtBoxTurnedInBy.Height);
            txtBoxTurnedInID.SetBounds(rowRight - boxWidth, txtBoxTurnedInID.Top, boxWidth, txtBoxTurnedInID.Height);
            lblTurnedInBy.Left = txtBoxTurnedInBy.Left;
            lblTurnedInID.Left = txtBoxTurnedInID.Left;

            for (int i = 0; i < pnlLockerGrid.Controls.Count; i++)
                PlaceLocker(pnlLockerGrid.Controls[i], i);
        }

        // The admin rail has no "Log item" button; the page is opened from Items
        public override string RailKey
        {
            get { return Session.IsAdmin ? "AllItems" : null; }
        }

        public override void OnPageShown(object data)
        {
            if (IsDesignMode)
                return;

            ClearForm();
            try
            {
                LoadLookups();
                DisplayLockers(LookupRepository.GetLockers());
                nextItemNumber = ItemRepository.NextItemNumber();

                string reportNumber = data as string;
                if (!string.IsNullOrEmpty(reportNumber))
                    LoadReport(reportNumber.Trim().ToUpper());

                SuggestLocker();
            }
            catch (SqlException ex)
            {
                ShowError("The form could not be loaded.\n\n" + ex.Message);
            }
            UpdateSummary();
        }

        public override void RefreshPage()
        {
            UpdateSummary();
        }

        private void ClearForm()
        {
            reportID = null;
            photoBytes = null;
            chosenTile = null;
            lockerPickedByHand = false;
            picPhoto.Image = null;
            lblPhotoHint.Text = "No photo yet. Choose a JPG or PNG file.";
            btnChoosePhoto.Text = "Choose photo";
            lblInfo.Text = "Someone turned in an item? Add a photo and the details, then choose a locker.";

            txtBoxItemName.Text = "";
            txtBoxDateFound.Value = AppClock.Now;
            txtBoxPublic.Text = "";
            txtBoxHidden.Text = "";
            txtBoxSerial.Text = "";
            txtBoxTurnedInBy.Text = "";
            txtBoxTurnedInID.Text = "";
            chkPrintTag.Checked = true;
            ClearErrors();
        }

        private void ClearErrors()
        {
            txtBoxItemName.HasError = false;
            txtBoxDateFound.HasError = false;
            txtBoxTurnedInBy.HasError = false;
        }

        private void LoadLookups()
        {
            cboCategory.DataSource = LookupRepository.GetCategories();
            cboCategory.DisplayMember = "CategoryName";
            cboCategory.ValueMember = "CategoryID";
            cboCategory.SelectedIndex = -1;

            cboLocation.DataSource = LookupRepository.GetLocations();
            cboLocation.DisplayMember = "LocationName";
            cboLocation.ValueMember = "LocationID";
            cboLocation.SelectedIndex = -1;
        }

        // A student's "I found something" report fills in the form
        private void LoadReport(string reportNumber)
        {
            DataRow report = ReportRepository.GetFoundReport(reportNumber);
            if (report == null || report["ReportType"].ToString() != "Found")
            {
                ShowError("There is no found report " + reportNumber + ".");
                return;
            }
            if (report["Status"].ToString() != "NotTurnedIn")
            {
                ShowError(reportNumber + " was already turned in or cancelled.");
                return;
            }

            reportID = Convert.ToInt32(report["ReportID"]);
            txtBoxItemName.Text = report["ItemName"].ToString();
            cboCategory.SelectedValue = Convert.ToInt32(report["CategoryID"]);
            // A place typed by the student is not on the list, so the desk picks the nearest one
            if (report["LocationID"] != DBNull.Value)
                cboLocation.SelectedValue = Convert.ToInt32(report["LocationID"]);
            else
                cboLocation.SelectedIndex = -1;
            txtBoxDateFound.Value = Convert.ToDateTime(report["EventDate"]);
            txtBoxPublic.Text = report["PublicDescription"].ToString();
            txtBoxHidden.Text = report["HiddenDetails"].ToString();
            txtBoxTurnedInBy.Text = report["ReportedByName"].ToString();
            txtBoxTurnedInID.Text = report["ReportedByIDNumber"].ToString();

            if (report["Photo"] != DBNull.Value)
                ShowPhoto((byte[])report["Photo"], "Photo from the report");

            lblInfo.Text = "From report **" + reportNumber + "** by " + report["ReportedByName"].ToString() + " — details filled in for you.";
        }

        private void DisplayLockers(DataTable lockers)
        {
            for (int i = pnlLockerGrid.Controls.Count - 1; i >= 0; i--)
                pnlLockerGrid.Controls[i].Dispose();

            for (int i = 0; i < lockers.Rows.Count; i++)
            {
                DataRow row = lockers.Rows[i];
                LockerTile tile = new LockerTile();
                tile.LockerID = Convert.ToInt32(row["LockerID"]);
                tile.LockerCode = row["LockerCode"].ToString();
                tile.LockerType = row["LockerType"].ToString();
                tile.NormalState = Convert.ToInt32(row["ItemCount"]) > 0 ? LockerState.HasItems : LockerState.Empty;
                tile.State = tile.NormalState;
                PlaceLocker(tile, i);
                tile.Click += lockerTile_Click;
                pnlLockerGrid.Controls.Add(tile);
            }
        }

        // Four lockers to a row, sharing the width of the grid
        private void PlaceLocker(Control tile, int index)
        {
            int step = pnlLockerGrid.Width + LockerGap;
            int column = index % 4;
            int left = (int)Math.Floor(column * step / 4.0 + 0.5);
            int right = (int)Math.Floor((column + 1) * step / 4.0 + 0.5) - LockerGap;
            tile.SetBounds(left, (index / 4) * (40 + LockerGap), right - left, 40);
        }

        // Phones, IDs, keys and wallets go in the locked drawers
        private bool NeedsDrawer()
        {
            string category = cboCategory.SelectedIndex >= 0 ? cboCategory.Text : "";
            return category == "IDs and cards" || category == "Keys";
        }

        // Suggests the next empty locker after the one used last, so lockers fill up in order
        private void SuggestLocker()
        {
            if (lockerPickedByHand)
                return;

            string type = NeedsDrawer() ? "Drawer" : "Locker";
            List<LockerTile> tiles = new List<LockerTile>();
            foreach (Control control in pnlLockerGrid.Controls)
            {
                LockerTile tile = (LockerTile)control;
                if (tile.LockerType == type)
                    tiles.Add(tile);
            }
            if (tiles.Count == 0)
                return;

            string lastUsed = ItemRepository.GetLastUsedLocker(type);
            int start = 0;
            for (int i = 0; i < tiles.Count; i++)
            {
                if (tiles[i].LockerCode == lastUsed)
                    start = i + 1;
            }

            for (int i = 0; i < tiles.Count; i++)
            {
                LockerTile tile = tiles[(start + i) % tiles.Count];
                if (tile.NormalState == LockerState.Empty)
                {
                    ChooseLocker(tile);
                    return;
                }
            }
            ChooseLocker(null);
        }

        private void ChooseLocker(LockerTile tile)
        {
            if (chosenTile != null)
                chosenTile.State = chosenTile.NormalState;
            chosenTile = tile;
            if (chosenTile != null)
                chosenTile.State = LockerState.Chosen;
            UpdateSummary();
        }

        private string LockerText(LockerTile tile)
        {
            return (tile.LockerType == "Drawer" ? "Drawer " : "Locker ") + tile.LockerCode;
        }

        private void UpdateSummary()
        {
            string number = nextItemNumber.Length > 0 ? " Its item number will be **" + nextItemNumber + "**." : "";
            if (chosenTile == null)
                lblSummary.Text = "Choose a locker for this item." + number;
            else if (lockerPickedByHand)
                lblSummary.Text = "This item goes in **" + LockerText(chosenTile) + "**." + number;
            else
                lblSummary.Text = "iFOUND picked **" + LockerText(chosenTile) + "**, the next empty one. Click another locker to change it."
                    + number + " Put the item there after saving.";
        }

        private void ShowPhoto(byte[] data, string hint)
        {
            using (MemoryStream stream = new MemoryStream(data))
            using (Image image = Image.FromStream(stream))
            {
                picPhoto.Image = new Bitmap(image);
            }
            photoBytes = data;
            lblPhotoHint.Text = hint;
            btnChoosePhoto.Text = "Change photo";
        }

        // IT1811 files and streams: read the whole file into a byte array with a FileStream
        private byte[] ReadPhotoFile(string path)
        {
            byte[] data;
            using (FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read))
            {
                if (stream.Length > MaxPhotoBytes)
                    throw new InvalidInputException("This photo is too big. Choose one under 2 MB.");

                data = new byte[stream.Length];
                int total = 0;
                while (total < data.Length)
                {
                    int read = stream.Read(data, total, data.Length - total);
                    if (read == 0)
                        break;
                    total += read;
                }
            }
            return data;
        }

        private void btnChoosePhoto_Click(object sender, EventArgs e)
        {
            if (openPhotoDialog.ShowDialog(TopLevelControl) != DialogResult.OK)
                return;

            try
            {
                byte[] data = ReadPhotoFile(openPhotoDialog.FileName);
                ShowPhoto(data, Path.GetFileName(openPhotoDialog.FileName) + " · " + (data.Length / 1024).ToString() + " KB");
            }
            catch (InvalidInputException ex)
            {
                ShowError(ex.Message);
            }
            catch (IOException ex)
            {
                ShowError("The photo could not be opened.\n\n" + ex.Message);
            }
            catch (ArgumentException)
            {
                ShowError("That file is not a photo. Choose a JPG or PNG file.");
            }
        }

        private void cboCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (IsDesignMode || pnlLockerGrid.Controls.Count == 0)
                return;
            try
            {
                SuggestLocker();
            }
            catch (SqlException ex)
            {
                ShowError(ex.Message);
            }
        }

        private void lockerTile_Click(object sender, EventArgs e)
        {
            lockerPickedByHand = true;
            ChooseLocker((LockerTile)sender);
        }

        private void MarkError(InputBox box, string message)
        {
            box.HasError = true;
            box.Focus();
            throw new InvalidInputException(message);
        }

        private DateTime ValidateForm()
        {
            ClearErrors();
            if (txtBoxItemName.Text.Trim().Length == 0)
                MarkError(txtBoxItemName, "Type what the item is, like “Black umbrella”.");
            if (cboCategory.SelectedIndex < 0)
                throw new InvalidInputException("Choose a category for the item.");
            if (cboLocation.SelectedIndex < 0)
                throw new InvalidInputException("Choose where the item was found.");

            DateTime? typed = txtBoxDateFound.Value;
            if (!typed.HasValue)
                MarkError(txtBoxDateFound, "Type when it was found like 12/01/2026 04:00 PM.");
            DateTime dateFound = typed.Value;
            if (dateFound > AppClock.Now)
                MarkError(txtBoxDateFound, "The date found can’t be later than now.");

            if (txtBoxTurnedInBy.Text.Trim().Length == 0)
                MarkError(txtBoxTurnedInBy, "Type the name of the person who turned it in.");
            if (chosenTile == null)
                throw new InvalidInputException("Choose a locker or drawer for the item.");
            return dateFound;
        }

        private static string NullIfEmpty(string text)
        {
            text = text.Trim();
            return text.Length == 0 ? null : text;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime dateFound = ValidateForm();

                // A finder with an account is linked, so they can't claim the item later
                int? finderID = null;
                string finderNumber = NullIfEmpty(txtBoxTurnedInID.Text);
                if (finderNumber != null && reportID == null)
                {
                    DataRow finder = UserRepository.GetUserByIDNumber(finderNumber);
                    if (finder != null)
                        finderID = Convert.ToInt32(finder["UserID"]);
                }

                int itemID;
                string itemNumber = ItemRepository.LogItem(txtBoxItemName.Text.Trim(),
                    Convert.ToInt32(cboCategory.SelectedValue), Convert.ToInt32(cboLocation.SelectedValue), dateFound,
                    NullIfEmpty(txtBoxPublic.Text), NullIfEmpty(txtBoxHidden.Text), NullIfEmpty(txtBoxSerial.Text),
                    chosenTile.LockerID, txtBoxTurnedInBy.Text.Trim(), finderNumber, finderID,
                    Session.CurrentUser.UserID, reportID, out itemID);

                if (photoBytes != null)
                    ItemRepository.AddPhoto(itemID, photoBytes);

                tagItemNumber = itemNumber;
                tagItemName = txtBoxItemName.Text.Trim();
                tagLocker = LockerText(chosenTile);
                tagDateFound = dateFound;
                if (chkPrintTag.Checked)
                    PrintTag();

                MessageBox.Show(TopLevelControl, "Saved as " + itemNumber + ". Put it in " + tagLocker + ".", "iFOUND",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                GoTo("AllItems", itemNumber);
            }
            catch (InvalidInputException ex)
            {
                ShowError(ex.Message);
            }
            catch (SqlException ex)
            {
                ShowError("The item could not be saved.\n\n" + ex.Message);
            }
        }

        private void PrintTag()
        {
            using (PrintPreviewDialog preview = new PrintPreviewDialog())
            {
                preview.Document = printTagDocument;
                preview.Text = "Item tag " + tagItemNumber;
                preview.ShowDialog(TopLevelControl);
            }
        }

        private void printTagDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            ItemTag.Draw(e.Graphics, e.MarginBounds.Left, e.MarginBounds.Top, tagItemNumber, tagItemName,
                tagLocker, tagDateFound, Session.CurrentUser.FullName);
            e.HasMorePages = false;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // Admins open this page from All items or Reports, so they go back there
            GoTo(Session.IsAdmin ? "Back" : "DeskHome");
        }
    }
}
