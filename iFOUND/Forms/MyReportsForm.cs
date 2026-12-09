using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using iFOUND.Controls;
using iFOUND.Data;
using iFOUND.UI;

namespace iFOUND
{
    // Students see their own reports here ("My reports").
    // Admins and faculty open the same screen as "Reports" and see every student's report.
    public partial class MyReportsForm : PageForm
    {
        // GoTo("StudentReports", MyReportsForm.NotTurnedInFilter) opens the list on "Not turned in"
        public const string NotTurnedInFilter = "filter:NotTurnedIn";

        private DataTable reports;
        private DataRow selectedReport;
        private DataRow match;
        private bool staff;

        // Where the staff's second button goes (an item or a claim)
        private string openPageKey;
        private string openPageData;
        // The button the action hint sits after
        private ActionButton hintAfter;

        // Designer sizes, so a bigger window keeps the photos' shape and the cancel bar at the bottom
        private Size designSize;
        private Size designPhotoSize;
        private int designCancelBarTop;
        private int photoGrowth;
        private Control[] boxIcons;
        private int[] boxIconLefts;
        private int[] boxWidths;
        private Control[] boxContent;
        private int[] boxContentTops;

        public MyReportsForm()
        {
            InitializeComponent();

            designSize = ClientSize;
            designPhotoSize = pnlNoPhoto.Size;
            designCancelBarTop = pnlCancelBar.Top;
            boxIcons = new Control[] { icoNoPhoto, icoCamera, icoNoMatch };
            boxIconLefts = new int[boxIcons.Length];
            boxWidths = new int[boxIcons.Length];
            for (int i = 0; i < boxIcons.Length; i++)
            {
                boxIconLefts[i] = boxIcons[i].Left;
                boxWidths[i] = boxIcons[i].Parent.Width;
            }
            boxContent = new Control[] { icoNoPhoto, lblNoPhoto, icoCamera, lblItemPhoto, icoNoMatch, lblNoMatchTitle, lblNoMatchMessage };
            boxContentTops = new int[boxContent.Length];
            for (int i = 0; i < boxContent.Length; i++)
                boxContentTops[i] = boxContent[i].Top;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (boxContent != null)
                FitToWindow();
        }

        // Runs after the page has been widened to the window
        private void FitToWindow()
        {
            pnlCancelBar.Top = designCancelBarTop + Math.Max(0, ClientSize.Height - designSize.Height);

            // Wider photos get taller too, so the details under them move down
            int growth = pnlNoPhoto.Width * designPhotoSize.Height / designPhotoSize.Width - designPhotoSize.Height;
            int change = growth - photoGrowth;
            if (change != 0)
            {
                MoveDown(pnlYours, pnlNoPhoto.Bottom, change);
                MoveDown(pnlTurnedIn, pnlItemPhoto.Bottom, change);
                foreach (Control control in new Control[] { pnlNoPhoto, picYours, pnlItemPhoto, picMatch, pnlYours, pnlTurnedIn, pnlNoMatch })
                    control.Height += change;
                pnlActions.Top += change;
                photoGrowth = growth;
            }
            for (int i = 0; i < boxIcons.Length; i++)
                boxIcons[i].Left = boxIconLefts[i] + (boxIcons[i].Parent.Width - boxWidths[i]) / 2;
            for (int i = 0; i < boxContent.Length; i++)
                boxContent[i].Top = boxContentTops[i] + photoGrowth / 2;

            // The page layout puts back the designer widths, so whatever is sized to its text is sized again
            tagMatchStatus.Text = tagMatchStatus.Text;
            if (reports != null)
            {
                foreach (Chip chip in new Chip[] { chipAll, chipNotTurnedIn, chipLost, chipFound })
                    SizeChip(chip);
            }
            PlaceChips();
            SizeReportList();
            LayoutActions();
        }

        private static void MoveDown(Control panel, int below, int change)
        {
            foreach (Control control in panel.Controls)
            {
                if (control.Top >= below)
                    control.Top += change;
            }
        }

        public override string RailKey
        {
            get { return Session.IsStudent ? null : "StudentReports"; }
        }

