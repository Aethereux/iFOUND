using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;
using iFOUND.Controls;
using iFOUND.Data;
using iFOUND.UI;

namespace iFOUND
{
    public partial class SearchForm : PageForm
    {
        private const int CardGap = 14;
        private const int RowHeight = 62;

        // Text of the newest search; results of an older search that finish late are ignored
        private string currentText = "";
        private bool showingResults = false;

        public SearchForm()
        {
            InitializeComponent();
        }

        public override void OnPageShown(object data)
        {
            if (IsDesignMode)
                return;

            string text = data as string;
            if (!string.IsNullOrEmpty(text))
            {
                txtBoxSearch.Text = text;
                RunSearch();
            }
            else if (currentText.Length == 0)
            {
                ShowStart();
            }
            txtBoxSearch.Focus();
            txtBoxSearch.SelectionStart = txtBoxSearch.Text.Length;
        }

        public override bool LaysOutOwnWidth
        {
            get { return true; }
        }

        public override void RefreshPage()
        {
            if (currentText.Length > 0)
                RunSearch();
        }

        // IT1811 04: the database is searched on a child thread so typing never freezes the window
        private void RunSearch()
        {
            string text = txtBoxSearch.Text.Trim();
            if (text.Length == 0)
            {
                ShowStart();
                return;
            }

            currentText = text;
            Thread searchThread = new Thread(new ParameterizedThreadStart(SearchThreadMethod));
            searchThread.IsBackground = true;
            searchThread.Start(text);
        }

        private void SearchThreadMethod(object state)
        {
            string text = (string)state;
            DataSet results = new DataSet();
            string error = null;

            try
            {
                AddTable(results, "Items", SearchRepository.SearchItems(text));
                AddTable(results, "Claims", SearchRepository.SearchClaims(text));
                AddTable(results, "Tickets", SearchRepository.SearchTickets(text));
                AddTable(results, "People", SearchRepository.SearchPeople(text));
            }
            catch (SqlException ex)
            {
                error = ex.Message;
            }

            // Controls may only be changed on the UI thread, so the results are handed back with BeginInvoke
            try
            {
                if (IsHandleCreated && !IsDisposed)
                    BeginInvoke(new Action<string, DataSet, string>(ShowResults), text, results, error);
            }
            catch (InvalidOperationException)
            {
                // The page was closed while the search was running
            }
        }

        private static void AddTable(DataSet results, string name, DataTable table)
        {
            table.TableName = name;
            results.Tables.Add(table);
        }

        private void ShowResults(string text, DataSet results, string error)
        {
            if (text != currentText)
                return;

            if (error != null)
            {
                ShowError("The search could not finish.\n\n" + error);
                return;
            }

            int items = results.Tables["Items"].Rows.Count;
            int claims = results.Tables["Claims"].Rows.Count;
            int tickets = results.Tables["Tickets"].Rows.Count;
            int people = results.Tables["People"].Rows.Count;
            int total = items + claims + tickets + people;

            if (total == 0)
            {
                ShowNoResults(text);
                return;
            }

            chipAll.CountText = total.ToString();
            chipItems.CountText = items.ToString();
            chipClaims.CountText = claims.ToString();
            chipTickets.CountText = tickets.ToString();
            chipPeople.CountText = people.ToString();
            FitChips();

            lblResultCount.Text = total.ToString() + (total == 1 ? " result for" : " results for");
            lblResultText.Text = text;
            PlaceResultCount();

            DisplayItems(results.Tables["Items"], text);
            DisplayClaims(results.Tables["Claims"], text);
            DisplayTickets(results.Tables["Tickets"], text);
            DisplayPeople(results.Tables["People"], text);

            SetResultsVisible(true);
            LayoutCards();
        }

