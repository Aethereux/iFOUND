using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using iFOUND.Controls;
using iFOUND.Data;
using iFOUND.UI;

namespace iFOUND
{
    public partial class MyTicketsForm : PageForm
    {
        private DataTable claims;
        private DataRow selectedClaim;
        private string officeHours;
        private Bitmap ticketImage;
        private bool showTicket;

        // Designer sizes of the "Where your claim is" column
        private int designProgressWidth;
        private int progressRightMargin;

        public MyTicketsForm()
        {
            InitializeComponent();
            cboStatus.SelectedIndex = 0;
            designProgressWidth = pnlProgress.Width;
            progressRightMargin = ClientSize.Width - pnlProgress.Right;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (designProgressWidth == 0)
                return;
            LayoutProgress();
            lblExpiryDate.Left = lblExpiry1.Right + 4;
            lblExpiry2.Left = lblExpiryDate.Right;
        }

        public override void OnPageShown(object data)
        {
            if (IsDesignMode)
                return;

            LoadClaims();
            string claimNumber = data as string;
            if (claimNumber == null && selectedClaim != null)
                claimNumber = selectedClaim["ClaimNumber"].ToString();
            SelectClaim(claimNumber);
        }

        public override bool ReloadsByItself
        {
            get { return true; }
        }

        public override void RefreshPage()
        {
            if (IsDesignMode || claims == null)
                return;
            OnPageShown(null);
        }

        private void LoadClaims()
        {
            try
            {
                claims = ClaimRepository.GetMyClaims(Session.CurrentUser.UserID);
                Dictionary<string, string> settings = LookupRepository.GetSettings();
                officeHours = settings.ContainsKey("OfficeHours") ? settings["OfficeHours"] : "Mon to Fri, 8:00 AM to 5:00 PM";

                int openClaims = 0;
                foreach (DataRow row in claims.Rows)
                {
                    string status = row["Status"].ToString();
                    if (status == "Pending" || status == "MoreProof" || status == "OnHold" || status == "Approved")
                        openClaims++;
                }
                int maxOpen = LookupRepository.GetSettingInt("MaxOpenClaims", 3);
                lblOpenClaims.Text = "You have " + openClaims.ToString() + " of " + maxOpen.ToString() + " open claims.";
            }
            catch (SqlException ex)
            {
                claims = new DataTable();
                ShowError("Your claims could not be loaded.\n\n" + ex.Message);
            }
            DisplayClaims();
        }

        private void DisplayClaims()
        {
            pnlClaims.SuspendLayout();
            while (pnlClaims.Controls.Count > 0)
                pnlClaims.Controls[0].Dispose();

            string search = txtBoxSearch.Text.Trim().ToLower();
            int y = 0;
            foreach (DataRow row in claims.Rows)
            {
                if (!InFilter(row["Status"].ToString()))
                    continue;
                if (search.Length > 0 && !row["ItemName"].ToString().ToLower().Contains(search)
                    && !row["ClaimNumber"].ToString().ToLower().Contains(search)
                    && !row["TicketNumber"].ToString().ToLower().Contains(search))
                    continue;

                ClaimRowCard card = new ClaimRowCard();
                card.ClaimNumber = row["ClaimNumber"].ToString();
                card.ItemName = row["ItemName"].ToString();
                card.Status = StatusTag.FromClaimStatus(row["Status"].ToString());
                card.Note = ShortNote(row);
                card.Location = new Point(0, y);
                card.Width = pnlClaims.ClientSize.Width;
                card.Click += new EventHandler(card_Click);
                pnlClaims.Controls.Add(card);
                y += card.Height;
            }
            pnlClaims.ResumeLayout();
            lblNoResults.Text = search.Length > 0 ? "No claims match your search." : "No claims with this status.";
            lblNoResults.Visible = pnlClaims.Controls.Count == 0 && claims.Rows.Count > 0;
            pnlClaims.Visible = !lblNoResults.Visible;
        }

        private bool InFilter(string status)
        {
            switch (cboStatus.SelectedIndex)
            {
                case 1:
                    return status == "Pending" || status == "MoreProof" || status == "OnHold";
                case 2:
                    return status == "Approved";
                case 3:
                    return status == "Returned";
                case 4:
                    return status == "Declined" || status == "Expired" || status == "Withdrawn";
                default:
                    return true;
            }
        }