        public override bool ReloadsByItself
        {
            get { return true; }
        }

        public override void OnPageShown(object data)
        {
            if (IsDesignMode)
                return;

            staff = !Session.IsStudent;
            if (staff)
                ShowStaffLabels();

            string reportNumber = data as string;
            if (reportNumber == NotTurnedInFilter)
            {
                chipNotTurnedIn.Selected = true;
                reportNumber = null;
            }
            if (reportNumber == null && selectedReport != null)
                reportNumber = selectedReport["ReportNumber"].ToString();
            LoadReports();
            SelectReport(reportNumber);
        }

        public override void RefreshPage()
        {
            if (IsDesignMode || reports == null)
                return;
            OnPageShown(null);
        }

        private void ShowStaffLabels()
        {
            lblListContext.Text = "Lost and found reports from students";
            lblListTitle.Text = "Reports";
            txtBoxSearch.Placeholder = "Search by item, report number, or student";
            chipNotTurnedIn.Visible = true;
            lblYoursTitle.Text = "What the student reported";
            emptyReports.Title = "No reports yet";
            emptyReports.Message = "When a student reports a lost or found item, it shows up here.";
            emptyReports.ButtonText = "";
        }

        private void LoadReports()
        {
            try
            {
                if (staff)
                    reports = ReportRepository.GetAllReports();
                else
                    reports = ReportRepository.GetMyReports(Session.CurrentUser.UserID);
            }
            catch (SqlException ex)
            {
                reports = new DataTable();
                ShowError("The reports could not be loaded.\n\n" + ex.Message);
            }

            int lost = 0;
            int found = 0;
            int notTurnedIn = 0;
            foreach (DataRow row in reports.Rows)
            {
                if (row["ReportType"].ToString() == "Lost")
                    lost++;
                else
                    found++;
                if (row["Status"].ToString() == "NotTurnedIn")
                    notTurnedIn++;
            }

            if (staff)
            {
                SetChip(chipAll, "All " + reports.Rows.Count.ToString());
                SetChip(chipNotTurnedIn, "Not turned in " + notTurnedIn.ToString());
                SetChip(chipLost, "Lost " + lost.ToString());
                SetChip(chipFound, "Found " + found.ToString());
            }
            else
            {
                SetChip(chipAll, "All " + reports.Rows.Count.ToString());
                SetChip(chipLost, "I lost " + lost.ToString());
                SetChip(chipFound, "I found " + found.ToString());
            }
            PlaceChips();
            DisplayReports();
        }

        private void PlaceChips()
        {
            if (staff)
            {
                chipNotTurnedIn.Left = chipAll.Right + 6;
                chipLost.Left = chipNotTurnedIn.Right + 6;
            }
            else
            {
                chipLost.Left = chipAll.Right + 6;
            }
            chipFound.Left = chipLost.Right + 6;
        }

        private void SetChip(Chip chip, string text)
        {
            chip.Text = text;
            SizeChip(chip);
        }

        // The staff have four chips on the same line, so theirs are a little tighter
        private void SizeChip(Chip chip)
        {
            int padding = staff ? 20 : 27;
            using (Graphics g = chip.CreateGraphics())
                chip.Width = TextRenderer.MeasureText(g, chip.Text, chip.Font, Size.Empty, TextFormatFlags.NoPadding).Width + padding;
        }

