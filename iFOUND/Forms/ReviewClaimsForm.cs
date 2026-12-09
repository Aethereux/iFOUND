using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using iFOUND.Controls;
using iFOUND.Data;
using iFOUND.UI;

namespace iFOUND
{
    public partial class ReviewClaimsForm : PageForm
    {
        private string show = "Waiting";
        private string selectedNumber = null;
        private DataRow claim = null;
        private DataTable queue = null;
        private DataTable claimsOnItem = null;
        private bool loading = false;
        private bool footerHasButtons = true;

        public ReviewClaimsForm()
        {
            InitializeComponent();
            txtBoxMessage.TextBox.ScrollBars = ScrollBars.None;
            pnlQueueClip.MouseWheel += new MouseEventHandler(pnlQueueClip_MouseWheel);
        }

        // data = a claim number like CL-2026-0036 to open that claim
        public override void OnPageShown(object data)
        {
            if (IsDesignMode)
                return;

            lblContext.Text = Session.IsAdmin ? "Admin · Claims" : "Front desk · Claims";

            string claimNumber = data as string;
            string goTo = "Waiting";
            if (!string.IsNullOrEmpty(claimNumber))
            {
                string status = ClaimRepository.GetClaimStatus(claimNumber);
                if (status == "Approved" || status == "Returned" || status == "Expired")
                    goTo = "Approved";
                else if (status == "Declined")
                    goTo = "Declined";
            }

            loading = true;
            txtBoxSearch.Text = "";
            show = goTo;
            chipWaiting.Selected = goTo == "Waiting";
            chipApproved.Selected = goTo == "Approved";
            chipDeclined.Selected = goTo == "Declined";
            loading = false;

            LoadQueue(claimNumber);
        }

        public override void RefreshPage()
        {
            if (IsDesignMode)
                return;
            try
            {
                LoadQueue(selectedNumber);
            }
            catch (SqlException ex)
            {
                ShowError(ex.Message);
            }
        }

        private void LoadQueue(string selectNumber)
        {
            DataTable waiting = ClaimRepository.GetWaitingClaims();
            DataTable claims = show == "Waiting" ? waiting : ClaimRepository.GetReviewedClaims(show);

            chipWaiting.CountText = waiting.Rows.Count.ToString();

            // "5 claims on 4 items": some items have more than one claim
            List<int> items = new List<int>();
            foreach (DataRow row in waiting.Rows)
            {
                int itemID = Convert.ToInt32(row["ItemID"]);
                if (!items.Contains(itemID))
                    items.Add(itemID);
            }
            lblQueueFooter.Text = waiting.Rows.Count.ToString() + (waiting.Rows.Count == 1 ? " claim on " : " claims on ")
                + items.Count.ToString() + (items.Count == 1 ? " item" : " items");

            if (show == "Waiting")
                lblHint.Text = "Oldest first. Yellow means waiting more than a day.";
            else
                lblHint.Text = "Newest decision first.";

            queue = claims;
            ShowQueue(selectNumber);
        }

        private void ShowQueue(string selectNumber)
        {
            DataTable claims = MatchingClaims();
            DisplayQueue(claims);

            if (claims.Rows.Count == 0)
            {
                ShowEmpty();
                return;
            }

            string number = claims.Rows[0]["ClaimNumber"].ToString();
            foreach (DataRow row in claims.Rows)
            {
                if (row["ClaimNumber"].ToString() == selectNumber)
                    number = selectNumber;
            }
            SelectClaim(number);
        }

        // Filters the loaded list in memory, so typing does not ask the database again
        private DataTable MatchingClaims()
        {
            string text = txtBoxSearch.Text.Trim().ToLower();
            if (text.Length == 0)
                return queue;

            DataTable matches = queue.Clone();
            foreach (DataRow row in queue.Rows)
            {
                string words = row["ClaimantName"].ToString() + " " + row["ItemName"].ToString() + " "
                    + row["ItemNumber"].ToString() + " " + row["ClaimNumber"].ToString();
                if (words.ToLower().Contains(text))
                    matches.ImportRow(row);
            }
            return matches;
        }

