using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;
using iFOUND.Controls;
using iFOUND.Data;

namespace iFOUND
{
    public partial class ActivityLogForm : PageForm
    {
        // A page holds more rows than fit on screen; the list scrolls inside pnlRows
        private const int PageSize = 50;
        private static readonly CultureInfo english = CultureInfo.InvariantCulture;

        private DataTable activity;
        private DataTable staff;
        private int pageIndex = 0;
        private DateTime? fromDate = null;
        private DateTime? toDate = null;
        private bool loading = true;

        private ToolStripDropDown dropDates;
        private MonthCalendar calDates;

        private int designHeight;
        private int tableGap;
        private int filterGap;
        private int whoWidth;
        private int whatWidth;
        private int datesWidth;

        public ActivityLogForm()
        {
            InitializeComponent();
            designHeight = ClientSize.Height;
            tableGap = ClientSize.Height - pnlTable.Bottom;
            filterGap = cboWho.Left - txtBoxSearch.Right;
            whoWidth = cboWho.Width;
            whatWidth = cboWhat.Width;
            datesWidth = txtBoxDates.Width;
            cboWhat.SelectedIndex = 0;
            txtBoxDates.TextBox.Click += new EventHandler(txtBoxDates_Click);
        }

        public override void OnPageShown(object data)
        {
            if (IsDesignMode)
                return;

            loading = true;
            if (!Session.IsAdmin)
            {
                // Faculty only see what they did themselves, from the last 30 days
                lblContext.Text = "Things you did in iFOUND, newest first";
                lblTitle.Text = "My activity";
                lblWho.Visible = false;
                cboWho.Visible = false;
                txtBoxSearch.Width = cboWho.Right - txtBoxSearch.Left;
                fromDate = AppClock.Today.AddDays(-30);
                toDate = AppClock.Today;
            }
            // Other pages can open the log already searched, e.g. for one person's name
            string search = data as string;
            if (!string.IsNullOrEmpty(search))
                txtBoxSearch.Text = search;

            LoadWhoList();
            loading = false;
            LoadActivity();
        }

        public override bool ReloadsByItself
        {
            get { return true; }
        }

        public override void RefreshPage()
        {
            LoadActivity();
        }

        private void LoadWhoList()
        {
            if (!Session.IsAdmin)
                return;

            try
            {
                staff = ActivityRepository.GetStaffInLog();
            }
            catch (SqlException ex)
            {
                ShowError("The list of people could not be loaded.\n\n" + ex.Message);
                return;
            }

            cboWho.Items.Clear();
            cboWho.Items.Add("Everyone");
            foreach (DataRow row in staff.Rows)
                cboWho.Items.Add(row["FullName"].ToString() + " (" + row["Role"].ToString() + ")");
            cboWho.Items.Add("Students");
            cboWho.SelectedIndex = 0;
        }

        private void LoadActivity()
        {
            if (loading || Session.CurrentUser == null)
                return;

            int? userID = null;
            bool studentsOnly = false;
            if (!Session.IsAdmin)
            {
                userID = Session.CurrentUser.UserID;
            }
            else if (cboWho.SelectedIndex == cboWho.Items.Count - 1)
            {
                studentsOnly = true;
            }
            else if (cboWho.SelectedIndex > 0)
            {
                userID = Convert.ToInt32(staff.Rows[cboWho.SelectedIndex - 1]["UserID"]);
            }

            try
            {
                activity = ActivityRepository.GetActivity(userID, studentsOnly, cboWhat.Text,
                    txtBoxSearch.Text.Trim(), fromDate, toDate);
            }
            catch (SqlException ex)
            {
                ShowError("The activity log could not be loaded.\n\n" + ex.Message);
                return;
            }

            pageIndex = 0;
            DisplayActivity();
        }