        private void DisplayReports()
        {
            string type = chipLost.Selected ? "Lost" : (chipFound.Selected ? "Found" : "");
            bool onlyNotTurnedIn = chipNotTurnedIn.Selected;
            string search = txtBoxSearch.Text.Trim().ToLower();

            pnlReports.SuspendLayout();
            while (pnlReports.Controls.Count > 0)
                pnlReports.Controls[0].Dispose();

            int y = 0;
            foreach (DataRow row in reports.Rows)
            {
                if (type.Length > 0 && row["ReportType"].ToString() != type)
                    continue;
                if (onlyNotTurnedIn && row["Status"].ToString() != "NotTurnedIn")
                    continue;
                if (search.Length > 0 && !row["ItemName"].ToString().ToLower().Contains(search)
                    && !row["ReportNumber"].ToString().ToLower().Contains(search)
                    && !(staff && row["ReportedByName"].ToString().ToLower().Contains(search)))
                    continue;

                ReportRowCard card = new ReportRowCard();
                card.ReportNumber = row["ReportNumber"].ToString();
                card.ItemName = row["ItemName"].ToString();
                card.ItemIcon = IconFor(row["ItemName"].ToString(), row["CategoryName"].ToString());
                card.Meta = MetaLine(row);
                card.Note = ShortNote(row);
                TagStatus colors;
                card.SetTag(TagText(row, out colors), colors);
                card.Selected = selectedReport != null && card.ReportNumber == selectedReport["ReportNumber"].ToString();
                card.Location = new Point(0, y);
                card.Width = txtBoxSearch.Width - 1;
                card.Click += new EventHandler(card_Click);
                pnlReports.Controls.Add(card);
                y += card.Height + 8;
            }
            SizeReportList();
            pnlReports.ResumeLayout();
            Theme.ApplyScrollBars(pnlReports);
            lblNoResults.Visible = pnlReports.Controls.Count == 0 && (search.Length > 0 || onlyNotTurnedIn);
            lblNoResults.Text = search.Length > 0 ? "No reports match your search." : "Every found report was turned in.";
            pnlReports.Visible = !lblNoResults.Visible;
        }

        // A long list gets a scroll bar; it goes in the margin on the right so the cards keep their width
        // and the list never scrolls sideways
        private void SizeReportList()
        {
            int y = 0;
            foreach (Control card in pnlReports.Controls)
                y += card.Height + 8;
            if (y > pnlReports.Height)
                pnlReports.Width = Math.Min(pnlList.Width - pnlReports.Left, txtBoxSearch.Width - 1 + SystemInformation.VerticalScrollBarWidth);
            else
                pnlReports.Width = txtBoxSearch.Width;
        }

        private void card_Click(object sender, EventArgs e)
        {
            ReportRowCard card = (ReportRowCard)sender;
            SelectReport(card.ReportNumber);
        }

        private void chip_SelectedChanged(object sender, EventArgs e)
        {
            Chip chip = (Chip)sender;
            if (chip.Selected && reports != null)
                DisplayReports();
        }

        private void txtBoxSearch_TextChanged(object sender, EventArgs e)
        {
            if (reports != null)
                DisplayReports();
        }

        private void SelectReport(string reportNumber)
        {
            selectedReport = null;
            foreach (DataRow row in reports.Rows)
            {
                if (row["ReportNumber"].ToString() == reportNumber)
                    selectedReport = row;
            }
            // Without a number, open the first report in the list as it is filtered now
            if (selectedReport == null && pnlReports.Controls.Count > 0)
                reportNumber = ((ReportRowCard)pnlReports.Controls[0]).ReportNumber;
            foreach (DataRow row in reports.Rows)
            {
                if (selectedReport == null && row["ReportNumber"].ToString() == reportNumber)
                    selectedReport = row;
            }
            if (selectedReport == null && reports.Rows.Count > 0)
                selectedReport = reports.Rows[0];

            foreach (Control control in pnlReports.Controls)
            {
                ReportRowCard card = (ReportRowCard)control;
                card.Selected = selectedReport != null && card.ReportNumber == selectedReport["ReportNumber"].ToString();
                if (card.Selected)
                    pnlReports.ScrollControlIntoView(card);
            }
            DisplayReport();
        }

