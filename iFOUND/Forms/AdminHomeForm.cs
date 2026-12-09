using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;
using iFOUND.Controls;
using iFOUND.Data;
using iFOUND.UI;

namespace iFOUND
{
    public partial class AdminHomeForm : PageForm
    {
        private const int TodayRows = 4;
        private const int TodayRowHeight = 102;

        private int fullLogGap;
        private int todaySlots = 0;

        public AdminHomeForm()
        {
            InitializeComponent();
            fullLogGap = pnlToday.Width - btnFullLog.Right;
        }

        public override void OnPageShown(object data)
        {
            LoadPage();
        }

        public override void RefreshPage()
        {
            LoadPage();
        }

        public override bool ReloadsByItself
        {
            get { return true; }
        }

        private void LoadPage()
        {
            if (IsDesignMode)
                return;

            DateTime now = AppClock.Now;
            lblDate.Text = now.ToString("dddd, MMMM d, yyyy", CultureInfo.InvariantCulture);
            lblGreeting.Text = Greeting(now) + ", " + Session.CurrentUser.FullName;

            try
            {
                DisplayCounts();
                DisplayOldest();
                DisplayPickups();
                DisplayToday();
            }
            catch (SqlException ex)
            {
                ShowError("The home page could not load its data.\n\n" + ex.Message);
            }
        }

        private void DisplayCounts()
        {
            DataRow counts = ItemRepository.GetDashboard();
            int waiting = Convert.ToInt32(counts["WaitingClaims"]);

            if (waiting == 0)
            {
                lblReviewTitle.Text = "No claims need your review";
                lblReviewSub.Text = "You’re all caught up.";
            }
            else
            {
                lblReviewTitle.Text = waiting.ToString() + (waiting == 1 ? " claim needs your review" : " claims need your review");
                DateTime? oldest = ClaimRepository.GetOldestWaitingDate();
                int days = oldest.HasValue ? (AppClock.Today - oldest.Value.Date).Days : 0;
                if (days <= 0)
                    lblReviewSub.Text = "The oldest came in today.";
                else
                    lblReviewSub.Text = "The oldest has waited " + days.ToString() + (days == 1 ? " day." : " days.");
            }

            statNotTurnedIn.Number = counts["NotTurnedInReports"].ToString();
            statInOffice.Number = counts["InOffice"].ToString();
            statReady.Number = counts["ReadyPickup"].ToString();
            statReturned.Number = counts["ReturnedAll"].ToString();
        }

        private void DisplayOldest()
        {
            int archiveAfter = LookupRepository.GetSettingInt("ArchiveAfterDays", 60);
            lblOldestSub.Text = "Items move to archive after " + archiveAfter.ToString() + " days in the office.";

            DataTable items = ItemRepository.GetLongestUnclaimed(3, AppClock.Today);
            ClearRows(pnlOldestRows);
            int rowHeight = pnlOldestRows.Height / 3;

            for (int i = 0; i < items.Rows.Count; i++)
            {
                DataRow item = items.Rows[i];
                int days = Convert.ToInt32(item["DaysInOffice"]);

                OldItemRow row = new OldItemRow();
                row.ItemID = Convert.ToInt32(item["ItemID"]);
                row.ItemNumber = item["ItemNumber"].ToString();
                row.LockerCode = item["LockerCode"].ToString();
                row.ItemName = item["ItemName"].ToString();
                row.Details = item["ItemNumber"].ToString() + " · " + LockerText(item["LockerText"])
                    + " · found " + FoundAt(item["LocationName"].ToString());
                row.Days = days;
                // Warn during the last 5 days before the archive limit
                row.Warn = days >= archiveAfter - 5;
                row.ShowDivider = i < items.Rows.Count - 1;
                row.SetBounds(0, i * rowHeight, pnlOldestRows.Width, rowHeight);
                row.ArchiveClicked += new EventHandler(oldItemRow_ArchiveClicked);
                pnlOldestRows.Controls.Add(row);
            }
            lblOldestEmpty.Visible = items.Rows.Count == 0;
        }

