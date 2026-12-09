using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using iFOUND.Controls;
using iFOUND.Data;
using iFOUND.UI;

namespace iFOUND
{
    public partial class DeskHomeForm : PageForm
    {
        private const int CellGap = 12;

        // Designer places used when the page is wider or taller than it was drawn
        private readonly int designHeight;
        private readonly int listsHeight;
        private readonly int listHeight;
        private readonly int todayTop;
        private readonly int claimsArrowGap;
        private readonly int logTitleTop;
        private readonly int logTextTop;

        public DeskHomeForm()
        {
            InitializeComponent();
            designHeight = ClientSize.Height;
            listsHeight = pnlPickups.Height;
            listHeight = pnlPickupList.Height;
            todayTop = pnlToday.Top;
            claimsArrowGap = iconClaimsArrow.Left - lblClaimsCaption.Right;
            logTitleTop = lblLogTitle.Top;
            logTextTop = lblLogText.Top;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            // PageForm sets its size before InitializeComponent makes the controls
            if (pnlTodayList == null)
                return;

            // A taller window shows more pickups and reports; Today stays at the bottom
            int extraHeight = Math.Max(ClientSize.Height - designHeight, 0);
            pnlPickups.Height = listsHeight + extraHeight;
            pnlReports.Height = listsHeight + extraHeight;
            pnlPickupList.Height = listHeight + extraHeight;
            pnlReportList.Height = listHeight + extraHeight;
            pnlToday.Top = todayTop + extraHeight;

            iconClaimsArrow.Left = lblClaimsCaption.Right + claimsArrowGap;

            // On a wide tile the text fits on one line, so the title lines up with the Give back tile
            int textWidth = Painter.MeasureText(lblLogText.Text, lblLogText.Font, Size.Empty, TextFormatFlags.NoPadding).Width;
            bool oneLine = textWidth < lblLogText.Width;
            lblLogTitle.Top = oneLine ? lblGiveTitle.Top : logTitleTop;
            lblLogText.Top = oneLine ? lblGiveText.Top : logTextTop;

            LayoutToday();
        }

        public override void OnPageShown(object data)
        {
            if (IsDesignMode)
                return;
            lblContext.Text = "Front desk · " + Session.CurrentUser.FullName + " on duty";
            LoadDesk();
        }

        public override bool ReloadsByItself
        {
            get { return true; }
        }

        public override void RefreshPage()
        {
            LoadDesk();
        }

        private void LoadDesk()
        {
            try
            {
                DataRow counts = ItemRepository.GetDeskCounts();
                lblOfficeCount.Text = counts["InOffice"].ToString();
                lblClaimsCount.Text = counts["WaitingClaims"].ToString();
                lblReportsCount.Text = counts["NotTurnedInReports"].ToString();

                DataTable pickups = ClaimRepository.GetOwnersComingToPickUp();
                lblPickupsCount.Text = pickups.Rows.Count.ToString();
                DisplayPickups(pickups);
                DisplayReports(ReportRepository.GetReportsToReceive());
                DisplayToday(ActivityRepository.GetTodayAtDesk(AppClock.Today, 4));
            }
            catch (SqlException ex)
            {
                ShowError("The front desk numbers could not be loaded.\n\n" + ex.Message);
            }
        }

        private void DisplayPickups(DataTable table)
        {
            ClearRows(pnlPickupList);
            emptyPickups.Visible = table.Rows.Count == 0;

            int y = 0;
            for (int i = 0; i < table.Rows.Count; i++)
            {
                DataRow row = table.Rows[i];
                string locker = row["LockerCode"] == DBNull.Value ? "No locker" : row["LockerCode"].ToString();
                string details = row["ItemName"].ToString() + " · " + locker + " · " + row["TicketNumber"].ToString() +
                    " · by " + Convert.ToDateTime(row["ExpiresOn"]).ToString("MMM d");

                PickupRowCard card = new PickupRowCard();
                card.TicketNumber = row["TicketNumber"].ToString();
                card.SetPickup(row["OwnerName"].ToString(), details);
                card.ShowDivider = i < table.Rows.Count - 1;
                card.Location = new System.Drawing.Point(0, y);
                card.Width = pnlPickupList.Width;
                card.GiveBackClicked += pickupCard_GiveBackClicked;
                pnlPickupList.Controls.Add(card);
                y += card.Height;
            }
        }