        private void DisplayQueue(DataTable claims)
        {
            pnlQueueList.SuspendLayout();
            while (pnlQueueList.Controls.Count > 0)
            {
                Control old = pnlQueueList.Controls[0];
                pnlQueueList.Controls.Remove(old);
                old.Dispose();
            }

            int y = 0;
            foreach (DataRow row in claims.Rows)
            {
                DateTime sent = Convert.ToDateTime(row["DateSubmitted"]);
                int days = (AppClock.Today - sent.Date).Days;
                string name = row["ClaimantName"].ToString();

                ClaimQueueRow item = new ClaimQueueRow();
                item.Location = new System.Drawing.Point(0, y);
                item.Width = pnlQueueClip.Width;
                item.ShowClaim(row["ClaimNumber"].ToString(), InitialsOf(name), name,
                    row["ItemNumber"].ToString() + " · " + row["ItemName"].ToString(),
                    AgeText(sent), show == "Waiting" && days > 1,
                    Convert.ToInt32(row["OtherClaimsOnItem"]) + 1);
                item.Click += new EventHandler(queueRow_Click);
                pnlQueueList.Controls.Add(item);
                y += item.Height;
            }
            pnlQueueList.Height = Math.Max(pnlQueueClip.Height, y);
            ScrollQueue(0);
            pnlQueueList.ResumeLayout();
        }

        // Counted in calendar days like the design: sent yesterday afternoon = "1 day"
        private string AgeText(DateTime sent)
        {
            int days = (AppClock.Today - sent.Date).Days;
            if (days == 1)
                return "1 day";
            if (days > 1)
                return days.ToString() + " days";

            int hours = (int)Math.Round((AppClock.Now - sent).TotalHours);
            if (hours < 1)
                return "Just now";
            return hours == 1 ? "1 hr" : hours.ToString() + " hrs";
        }

        private static string InitialsOf(string name)
        {
            string[] parts = name.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0)
                return "";
            string initials = parts[0].Substring(0, 1);
            if (parts.Length > 1)
                initials += parts[parts.Length - 1].Substring(0, 1);
            return initials.ToUpper();
        }

        private void SelectClaim(string claimNumber)
        {
            claim = ClaimRepository.GetClaimDetail(claimNumber);
            if (claim == null)
            {
                ShowEmpty();
                return;
            }
            selectedNumber = claimNumber;

            foreach (Control c in pnlQueueList.Controls)
            {
                ClaimQueueRow row = c as ClaimQueueRow;
                if (row != null)
                    row.Selected = row.ClaimNumber == claimNumber;
            }

            emptyClaims.Visible = false;
            pnlDetail.Visible = true;
            DisplayClaim();
        }