        private void DisplayReport()
        {
            bool hasReport = selectedReport != null;
            foreach (Control control in new Control[] { lblContext, lblTitle, icoCompareInfo, lblCompareInfo, pnlYours, pnlTurnedIn, pnlNoMatch, pnlActions, pnlCancelBar })
                control.Visible = hasReport;
            emptyReports.Visible = !hasReport;
            if (!hasReport)
                return;

            DataRow row = selectedReport;
            bool lost = row["ReportType"].ToString() == "Lost";
            string status = row["Status"].ToString();
            string claimStatus = row["ClaimStatus"].ToString();
            string shortName = ShortName(row["ItemName"].ToString());

            match = null;
            try
            {
                if (lost)
                    match = ReportRepository.GetMyReportMatch(Convert.ToInt32(row["ReportID"]));
                DisplayReportPhoto(Convert.ToInt32(row["ReportID"]));
            }
            catch (SqlException ex)
            {
                ShowError("This report could not be loaded.\n\n" + ex.Message);
            }
            bool suggested = match != null && match["MatchStatus"].ToString() == "Suggested";

            if (staff)
                DisplayStaffHeading(row, lost, status, claimStatus, ItemPhrase(row["ItemName"].ToString()), suggested);
            else
            {
                lblContext.Text = "Report " + row["ReportNumber"].ToString() + " · " + (lost ? "I lost" : "I found") + " · " + row["ItemName"].ToString();
                if (status == "Cancelled")
                    lblTitle.Text = "You cancelled this report";
                else if (suggested)
                    lblTitle.Text = "Is this your " + shortName + "?";
                else if (status == "Resolved" || claimStatus == "Returned")
                    lblTitle.Text = "You got your " + shortName + " back";
                else if (match != null)
                    lblTitle.Text = "We found your " + shortName;
                else if (lost)
                    lblTitle.Text = "Still looking for your " + shortName;
                else if (status == "TurnedIn")
                    lblTitle.Text = "Thank you for turning it in";
                else
                    lblTitle.Text = "Bring the " + shortName + " to the office";

                // The matching rule only applies to lost reports
                icoCompareInfo.Visible = lost;
                lblCompareInfo.Visible = lost;
            }

            lblYourReportNo.Text = row["ReportNumber"].ToString();
            lblYourItem.Text = row["ItemName"].ToString();
            lblYourCategory.Text = row["CategoryName"].ToString();
            lblYourPlaceCaption.Text = lost ? "Lost at" : "Found at";
            lblYourPlace.Text = row["LocationName"].ToString();
            DateTime eventDate = Convert.ToDateTime(row["EventDate"]);
            lblYourDate.Text = lost ? eventDate.ToString("MMM d") : eventDate.ToString("MMM d, h:mm tt");
            icoNoPhoto.Icon = IconFor(row["ItemName"].ToString(), row["CategoryName"].ToString());

            pnlTurnedIn.Visible = match != null;
            pnlNoMatch.Visible = match == null;
            if (match != null)
                DisplayMatch();
            else if (staff)
                DisplayStaffNoMatch(row, lost, status);
            else if (status == "Cancelled")
                SetNoMatch(FaIcon.Ban, "This report is closed", "You cancelled it, so it no longer shows up for the office.");
            else if (lost)
                SetNoMatch(FaIcon.MagnifyingGlass, "Nothing like it was turned in yet", "We check every item the office logs. A possible match shows up here.");
            else if (status == "TurnedIn")
                SetNoMatch(FaIcon.CircleCheck, "Logged as " + row["LoggedItemNumber"].ToString(), "The office keeps it until the owner claims it.");
            else
                SetNoMatch(FaIcon.BoxOpen, "Not turned in yet", "Bring it to the Lost & Found Office so the owner can claim it.");

            if (staff)
            {
                DisplayStaffActions(row, lost, status, claimStatus);
                pnlCancelBar.Visible = false;
                return;
            }

            // "This is mine" only for a suggested match; an existing claim gets a link instead
            pnlActions.Visible = suggested || row["ClaimNumber"] != DBNull.Value;
            btnThisIsMine.Visible = suggested;
            btnNotMine.Visible = suggested;
            btnSeeClaim.Visible = !suggested;
            hintAfter = suggested ? btnThisIsMine : btnSeeClaim;
            LayoutActions();
            lblActionHint.Text = suggested
                ? "“This is mine” starts a claim. You’ll answer a few questions to prove it."
                : "Claim " + row["ClaimNumber"].ToString() + " " + ClaimWords(claimStatus) + ".";

            bool claimOpen = claimStatus == "Pending" || claimStatus == "MoreProof" || claimStatus == "OnHold" || claimStatus == "Approved" || claimStatus == "Returned";
            bool canCancel = (status == "Open" || status == "Matched" || status == "NotTurnedIn") && !claimOpen;
            pnlCancelBar.Visible = canCancel;
            lblCancelHint.Text = lost
                ? "Cancel it if you already got your " + shortName + " back."
                : "Cancel it if you no longer have the " + shortName + ".";
        }