        private void DisplayActivity()
        {
            int total = activity.Rows.Count;
            int pageCount = Math.Max(1, (total + PageSize - 1) / PageSize);
            int first = pageIndex * PageSize;
            int last = Math.Min(first + PageSize, total);

            pnlRows.SuspendLayout();
            while (pnlRows.Controls.Count > 0)
                pnlRows.Controls[0].Dispose();

            for (int i = first; i < last; i++)
            {
                DataRow row = activity.Rows[i];
                DateTime logDate = Convert.ToDateTime(row["LogDate"]);
                string what, detail;
                SplitDetails(row["Details"].ToString(), out what, out detail);

                ActivityRow item = new ActivityRow();
                item.Dock = DockStyle.Top;
                item.Day = logDate.ToString("MMM d", english);
                item.Time = logDate.ToString("h:mm tt", english);
                item.Initials = GetInitials(row["FullName"].ToString());
                item.WhoName = row["FullName"].ToString();
                item.WhoRole = row["Role"].ToString();
                item.What = what;
                item.Detail = detail;
                item.IsOverride = Convert.ToBoolean(row["IsOverride"]);
                pnlRows.Controls.Add(item);
                // Docked rows stack from the top in reverse order, so each new row goes to the back
                item.BringToFront();
            }
            pnlRows.ResumeLayout();
            pnlRows.AutoScrollPosition = new Point(0, 0);

            emptyState.Visible = total == 0;
            pnlRows.Visible = total > 0;
            if (total == 0)
                lblShowing.Text = "Nothing to show";
            else
                lblShowing.Text = "Showing " + (first + 1).ToString() + "–" + last.ToString() + " of " + total.ToString();

            lblPage.Text = "Page " + (pageIndex + 1).ToString() + " of " + pageCount.ToString();
            LayoutPager();
            btnPrevious.Enabled = pageIndex > 0;
            btnNext.Enabled = pageIndex < pageCount - 1;

            // With no date filter the box shows the dates of the rows on this page
            if (fromDate.HasValue && toDate.HasValue)
                txtBoxDates.Text = FormatRange(fromDate.Value, toDate.Value);
            else if (total > 0)
                txtBoxDates.Text = FormatRange(Convert.ToDateTime(activity.Rows[last - 1]["LogDate"]), Convert.ToDateTime(activity.Rows[first]["LogDate"]));
            else
                txtBoxDates.Text = "All dates";
        }

        private void LayoutPager()
        {
            lblPage.Left = btnNext.Left - 10 - TextWidth(lblPage);
            btnPrevious.Left = lblPage.Left - 10 - btnPrevious.Width;
        }

        private void ActivityLogForm_Resize(object sender, EventArgs e)
        {
            // The table takes the extra height and the footer stays under it
            pnlTable.Height = Math.Max(ClientSize.Height, designHeight) - tableGap - pnlTable.Top;
            pnlFooterLine.Top = pnlTable.Bottom + 14;
            lblShowing.Top = pnlFooterLine.Top + 22;
            lblPage.Top = pnlFooterLine.Top + 22;
            btnPrevious.Top = pnlFooterLine.Top + 11;
            btnNext.Top = pnlFooterLine.Top + 11;
            LayoutPager();

            // The filters keep their size next to Save as CSV and the search box takes the rest
            txtBoxDates.SetBounds(btnSaveCsv.Left - filterGap - datesWidth, txtBoxDates.Top, datesWidth, txtBoxDates.Height);
            cboWhat.SetBounds(txtBoxDates.Left - filterGap - whatWidth, cboWhat.Top, whatWidth, cboWhat.Height);
            cboWho.SetBounds(cboWhat.Left - filterGap - whoWidth, cboWho.Top, whoWidth, cboWho.Height);
            lblDates.Left = txtBoxDates.Left;
            lblWhat.Left = cboWhat.Left;
            lblWho.Left = cboWho.Left;
            if (Session.IsAdmin)
                txtBoxSearch.Width = cboWho.Left - filterGap - txtBoxSearch.Left;
            else
                txtBoxSearch.Width = cboWho.Right - txtBoxSearch.Left;
        }

        // The log keeps extra facts after " - " (and the reason of an override after ". Reason: ").
        // They are shown on a second, smaller line.
        private static void SplitDetails(string details, out string what, out string detail)
        {
            details = details.Replace("'", "’");
            detail = "";

            int reason = details.IndexOf(". Reason: ");
            if (reason >= 0)
            {
                detail = details.Substring(reason + 2);
                details = details.Substring(0, reason);
            }

            string[] parts = details.Split(new string[] { " - " }, StringSplitOptions.None);
            what = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string part = parts[i].Substring(0, 1).ToUpper() + parts[i].Substring(1);
                detail = detail.Length == 0 ? part : detail + " · " + part;
            }
        }

        // Width of the letters only; a label's own Width has some empty space after the text
        private static int TextWidth(Label label)
        {
            using (Graphics g = label.CreateGraphics())
            {
                SizeF size = g.MeasureString(label.Text, label.Font, PointF.Empty, StringFormat.GenericTypographic);
                return (int)size.Width;
            }
        }

