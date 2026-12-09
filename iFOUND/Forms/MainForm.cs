using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using iFOUND.Controls;
using iFOUND.Data;
using iFOUND.UI;

namespace iFOUND
{
    // The window after sign-in: the rail on the left, the open page on the right
    public partial class MainForm : Form
    {
        private PageForm currentPage;
        private string currentKey;
        private const int MaxHistory = 20;
        private List<string> history;
        private bool goingBack;

        public MainForm()
        {
            InitializeComponent();
            Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            history = new List<string>();
            Theme.ThemeChanged += Theme_ThemeChanged;
        }

        // True when the user pressed Log out, so Program shows the login screen again
        public bool SignedOut { get; private set; }

        public string CurrentPageKey
        {
            get { return currentKey; }
        }

        // Used by the screenshot mode so the window stays exactly 1366 x 768
        public bool KeepSize { get; set; }

        // Page to open first instead of the user's home page (used by the screenshot mode)
        public string StartPage { get; set; }

        public object StartData { get; set; }

        // True right after the user signs in, so the window greets them once
        public bool ShowLoginMessage { get; set; }

        private void MainForm_Load(object sender, EventArgs e)
        {
            User user = Session.CurrentUser;
            if (user.IsAdmin) navRail.Role = RailRole.Admin;
            else if (user.IsFaculty) navRail.Role = RailRole.Faculty;
            else navRail.Role = RailRole.Student;
            navRail.UserInitials = user.Initials;
            navRail.UserTitle = user.FullName + ", " + user.Role;

            Rectangle work = Screen.FromControl(this).WorkingArea;
            if (!KeepSize && (Width > work.Width || Height > work.Height))
                WindowState = FormWindowState.Maximized;

            Theme.ApplyToWindow(this);
            if (StartPage != null)
                ShowPage(StartPage, StartData);
            else
                ShowPage(Pages.HomeFor(user), null);

            tmrReload.Start();
        }

        private void MainForm_Shown(object sender, EventArgs e)
        {
            if (!ShowLoginMessage)
                return;
            LoginToast toast = new LoginToast();
            toast.Message = "Welcome, " + Session.CurrentUser.FullName + ".";
            toast.ShowIn(this);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Theme.ApplyToWindow(this);
        }