        // The staff read the same report about someone else, so the words change
        private void DisplayStaffHeading(DataRow row, bool lost, string status, string claimStatus, string itemPhrase, bool suggested)
        {
            string student = row["ReportedByName"].ToString();
            lblContext.Text = "Report " + row["ReportNumber"].ToString() + " · " + (lost ? "Lost" : "Found") + " · sent by "
                + student + " (" + row["ReportedByIDNumber"].ToString() + ")";

            if (status == "Cancelled")
                lblTitle.Text = student + " cancelled this report";
            else if (suggested)
                lblTitle.Text = "Possible match for " + student + "’s " + itemPhrase;
            else if (status == "Resolved" || claimStatus == "Returned")
                lblTitle.Text = "Given back to " + student;
            else if (match != null)
                lblTitle.Text = student + " claimed " + match["ItemNumber"].ToString();
            else if (lost)
                lblTitle.Text = student + " is still looking for the " + itemPhrase;
            else if (status == "TurnedIn")
                lblTitle.Text = "Turned in and logged as " + row["LoggedItemNumber"].ToString();
            else
                lblTitle.Text = student + " still has the " + itemPhrase;

            icoCompareInfo.Visible = true;
            lblCompareInfo.Visible = true;
            lblCompareInfo.Text = lost
                ? "iFOUND compares this report with every item logged: same category and place, found on or after the day it was lost."
                : "A found report becomes an item only when the student brings it to the desk and it is logged into a locker.";
        }

        private void DisplayStaffNoMatch(DataRow row, bool lost, string status)
        {
            string firstName = FirstName(row["ReportedByName"].ToString());
            if (status == "Cancelled")
                SetNoMatch(FaIcon.Ban, "This report is closed", firstName + " cancelled it.");
            else if (lost)
                SetNoMatch(FaIcon.MagnifyingGlass, "Nothing like it was turned in yet", "When a matching item is logged, it shows up here and " + firstName + " is told on their home page.");
            else if (status == "TurnedIn")
                SetNoMatch(FaIcon.CircleCheck, "Logged as " + row["LoggedItemNumber"].ToString(), "It stays in its locker until the owner claims it.");
            else
                SetNoMatch(FaIcon.BoxOpen, "Not turned in yet", firstName + " still has it. When it is brought to the desk, receive it and choose a locker.");
        }

        private void DisplayStaffActions(DataRow row, bool lost, string status, string claimStatus)
        {
            string firstName = FirstName(row["ReportedByName"].ToString());
            openPageKey = null;
            openPageData = null;
            btnNotMine.Visible = false;
            btnThisIsMine.Visible = false;
            btnSeeClaim.Visible = false;

            if (!lost && status == "NotTurnedIn")
            {
                SetButton(btnThisIsMine, "Receive and log it", FaIcon.BoxOpen);
                btnThisIsMine.Visible = true;
                lblActionHint.Text = "Use this when " + firstName + " brings it to the desk. You choose its locker next.";
            }
            else if (claimStatus == "Pending" || claimStatus == "MoreProof")
            {
                openPageKey = "ReviewClaims";
                openPageData = row["ClaimNumber"].ToString();
                SetButton(btnSeeClaim, "Open claim", FaIcon.UserCheck);
                lblActionHint.Text = "Claim " + openPageData + " " + ClaimWords(claimStatus) + ".";
            }
            else if (!lost && status == "TurnedIn")
            {
                openPageKey = "AllItems";
                openPageData = row["LoggedItemNumber"].ToString();
                SetButton(btnSeeClaim, "Open " + openPageData, FaIcon.BoxesStacked);
                lblActionHint.Text = "See its locker, its history and any claims.";
            }
            else if (match != null)
            {
                openPageKey = "AllItems";
                openPageData = match["ItemNumber"].ToString();
                SetButton(btnSeeClaim, "Open " + openPageData, FaIcon.BoxesStacked);
                lblActionHint.Text = match["MatchStatus"].ToString() == "Suggested"
                    ? firstName + " was told about it and can claim it from their home page."
                    : (row["ClaimNumber"] == DBNull.Value ? "" : "Claim " + row["ClaimNumber"].ToString() + " " + ClaimWords(claimStatus) + ".");
            }

            btnSeeClaim.Visible = openPageKey != null;
            pnlActions.Visible = btnThisIsMine.Visible || btnSeeClaim.Visible;
            hintAfter = btnThisIsMine.Visible ? btnThisIsMine : btnSeeClaim;
            LayoutActions();
            lblActionHint.Width = pnlActions.Width - lblActionHint.Left;
        }

