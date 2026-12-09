using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using iFOUND.Controls;
using iFOUND.Data;
using iFOUND.UI;

namespace iFOUND
{
    public partial class StudentHomeForm : PageForm
    {
        private const int CardGap = 12;
        private const int CardHeight = 203;

        private string ticketClaimNumber = "";
        private string matchReportNumber = "";
        private string reportNoticeNumber = "";
        private string category = "";
        private bool loading = true;

        public StudentHomeForm()
        {
            InitializeComponent();
            cboSort.SelectedIndex = 0;
        }

        public override void OnPageShown(object data)
        {
            if (IsDesignMode)
                return;
            Theme.ApplyScrollBars(this);
            // GoTo("StudentHome", "umbrella") opens the feed already searched
            string search = data as string;
            if (search != null)
                txtBoxSearch.Text = search;
            loading = false;
            RefreshPage();
        }

        public override bool ReloadsByItself
        {
            get { return true; }
        }

        public override bool LaysOutOwnWidth
        {
            get { return true; }
        }

        public override void RefreshPage()
        {
            User user = Session.CurrentUser;
            lblContext.Text = AppClock.Today.ToString("dddd, MMM d") + " · " + user.FullName + ", " + user.CourseOrDept;
            lblTitle.Text = "Hi, " + user.FirstName;

            // Reloading must not throw the student back to the top of the feed
            Point scrolled = AutoScrollPosition;
            try
            {
                LayoutWidth();
                DisplayNotices();
                DisplayItems();
            }
            catch (SqlException ex)
            {
                ShowError("The found items could not be loaded.\n\n" + ex.Message);
            }
            AutoScrollPosition = new Point(-scrolled.X, -scrolled.Y);
        }

        // The design is 1222px wide at 1366 x 768. A bigger or maximized window gets wider
        // notices and more card columns instead of an empty strip on the right.
        private int ContentWidth()
        {
            return Math.Max(1222, ClientSize.Width - 48);
        }

        private int Columns()
        {
            return Math.Max(4, (pnlItems.Width + CardGap) / (290 + CardGap));
        }

        protected override void OnClientSizeChanged(EventArgs e)
        {
            base.OnClientSizeChanged(e);
            if (loading || IsDesignMode || pnlBody.Width == ContentWidth())
                return;
            LayoutWidth();
            LayoutCards();
        }

        private void LayoutWidth()
        {
            int width = ContentWidth();
            foreach (Control notice in new Control[] { pnlTicket, pnlMatch, pnlReport, pnlBody, pnlItems })
                notice.Width = width;

            LayoutNotice(lblTicket, lnkTicket, icoTicketArrow, 12);
            LayoutNotice(lblMatch, lnkMatch, icoMatchArrow, 17);
            LayoutNotice(lblReport, lnkReport, icoReportArrow, 17);

            int half = (width - 12) / 2;
            pnlLostTile.Width = half;
            pnlFoundTile.SetBounds(half + 12, pnlFoundTile.Top, width - half - 12, pnlFoundTile.Height);
            icoLostArrow.Left = pnlLostTile.Width - 30;
            icoFoundArrow.Left = pnlFoundTile.Width - 30;
            emptyItems.Left = (width - emptyItems.Width) / 2;
        }

        // The link and arrow stay at the right end of the notice; the text takes the rest
        private static void LayoutNotice(Control text, Control link, Control arrow, int gap)
        {
            arrow.Left = arrow.Parent.Width - 25;
            link.Left = arrow.Left - 9 - link.Width;
            text.Width = link.Left - gap - text.Left;
        }

        private void DisplayNotices()
        {
            int userID = Session.CurrentUser.UserID;

            DataRow ticket = ClaimRepository.GetPickupNotice(userID);
            pnlTicket.Visible = ticket != null;
            if (ticket != null)
            {
                ticketClaimNumber = ticket["ClaimNumber"].ToString();
                DateTime expires = Convert.ToDateTime(ticket["ExpiresOn"]);
                lblTicket.Text = "**Good news: your claim for the " + ticket["ItemName"] + " was approved.** Pick it up by " +
                    expires.ToString("MMM d, h:mm tt") + ". Bring your school ID.";
            }

            DataRow match = ReportRepository.GetMatchNotice(userID);
            pnlMatch.Visible = match != null;
            if (match != null)
            {
                matchReportNumber = match["ReportNumber"].ToString();
                string found = match["PublicDescription"] == DBNull.Value ? match["ItemName"].ToString() : match["PublicDescription"].ToString();
                found = LowerFirst(FirstPart(found));
                lblMatch.Text = "**Possible match for your lost " + LowerFirst(FirstPart(match["ReportItemName"].ToString())) + "** — " +
                    (StartsWithVowel(found) ? "an " : "a ") + found + " was turned in at the " + match["FoundAt"] + ".";
            }

            // A report the student just sent shows here, so they see the office got it
            DataRow report = ReportRepository.GetReportNotice(userID);
            pnlReport.Visible = report != null;
            if (report != null)
            {
                reportNoticeNumber = report["ReportNumber"].ToString();
                string name = LowerFirst(FirstPart(report["ItemName"].ToString()));
                int open = Convert.ToInt32(report["OpenCount"]);
                if (report["Status"].ToString() == "NotTurnedIn")
                {
                    icoReport.Icon = FaIcon.BoxOpen;
                    lblReport.Text = "**Please bring the " + name + " to the Lost & Found Office.** Your report " + reportNoticeNumber
                        + " was sent. The office puts it in a locker when you hand it in.";
                }
                else
                {
                    icoReport.Icon = FaIcon.MagnifyingGlass;
                    lblReport.Text = "**The office is looking for your " + name + "** (" + reportNoticeNumber
                        + "). If something like it is turned in, you’ll see it here.";
                }
                lnkReport.Text = open > 1 ? "My reports (" + open.ToString() + ")" : "My reports";
                LayoutNotice(lblReport, lnkReport, icoReportArrow, 17);
            }

            // The notices that are hidden give their space to the rest of the page
            int y = pnlTicket.Top;
            if (pnlTicket.Visible)
                y = pnlTicket.Bottom + 8;
            pnlMatch.Top = y;
            if (pnlMatch.Visible)
                y = pnlMatch.Bottom + 8;
            pnlReport.Top = y;
            if (pnlReport.Visible)
                y = pnlReport.Bottom + 8;
            pnlBody.Top = y == pnlTicket.Top ? y : y + 6;
        }