        private void DisplayItems(DataTable items, string text)
        {
            ClearRows(pnlItemRows);
            lblItemsCount.Text = items.Rows.Count.ToString();
            for (int i = 0; i < items.Rows.Count; i++)
            {
                DataRow item = items.Rows[i];
                string details = "found " + FoundAt(item["LocationName"].ToString()) + ", "
                    + Convert.ToDateTime(item["DateFound"]).ToString("MMM d", CultureInfo.InvariantCulture);
                if (item["LockerText"] != DBNull.Value)
                    details = item["LockerText"].ToString() + " · " + details;

                SearchResultRow row = NewRow(pnlItemRows, i);
                row.Icon = ItemIcon(item["ItemName"].ToString(), item["CategoryName"].ToString());
                row.SetTitle(item["ItemNumber"].ToString(), item["ItemName"].ToString());
                row.SetDetails(details, text);
                row.SetStatus(StatusTag.FromItemStatus(item["Status"].ToString()), "");
                row.PageKey = "AllItems";
                row.PageData = item["ItemNumber"].ToString();
            }
            emptyItems.Title = "No items match " + text + ".";
            FitCard(cardItems, pnlItemRows, emptyItems, items.Rows.Count);
        }

        private void DisplayClaims(DataTable claims, string text)
        {
            ClearRows(pnlClaimRows);
            lblClaimsCount.Text = claims.Rows.Count.ToString();
            for (int i = 0; i < claims.Rows.Count; i++)
            {
                DataRow claim = claims.Rows[i];
                string details = claim["ItemName"].ToString();
                if (claim["LockerText"] != DBNull.Value)
                    details += " · " + claim["LockerText"].ToString();

                SearchResultRow row = NewRow(pnlClaimRows, i);
                row.ShowInitials = true;
                row.Initials = Initials(claim["FullName"].ToString());
                row.SetTitle(claim["ClaimNumber"].ToString(), claim["FullName"].ToString());
                row.SetDetails(details, text);
                if (claim["Status"].ToString() == "Withdrawn")
                    row.SetStatus(TagStatus.Custom, TagStatus.Archived, "Withdrawn");
                else
                    row.SetStatus(StatusTag.FromClaimStatus(claim["Status"].ToString()), "");
                row.PageKey = "ReviewClaims";
                row.PageData = claim["ClaimNumber"].ToString();
            }
            emptyClaims.Title = "No claims match " + text + ".";
            FitCard(cardClaims, pnlClaimRows, emptyClaims, claims.Rows.Count);
        }

        private void DisplayTickets(DataTable tickets, string text)
        {
            ClearRows(pnlTicketRows);
            lblTicketsCount.Text = tickets.Rows.Count.ToString();
            for (int i = 0; i < tickets.Rows.Count; i++)
            {
                DataRow ticket = tickets.Rows[i];
                string status = ticket["TicketStatus"].ToString();
                string expires = Convert.ToDateTime(ticket["ExpiresOn"]).ToString("MMM d", CultureInfo.InvariantCulture);
                string details = ticket["ItemName"].ToString();
                if (ticket["LockerText"] != DBNull.Value)
                    details += " · " + ticket["LockerText"].ToString();

                SearchResultRow row = NewRow(pnlTicketRows, i);
                row.Icon = FaIcon.Ticket;
                row.SetTitle(ticket["TicketNumber"].ToString(), ticket["FullName"].ToString());

                if (status == "Active")
                {
                    details += " · pick up by " + expires;
                    row.SetStatus(TagStatus.ReadyPickup, "");
                }
                else if (status == "Expired")
                {
                    details += " · expired " + expires;
                    row.SetStatus(TagStatus.Expired, "");
                }
                else
                {
                    row.SetStatus(TagStatus.Returned, "");
                }
                row.SetDetails(details, text);

                // Faculty give the item back from an active ticket; everyone else opens the item
                if (Session.IsFaculty && status == "Active")
                {
                    row.PageKey = "GiveBack";
                    row.PageData = ticket["TicketNumber"].ToString();
                }
                else
                {
                    row.PageKey = "AllItems";
                    row.PageData = ticket["ItemNumber"].ToString();
                }
            }
            emptyTickets.Title = "No tickets match " + text + ".";
            FitCard(cardTickets, pnlTicketRows, emptyTickets, tickets.Rows.Count);
        }