        // The buttons start at the left; the hint follows the last one
        private void LayoutActions()
        {
            // The staff's buttons are sized to their text
            if (staff)
            {
                FitButton(btnThisIsMine);
                FitButton(btnSeeClaim);
            }
            btnThisIsMine.Left = staff ? 0 : btnNotMine.Right + 10;
            if (hintAfter != null)
                lblActionHint.Left = hintAfter.Right + 10;
        }

        private static void SetButton(ActionButton button, string text, FaIcon icon)
        {
            button.Text = text;
            button.Icon = icon;
            FitButton(button);
        }

        private static void FitButton(ActionButton button)
        {
            using (Graphics g = button.CreateGraphics())
                button.Width = TextRenderer.MeasureText(g, button.Text, button.Font, Size.Empty, TextFormatFlags.NoPadding).Width + 58;
        }

        private void DisplayMatch()
        {
            lblMatchItemNo.Text = match["ItemNumber"].ToString();
            lblMatchItem.Text = match["ItemName"].ToString();
            lblMatchCategory.Text = match["CategoryName"].ToString();
            lblMatchPlace.Text = match["LocationName"].ToString();
            lblMatchDate.Text = Convert.ToDateTime(match["DateFound"]).ToString("MMM d");
            tagMatchStatus.Status = StatusTag.FromItemStatus(match["Status"].ToString());

            picMatch.Visible = false;
            try
            {
                byte[] photo = ItemRepository.GetPhoto(Convert.ToInt32(match["ItemID"]));
                if (photo != null)
                {
                    picMatch.Image = Image.FromStream(new MemoryStream(photo));
                    picMatch.Visible = true;
                }
            }
            catch (SqlException)
            {
                // The gray "Item photo" box stays when the photo can't be read
            }
        }

        private void DisplayReportPhoto(int reportID)
        {
            byte[] photo = ReportRepository.GetMyReportPhoto(reportID);
            picYours.Visible = photo != null;
            pnlNoPhoto.Visible = photo == null;
            if (photo != null)
                picYours.Image = Image.FromStream(new MemoryStream(photo));
        }

        private void SetNoMatch(FaIcon icon, string title, string message)
        {
            icoNoMatch.Icon = icon;
            lblNoMatchTitle.Text = title;
            lblNoMatchMessage.Text = message;
        }

        private void btnThisIsMine_Click(object sender, EventArgs e)
        {
            if (staff)
            {
                // Logging the item marks the report as turned in
                if (selectedReport != null)
                    GoTo("LogItem", selectedReport["ReportNumber"].ToString());
                return;
            }
            if (match != null)
                GoTo("ClaimItem", match["ItemNumber"].ToString());
        }

        private void btnNotMine_Click(object sender, EventArgs e)
        {
            if (match == null)
                return;
            try
            {
                ReportRepository.MarkNotMine(Convert.ToInt32(selectedReport["ReportID"]), Convert.ToInt32(match["ItemID"]), Session.CurrentUser.UserID);
                OnPageShown(selectedReport["ReportNumber"].ToString());
                UpdateRailBadges();
            }
            catch (InvalidInputException ex)
            {
                ShowError(ex.Message);
                OnPageShown(selectedReport["ReportNumber"].ToString());
            }
            catch (SqlException ex)
            {
                ShowError("That could not be saved.\n\n" + ex.Message);
            }
        }