        private void DisplayReports(DataTable table)
        {
            ClearRows(pnlReportList);
            emptyReports.Visible = table.Rows.Count == 0;

            int y = 0;
            for (int i = 0; i < table.Rows.Count; i++)
            {
                DataRow row = table.Rows[i];
                string details = "Found by " + row["ReportedByName"].ToString() + " · " + row["LocationName"].ToString() +
                    " · " + ShortWhen(Convert.ToDateTime(row["EventDate"]));

                ReceiveRowCard card = new ReceiveRowCard();
                card.ReportNumber = row["ReportNumber"].ToString();
                card.SetReport(row["ItemName"].ToString(), details);
                card.ShowDivider = i < table.Rows.Count - 1;
                card.Location = new System.Drawing.Point(0, y);
                card.Width = pnlReportList.Width;
                card.ReceiveClicked += receiveCard_ReceiveClicked;
                pnlReportList.Controls.Add(card);
                y += card.Height;
            }
        }

        private void DisplayToday(DataTable table)
        {
            ClearRows(pnlTodayList);
            lblNoActivity.Visible = table.Rows.Count == 0;

            for (int i = 0; i < table.Rows.Count; i++)
            {
                DataRow row = table.Rows[i];
                DeskActivityCell cell = new DeskActivityCell();
                cell.ShowDivider = i > 0;
                cell.SetActivity(Convert.ToDateTime(row["LogDate"]).ToString("h:mm tt"), ActivityText(row));
                pnlTodayList.Controls.Add(cell);
            }
            LayoutToday();
        }

        // Four columns share the width of the list
        private void LayoutToday()
        {
            double step = (pnlTodayList.Width + CellGap) / 4.0;
            int column = 0;
            foreach (Control control in pnlTodayList.Controls)
            {
                if (!(control is DeskActivityCell))
                    continue;
                int left = (int)Math.Round(column * step);
                int right = (int)Math.Round((column + 1) * step) - CellGap;
                control.SetBounds(left, 0, right - left, control.Height);
                column++;
            }
        }

        // Removes the rows added last time but keeps the empty-state controls from the designer
        private void ClearRows(Control container)
        {
            for (int i = container.Controls.Count - 1; i >= 0; i--)
            {
                Control control = container.Controls[i];
                if (control is PickupRowCard || control is ReceiveRowCard || control is DeskActivityCell)
                {
                    container.Controls.RemoveAt(i);
                    control.Dispose();
                }
            }
        }

        // "Logged Silver house keys ... - slip RS-..." by M. Santos -> "You logged Silver house keys ..."
        private string ActivityText(DataRow row)
        {
            string details = row["Details"].ToString();
            int extra = details.IndexOf(" - ");
            if (extra > 0)
                details = details.Substring(0, extra);
            details = Regex.Replace(details, @" \(CL-\d{4}-\d{4}\)", "");
            details = details.Replace("'", "’");

            string who;
            if (row["UserID"] == DBNull.Value)
                who = "iFOUND";
            else if (Convert.ToInt32(row["UserID"]) == Session.CurrentUser.UserID)
                who = "You";
            else
                who = row["FullName"].ToString();

            return who + " " + details.Substring(0, 1).ToLower() + details.Substring(1);
        }

        private string ShortWhen(DateTime when)
        {
            if (when.Date == AppClock.Today)
                return "today " + when.ToString("h:mm tt");
            return when.ToString("MMM d");
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F2)
            {
                GoTo("LogItem");
                return true;
            }
            if (keyData == Keys.F3)
            {
                GoTo("GiveBack");
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void pickupCard_GiveBackClicked(object sender, EventArgs e)
        {
            PickupRowCard card = (PickupRowCard)sender;
            GoTo("GiveBack", card.TicketNumber);
        }

        private void receiveCard_ReceiveClicked(object sender, EventArgs e)
        {
            ReceiveRowCard card = (ReceiveRowCard)sender;
            GoTo("LogItem", card.ReportNumber);
        }

        private void pnlLogTile_Click(object sender, EventArgs e)
        {
            GoTo("LogItem");
        }

        private void pnlGiveTile_Click(object sender, EventArgs e)
        {
            GoTo("GiveBack");
        }

        private void pnlCountOffice_Click(object sender, EventArgs e)
        {
            GoTo("AllItems");
        }

        private void pnlCountClaims_Click(object sender, EventArgs e)
        {
            GoTo("ReviewClaims");
        }

        // The list here shows the oldest three; the count opens all of them
        private void pnlCountReports_Click(object sender, EventArgs e)
        {
            GoTo("StudentReports", MyReportsForm.NotTurnedInFilter);
        }

        private void btnMyActivity_Click(object sender, EventArgs e)
        {
            GoTo("ActivityLog");
        }
    }
}
