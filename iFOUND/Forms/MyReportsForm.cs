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
    public partial class MyReportsForm : PageForm
    {
        private DataTable reports;
        private DataRow selectedReport;
        private DataRow match;

        public MyReportsForm()
        {
            InitializeComponent();
        }

        public override void OnPageShown(object data)
        {
            if (IsDesignMode)
                return;

            string reportNumber = data as string;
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

        private void LoadReports()
        {
            try
            {
                reports = ReportRepository.GetMyReports(Session.CurrentUser.UserID);
            }
            catch (SqlException ex)
            {
                reports = new DataTable();
                ShowError("Your reports could not be loaded.\n\n" + ex.Message);
            }

            int lost = 0;
            int found = 0;
            foreach (DataRow row in reports.Rows)
            {
                if (row["ReportType"].ToString() == "Lost")
                    lost++;
                else
                    found++;
            }
            SetChip(chipAll, "Everything " + reports.Rows.Count.ToString());
            SetChip(chipLost, "I lost " + lost.ToString());
            SetChip(chipFound, "I found " + found.ToString());
            chipLost.Left = chipAll.Right + 6;
            chipFound.Left = chipLost.Right + 6;
            DisplayReports();
        }

        private void SetChip(Chip chip, string text)
        {
            chip.Text = text;
            using (Graphics g = chip.CreateGraphics())
                chip.Width = TextRenderer.MeasureText(g, text, chip.Font, Size.Empty, TextFormatFlags.NoPadding).Width + 27;
        }

        private void DisplayReports()
        {
            string type = chipLost.Selected ? "Lost" : (chipFound.Selected ? "Found" : "");
            string search = txtBoxSearch.Text.Trim().ToLower();

            pnlReports.SuspendLayout();
            while (pnlReports.Controls.Count > 0)
                pnlReports.Controls[0].Dispose();

            int y = 0;
            foreach (DataRow row in reports.Rows)
            {
                if (type.Length > 0 && row["ReportType"].ToString() != type)
                    continue;
                if (search.Length > 0 && !row["ItemName"].ToString().ToLower().Contains(search)
                    && !row["ReportNumber"].ToString().ToLower().Contains(search))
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
                card.Click += new EventHandler(card_Click);
                pnlReports.Controls.Add(card);
                y += card.Height + 8;
            }
            pnlReports.ResumeLayout();
            lblNoResults.Visible = pnlReports.Controls.Count == 0 && search.Length > 0;
            pnlReports.Visible = !lblNoResults.Visible;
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
            if (selectedReport == null && reports.Rows.Count > 0)
                selectedReport = reports.Rows[0];

            foreach (Control control in pnlReports.Controls)
            {
                ReportRowCard card = (ReportRowCard)control;
                card.Selected = selectedReport != null && card.ReportNumber == selectedReport["ReportNumber"].ToString();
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
            else if (status == "Cancelled")
                SetNoMatch(FaIcon.Ban, "This report is closed", "You cancelled it, so it no longer shows up for the office.");
            else if (lost)
                SetNoMatch(FaIcon.MagnifyingGlass, "Nothing like it was turned in yet", "We check every item the office logs. A possible match shows up here.");
            else if (status == "TurnedIn")
                SetNoMatch(FaIcon.CircleCheck, "Logged as " + row["LoggedItemNumber"].ToString(), "The office keeps it until the owner claims it.");
            else
                SetNoMatch(FaIcon.BoxOpen, "Not turned in yet", "Bring it to the Lost & Found Office so the owner can claim it.");

            // "This is mine" only for a suggested match; an existing claim gets a link instead
            pnlActions.Visible = suggested || row["ClaimNumber"] != DBNull.Value;
            btnThisIsMine.Visible = suggested;
            btnNotMine.Visible = suggested;
            btnSeeClaim.Visible = !suggested;
            lblActionHint.Left = suggested ? btnThisIsMine.Right + 10 : btnSeeClaim.Right + 10;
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
            }
            catch (SqlException ex)
            {
                ShowError("That could not be saved.\n\n" + ex.Message);
            }
        }

        private void btnSeeClaim_Click(object sender, EventArgs e)
        {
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
            if (row["ReportType"].ToString() == "Lost")
                return "I lost · " + row["LocationName"].ToString() + " · " + eventDate.ToString("MMM d");
            return "I found · " + row["LocationName"].ToString() + " · " + eventDate.ToString("MMM d, h:mm tt");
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