        private void txtBoxSearch_TextChanged(object sender, EventArgs e)
        {
            if (claims == null)
                return;
            DisplayClaims();

            // Keep the open claim if it is still in the list, otherwise open the first one shown
            string claimNumber = selectedClaim == null ? null : selectedClaim["ClaimNumber"].ToString();
            bool listed = false;
            foreach (Control control in pnlClaims.Controls)
            {
                if (((ClaimRowCard)control).ClaimNumber == claimNumber)
                    listed = true;
            }
            if (!listed && pnlClaims.Controls.Count > 0)
                claimNumber = ((ClaimRowCard)pnlClaims.Controls[0]).ClaimNumber;
            SelectClaim(claimNumber);
        }

        private void cboStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtBoxSearch_TextChanged(sender, e);
        }

        private void card_Click(object sender, EventArgs e)
        {
            ClaimRowCard card = (ClaimRowCard)sender;
            SelectClaim(card.ClaimNumber);
        }

        private void SelectClaim(string claimNumber)
        {
            selectedClaim = null;
            foreach (DataRow row in claims.Rows)
            {
                if (row["ClaimNumber"].ToString() == claimNumber)
                    selectedClaim = row;
            }
            if (selectedClaim == null && claims.Rows.Count > 0)
                selectedClaim = claims.Rows[0];

            foreach (Control control in pnlClaims.Controls)
            {
                ClaimRowCard card = (ClaimRowCard)control;
                card.Selected = selectedClaim != null && card.ClaimNumber == selectedClaim["ClaimNumber"].ToString();
            }
            DisplayClaim();
        }

        private void DisplayClaim()
        {
            bool hasClaim = selectedClaim != null;
            lblContext.Visible = hasClaim;
            lblTitle.Visible = hasClaim;
            pnlProgress.Visible = hasClaim;
            emptyClaims.Visible = !hasClaim;
            if (!hasClaim)
            {
                pnlTicket.Visible = false;
                pnlExpiryNote.Visible = false;
                btnSavePdf.Visible = false;
                return;
            }

            DataRow row = selectedClaim;
            string status = row["Status"].ToString();
            lblContext.Text = "Claim " + row["ClaimNumber"].ToString() + " · sent " + DateAndTime(row["DateSubmitted"]);
            lblTitle.Text = row["ItemName"].ToString();

            // Only an approved claim has a ticket the student can still use
            showTicket = status == "Approved" && row["TicketNumber"] != DBNull.Value;
            pnlTicket.Visible = showTicket;
            pnlExpiryNote.Visible = showTicket;
            btnSavePdf.Visible = showTicket;
            LayoutProgress();

            if (showTicket)
            {
                DateTime expiresOn = Convert.ToDateTime(row["ExpiresOn"]);
                lblTicketNumber.Text = row["TicketNumber"].ToString();
                lblTicketItem.Text = row["ItemName"].ToString() + " (" + row["ItemNumber"].ToString() + ")";
                lblTicketFor.Text = Session.CurrentUser.FullName + ", " + Session.CurrentUser.IDNumber;
                lblTicketPickUp.Text = expiresOn.ToString("MMM d, yyyy, h:mm tt");
                lblExpiryDate.Text = expiresOn.ToString("MMM d, h:mm tt");
                lblExpiryDate.Left = lblExpiry1.Right + 4;
                lblExpiry2.Left = lblExpiryDate.Right;
            }

            DisplaySteps(row);
        }