        private void DisplayClaim()
        {
            string status = claim["Status"].ToString();
            string name = claim["ClaimantName"].ToString();
            string itemName = claim["ItemName"].ToString();
            DateTime sent = Convert.ToDateTime(claim["DateSubmitted"]);
            bool isOpen = status == "Pending" || status == "MoreProof";

            lblClaimContext.Text = "Claim " + claim["ClaimNumber"].ToString() + " · sent " + sent.ToString("MMM d, h:mm tt");
            // The database has no gender, so the title says "theirs" like the banner
            lblClaimTitle.Text = name + " says the " + itemName + " is theirs";
            tagClaimStatus.Status = StatusTag.FromClaimStatus(status);
            tagClaimStatus.Left = pnlDetail.Width - 24 - tagClaimStatus.Width;

            claimsOnItem = ClaimRepository.GetOpenClaimsOnItem(Convert.ToInt32(claim["ItemID"]));
            bool showBanner = isOpen && claimsOnItem.Rows.Count > 1;
            pnlBanner.Visible = showBanner;
            if (showBanner)
                lblBanner.Text = claimsOnItem.Rows.Count.ToString() + " people say this item is theirs: "
                    + NameList(claimsOnItem) + ". Compare " + (claimsOnItem.Rows.Count == 2 ? "both" : "them") + " before approving.";

            string course = claim["CourseOrDept"] == DBNull.Value ? "" : " · " + claim["CourseOrDept"].ToString();
            lblStudent.Text = name + course;
            lblStudentNo.Text = claim["ClaimantIDNumber"].ToString();
            lblPhone.Text = claim["ContactNumber"] == DBNull.Value ? "Not given" : claim["ContactNumber"].ToString();
            lblHow.Text = "“" + claim["OwnerDetails"].ToString() + "”";

            lblItemValue.Text = claim["ItemNumber"].ToString() + " · " + itemName;
            if (claim["LockerCode"] == DBNull.Value)
                lblKeptIn.Text = "Not in a locker";
            else
                lblKeptIn.Text = claim["LockerType"].ToString() + " " + claim["LockerCode"].ToString();
            lblFoundAt.Text = claim["FoundAt"].ToString() + ", " + Convert.ToDateTime(claim["DateFound"]).ToString("MMM d, h:mm tt");
            lblHidden.Text = claim["HiddenDetails"] == DBNull.Value ? "None recorded" : claim["HiddenDetails"].ToString();

            // A reviewed claim shows what the reviewer ticked. A new one starts with the place
            // ticked when the student lost it where it was found.
            chkMarks.Checked = claim["MarksMatch"] != DBNull.Value && Convert.ToBoolean(claim["MarksMatch"]);
            if (claim["PlaceDateOk"] != DBNull.Value)
                chkPlace.Checked = Convert.ToBoolean(claim["PlaceDateOk"]);
            else
                chkPlace.Checked = claim["LostLocationID"] != DBNull.Value
                    && Convert.ToInt32(claim["LostLocationID"]) == Convert.ToInt32(claim["FoundLocationID"]);
            chkDescription.Checked = claim["DescriptionOk"] != DBNull.Value && Convert.ToBoolean(claim["DescriptionOk"]);
            chkSchoolID.Checked = claim["IDChecked"] != DBNull.Value && Convert.ToBoolean(claim["IDChecked"]);

            bool marksFailed = claim["MarksMatch"] != DBNull.Value && !Convert.ToBoolean(claim["MarksMatch"]);
            icoMarksNote.Visible = marksFailed;
            lblMarksNote.Visible = marksFailed;
            lblMarksNote.Text = "Doesn’t match the hidden marks.";
            chkMarks.Enabled = isOpen;
            chkPlace.Enabled = isOpen;
            chkDescription.Enabled = isOpen;
            chkSchoolID.Enabled = isOpen;

            txtBoxMessage.Text = "";
            txtBoxMessage.ReadOnly = !isOpen;

            btnDecline.Visible = isOpen;
            btnAskProof.Visible = isOpen;
            btnApprove.Visible = isOpen;
            if (isOpen)
                lblFooterHint.Text = "Approving gives the student a claim ticket. Other claims on this item go on hold.";
            else if (status == "Declined")
                lblFooterHint.Text = "Declined. Reason: " + claim["DeclineReason"].ToString();
            else
                lblFooterHint.Text = "This claim was approved.";
            footerHasButtons = isOpen;
            LayoutFooter();

            LayoutDetail(showBanner, marksFailed);
        }

        // The three buttons stay together on the right; the hint takes the space before them
        private void LayoutFooter()
        {
            btnApprove.Left = pnlFooterLine.Right - btnApprove.Width;
            btnDecline.Left = btnApprove.Left - 10 - btnDecline.Width;
            btnAskProof.Left = btnDecline.Left - 10 - btnAskProof.Width;
            if (footerHasButtons)
                lblFooterHint.Width = btnAskProof.Left - 10 - lblFooterHint.Left;
            else
                lblFooterHint.Width = pnlFooterLine.Width;
        }

        // The three filter chips share the width of the search box
        private void LayoutChips()
        {
            int gap = 6;
            int width = (txtBoxSearch.Width - 2 * gap) / 3;
            chipWaiting.SetBounds(txtBoxSearch.Left, chipWaiting.Top, width, chipWaiting.Height);
            chipApproved.SetBounds(chipWaiting.Right + gap, chipApproved.Top, txtBoxSearch.Width - 2 * width - 2 * gap, chipApproved.Height);
            chipDeclined.SetBounds(chipApproved.Right + gap, chipDeclined.Top, width, chipDeclined.Height);
        }