        private void DisplayPeople(DataTable people, string text)
        {
            ClearRows(pnlPeopleRows);
            lblPeopleCount.Text = people.Rows.Count.ToString();
            for (int i = 0; i < people.Rows.Count; i++)
            {
                DataRow person = people.Rows[i];
                string details = person["Role"].ToString();
                if (person["CourseOrDept"] != DBNull.Value)
                    details += " · " + person["CourseOrDept"].ToString();

                SearchResultRow row = NewRow(pnlPeopleRows, i);
                row.ShowInitials = true;
                row.Initials = Initials(person["FullName"].ToString());
                row.SetTitle(person["IDNumber"].ToString(), person["FullName"].ToString());
                row.SetDetails(details, text);

                if (Convert.ToBoolean(person["IsActive"]))
                    row.ShowTag = false;
                else
                    row.SetStatus(TagStatus.Custom, TagStatus.Archived, "Deactivated");

                // Only an admin can open accounts
                if (Session.IsAdmin)
                {
                    row.PageKey = "Accounts";
                    row.PageData = person["IDNumber"].ToString();
                }
                else
                {
                    row.ShowArrow = false;
                }
            }
            emptyPeople.Title = "No people match " + text + ".";
            FitCard(cardPeople, pnlPeopleRows, emptyPeople, people.Rows.Count);
        }

        private SearchResultRow NewRow(Control container, int index)
        {
            SearchResultRow row = new SearchResultRow();
            row.SetBounds(0, index * RowHeight, container.Width, RowHeight);
            row.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            row.Click += new EventHandler(resultRow_Click);
            container.Controls.Add(row);
            return row;
        }

        // A group is its header (42px), its rows or the "no match" row, and the bottom border
        private static void FitCard(Control card, Control rows, Control emptyRow, int count)
        {
            emptyRow.Visible = count == 0;
            rows.Visible = count > 0;
            rows.Height = count * RowHeight;
            card.Height = 42 + (count == 0 ? emptyRow.Height : rows.Height) + 1;
        }

        // Everything shows the groups in two columns like the design; one chip shows only that group
        private void LayoutCards()
        {
            if (!showingResults)
                return;

            int width = pnlResults.ClientSize.Width;
            int column = (width - CardGap) / 2;
            int scroll = pnlResults.AutoScrollPosition.Y;

            if (chipAll.Selected)
            {
                cardItems.SetBounds(0, scroll, column, cardItems.Height);
                cardTickets.SetBounds(0, scroll + cardItems.Height + CardGap, column, cardTickets.Height);
                cardClaims.SetBounds(width - column, scroll, column, cardClaims.Height);
                cardPeople.SetBounds(width - column, scroll + cardClaims.Height + CardGap, column, cardPeople.Height);
            }

            cardItems.Visible = chipAll.Selected || chipItems.Selected;
            cardClaims.Visible = chipAll.Selected || chipClaims.Selected;
            cardTickets.Visible = chipAll.Selected || chipTickets.Selected;
            cardPeople.Visible = chipAll.Selected || chipPeople.Selected;

            Control only = null;
            if (chipItems.Selected) only = cardItems;
            if (chipClaims.Selected) only = cardClaims;
            if (chipTickets.Selected) only = cardTickets;
            if (chipPeople.Selected) only = cardPeople;
            if (only != null)
                only.SetBounds(0, scroll, width, only.Height);
        }

        private void FitChips()
        {
            int x = chipAll.Left;
            foreach (Chip chip in new Chip[] { chipAll, chipItems, chipClaims, chipTickets, chipPeople })
            {
                chip.Width = chip.GetPreferredSize(Size.Empty).Width;
                chip.Left = x;
                x += chip.Width + 8;
            }
        }

        private void PlaceResultCount()
        {
            lblResultText.Left = pnlResults.Right - lblResultText.Width;
            lblResultCount.Left = lblResultText.Left - 4 - lblResultCount.Width;
        }