        private void DisplaySteps(DataRow row)
        {
            string status = row["Status"].ToString();
            string pickUp = "Open " + officeHours + ". Bring your school ID.";

            ClaimStepRow sent = NewStep(FaIcon.CircleCheck, ColorRole.OkText, "You sent the claim", DateAndTime(row["DateSubmitted"]));
            ClaimStepRow review;
            ClaimStepRow pickup = NewStep(FaIcon.Circle, ColorRole.Ink2, "Pick it up at the office", pickUp);
            ClaimStepRow returned = NewStep(FaIcon.Circle, ColorRole.Ink2, "Returned", "You sign a release slip and take it home.");
            pickup.IconRegular = true;
            returned.IconRegular = true;

            if (status == "Pending")
            {
                review = NewStep(FaIcon.CircleDot, ColorRole.Link, "The office checks it", "They compare your answers with the item. This takes 1 to 2 school days.");
                review.Current = true;
            }
            else if (status == "MoreProof")
            {
                string asked = OfficeNote(row, false);
                if (asked.Length == 0)
                    asked = "Bring a receipt, a photo or anything else that shows it is yours.";
                else
                    asked = "The office wrote: “" + asked + "”\nBring it to the office with your school ID.";
                review = NewStep(FaIcon.CircleDot, ColorRole.Link, "The office needs more proof", asked);
                review.Current = true;
            }
            else if (status == "OnHold")
            {
                review = NewStep(FaIcon.CircleDot, ColorRole.Link, "Your claim is on hold", "Another claim on this item was approved first. If it isn’t picked up, yours is reviewed next.");
                review.Current = true;
            }
            else if (status == "Declined")
            {
                review = NewStep(FaIcon.CircleXmark, ColorRole.BadTagInk, "The office declined it",
                    DateAndTime(row["DateReviewed"]) + " · " + Sentence(row["DeclineReason"].ToString()) + NoteLine(OfficeNote(row, true)));
            }
            else if (status == "Withdrawn")
            {
                review = NewStep(FaIcon.CircleXmark, ColorRole.Ink2, "You took the claim back", "The item went back on the list.");
            }
            else
            {
                review = NewStep(FaIcon.CircleCheck, ColorRole.OkText, "The office approved it",
                    DateAndTime(row["DateReviewed"]) + NoteLine(OfficeNote(row, true)));
                if (status == "Approved")
                {
                    pickup.StepIcon = FaIcon.CircleDot;
                    pickup.IconRegular = false;
                    pickup.IconRole = ColorRole.Link;
                    pickup.Current = true;
                }
                else if (status == "Expired")
                {
                    pickup.StepIcon = FaIcon.CircleXmark;
                    pickup.IconRegular = false;
                    pickup.IconRole = ColorRole.ExpiredInk;
                    pickup.Title = "Not picked up";
                    pickup.Detail = "The ticket expired " + DateAndTime(row["ExpiresOn"]) + ". The item went back on the list.";
                }
                else if (status == "Returned")
                {
                    pickup.StepIcon = FaIcon.CircleCheck;
                    pickup.IconRegular = false;
                    pickup.IconRole = ColorRole.OkText;
                    pickup.Title = "Picked up at the office";
                    pickup.Detail = DateAndTime(row["DateReleased"]);
                    returned.StepIcon = FaIcon.CircleCheck;
                    returned.IconRegular = false;
                    returned.IconRole = ColorRole.OkText;
                    returned.Detail = "You signed the release slip. It’s yours again.";
                }
            }

            // A declined or withdrawn claim ends at the review step
            ClaimStepRow[] steps;
            if (status == "Declined" || status == "Withdrawn")
            {
                steps = new ClaimStepRow[] { sent, review };
                pickup.Dispose();
                returned.Dispose();
            }
            else
            {
                steps = new ClaimStepRow[] { sent, review, pickup, returned };
            }
            pnlSteps.SuspendLayout();
            while (pnlSteps.Controls.Count > 0)
                pnlSteps.Controls[0].Dispose();
            foreach (ClaimStepRow step in steps)
            {
                // Steps not reached yet are grayed out
                if (step.StepIcon == FaIcon.Circle && step.IconRegular)
                    step.TitleRole = ColorRole.Ink2;
                pnlSteps.Controls.Add(step);
            }
            StackSteps();
            pnlSteps.ResumeLayout();
        }

        // Each step is as wide as the panel, so its height depends on how its text wraps
        private void StackSteps()
        {
            int y = 0;
            foreach (Control step in pnlSteps.Controls)
            {
                step.Width = pnlSteps.ClientSize.Width;
                step.Location = new Point(0, y);
                y += step.Height + 14;
            }
            if (y > 0)
                pnlSteps.Height = y - 14;
            pnlProgress.Height = pnlSteps.Bottom + 17;
        }

        // Next to the ticket, or in its place when there is none
        private void LayoutProgress()
        {
            int columnLeft = pnlTicket.Right + 16;
            pnlProgress.Width = Math.Max(designProgressWidth, ClientSize.Width - progressRightMargin - columnLeft);
            pnlProgress.Left = showTicket ? columnLeft : pnlTicket.Left;
            pnlSteps.Width = pnlProgress.ClientSize.Width - pnlSteps.Left * 2;
            StackSteps();
        }

        private ClaimStepRow NewStep(FaIcon icon, ColorRole iconRole, string title, string detail)
        {
            ClaimStepRow step = new ClaimStepRow();
            step.StepIcon = icon;
            step.IconRole = iconRole;
            step.Title = title;
            step.Detail = detail;
            return step;
        }