        private void ReviewClaimsForm_Resize(object sender, EventArgs e)
        {
            LayoutChips();
            LayoutFooter();
            tagClaimStatus.Left = pnlDetail.Width - 24 - tagClaimStatus.Width;

            // The list stays as tall as its rows, so the ones below the clip can still be scrolled to
            int rowsBottom = 0;
            foreach (Control row in pnlQueueList.Controls)
                rowsBottom = Math.Max(rowsBottom, row.Bottom);
            pnlQueueList.Height = Math.Max(pnlQueueClip.Height, rowsBottom);
            ScrollQueue(0);
        }

        // Without the yellow banner the cards move up into its place, and without the
        // red marks note the checks below it move up. The message box ends with the checks.
        private void LayoutDetail(bool showBanner, bool marksFailed)
        {
            int top = showBanner ? 148 : 82;
            pnlStudent.Top = top;
            pnlOnFile.Top = top;
            grpChecks.Top = top + 207;
            lblMessage.Top = top + 206;
            txtBoxMessage.Top = top + 231;

            int checkTop = marksFailed ? 98 : 58;
            chkPlace.Top = checkTop;
            chkDescription.Top = checkTop + 30;
            chkSchoolID.Top = checkTop + 60;
            grpChecks.Height = chkSchoolID.Bottom + 14;
            txtBoxMessage.Height = grpChecks.Bottom - txtBoxMessage.Top;
        }

        private static string NameList(DataTable claims)
        {
            string names = "";
            for (int i = 0; i < claims.Rows.Count; i++)
            {
                if (i > 0)
                    names += i == claims.Rows.Count - 1 ? " and " : ", ";
                names += claims.Rows[i]["ClaimantName"].ToString();
            }
            return names;
        }

        private void ShowEmpty()
        {
            claim = null;
            selectedNumber = null;
            pnlDetail.Visible = false;
            if (queue != null && queue.Rows.Count > 0 && txtBoxSearch.Text.Trim().Length > 0)
            {
                emptyClaims.Icon = FaIcon.MagnifyingGlass;
                emptyClaims.IconRole = ColorRole.Ink2;
                emptyClaims.Title = "No matching claims";
                emptyClaims.Message = "No claim here matches your search. Try another name or item, or clear the search.";
            }
            else if (show == "Waiting")
            {
                emptyClaims.Icon = FaIcon.CircleCheck;
                emptyClaims.IconRole = ColorRole.Ok;
                emptyClaims.Title = "All caught up";
                emptyClaims.Message = "No claims are waiting for review. New claims will show up here.";
            }
            else
            {
                emptyClaims.Icon = FaIcon.FolderOpen;
                emptyClaims.IconRole = ColorRole.Ink2;
                emptyClaims.Title = show == "Approved" ? "No approved claims" : "No declined claims";
                emptyClaims.Message = "Claims show up here after someone reviews them.";
            }
            emptyClaims.Visible = true;
        }

        // The queue has no scroll bar in the design, so the mouse wheel moves it inside pnlQueueClip
        private void pnlQueueClip_MouseWheel(object sender, MouseEventArgs e)
        {
            ScrollQueue(e.Delta * 62 / 120);
        }

        private void ScrollQueue(int by)
        {
            int lowest = Math.Min(0, pnlQueueClip.Height - pnlQueueList.Height);
            pnlQueueList.Top = Math.Max(lowest, Math.Min(0, pnlQueueList.Top + by));
        }

        private void queueRow_Click(object sender, EventArgs e)
        {
            ClaimQueueRow row = (ClaimQueueRow)sender;
            try
            {
                SelectClaim(row.ClaimNumber);
            }
            catch (SqlException ex)
            {
                ShowError(ex.Message);
            }
        }