        // "R. Villanueva" -> "RV", "Kim Lim" -> "KL"
        private static string GetInitials(string fullName)
        {
            string[] parts = fullName.Replace(".", " ").Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0)
                return "";
            string initials = parts[0].Substring(0, 1);
            if (parts.Length > 1)
                initials += parts[parts.Length - 1].Substring(0, 1);
            return initials.ToUpper();
        }

        private static string FormatRange(DateTime from, DateTime to)
        {
            if (from.Date == to.Date)
                return to.ToString("MMM d, yyyy", english);
            if (from.Year == to.Year)
                return from.ToString("MMM d", english) + " – " + to.ToString("MMM d, yyyy", english);
            return from.ToString("MMM d, yyyy", english) + " – " + to.ToString("MMM d, yyyy", english);
        }

        private void txtBoxSearch_TextChanged(object sender, EventArgs e)
        {
            LoadActivity();
        }

        private void cboWho_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadActivity();
        }

        private void cboWhat_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadActivity();
        }

        private void txtBoxDates_Click(object sender, EventArgs e)
        {
            if (dropDates == null)
            {
                calDates = new MonthCalendar();
                calDates.MaxSelectionCount = 366;
                calDates.ShowToday = false;
                calDates.DateSelected += new DateRangeEventHandler(calDates_DateSelected);

                ToolStripMenuItem itemAllDates = new ToolStripMenuItem("All dates");
                itemAllDates.Click += new EventHandler(itemAllDates_Click);

                dropDates = new ToolStripDropDown();
                dropDates.Items.Add(new ToolStripControlHost(calDates));
                dropDates.Items.Add(itemAllDates);
            }

            calDates.MaxDate = AppClock.Today;
            if (fromDate.HasValue && toDate.HasValue)
                calDates.SelectionRange = new SelectionRange(fromDate.Value, toDate.Value);
            else
                calDates.SetDate(AppClock.Today);
            dropDates.Show(txtBoxDates, new Point(0, txtBoxDates.Height + 2));
        }

        private void calDates_DateSelected(object sender, DateRangeEventArgs e)
        {
            fromDate = e.Start.Date;
            toDate = e.End.Date;
            dropDates.Close();
            LoadActivity();
        }

        private void itemAllDates_Click(object sender, EventArgs e)
        {
            fromDate = null;
            toDate = null;
            LoadActivity();
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (pageIndex > 0)
            {
                pageIndex--;
                DisplayActivity();
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if ((pageIndex + 1) * PageSize < activity.Rows.Count)
            {
                pageIndex++;
                DisplayActivity();
            }
        }

        // Saves every row that matches the filters, not just this page (IT1811 05 - StreamWriter)
        private void btnSaveCsv_Click(object sender, EventArgs e)
        {
            if (activity == null || activity.Rows.Count == 0)
            {
                ShowError("There is no activity to save. Change the filters and try again.");
                return;
            }

            saveCsvDialog.FileName = "iFOUND activity " + AppClock.Today.ToString("yyyy-MM-dd") + ".csv";
            if (saveCsvDialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                using (FileStream stream = new FileStream(saveCsvDialog.FileName, FileMode.Create))
                using (StreamWriter writer = new StreamWriter(stream, Encoding.UTF8))
                {
                    writer.WriteLine("Date,Time,Who,Role,What happened,Details,Override");
                    foreach (DataRow row in activity.Rows)
                    {
                        DateTime logDate = Convert.ToDateTime(row["LogDate"]);
                        string what, detail;
                        SplitDetails(row["Details"].ToString(), out what, out detail);
                        writer.WriteLine(
                            CsvField(logDate.ToString("yyyy-MM-dd", english)) + "," +
                            CsvField(logDate.ToString("h:mm tt", english)) + "," +
                            CsvField(row["FullName"].ToString()) + "," +
                            CsvField(row["Role"].ToString()) + "," +
                            CsvField(what) + "," +
                            CsvField(detail) + "," +
                            CsvField(Convert.ToBoolean(row["IsOverride"]) ? "Yes" : "No"));
                    }
                }
                MessageBox.Show(this, "Saved " + activity.Rows.Count.ToString() + " rows to\n" + saveCsvDialog.FileName,
                    "iFOUND", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (IOException ex)
            {
                ShowError("The file could not be saved. Close it in Excel if it is open, then try again.\n\n" + ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                ShowError("You can't save in that folder. Pick another one.\n\n" + ex.Message);
            }
        }

        // Every value goes in quotes, and a quote inside the value is written twice
        private static string CsvField(string value)
        {
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
    }
}