        private void DisplayItems()
        {
            DataTable items = ItemRepository.GetPublicItems(txtBoxSearch.Text, category);
            DataView view = items.DefaultView;
            if (cboSort.SelectedIndex == 1)
                view.Sort = "DateFound ASC, ItemNumber ASC";
            else if (cboSort.SelectedIndex == 2)
                view.Sort = "ItemName ASC";
            else
                view.Sort = "DateFound DESC, ItemNumber DESC";
            items = view.ToTable();

            for (int i = pnlItems.Controls.Count - 1; i >= 0; i--)
            {
                if (pnlItems.Controls[i] is ItemCard)
                    pnlItems.Controls[i].Dispose();
            }
            pnlItems.Controls.Clear();

            for (int i = 0; i < items.Rows.Count; i++)
            {
                DataRow row = items.Rows[i];
                ItemCard card = new ItemCard();
                card.ShowItem(row["ItemNumber"].ToString(), row["ItemName"].ToString(), row["CategoryName"].ToString(),
                    row["FoundAt"].ToString(), Convert.ToDateTime(row["DateFound"]), row["Status"].ToString());
                card.ClaimClicked += card_ClaimClicked;
                pnlItems.Controls.Add(card);
            }

            if (items.Rows.Count == 0)
            {
                if (txtBoxSearch.Text.Trim().Length > 0 || category.Length > 0)
                {
                    emptyItems.Title = "No matching items";
                    emptyItems.Message = "Nothing in the office matches your search. Try another word or pick Everything.";
                }
                else
                {
                    emptyItems.Title = "No found items right now";
                    emptyItems.Message = "Items turned in to the Lost & Found Office will show up here.";
                }
                pnlItems.Controls.Add(emptyItems);
            }
            LayoutCards();
        }

        // Cards fill the row evenly: 4 columns at 1366 x 768, more on a wider window
        private void LayoutCards()
        {
            int columns = Columns();
            double step = (pnlItems.Width + CardGap) / (double)columns;
            int count = 0;
            foreach (Control control in pnlItems.Controls)
            {
                ItemCard card = control as ItemCard;
                if (card == null)
                    continue;
                int column = count % columns;
                int left = (int)Math.Ceiling(column * step);
                int right = (int)Math.Ceiling(column * step + step - CardGap);
                card.SetBounds(left, (count / columns) * (CardHeight + CardGap), right - left, CardHeight);
                count++;
            }

            if (count == 0)
                pnlItems.Height = emptyItems.Bottom;
            else
                pnlItems.Height = ((count + columns - 1) / columns) * (CardHeight + CardGap) - CardGap;
            pnlBody.Height = pnlItems.Bottom;
        }

        // "Black umbrella, wooden handle" -> "Black umbrella"
        private static string FirstPart(string text)
        {
            int cut = text.IndexOfAny(new char[] { ',', '.' });
            return cut > 0 ? text.Substring(0, cut).Trim() : text.Trim();
        }

        private static string LowerFirst(string text)
        {
            if (text.Length < 2 || Char.IsUpper(text[1]))
                return text;
            return Char.ToLower(text[0]) + text.Substring(1);
        }

        private static bool StartsWithVowel(string text)
        {
            return text.Length > 0 && "aeiou".IndexOf(Char.ToLower(text[0])) >= 0;
        }

        private void card_ClaimClicked(object sender, EventArgs e)
        {
            ItemCard card = (ItemCard)sender;
            GoTo("ClaimItem", card.ItemNumber);
        }

        private void txtBoxSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                DisplayItems();
            }
            catch (SqlException ex)
            {
                ShowError("The search did not work.\n\n" + ex.Message);
            }
        }

        private void cboSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (loading)
                return;
            txtBoxSearch_TextChanged(sender, e);
        }

        private void chipCategory_SelectedChanged(object sender, EventArgs e)
        {
            Chip chip = (Chip)sender;
            if (!chip.Selected || IsDesignMode)
                return;
            category = chip == chipEverything ? "" : chip.Text;
            txtBoxSearch_TextChanged(sender, e);
        }

        private void lnkTicket_Click(object sender, EventArgs e)
        {
            GoTo("MyTickets", ticketClaimNumber);
        }

        private void lnkMatch_Click(object sender, EventArgs e)
        {
            GoTo("MyReports", matchReportNumber);
        }

        private void lnkReport_Click(object sender, EventArgs e)
        {
            GoTo("MyReports", reportNoticeNumber);
        }

        private void pnlLostTile_Click(object sender, EventArgs e)
        {
            GoTo("ReportForm", "Lost");
        }

        private void pnlFoundTile_Click(object sender, EventArgs e)
        {
            GoTo("ReportForm", "Found");
        }
    }
}