        private void chipShow_SelectedChanged(object sender, EventArgs e)
        {
            Chip chip = (Chip)sender;
            if (loading || !chip.Selected)
                return;

            if (chip == chipApproved)
                show = "Approved";
            else if (chip == chipDeclined)
                show = "Declined";
            else
                show = "Waiting";

            try
            {
                LoadQueue(null);
            }
            catch (SqlException ex)
            {
                ShowError(ex.Message);
            }
        }

        private void txtBoxSearch_TextChanged(object sender, EventArgs e)
        {
            if (loading || queue == null)
                return;
            try
            {
                ShowQueue(selectedNumber);
            }
            catch (SqlException ex)
            {
                ShowError(ex.Message);
            }
        }

        // Jumps to the next person who claims the same item
        private void btnCompare_Click(object sender, EventArgs e)
        {
            if (claimsOnItem == null || claimsOnItem.Rows.Count < 2)
                return;

            int index = 0;
            for (int i = 0; i < claimsOnItem.Rows.Count; i++)
            {
                if (claimsOnItem.Rows[i]["ClaimNumber"].ToString() == selectedNumber)
                    index = i;
            }
            string next = claimsOnItem.Rows[(index + 1) % claimsOnItem.Rows.Count]["ClaimNumber"].ToString();
            try
            {
                SelectClaim(next);
            }
            catch (SqlException ex)
            {
                ShowError(ex.Message);
            }
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            if (claim == null)
                return;
            try
            {
                if (!chkMarks.Checked || !chkPlace.Checked || !chkDescription.Checked || !chkSchoolID.Checked)
                    throw new InvalidInputException("Check all four boxes before approving.");

                int claimID = Convert.ToInt32(claim["ClaimID"]);
                string ticket = ClaimRepository.ApproveClaim(claimID, Session.CurrentUser.UserID, chkMarks.Checked, chkPlace.Checked,
                    chkDescription.Checked, chkSchoolID.Checked);

                string note = txtBoxMessage.Text.Trim();
                if (note.Length > 0)
                    ClaimRepository.AddMessage(claimID, Session.CurrentUser.UserID, note);

                MessageBox.Show(this, "Claim approved. " + claim["ClaimantName"].ToString() + "’s claim ticket is " + ticket + ".",
                    "iFOUND", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadQueue(null);
                UpdateRailBadges();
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

        private void btnDecline_Click(object sender, EventArgs e)
        {
            if (claim == null)
                return;

            using (DeclineClaimDialog dialog = new DeclineClaimDialog(claim["ClaimNumber"].ToString(), claim["ItemName"].ToString(),
                claim["ItemNumber"].ToString(), claim["ClaimantName"].ToString()))
            {
                if (DialogHost.ShowModal(this, dialog) != DialogResult.OK)
                    return;

                try
                {
                    int claimID = Convert.ToInt32(claim["ClaimID"]);
                    ClaimRepository.DeclineClaim(claimID, Session.CurrentUser.UserID, dialog.Reason, chkMarks.Checked, chkPlace.Checked,
                        chkDescription.Checked, chkSchoolID.Checked);
                    if (!string.IsNullOrEmpty(dialog.Note))
                        ClaimRepository.AddMessage(claimID, Session.CurrentUser.UserID, dialog.Note);
                    LoadQueue(null);
                    UpdateRailBadges();
                }
                catch (SqlException ex)
                {
                    ShowError(ex.Message);
                }
            }
        }

        private void txtBoxMessage_TextChanged(object sender, EventArgs e)
        {
            txtBoxMessage.HasError = false;
        }

        private void btnAskProof_Click(object sender, EventArgs e)
        {
            if (claim == null)
                return;
            try
            {
                string message = txtBoxMessage.Text.Trim();
                if (message.Length == 0)
                {
                    txtBoxMessage.HasError = true;
                    throw new InvalidInputException("Write what proof the student should send in the message box.");
                }
                txtBoxMessage.HasError = false;

                ClaimRepository.AskMoreProof(Convert.ToInt32(claim["ClaimID"]), Session.CurrentUser.UserID, message);
                MessageBox.Show(this, "Your message was sent to " + claim["ClaimantName"].ToString() + ".",
                    "iFOUND", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadQueue(selectedNumber);
                UpdateRailBadges();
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
    }
}
