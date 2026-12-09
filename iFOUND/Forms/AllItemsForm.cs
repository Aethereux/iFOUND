using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using iFOUND.Controls;
using iFOUND.Data;
using iFOUND.UI;

namespace iFOUND
{
    public partial class AllItemsForm : PageForm
    {
        private const int PageSize = 9;

        private string status = "";
        private int shown = PageSize;
        private string selectedNumber = null;
        private DataRow item = null;
        private string claimNumber = null;
        private string reportNumber = null;
        private bool loading = false;
        private int listHeight = 0;
        private DataTable history = null;

        // Used while the list is printed; one page can only hold part of it
        private static readonly CultureInfo english = CultureInfo.InvariantCulture;
        private DataTable printRows;
        private int printIndex;
        private int printPageNumber;

        public AllItemsForm()
        {
            InitializeComponent();
            pnlItemsClip.MouseWheel += new MouseEventHandler(pnlItemsClip_MouseWheel);
        }

        // GoTo("AllItems", AllItemsForm.StatusFilter("Returned")) opens the list on one status chip
        public static string StatusFilter(string itemStatus)
        {
            return "status:" + itemStatus;
        }

        // data = an item number like LF-0142 to open that item, or a StatusFilter
        public override void OnPageShown(object data)
        {
            if (IsDesignMode)
                return;

            ShowFooterFor(Session.IsAdmin);

            string selectNumber = data as string;
            string startStatus = "";
            if (selectNumber != null && selectNumber.StartsWith("status:"))
            {
                startStatus = selectNumber.Substring(7);
                selectNumber = null;
            }

            loading = true;
            status = startStatus;
            shown = PageSize;
            txtBoxSearch.Text = "";
            ChipFor(startStatus).Selected = true;
            loading = false;

            try
            {
                LoadList(selectNumber);
            }
            catch (SqlException ex)
            {
                ShowError(ex.Message);
            }
        }

        private Chip ChipFor(string itemStatus)
        {
            switch (itemStatus)
            {
                case "InOffice": return chipInOffice;
                case "UnderReview": return chipUnderReview;
                case "ReadyPickup": return chipReadyPickup;
                case "Returned": return chipReturned;
                case "Archived": return chipArchived;
                default: return chipAll;
            }
        }

        public override bool ReloadsByItself
        {
            get { return true; }
        }

        public override void RefreshPage()
        {
            if (IsDesignMode)
                return;
            try
            {
                LoadList(selectedNumber);
            }
            catch (SqlException ex)
            {
                ShowError(ex.Message);
            }
        }

        // Archive and give back are admin only; the front desk keeps a shorter footer
        private void ShowFooterFor(bool admin)
        {
            btnArchive.Visible = admin;
            btnGiveBack.Visible = admin;
            lblGiveBackHint.Visible = admin;

            int top = pnlDetail.Height - (admin ? 91 : 71);
            pnlFooterLine.Top = top;
            btnEdit.Top = top + 13;
            btnPrintTag.Top = top + 13;
            btnArchive.Top = top + 13;
            btnGiveBack.Top = top + 13;
        }

        private void LoadList(string selectNumber)
        {
            DataRow counts = ItemRepository.GetStatusCounts();
            lblContext.Text = counts["AllItems"].ToString() + " items logged";
            chipAll.CountText = counts["AllItems"].ToString();
            chipInOffice.CountText = counts["InOffice"].ToString();
            chipUnderReview.CountText = counts["UnderReview"].ToString();
            chipReadyPickup.CountText = counts["ReadyPickup"].ToString();
            chipReturned.CountText = counts["Returned"].ToString();
            chipArchived.CountText = counts["Archived"].ToString();
            LayoutChips();

            DataTable items = ItemRepository.SearchItems(status, txtBoxSearch.Text.Trim(), shown);
            int total = items.Rows.Count == 0 ? 0 : Convert.ToInt32(items.Rows[0]["TotalCount"]);
            lblShowing.Text = "Showing " + items.Rows.Count.ToString() + " of " + total.ToString() + " · newest first";

            DisplayItems(items, total);

            if (items.Rows.Count == 0 && string.IsNullOrEmpty(selectNumber))
            {
                ShowNoItem();
                return;
            }

            // Without a number, open the first item that needs attention (a claim to review)
            string number = null;
            foreach (DataRow row in items.Rows)
            {
                if (row["ItemNumber"].ToString() == selectNumber)
                    number = selectNumber;
            }
            if (number == null && !string.IsNullOrEmpty(selectNumber))
                number = selectNumber;
            if (number == null)
            {
                foreach (DataRow row in items.Rows)
                {
                    if (number == null && row["Status"].ToString() == "UnderReview")
                        number = row["ItemNumber"].ToString();
                }
            }
            if (number == null)
                number = items.Rows[0]["ItemNumber"].ToString();

            SelectItem(number);
        }