        private void DisplayPickups()
        {
            DataTable pickups = ClaimRepository.GetPickups();
            ClearRows(pnlPickupRows);
            lblPickupsCount.Text = pickups.Rows.Count.ToString();

            for (int i = 0; i < pickups.Rows.Count; i++)
            {
                DataRow pickup = pickups.Rows[i];
                DateTime pickUpBy = Convert.ToDateTime(pickup["ExpiresOn"]);

                PickupRow row = new PickupRow();
                row.Initials = Initials(pickup["FullName"].ToString());
                row.OwnerName = pickup["FullName"].ToString();
                row.ItemText = pickup["ItemName"].ToString() + " · " + LockerText(pickup["LockerText"]);
                row.TicketText = pickup["TicketNumber"].ToString() + " · pick up by " + pickUpBy.ToString("MMM d", CultureInfo.InvariantCulture);
                row.ShowDivider = i < pickups.Rows.Count - 1;
                row.SetBounds(0, i * row.Height, pnlPickupRows.ClientSize.Width, row.Height);
                pnlPickupRows.Controls.Add(row);
            }
            lblPickupsEmpty.Visible = pickups.Rows.Count == 0;
        }

        private void DisplayToday()
        {
            todaySlots = TodaySlotCount();
            DataTable events = ActivityRepository.GetDayEvents(AppClock.Today, todaySlots);
            ClearRows(pnlTodayRows);

            for (int i = 0; i < events.Rows.Count; i++)
            {
                DataRow log = events.Rows[i];
                string sentence, details;
                DescribeEvent(log, out sentence, out details);

                TodayActivityRow row = new TodayActivityRow();
                row.TimeText = Convert.ToDateTime(log["LogDate"]).ToString("h:mm tt", CultureInfo.InvariantCulture);
                row.Icon = EventIcon(log["Action"].ToString());
                row.Sentence = sentence;
                row.Details = details;
                row.ShowDivider = i < todaySlots - 1;
                pnlTodayRows.Controls.Add(row);
            }
            LayoutTodayRows();
            lblTodayEmpty.Visible = events.Rows.Count == 0;
        }

        // A taller window shows more of today's events, each about as tall as in the design
        private int TodaySlotCount()
        {
            return Math.Max(TodayRows, pnlTodayRows.Height / TodayRowHeight);
        }

        // The rows share the panel's height evenly, like the design
        private void LayoutTodayRows()
        {
            int height = pnlTodayRows.Height;
            for (int i = 0; i < pnlTodayRows.Controls.Count; i++)
            {
                int top = (i * height + todaySlots - 1) / todaySlots;
                int bottom = ((i + 1) * height + todaySlots - 1) / todaySlots;
                pnlTodayRows.Controls[i].SetBounds(0, top, pnlTodayRows.Width, bottom - top);
            }
        }

        private void AdminHomeForm_Resize(object sender, EventArgs e)
        {
            btnFullLog.Left = pnlToday.Width - fullLogGap - btnFullLog.Width;

            if (todaySlots == 0)
                return;
            if (TodaySlotCount() == todaySlots)
            {
                LayoutTodayRows();
                return;
            }
            try
            {
                DisplayToday();
            }
            catch (SqlException ex)
            {
                ShowError("The home page could not load its data.\n\n" + ex.Message);
            }
        }