        public void ShowPage(string pageKey, object data)
        {
            if (!Pages.Exists(pageKey) || !Pages.CanOpen(pageKey))
                return;

            // Opening any page is usually right after a save, so the badges are counted again
            LoadBadgesLater();

            if (pageKey == currentKey && currentPage != null)
            {
                currentPage.OnPageShown(data);
                return;
            }

            PageForm page;
            try
            {
                page = Pages.CreatePage(pageKey);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "This page could not open.\n\n" + ex.Message, "iFOUND", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            pnlContent.SuspendLayout();
            if (currentPage != null)
            {
                if (!goingBack)
                {
                    // Only the last 20 pages are kept, so a long session does not keep growing the list
                    history.Add(currentKey);
                    if (history.Count > MaxHistory)
                        history.RemoveAt(0);
                }
                currentPage.NavigateRequested -= page_NavigateRequested;
                pnlContent.Controls.Remove(currentPage);
                currentPage.Dispose();
            }

            page.TopLevel = false;
            page.StartResponsiveLayout();
            page.Dock = DockStyle.Fill;
            page.NavigateRequested += page_NavigateRequested;
            pnlContent.Controls.Add(page);
            currentPage = page;
            currentKey = pageKey;
            navRail.ActiveKey = page.RailKey ?? pageKey;
            page.Show();
            pnlContent.ResumeLayout();

            try
            {
                page.OnPageShown(data);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "The database had a problem loading this page.\n\n" + ex.Message, "iFOUND", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void GoBack()
        {
            // The page being left is not pushed, so each Back goes one more page back
            if (history.Count > 0)
            {
                goingBack = true;
                try
                {
                    string previous = history[history.Count - 1];
                    history.RemoveAt(history.Count - 1);
                    ShowPage(previous, null);
                }
                finally
                {
                    goingBack = false;
                }
            }
        }

        private void page_NavigateRequested(object sender, PageNavigateEventArgs e)
        {
            if (e.PageKey == "Back")
                GoBack();
            else
                ShowPage(e.PageKey, e.Data);
        }

        private void navRail_NavigateRequested(object sender, PageNavigateEventArgs e)
        {
            ShowPage(e.PageKey, e.Data);
        }

        private void navRail_ThemeToggleClicked(object sender, EventArgs e)
        {
            Theme.SetDark(!Theme.IsDark);
            try
            {
                UserRepository.SaveTheme(Session.CurrentUser.UserID, Theme.IsDark ? "Dark" : "Light");
                Session.CurrentUser.Theme = Theme.IsDark ? "Dark" : "Light";
            }
            catch (SqlException)
            {
                // The theme still changes for this session even if it can't be saved
            }
        }

        private void navRail_SignOutClicked(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, "Log out of iFOUND?\n\nAnything you haven't saved on this page will be lost.",
                    "Log out", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;
            SignedOut = true;
            Close();
        }

        // The sidebar has no Search item, so Ctrl+F is how faculty open it.
        // Pages with their own search box (admin home, Search) handle Ctrl+F first.
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.F) && Pages.CanOpen("Search"))
            {
                ShowPage("Search", null);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void Theme_ThemeChanged(object sender, EventArgs e)
        {
            Theme.ApplyToWindow(this);
            if (currentPage != null)
                currentPage.RefreshPage();
        }

        // Another window (a student on another PC, or a second copy of iFOUND) may have saved
        // something, so a page that only shows data loads it again when the user comes back
        protected override void WndProc(ref Message m)
        {
            const int WM_ACTIVATEAPP = 0x001C;
            base.WndProc(ref m);
            if (m.Msg == WM_ACTIVATEAPP && m.WParam != IntPtr.Zero && IsHandleCreated)
                BeginInvoke(new Action(ReloadCurrentPage));
        }

        // Every minute: the badges, plus the admin and front desk home pages, which only show counts.
        // Lists are left alone so they don't jump back to the top while someone reads them.
        private void tmrReload_Tick(object sender, EventArgs e)
        {
            if (Form.ActiveForm != this)
                return;
            if (currentKey == Pages.HomeFor(Session.CurrentUser) && !Session.IsStudent)
                ReloadCurrentPage();
            else
                LoadBadgesLater();
        }

        private void ReloadCurrentPage()
        {
            // Not while a dialog or message box is open; the page may be in the middle of a save
            if (Form.ActiveForm != this || currentPage == null)
                return;

            LoadBadgesLater();
            if (!currentPage.ReloadsByItself)
                return;
            try
            {
                currentPage.RefreshPage();
            }
            catch (SqlException)
            {
                // The page keeps what it showed; the next reload tries again
            }
        }

        // IT1811 04: badge counts come from a background thread so the window stays responsive
        public void LoadBadgesLater()
        {
            Thread badgeThread = new Thread(LoadBadges);
            badgeThread.IsBackground = true;
            badgeThread.Start();
        }

        private void LoadBadges()
        {
            try
            {
                User user = Session.CurrentUser;
                Dictionary<string, int> badges = new Dictionary<string, int>();
                if (user.IsStudent)
                {
                    badges["MyTickets"] = Convert.ToInt32(DbHelper.ExecuteScalar(
                        "SELECT COUNT(*) FROM Claims WHERE ClaimantID = @UserID AND Status IN ('Approved', 'MoreProof')",
                        new SqlParameter("@UserID", user.UserID)));
                    badges["MyReports"] = Convert.ToInt32(DbHelper.ExecuteScalar(
                        "SELECT COUNT(DISTINCT R.ReportID) FROM Reports R INNER JOIN ReportMatches M ON M.ReportID = R.ReportID " +
                        "INNER JOIN Items I ON I.ItemID = M.ItemID AND I.Status IN ('InOffice', 'UnderReview') " +
                        "WHERE R.ReportedBy = @UserID AND R.Status IN ('Open', 'Matched') AND M.MatchStatus = 'Suggested'",
                        new SqlParameter("@UserID", user.UserID)));
                }
                else
                {
                    badges["ReviewClaims"] = Convert.ToInt32(DbHelper.ExecuteScalar(
                        "SELECT COUNT(*) FROM Claims WHERE Status IN ('Pending', 'MoreProof')"));
                    badges["StudentReports"] = Convert.ToInt32(DbHelper.ExecuteScalar(
                        "SELECT COUNT(*) FROM Reports WHERE ReportType = 'Found' AND Status = 'NotTurnedIn'"));
                }

                if (IsHandleCreated && !IsDisposed)
                    BeginInvoke(new Action<Dictionary<string, int>>(ShowBadges), badges);
            }
            catch (Exception)
            {
                // Badges are only a hint; the pages show the real numbers
            }
        }

        private void ShowBadges(Dictionary<string, int> badges)
        {
            foreach (KeyValuePair<string, int> badge in badges)
                navRail.SetBadge(badge.Key, badge.Value);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            Theme.ThemeChanged -= Theme_ThemeChanged;
            base.OnFormClosed(e);
        }
    }
}