        // The chips wrap to a second line like the design; their widths change with the counts
        private void LayoutChips()
        {
            Chip[] chips = { chipAll, chipInOffice, chipUnderReview, chipReadyPickup, chipReturned, chipArchived };
            int x = 16;
            int y = 133;
            foreach (Chip chip in chips)
            {
                int width = chip.GetPreferredSize(Size.Empty).Width;
                if (x > 16 && x + width > 384)
                {
                    x = 16;
                    y += 38;
                }
                chip.SetBounds(x, y, width, 32);
                x += width + 6;
            }
        }

        private void DisplayItems(DataTable items, int total)
        {
            pnlItems.SuspendLayout();
            for (int i = pnlItems.Controls.Count - 1; i >= 0; i--)
            {
                ItemListRow old = pnlItems.Controls[i] as ItemListRow;
                if (old != null)
                {
                    pnlItems.Controls.Remove(old);
                    old.Dispose();
                }
            }

            int y = 0;
            foreach (DataRow row in items.Rows)
            {
                string name = row["ItemName"].ToString();
                ItemListRow listRow = new ItemListRow();
                listRow.Location = new Point(0, y);
                listRow.Width = pnlItemsClip.Width;
                listRow.ShowItem(row["ItemNumber"].ToString(), name, DetailsOf(row), row["Status"].ToString(),
                    ItemListRow.IconFor(row["CategoryName"].ToString(), name));
                listRow.Click += new EventHandler(itemRow_Click);
                pnlItems.Controls.Add(listRow);
                y += listRow.Height;
            }

            btnShowMore.Visible = items.Rows.Count < total;
            btnShowMore.Top = y + 16;
            emptyItems.Visible = items.Rows.Count == 0;
            if (emptyItems.Visible)
                ExplainEmptyList();
            listHeight = btnShowMore.Visible ? btnShowMore.Bottom + 16 : y;
            pnlItems.Height = Math.Max(pnlItemsClip.Height, listHeight);
            ScrollList(0);
            pnlItems.ResumeLayout();
        }

        // A student's found report is not an item until the desk logs it, so a search for it
        // finds nothing here. Point to the report instead of saying "No items found".
        private void ExplainEmptyList()
        {
            reportNumber = null;
            string search = txtBoxSearch.Text.Trim();
            DataRow report = search.Length == 0 ? null : ReportRepository.FindReportNotTurnedIn(search);
            if (report == null)
            {
                emptyItems.Title = "No items found";
                emptyItems.Message = "Try another word, or pick a different status.";
                emptyItems.ButtonText = "";
                return;
            }

            reportNumber = report["ReportNumber"].ToString();
            emptyItems.Title = "Not an item yet";
            emptyItems.Message = report["ReportedByName"].ToString() + " reported finding the " + report["ItemName"].ToString()
                + " (" + reportNumber + "). It becomes an item once it is turned in and logged into a locker.";
            emptyItems.ButtonText = "Open the report";
        }

        private void emptyItems_ButtonClick(object sender, EventArgs e)
        {
            if (reportNumber != null)
                GoTo("StudentReports", reportNumber);
        }

        private void btnLogItem_Click(object sender, EventArgs e)
        {
            GoTo("LogItem");
        }

        // "LF-0144 · Locker L-05 · found Nov 28"
        private static string DetailsOf(DataRow row)
        {
            return row["ItemNumber"].ToString() + " · " + WhereText(row) + " · found "
                + Convert.ToDateTime(row["DateFound"]).ToString("MMM d");
        }