        // Writes a log row as the sentence shown on the home page
        private void DescribeEvent(DataRow log, out string sentence, out string details)
        {
            string who;
            if (log["UserID"] == DBNull.Value)
                who = "iFOUND";
            else if (Convert.ToInt32(log["UserID"]) == Session.CurrentUser.UserID)
                who = "You";
            else
                who = log["DoneBy"].ToString();

            string itemName = log["ItemName"].ToString();
            string itemNumber = log["ItemNumber"].ToString();

            switch (log["Action"].ToString())
            {
                case "LogItem":
                    sentence = who + " logged " + itemName
                        + (log["LockerText"] == DBNull.Value ? "." : " into " + log["LockerText"].ToString() + ".");
                    details = itemNumber;
                    break;
                case "GiveBack":
                case "GiveBackOverride":
                    sentence = who + " gave back the " + itemName + " to " + log["ReceivedByName"].ToString() + ".";
                    details = itemNumber + " · Release slip " + log["SlipNumber"].ToString();
                    break;
                case "ApproveClaim":
                    sentence = who + " approved " + log["ClaimantName"].ToString() + "’s claim for the " + itemName + ".";
                    details = log["ClaimNumber"].ToString();
                    if (log["TicketNumber"] != DBNull.Value)
                        details += " · Ticket " + log["TicketNumber"].ToString();
                    if (log["OnHoldName"] != DBNull.Value)
                        details += " · " + log["OnHoldName"].ToString() + "’s claim is on hold";
                    break;
                case "SubmitClaim":
                    sentence = who + " sent a claim for the " + itemName + ".";
                    details = log["ClaimNumber"].ToString() + " · " + ClaimStatusWords(log["ClaimStatus"].ToString());
                    break;
                case "DeclineClaim":
                    sentence = who + " declined " + log["ClaimantName"].ToString() + "’s claim for the " + itemName + ".";
                    details = log["ClaimNumber"].ToString();
                    break;
                case "AskMoreProof":
                    sentence = who + " asked " + log["ClaimantName"].ToString() + " for more proof for the " + itemName + ".";
                    details = log["ClaimNumber"].ToString();
                    break;
                case "ArchiveItem":
                    sentence = who + " moved " + itemName + " to the archive.";
                    details = itemNumber;
                    break;
                case "EditItem":
                    sentence = who + " edited the details of " + itemName + ".";
                    details = itemNumber;
                    break;
                case "ReportLost":
                case "ReportFound":
                    sentence = who + (log["Action"].ToString() == "ReportLost" ? " reported losing " : " reported finding ")
                        + log["ReportItemName"].ToString() + ".";
                    details = log["ReportNumber"].ToString() + " · " + ReportStatusWords(log["ReportType"].ToString(), log["ReportStatus"].ToString());
                    break;
                case "ExpireTicket":
                    sentence = log["Details"].ToString() + ".";
                    details = "";
                    break;
                default:
                    // The other actions already save a sentence like "Reset the password of Ana Lopez"
                    sentence = who + " " + LowerFirst(log["Details"].ToString()) + ".";
                    details = log["ReportNumber"] != DBNull.Value ? log["ReportNumber"].ToString() : itemNumber;
                    break;
            }
        }

        private static string ReportStatusWords(string reportType, string status)
        {
            switch (status)
            {
                case "NotTurnedIn": return "not yet turned in";
                case "TurnedIn": return "turned in";
                case "Matched": return "possible match";
                case "Resolved": return "given back";
                case "Cancelled": return "cancelled";
                default: return reportType == "Lost" ? "still looking" : status;
            }
        }

        private static string LowerFirst(string text)
        {
            if (text.Length < 2 || Char.IsUpper(text[1]))
                return text;
            return Char.ToLower(text[0]) + text.Substring(1);
        }

        private static string ClaimStatusWords(string status)
        {
            switch (status)
            {
                case "Pending": return "waiting for review";
                case "MoreProof": return "waiting for more proof";
                case "OnHold": return "on hold";
                case "Approved": return "approved";
                case "Declined": return "declined";
                case "Returned": return "given back";
                case "Expired": return "ticket expired";
                default: return "withdrawn";
            }
        }

        private static FaIcon EventIcon(string action)
        {
            switch (action)
            {
                case "LogItem": return FaIcon.BoxOpen;
                case "GiveBack":
                case "GiveBackOverride": return FaIcon.HandHoldingHeart;
                case "ApproveClaim": return FaIcon.UserCheck;
                case "SubmitClaim": return FaIcon.FileSignature;
                case "DeclineClaim": return FaIcon.CircleXmark;
                case "AskMoreProof": return FaIcon.Comment;
                case "ArchiveItem": return FaIcon.BoxArchive;
                case "RestoreItem": return FaIcon.BoxOpen;
                case "EditItem": return FaIcon.PenToSquare;
                case "EditReport": return FaIcon.PenToSquare;
                case "ReportLost": return FaIcon.MagnifyingGlass;
                case "ReportFound": return FaIcon.HandHolding;
                case "CancelReport": return FaIcon.Ban;
                case "CreateAccount":
                case "CreateAccounts": return FaIcon.UserPlus;
                case "DeactivateUser": return FaIcon.UserSlash;
                case "ChangeSetting": return FaIcon.Gear;
                default: return FaIcon.ClockRotateLeft;
            }
        }