        private void btnSeeClaim_Click(object sender, EventArgs e)
        {
            if (staff)
            {
                if (openPageKey != null)
                    GoTo(openPageKey, openPageData);
                return;
            }
            if (selectedReport != null && selectedReport["ClaimNumber"] != DBNull.Value)
                GoTo("MyTickets", selectedReport["ClaimNumber"].ToString());
        }

        private void btnCancelReport_Click(object sender, EventArgs e)
        {
            if (selectedReport == null)
                return;

            DialogResult answer = MessageBox.Show(this,
                "Cancel report " + selectedReport["ReportNumber"].ToString() + " (" + selectedReport["ItemName"].ToString() + ")?\n\nThe office will stop looking for matches.",
                "Cancel this report", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (answer != DialogResult.Yes)
                return;

            try
            {
                ReportRepository.CancelMyReport(Convert.ToInt32(selectedReport["ReportID"]), Session.CurrentUser.UserID);
                OnPageShown(selectedReport["ReportNumber"].ToString());
                UpdateRailBadges();
            }
            catch (InvalidInputException ex)
            {
                ShowError(ex.Message);
            }
            catch (SqlException ex)
            {
                ShowError("The report could not be cancelled.\n\n" + ex.Message);
            }
        }

        private void emptyReports_ButtonClick(object sender, EventArgs e)
        {
            GoTo("ReportForm");
        }

        private string MetaLine(DataRow row)
        {
            DateTime eventDate = Convert.ToDateTime(row["EventDate"]);
            bool lost = row["ReportType"].ToString() == "Lost";
            string who = staff ? FirstName(row["ReportedByName"].ToString()) + (lost ? " lost" : " found") : (lost ? "I lost" : "I found");
            if (lost)
                return who + " · " + row["LocationName"].ToString() + " · " + eventDate.ToString("MMM d");
            return who + " · " + row["LocationName"].ToString() + " · " + eventDate.ToString(staff ? "MMM d" : "MMM d, h:mm tt");
        }

        private string TagText(DataRow row, out TagStatus colors)
        {
            string status = row["Status"].ToString();
            string claimStatus = row["ClaimStatus"].ToString();

            if (status == "Cancelled")
            {
                colors = TagStatus.Archived;
                return "Cancelled";
            }
            if (row["ReportType"].ToString() == "Found")
            {
                colors = status == "TurnedIn" ? TagStatus.ReadyPickup : TagStatus.NotTurnedIn;
                return status == "TurnedIn" ? "Turned in" : "Not yet turned in";
            }
            if (status == "Resolved" || claimStatus == "Returned")
            {
                colors = TagStatus.Returned;
                return "Returned";
            }
            if (Convert.ToInt32(row["SuggestedCount"]) > 0)
            {
                colors = TagStatus.PossibleMatch;
                return "Possible match";
            }
            if (claimStatus == "Approved")
            {
                colors = TagStatus.ReadyPickup;
                return "Matched";
            }
            if (claimStatus == "Pending" || claimStatus == "MoreProof" || claimStatus == "OnHold")
            {
                colors = TagStatus.UnderReview;
                return "Claim sent";
            }
            colors = TagStatus.InOffice;
            return "Still looking";
        }

        private string ShortNote(DataRow row)
        {
            string status = row["Status"].ToString();
            string claimStatus = row["ClaimStatus"].ToString();
            string shortName = ShortName(row["ItemName"].ToString());

            if (staff)
            {
                if (status == "Cancelled")
                    return "Cancelled by the student.";
                if (row["ReportType"].ToString() == "Found")
                    return status == "TurnedIn" ? "Logged as " + row["LoggedItemNumber"].ToString() + "." : "The student still has it.";
                if (status == "Resolved" || claimStatus == "Returned")
                    return "Given back.";
                if (Convert.ToInt32(row["SuggestedCount"]) > 0)
                    return "A possible match was logged.";
                if (claimStatus.Length > 0)
                    return "Claim " + ClaimWords(claimStatus) + ".";
                return "Nothing like it was turned in yet.";
            }

            if (status == "Cancelled")
                return "You cancelled this report.";
            if (row["ReportType"].ToString() == "Found")
                return status == "TurnedIn" ? "Logged as " + row["LoggedItemNumber"].ToString() + ". Thank you!" : "Bring it to the Lost & Found Office.";
            if (status == "Resolved" || claimStatus == "Returned")
                return "You got it back.";
            if (Convert.ToInt32(row["SuggestedCount"]) > 0)
                return AOrAn(shortName) + " " + shortName + " like yours was turned in.";
            if (claimStatus.Length > 0)
                return "Your claim " + ClaimWords(claimStatus) + ".";
            return "Nothing like it was turned in yet.";
        }

        private static string ClaimWords(string claimStatus)
        {
            switch (claimStatus)
            {
                case "Approved": return "was approved";
                case "Pending": return "is being checked";
                case "MoreProof": return "needs more proof";
                case "OnHold": return "is on hold";
                case "Declined": return "was declined";
                case "Expired": return "expired";
                case "Returned": return "is done";
                default: return "was withdrawn";
            }
        }

        // "Ana Lopez" -> "Ana"
        private static string FirstName(string fullName)
        {
            int space = fullName.IndexOf(' ');
            return space > 0 ? fullName.Substring(0, space) : fullName;
        }

        // "Black umbrella, wooden handle" -> "black umbrella", "Red Hydro Flask 40oz" -> "red Hydro Flask 40oz"
        private static string ItemPhrase(string itemName)
        {
            string name = itemName.Split(',')[0].Trim();
            if (name.Length < 2 || Char.IsUpper(name[1]))
                return name;
            return Char.ToLower(name[0]) + name.Substring(1);
        }

        // "Black umbrella, wooden handle" -> "umbrella", "Pink pencil case" -> "pencil case"
        private static string ShortName(string itemName)
        {
            string name = itemName.Split(',')[0].Trim();
            int space = name.IndexOf(' ');
            if (space > 0)
                name = name.Substring(space + 1);
            return name == "ID" ? name : name.ToLower();
        }

        private static string AOrAn(string word)
        {
            string first = word.Length > 0 ? word.Substring(0, 1).ToLower() : "";
            return first.Length > 0 && "aeiou".IndexOf(first) >= 0 ? "An" : "A";
        }

        // The icon tile in the list: a few common items, otherwise the category
        private static FaIcon IconFor(string itemName, string category)
        {
            string name = itemName.ToLower();
            if (name.Contains("umbrella")) return FaIcon.Umbrella;
            if (name.Contains("calculator")) return FaIcon.Calculator;
            if (name.Contains("pencil") || name.Contains("pen ")) return FaIcon.Pencil;
            if (name.Contains("phone")) return FaIcon.MobileScreen;
            if (name.Contains("laptop")) return FaIcon.Laptop;
            if (name.Contains("earbuds") || name.Contains("headphone")) return FaIcon.Headphones;
            if (name.Contains("key")) return FaIcon.Key;
            if (name.Contains("wallet")) return FaIcon.Wallet;
            if (name.Contains("glasses")) return FaIcon.Glasses;
            if (name.Contains("bottle") || name.Contains("tumbler")) return FaIcon.BottleWater;

            switch (category)
            {
                case "Electronics": return FaIcon.Laptop;
                case "IDs and cards": return FaIcon.IdCard;
                case "Bags": return FaIcon.BagShopping;
                case "Bottles": return FaIcon.BottleWater;
                case "Clothing": return FaIcon.Shirt;
                case "Keys": return FaIcon.Key;
                case "Umbrellas": return FaIcon.Umbrella;
                case "Books and notes": return FaIcon.Book;
                case "Accessories": return FaIcon.Glasses;
                default: return FaIcon.Box;
            }
        }
    }
}