        private static string WhereText(DataRow row)
        {
            if (row["Status"].ToString() == "Returned" && row["DateReleased"] != DBNull.Value)
                return "Given back " + Convert.ToDateTime(row["DateReleased"]).ToString("MMM d");
            if (row["Status"].ToString() == "Archived" && row["DateArchived"] != DBNull.Value)
                return "Archived " + Convert.ToDateTime(row["DateArchived"]).ToString("MMM d");
            return LockerText(row);
        }

        private static string LockerText(DataRow row)
        {
            if (row["LockerCode"] == DBNull.Value)
                return "Not in a locker";
            return (row["LockerType"].ToString() == "Drawer" ? "Drawer " : "Locker ") + row["LockerCode"].ToString();
        }

        private void SelectItem(string itemNumber)
        {
            item = ItemRepository.GetItemDetail(itemNumber);
            if (item == null)
            {
                ShowNoItem();
                return;
            }
            selectedNumber = itemNumber;

            foreach (Control c in pnlItems.Controls)
            {
                ItemListRow row = c as ItemListRow;
                if (row != null)
                    row.Selected = row.ItemNumber == itemNumber;
            }

            pnlDetail.Visible = true;
            DisplayItem();
        }

        private void ShowNoItem()
        {
            item = null;
            selectedNumber = null;
            claimNumber = null;
            pnlDetail.Visible = false;
        }

        private void DisplayItem()
        {
            int itemID = Convert.ToInt32(item["ItemID"]);
            string itemStatus = item["Status"].ToString();

            DisplayPhoto(ItemRepository.GetPhoto(itemID));

            lblItemContext.Text = "Item " + item["ItemNumber"].ToString() + " · " + item["CategoryName"].ToString();
            lblItemName.Text = item["ItemName"].ToString();
            ShowStatusTag();

            lblKeptIn.Text = LockerText(item);
            // A tag only makes sense while the item sits in a locker or drawer
            btnPrintTag.Enabled = item["LockerCode"] != DBNull.Value;
            // An archived item can be brought back with the same button
            btnArchive.Text = itemStatus == "Archived" ? "Bring back" : "Move to archive";
            btnArchive.Icon = itemStatus == "Archived" ? FaIcon.BoxOpen : FaIcon.BoxArchive;
            // Only what the database accepts for this status: an item with a claim or a ticket goes through the claim
            btnArchive.Enabled = itemStatus == "InOffice" || itemStatus == "Archived";
            btnGiveBack.Enabled = itemStatus == "InOffice" || itemStatus == "UnderReview";
            lblFoundAt.Text = item["FoundAt"].ToString();

            // The archive clock restarts when an item is brought back or its ticket expired
            DateTime clockFrom = Convert.ToDateTime(item["ClockFrom"]);
            if (itemStatus == "Returned" && item["DateReleased"] != DBNull.Value)
            {
                lblDaysKey.Text = "Given back on";
                lblDays.Text = Convert.ToDateTime(item["DateReleased"]).ToString("MMM d, yyyy");
            }
            else if (itemStatus == "Archived" && item["DateArchived"] != DBNull.Value)
            {
                lblDaysKey.Text = "Archived on";
                lblDays.Text = Convert.ToDateTime(item["DateArchived"]).ToString("MMM d, yyyy");
            }
            else
            {
                int days = (AppClock.Today - clockFrom.Date).Days;
                int limit = LookupRepository.GetSettingInt("ArchiveAfterDays", 60);
                lblDaysKey.Text = "In the office for";
                lblDays.Text = days.ToString() + " of " + limit.ToString() + " days";
            }

            bool hasClaim = DisplayClaimStrip(ClaimRepository.GetActiveClaimsForItem(itemID));
            pnlClaim.Visible = hasClaim;
            pnlHistory.Top = hasClaim ? 373 : pnlClaim.Top;

            history = ItemRepository.GetItemHistory(itemID);
            DisplayHistory();
        }

        // The tag fits its text at the right end of the name line
        private void ShowStatusTag()
        {
            tagItemStatus.Status = StatusTag.FromItemStatus(item["Status"].ToString());
            tagItemStatus.Left = pnlDetail.Width - 24 - tagItemStatus.Width;
            lblItemName.Width = tagItemStatus.Left - 24 - lblItemName.Left;
        }