        private static string Greeting(DateTime now)
        {
            if (now.Hour < 12)
                return "Good morning";
            if (now.Hour < 18)
                return "Good afternoon";
            return "Good evening";
        }

        // "found at the Gym", "found in Room 210", "found in the Lobby"
        private static string FoundAt(string place)
        {
            if (place.StartsWith("Room") || place.StartsWith("Computer Lab"))
                return "in " + place;
            if (place.StartsWith("Lobby") || place.StartsWith("Library"))
                return "in the " + place;
            return "at the " + place;
        }

        private static string LockerText(object value)
        {
            return value == DBNull.Value ? "No locker" : value.ToString();
        }

        // "Ana Lopez" -> "AL"
        private static string Initials(string name)
        {
            string[] parts = name.Replace(".", " ").Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0)
                return "?";
            string initials = parts[0].Substring(0, 1);
            if (parts.Length > 1)
                initials += parts[parts.Length - 1].Substring(0, 1);
            return initials.ToUpper();
        }

        // Rows subscribe to the theme event, so they are disposed instead of only removed
        private static void ClearRows(Control container)
        {
            while (container.Controls.Count > 0)
                container.Controls[0].Dispose();
        }

        private void oldItemRow_ArchiveClicked(object sender, EventArgs e)
        {
            OldItemRow row = (OldItemRow)sender;
            using (ArchiveItemDialog dialog = new ArchiveItemDialog(row.ItemNumber, row.ItemName, row.LockerCode, row.Days))
            {
                if (DialogHost.ShowModal(this, dialog) != DialogResult.OK)
                    return;
            }

            try
            {
                ItemRepository.Archive(row.ItemID, Session.CurrentUser.UserID, "Unclaimed for " + row.Days.ToString() + " days");
                LoadPage();
            }
            catch (SqlException ex)
            {
                ShowError(ex.Message);
            }
        }

        private void txtBoxSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                GoTo("Search", txtBoxSearch.Text.Trim());
            }
        }

        // Blue border while typing, like the other text fields
        private void txtBoxSearch_Enter(object sender, EventArgs e)
        {
            pnlSearch.BorderRole = ColorRole.Pri;
            pnlSearch.BorderWidth = 2F;
        }

        private void txtBoxSearch_Leave(object sender, EventArgs e)
        {
            pnlSearch.BorderRole = ColorRole.Ctl;
            pnlSearch.BorderWidth = 1.5F;
        }

        private void pnlSearch_Click(object sender, EventArgs e)
        {
            txtBoxSearch.Focus();
        }

        // Ctrl+F jumps to the search box
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.F))
            {
                txtBoxSearch.Focus();
                txtBoxSearch.SelectAll();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void pnlReviewTile_Click(object sender, EventArgs e)
        {
            GoTo("ReviewClaims");
        }

        private void pnlAccountTile_Click(object sender, EventArgs e)
        {
            GoTo("Accounts", "create");
        }

        // Each count opens the list of exactly those items or reports
        private void statInOffice_Click(object sender, EventArgs e)
        {
            GoTo("AllItems", AllItemsForm.StatusFilter("InOffice"));
        }

        private void statReady_Click(object sender, EventArgs e)
        {
            GoTo("AllItems", AllItemsForm.StatusFilter("ReadyPickup"));
        }

        private void statReturned_Click(object sender, EventArgs e)
        {
            GoTo("AllItems", AllItemsForm.StatusFilter("Returned"));
        }

        private void statNotTurnedIn_Click(object sender, EventArgs e)
        {
            GoTo("StudentReports", MyReportsForm.NotTurnedInFilter);
        }

        private void btnFullLog_Click(object sender, EventArgs e)
        {
            GoTo("ActivityLog");
        }
    }
}