        // What the office wrote to the student. sinceReview = true skips messages from before the decision,
        // like an earlier request for more proof.
        private string OfficeNote(DataRow row, bool sinceReview)
        {
            DateTime? since = null;
            if (sinceReview && row["DateReviewed"] != DBNull.Value)
                since = Convert.ToDateTime(row["DateReviewed"]);
            try
            {
                return ClaimRepository.GetOfficeNote(Convert.ToInt32(row["ClaimID"]), Session.CurrentUser.UserID, since);
            }
            catch (SqlException ex)
            {
                ShowError("Could not load the office’s message. " + ex.Message);
                return "";
            }
        }

        private static string NoteLine(string note)
        {
            if (note.Length == 0)
                return "";
            return "\nThe office wrote: “" + note + "”";
        }

        // The short line under the item name in the list
        private string ShortNote(DataRow row)
        {
            string status = row["Status"].ToString();
            switch (status)
            {
                case "Approved":
                    return "Approved " + ShortDate(row["DateReviewed"]) + " · pick up by " + DateAndTime(row["ExpiresOn"]);
                case "Expired":
                    return "Not picked up by " + ShortDate(row["ExpiresOn"]) + ". It went back on the list.";
                case "Declined":
                    return Sentence(row["DeclineReason"].ToString());
                case "Returned":
                    return "Picked up " + ShortDate(row["DateReleased"]);
                case "MoreProof":
                    return "The office asked for more proof.";
                case "OnHold":
                    return "Another claim on this item was approved first.";
                case "Withdrawn":
                    return "You took this claim back.";
                default:
                    return "Sent " + ShortDate(row["DateSubmitted"]) + " · the office is checking it";
            }
        }

        private static string ShortDate(object value)
        {
            if (value == DBNull.Value)
                return "";
            return Convert.ToDateTime(value).ToString("MMM d");
        }

        private static string DateAndTime(object value)
        {
            if (value == DBNull.Value)
                return "";
            return Convert.ToDateTime(value).ToString("MMM d, h:mm tt");
        }

        // Reasons are saved without a period ("Hidden marks didn't match")
        private static string Sentence(string text)
        {
            text = text.Trim().Replace("'", "’");
            if (text.Length > 0 && !text.EndsWith(".") && !text.EndsWith("!") && !text.EndsWith("?"))
                text = text + ".";
            return text;
        }

        private void pnlTicketDivider_Paint(object sender, PaintEventArgs e)
        {
            using (Pen pen = new Pen(Theme.Current.Line, 1.5f))
            {
                pen.DashPattern = new float[] { 2f, 1.33f };
                e.Graphics.DrawLine(pen, 0, 0.75f, pnlTicketDivider.Width, 0.75f);
            }
        }

        private void btnSavePdf_Click(object sender, EventArgs e)
        {
            if (selectedClaim == null)
                return;

            dlgSavePdf.FileName = selectedClaim["TicketNumber"].ToString() + ".pdf";
            if (dlgSavePdf.ShowDialog(this) != DialogResult.OK)
                return;

            // Windows 10 and 11 come with the "Microsoft Print to PDF" printer
            printTicket.PrinterSettings.PrinterName = "Microsoft Print to PDF";
            if (!printTicket.PrinterSettings.IsValid)
            {
                ShowError("This PC has no \"Microsoft Print to PDF\" printer, so the ticket can’t be saved as a PDF.");
                return;
            }
            printTicket.PrinterSettings.PrintToFile = true;
            printTicket.PrinterSettings.PrintFileName = dlgSavePdf.FileName;
            printTicket.DocumentName = selectedClaim["TicketNumber"].ToString();

            ticketImage = new Bitmap(pnlTicket.Width, pnlTicket.Height);
            pnlTicket.DrawToBitmap(ticketImage, new Rectangle(0, 0, pnlTicket.Width, pnlTicket.Height));
            try
            {
                printTicket.Print();
                MessageBox.Show(this, "The ticket was saved to " + dlgSavePdf.FileName + ".", "iFOUND", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowError("The ticket could not be saved.\n\n" + ex.Message);
            }
            finally
            {
                ticketImage.Dispose();
                ticketImage = null;
            }
        }

        private void printTicket_PrintPage(object sender, PrintPageEventArgs e)
        {
            Rectangle area = e.MarginBounds;
            e.Graphics.DrawImage(ticketImage, area.Left, area.Top, ticketImage.Width, ticketImage.Height);
            e.HasMorePages = false;
        }

        private void emptyClaims_ButtonClick(object sender, EventArgs e)
        {
            GoTo("StudentHome");
        }
    }
}