        private void DisplayPhoto(byte[] photo)
        {
            Image old = picPhoto.Image;
            picPhoto.Image = null;
            if (old != null)
                old.Dispose();

            if (photo != null)
            {
                using (MemoryStream stream = new MemoryStream(photo))
                using (Image image = Image.FromStream(stream))
                    picPhoto.Image = new Bitmap(image);
            }
            picPhoto.Visible = photo != null;
        }

        // Approved claims come first, then the ones still waiting
        private bool DisplayClaimStrip(DataTable claims)
        {
            claimNumber = null;
            if (claims.Rows.Count == 0)
                return false;

            DataRow first = claims.Rows[0];
            claimNumber = first["ClaimNumber"].ToString();
            string name = first["ClaimantName"].ToString();
            string claimStatus = first["Status"].ToString();

            if (claimStatus == "Approved")
            {
                string text = name + "’s claim was approved (" + claimNumber + ").";
                if (first["TicketNumber"] != DBNull.Value)
                    text += " Ticket " + first["TicketNumber"].ToString() + " is good until "
                        + Convert.ToDateTime(first["ExpiresOn"]).ToString("MMM d") + ".";
                lblClaim.Text = text;
            }
            else if (claims.Rows.Count > 1)
                lblClaim.Text = claims.Rows.Count.ToString() + " people sent a claim for this item (" + claimNumber
                    + " is the oldest). They are waiting for review.";
            else if (claimStatus == "MoreProof")
                lblClaim.Text = name + " sent a claim for this item (" + claimNumber + "). We asked for more proof.";
            else
                lblClaim.Text = name + " sent a claim for this item (" + claimNumber + "). It is waiting for review.";
            return true;
        }

        private void DisplayHistory()
        {
            pnlHistoryRows.SuspendLayout();
            while (pnlHistoryRows.Controls.Count > 0)
            {
                Control old = pnlHistoryRows.Controls[0];
                pnlHistoryRows.Controls.Remove(old);
                old.Dispose();
            }

            // Only the newest events that fit above the footer are listed
            int room = (pnlFooterLine.Top - 14 - pnlHistory.Top - 41 - 14 - 19) / 27 + 1;
            int start = Math.Max(0, history.Rows.Count - room);

            int y = 0;
            for (int i = start; i < history.Rows.Count; i++)
            {
                ItemHistoryRow row = new ItemHistoryRow();
                row.Location = new Point(0, y);
                row.Width = pnlHistoryRows.Width;
                row.ShowEvent(Convert.ToDateTime(history.Rows[i]["EventDate"]), history.Rows[i]["Details"].ToString());
                pnlHistoryRows.Controls.Add(row);
                y += 27;
            }
            pnlHistoryRows.Height = Math.Max(19, y - 8);
            pnlHistory.Height = pnlHistoryRows.Top + pnlHistoryRows.Height + 14;
            pnlHistoryRows.ResumeLayout();
        }

        // The list has no scroll bar in the design, so the mouse wheel moves it inside pnlItemsClip
        private void pnlItemsClip_MouseWheel(object sender, MouseEventArgs e)
        {
            ScrollList(e.Delta * 84 / 120);
        }

        private void ScrollList(int by)
        {
            int lowest = Math.Min(0, pnlItemsClip.Height - pnlItems.Height);
            pnlItems.Top = Math.Max(lowest, Math.Min(0, pnlItems.Top + by));
        }