        private void SetResultsVisible(bool visible)
        {
            showingResults = visible;
            chipAll.Visible = visible;
            chipItems.Visible = visible;
            chipClaims.Visible = visible;
            chipTickets.Visible = visible;
            chipPeople.Visible = visible;
            lblResultCount.Visible = visible;
            lblResultText.Visible = visible;
            cardItems.Visible = visible;
            cardClaims.Visible = visible;
            cardTickets.Visible = visible;
            cardPeople.Visible = visible;
            cardNoResults.Visible = !visible;
        }

        private void ShowStart()
        {
            currentText = "";
            SetResultsVisible(false);
            emptyResults.Title = "What are you looking for?";
            emptyResults.Message = "Type in the box above, then press Enter or Find.";
            emptyResults.ButtonText = "";
        }

        private void ShowNoResults(string text)
        {
            SetResultsVisible(false);
            emptyResults.Title = "No results for “" + text + "”";
            emptyResults.Message = "Check the spelling, or search by item number, locker, or student number.";
            emptyResults.ButtonText = "Clear search";
        }

        private void ClearSearch()
        {
            txtBoxSearch.Text = "";
            ShowStart();
            txtBoxSearch.Focus();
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

        // A picture of the item from words in its name, else from its category
        private static FaIcon ItemIcon(string name, string category)
        {
            string n = name.ToLower();
            if (n.Contains("calculator") || n.Contains("casio")) return FaIcon.Calculator;
            if (n.Contains("earphone") || n.Contains("earbud") || n.Contains("headphone")) return FaIcon.Headphones;
            if (n.Contains("umbrella")) return FaIcon.Umbrella;
            if (n.Contains("key")) return FaIcon.Key;
            if (n.Contains("id") && n.Contains("student")) return FaIcon.IdCard;
            if (n.Contains("phone") || n.Contains("samsung") || n.Contains("iphone")) return FaIcon.MobileScreen;
            if (n.Contains("laptop")) return FaIcon.Laptop;
            if (n.Contains("bottle") || n.Contains("tumbler") || n.Contains("aquaflask")) return FaIcon.BottleWater;
            if (n.Contains("bag") || n.Contains("backpack")) return FaIcon.BagShopping;
            if (n.Contains("wallet")) return FaIcon.Wallet;
            if (n.Contains("glasses")) return FaIcon.Glasses;

            switch (category)
            {
                case "Electronics": return FaIcon.MobileScreen;
                case "IDs and cards": return FaIcon.IdCard;
                case "Bags": return FaIcon.BagShopping;
                case "Bottles": return FaIcon.BottleWater;
                case "Clothing": return FaIcon.Shirt;
                case "Keys": return FaIcon.Key;
                case "Umbrellas": return FaIcon.Umbrella;
                case "Books and notes": return FaIcon.Book;
                default: return FaIcon.Box;
            }
        }

        // Rows subscribe to the theme event, so they are disposed instead of only removed
        private static void ClearRows(Control container)
        {
            while (container.Controls.Count > 0)
                container.Controls[0].Dispose();
        }

        private void resultRow_Click(object sender, EventArgs e)
        {
            SearchResultRow row = (SearchResultRow)sender;
            if (row.PageKey != null)
                GoTo(row.PageKey, row.PageData);
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            RunSearch();
        }

        private void txtBoxSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                RunSearch();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearSearch();
        }

        private void emptyResults_ButtonClick(object sender, EventArgs e)
        {
            ClearSearch();
        }

        private void chip_SelectedChanged(object sender, EventArgs e)
        {
            if (((Chip)sender).Selected)
                LayoutCards();
        }

        private void pnlResults_Resize(object sender, EventArgs e)
        {
            LayoutCards();
        }

        private void btnOpenItems_Click(object sender, EventArgs e)
        {
            GoTo("AllItems");
        }

        private void btnOpenClaims_Click(object sender, EventArgs e)
        {
            GoTo("ReviewClaims");
        }

        // Ctrl+F selects the search text, Esc clears it
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.F))
            {
                txtBoxSearch.Focus();
                txtBoxSearch.SelectAll();
                return true;
            }
            if (keyData == Keys.Escape && txtBoxSearch.Text.Length > 0)
            {
                ClearSearch();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