        // A bigger window widens every column. These parts keep their place beside each other:
        // the header buttons at the end of the search box, the photo hint in the middle, three equal cards.
        private void AllItemsForm_Resize(object sender, EventArgs e)
        {
            txtBoxSearch.Width = pnlList.Width - 16 - txtBoxSearch.Left;
            btnSavePdf.Left = txtBoxSearch.Right - btnSavePdf.Width;
            btnLogItem.Left = btnSavePdf.Left - 8 - btnLogItem.Width;
            LayoutChips();

            icoPhoto.Left = (pnlPhoto.Width - icoPhoto.Width) / 2;
            lblPhoto.Left = (pnlPhoto.Width - lblPhoto.Width) / 2;

            int cardWidth = (pnlPhoto.Width - 24) / 3;
            pnlKeptIn.Width = cardWidth;
            pnlFoundAt.SetBounds(pnlKeptIn.Right + 12, pnlFoundAt.Top, cardWidth, pnlFoundAt.Height);
            pnlDays.SetBounds(pnlFoundAt.Right + 12, pnlDays.Top, pnlPhoto.Right - pnlFoundAt.Right - 12, pnlDays.Height);

            pnlItems.Height = Math.Max(pnlItemsClip.Height, listHeight);
            ScrollList(0);
            if (item != null)
            {
                ShowStatusTag();
                DisplayHistory();
            }
        }

        private void itemRow_Click(object sender, EventArgs e)
        {
            ItemListRow row = (ItemListRow)sender;
            try
            {
                SelectItem(row.ItemNumber);
            }
            catch (SqlException ex)
            {
                ShowError(ex.Message);
            }
        }

        private void chipStatus_SelectedChanged(object sender, EventArgs e)
        {
            Chip chip = (Chip)sender;
            if (loading || !chip.Selected)
                return;

            if (chip == chipInOffice)
                status = "InOffice";
            else if (chip == chipUnderReview)
                status = "UnderReview";
            else if (chip == chipReadyPickup)
                status = "ReadyPickup";
            else if (chip == chipReturned)
                status = "Returned";
            else if (chip == chipArchived)
                status = "Archived";
            else
                status = "";

            shown = PageSize;
            try
            {
                LoadList(null);
            }
            catch (SqlException ex)
            {
                ShowError(ex.Message);
            }
        }

        private void txtBoxSearch_TextChanged(object sender, EventArgs e)
        {
            if (loading)
                return;
            shown = PageSize;
            try
            {
                LoadList(selectedNumber);
            }
            catch (SqlException ex)
            {
                ShowError(ex.Message);
            }
        }

        private void btnShowMore_Click(object sender, EventArgs e)
        {
            shown += PageSize;
            try
            {
                LoadList(selectedNumber);
            }
            catch (SqlException ex)
            {
                ShowError(ex.Message);
            }
        }

        private void btnOpenClaim_Click(object sender, EventArgs e)
        {
            if (claimNumber != null)
                GoTo("ReviewClaims", claimNumber);
        }

        private void btnArchive_Click(object sender, EventArgs e)
        {
            if (item == null)
                return;
            if (item["Status"].ToString() == "Archived")
            {
                BringBack();
                return;
            }

            int days = (AppClock.Today - Convert.ToDateTime(item["ClockFrom"]).Date).Days;
            string locker = item["LockerCode"] == DBNull.Value ? "" : item["LockerCode"].ToString();
            using (ArchiveItemDialog dialog = new ArchiveItemDialog(item["ItemNumber"].ToString(), item["ItemName"].ToString(), locker, days))
            {
                if (DialogHost.ShowModal(this, dialog) != DialogResult.OK)
                    return;

                try
                {
                    ItemRepository.Archive(Convert.ToInt32(item["ItemID"]), Session.CurrentUser.UserID,
                        "Not claimed after " + days.ToString() + " days");
                    LoadList(selectedNumber);
                }
                catch (SqlException ex)
                {
                    ShowError(ex.Message);
                }
            }
        }

        // IDs, cards and keys go back in a locked drawer, the same rule as logging an item
        private void BringBack()
        {
            string category = item["CategoryName"].ToString();
            string lockerType = category == "IDs and cards" || category == "Keys" ? "Drawer" : "Locker";
            string itemText = item["ItemName"].ToString() + " (" + item["ItemNumber"].ToString() + ")";

            if (MessageBox.Show(this, "Bring the " + itemText + " back from the archive? It goes back on the list and in the next empty "
                    + lockerType.ToLower() + ".", "iFOUND", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                string lockerText = ItemRepository.Restore(Convert.ToInt32(item["ItemID"]), Session.CurrentUser.UserID, lockerType);
                if (lockerText.Length > 0)
                    MessageBox.Show(this, "The " + itemText + " is back in the office. Put it in " + lockerText + ".",
                        "iFOUND", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show(this, "The " + itemText + " is back in the office, but every " + lockerType.ToLower()
                        + " is in use. Choose Edit details to pick one.", "iFOUND", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadList(selectedNumber);
                UpdateRailBadges();
            }
            catch (SqlException ex)
            {
                ShowError(ex.Message);
            }
        }

        private void btnGiveBack_Click(object sender, EventArgs e)
        {
            if (item == null)
                return;

            using (GiveBackOverrideDialog dialog = new GiveBackOverrideDialog(item["ItemNumber"].ToString(), item["ItemName"].ToString()))
            {
                if (DialogHost.ShowModal(this, dialog) != DialogResult.OK)
                    return;

                try
                {
                    // The dialog asks for the person's ID, so the ID check is done by then
                    string slip = ReleaseRepository.GiveBackOverride(Convert.ToInt32(item["ItemID"]), dialog.GivenTo, dialog.IDNumber,
                        null, null, null, true, null, true, null, Session.CurrentUser.UserID, dialog.Reason);
                    MessageBox.Show(this, "Given back to " + dialog.GivenTo + ". Release slip " + slip + ".",
                        "iFOUND", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadList(selectedNumber);
                }
                catch (SqlException ex)
                {
                    ShowError(ex.Message);
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (item == null)
                return;

            try
            {
                using (EditItemDialog dialog = new EditItemDialog(Convert.ToInt32(item["ItemID"])))
                {
                    if (DialogHost.ShowModal(this, dialog) == DialogResult.OK)
                        LoadList(selectedNumber);
                }
            }
            catch (InvalidInputException ex)
            {
                ShowError(ex.Message);
            }
            catch (SqlException ex)
            {
                ShowError(ex.Message);
            }
        }

        private void btnPrintTag_Click(object sender, EventArgs e)
        {
            if (item == null || item["LockerCode"] == DBNull.Value)
                return;

            try
            {
                using (PrintPreviewDialog preview = new PrintPreviewDialog())
                {
                    preview.Document = printTagDocument;
                    preview.Text = "Item tag " + item["ItemNumber"].ToString();
                    preview.ShowDialog(TopLevelControl);
                }
            }
            catch (InvalidPrinterException ex)
            {
                ShowError("The printer could not be used.\n\n" + ex.Message);
            }
        }

        private void printTagDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            ItemTag.Draw(e.Graphics, e.MarginBounds.Left, e.MarginBounds.Top, item["ItemNumber"].ToString(),
                item["ItemName"].ToString(), LockerText(item), Convert.ToDateTime(item["DateFound"]),
                item["LoggedByName"].ToString());
            e.HasMorePages = false;
        }

        // Saves every item that matches the chip and the search, not only the ones shown on screen.
        // It prints to Windows' built-in PDF printer, straight into the chosen file.
        private void btnSavePdf_Click(object sender, EventArgs e)
        {
            saveListPdfDialog.FileName = "iFOUND items " + AppClock.Today.ToString("yyyy-MM-dd") + ".pdf";
            if (saveListPdfDialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                PrinterSettings pdf = new PrinterSettings();
                pdf.PrinterName = "Microsoft Print to PDF";
                if (!pdf.IsValid)
                    throw new InvalidPrinterException(pdf);
                pdf.PrintToFile = true;
                pdf.PrintFileName = saveListPdfDialog.FileName;
                printListDocument.PrinterSettings = pdf;
                printListDocument.Print();
                MessageBox.Show(this, "The list was saved to\n" + saveListPdfDialog.FileName, "iFOUND",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (InvalidPrinterException)
            {
                ShowError("Saving as PDF needs the \"Microsoft Print to PDF\" printer, which is not installed on this computer.");
            }
            catch (Win32Exception ex)
            {
                ShowError("The PDF could not be saved.\n\n" + ex.Message);
            }
            catch (SqlException ex)
            {
                ShowError("The list could not be loaded.\n\n" + ex.Message);
            }
        }

        private void printListDocument_BeginPrint(object sender, PrintEventArgs e)
        {
            printRows = ItemRepository.SearchItems(status, txtBoxSearch.Text.Trim(), int.MaxValue);
            printIndex = 0;
            printPageNumber = 0;
        }

        // "In office matching "flask"", or "All items" when nothing is filtered
        private string ListTitle()
        {
            string title = "All items";
            Chip[] chips = { chipInOffice, chipUnderReview, chipReadyPickup, chipReturned, chipArchived };
            foreach (Chip chip in chips)
            {
                if (chip.Selected)
                    title = chip.Text;
            }
            if (txtBoxSearch.Text.Trim().Length > 0)
                title += " matching \"" + txtBoxSearch.Text.Trim() + "\"";
            return title;
        }

        // A table of the items. The title is only on the first page; the column names are on every page.
        private void printListDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Palette light = Palette.CreateLight();
            Rectangle area = e.MarginBounds;
            float y = area.Top;
            float rowHeight = 22;
            printPageNumber++;

            string[] heads = { "Item no.", "Item", "Category", "Status", "Where", "Found" };
            float[] starts = { 0f, 0.11f, 0.335f, 0.475f, 0.67f, 0.865f };

            using (Font titleFont = new Font(AppFonts.RubikSemiBold, 18F, FontStyle.Regular, GraphicsUnit.Point))
            using (Font headFont = new Font(AppFonts.RubikSemiBold, 9F, FontStyle.Regular, GraphicsUnit.Point))
            using (Font textFont = new Font(AppFonts.Nunito, 9F, FontStyle.Regular, GraphicsUnit.Point))
            using (SolidBrush ink = new SolidBrush(light.Ink))
            using (SolidBrush ink2 = new SolidBrush(light.Ink2))
            using (Pen line = new Pen(light.Line))
            using (StringFormat oneLine = new StringFormat(StringFormatFlags.NoWrap))
            using (StringFormat toRight = new StringFormat())
            {
                oneLine.Trimming = StringTrimming.EllipsisCharacter;
                toRight.Alignment = StringAlignment.Far;

                if (printPageNumber == 1)
                {
                    g.DrawString("iFOUND items", titleFont, ink, area.Left, y);
                    y += 36;
                    g.DrawString(ListTitle() + " · " + printRows.Rows.Count.ToString() + " items · printed "
                        + AppClock.Now.ToString("MMM d, yyyy h:mm tt", english), textFont, ink2, area.Left, y);
                    y += 32;
                }

                for (int c = 0; c < heads.Length; c++)
                    g.DrawString(heads[c], headFont, ink, CellBounds(area, starts, c, y, rowHeight), oneLine);
                y += rowHeight;
                g.DrawLine(Pens.Black, area.Left, y, area.Right, y);
                y += 4;

                if (printRows.Rows.Count == 0)
                    g.DrawString("No items match this list.", textFont, ink2, area.Left, y + 4);

                while (printIndex < printRows.Rows.Count && y + rowHeight <= area.Bottom - 24)
                {
                    DataRow row = printRows.Rows[printIndex];
                    string[] cells =
                    {
                        row["ItemNumber"].ToString(),
                        row["ItemName"].ToString(),
                        row["CategoryName"].ToString(),
                        StatusTag.LabelFor(StatusTag.FromItemStatus(row["Status"].ToString())),
                        WhereText(row),
                        Convert.ToDateTime(row["DateFound"]).ToString("MMM d, yyyy", english)
                    };
                    for (int c = 0; c < cells.Length; c++)
                        g.DrawString(cells[c], textFont, ink, CellBounds(area, starts, c, y + 3, rowHeight), oneLine);
                    y += rowHeight;
                    g.DrawLine(line, area.Left, y, area.Right, y);
                    printIndex++;
                }

                g.DrawString("Page " + printPageNumber.ToString(), textFont, ink2,
                    new RectangleF(area.Left, area.Bottom - 16, area.Width, 18), toRight);
            }
            e.HasMorePages = printIndex < printRows.Rows.Count;
        }

        // Column c runs from its start to the next column's start, less a small gap
        private static RectangleF CellBounds(Rectangle area, float[] starts, int c, float y, float height)
        {
            float left = area.Left + starts[c] * area.Width;
            float right = c + 1 < starts.Length ? area.Left + starts[c + 1] * area.Width - 8 : area.Right;
            return new RectangleF(left, y, right - left, height);
        }
    }
}
