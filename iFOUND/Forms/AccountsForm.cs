using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using iFOUND.Controls;
using iFOUND.Data;
using iFOUND.UI;

namespace iFOUND
{
    public partial class AccountsForm : PageForm
    {
        // Cards are shown 50 at a time; "Show more" adds the next 50
        private const int PageSize = 50;
        private const int RowHeight = 59;
        private const int StudentNumberLength = 11;

        private DataTable accounts;
        private int shownCount;
        private string filter = "All";
        private int selectedUserID;
        private bool creating;
        private bool selectedIsActive;

        public AccountsForm()
        {
            InitializeComponent();
        }

        public override void OnPageShown(object data)
        {
            if (IsDesignMode)
                return;

            string text = data == null ? "" : data.ToString().Trim();
            try
            {
                LoadCounts();
                LoadAccounts();

                if (text == "create")
                {
                    StartCreate();
                    return;
                }

                // An ID number opens that account; any other text is searched for
                int userID = text.Length > 0 ? UserRepository.FindUserID(text) : 0;
                if (userID == 0 && text.Length > 0)
                    txtBoxSearch.Text = text;
                if (userID == 0 && accounts.Rows.Count > 0)
                    userID = Convert.ToInt32(accounts.Rows[0]["UserID"]);
                if (userID == 0)
                    userID = Session.CurrentUser.UserID;
                ShowAccount(userID);
            }
            catch (SqlException ex)
            {
                ShowError("The accounts could not be loaded.\n\n" + ex.Message);
            }
        }

        public override void RefreshPage()
        {
            if (IsDesignMode)
                return;

            try
            {
                LoadCounts();
                LoadAccounts();
                if (!creating && selectedUserID > 0)
                    ShowAccount(selectedUserID);
            }
            catch (SqlException ex)
            {
                ShowError("The accounts could not be loaded.\n\n" + ex.Message);
            }
        }

        private void LoadCounts()
        {
            DataRow counts = UserRepository.GetAccountCounts();
            chipAll.Text = "All " + Convert.ToInt32(counts["AllCount"]).ToString("N0");
            chipStudents.Text = "Students " + Convert.ToInt32(counts["StudentCount"]).ToString("N0");
            chipFaculty.Text = "Faculty " + Convert.ToInt32(counts["FacultyCount"]).ToString("N0");
            chipAdmins.Text = "Admins " + Convert.ToInt32(counts["AdminCount"]).ToString("N0");
            chipActive.Text = "Active " + Convert.ToInt32(counts["ActiveCount"]).ToString("N0");
            chipDeactivated.Text = "Deactivated " + Convert.ToInt32(counts["DeactivatedCount"]).ToString("N0");
            LayoutChips();
        }

        // The chips wrap like the design: each one is as wide as its text
        private void LayoutChips()
        {
            Chip[] chips = { chipAll, chipStudents, chipFaculty, chipAdmins, chipActive, chipDeactivated };
            int x = 16;
            int y = 185;
            foreach (Chip chip in chips)
            {
                chip.Font = AppFonts.Get(chip.Selected ? AppFonts.RubikSemiBold : AppFonts.RubikMedium, 12.5f);
                chip.Width = TextRenderer.MeasureText(chip.Text, chip.Font, Size.Empty, TextFormatFlags.NoPadding).Width + 10;
                if (x + chip.Width > 373)
                {
                    x = 16;
                    y += 38;
                }
                chip.Location = new Point(x, y);
                x += chip.Width + 6;
            }
        }

        private void LoadAccounts()
        {
            accounts = UserRepository.GetAccounts(filter, txtBoxSearch.Text.Trim());
            shownCount = Math.Min(PageSize, accounts.Rows.Count);
            DisplayAccounts();
        }

        private void DisplayAccounts()
        {
            int scrollTop = -pnlRows.AutoScrollPosition.Y;
            pnlRows.SuspendLayout();
            for (int i = pnlRows.Controls.Count - 1; i >= 0; i--)
            {
                AccountRowCard old = pnlRows.Controls[i] as AccountRowCard;
                if (old != null)
                {
                    pnlRows.Controls.Remove(old);
                    old.Dispose();
                }
            }
            pnlRows.AutoScrollPosition = new Point(0, 0);

            bool hasMore = shownCount < accounts.Rows.Count;
            int listHeight = shownCount * RowHeight + (hasMore ? 64 : 0);
            int width = pnlRows.Width;
            if (listHeight > pnlRows.Height)
                width -= SystemInformation.VerticalScrollBarWidth;

            for (int i = 0; i < shownCount; i++)
            {
                AccountRowCard card = new AccountRowCard();
                card.SetAccount(accounts.Rows[i]);
                card.Location = new Point(0, i * RowHeight);
                card.Width = width;
                card.Selected = card.UserID == selectedUserID;
                card.Click += new EventHandler(card_Click);
                pnlRows.Controls.Add(card);
            }

            btnShowMore.Visible = hasMore;
            btnShowMore.Text = "Show more accounts (" + (accounts.Rows.Count - shownCount).ToString("N0") + " left)";
            btnShowMore.SetBounds(16, shownCount * RowHeight + 12, width - 32, 40);
            emptyAccounts.Visible = accounts.Rows.Count == 0;
            pnlRows.ResumeLayout();

            if (scrollTop > 0)
                pnlRows.AutoScrollPosition = new Point(0, scrollTop);
        }

        private void HighlightCard(int userID)
        {
            foreach (Control c in pnlRows.Controls)
            {
                AccountRowCard card = c as AccountRowCard;
                if (card != null)
                    card.Selected = card.UserID == userID;
            }
        }

        private void ShowAccount(int userID)
        {
            DataRow row = UserRepository.GetAccount(userID);
            if (row == null)
                return;

            creating = false;
            selectedUserID = userID;
            selectedIsActive = Convert.ToBoolean(row["IsActive"]);
            HighlightCard(userID);

            string role = row["Role"].ToString();
            User user = new User();
            user.FullName = row["FullName"].ToString();
            lblAvatar.Text = user.Initials;
            lblAccountName.Text = user.FullName;
            lblAccountStatus.Text = role + " · " + (selectedIsActive ? "Active" : "Deactivated");

            txtBoxFullName.Text = user.FullName;
            txtBoxIDNumber.Text = row["IDNumber"].ToString();
            cboRole.SelectedItem = role;
            SetCourse(row["CourseOrDept"] == DBNull.Value ? "" : row["CourseOrDept"].ToString());
            txtBoxContact.Text = row["ContactNumber"] == DBNull.Value ? "" : row["ContactNumber"].ToString();
            txtBoxEmail.Text = row["Email"] == DBNull.Value ? "" : row["Email"].ToString();

            // A NULL date means the office set the password and the owner hasn't changed it yet
            if (row["PasswordChangedOn"] == DBNull.Value)
            {
                lblPasswordInfo.Text = "Still using a temporary password from the office.";
            }
            else
            {
                string owner = role == "Student" ? "student" : "account owner";
                lblPasswordInfo.Text = "Last changed " + ShortDate(Convert.ToDateTime(row["PasswordChangedOn"])) + ". Set by the " + owner + ".";
            }
            btnResetPassword.Visible = true;
            lblResetHelp.Top = btnResetPassword.Bottom + 8;
            lblResetHelp.Text = "Gives a temporary password. It must be changed at the next login.";

            string lastSignIn = "never logged in";
            if (row["LastSignIn"] != DBNull.Value)
                lastSignIn = "last login " + WhenText(Convert.ToDateTime(row["LastSignIn"]));
            lblActivityInfo.Text = Plural(Convert.ToInt32(row["ClaimCount"]), "claim") + " · " +
                Plural(Convert.ToInt32(row["ReportCount"]), "report") + " · " + lastSignIn;
            btnActivityLog.Visible = true;

            if (selectedIsActive)
            {
                btnDeactivate.Text = "Deactivate account";
                btnDeactivate.Kind = ButtonKind.Decline;
                btnDeactivate.Icon = FaIcon.UserSlash;
            }
            else
            {
                btnDeactivate.Text = "Turn account back on";
                btnDeactivate.Kind = ButtonKind.ApproveOutline;
                btnDeactivate.Icon = FaIcon.UserCheck;
            }
            FitDeactivateButton();
            // You can't turn off your own account
            btnDeactivate.Visible = userID != Session.CurrentUser.UserID;

            btnSave.Text = "Save changes";
            btnSave.Icon = FaIcon.FloppyDisk;
        }

        private void FitDeactivateButton()
        {
            btnDeactivate.Width = TextRenderer.MeasureText(btnDeactivate.Text, btnDeactivate.Font).Width + 52;
        }

        // A bigger window widens every column. The name stays beside its avatar, Cancel beside Save,
        // the footer at the bottom, and the cards as wide as the list.
        private void AccountsForm_Resize(object sender, EventArgs e)
        {
            lblAccountName.Left = lblAvatar.Right + 14;
            lblAccountStatus.Left = lblAccountName.Left;
            pnlFooter.Top = ClientSize.Height - pnlFooter.Height;
            btnCancel.Left = btnSave.Left - 10 - btnCancel.Width;
            FitDeactivateButton();
            LayoutChips();

            foreach (Control c in pnlRows.Controls)
            {
                AccountRowCard card = c as AccountRowCard;
                if (card != null)
                    card.Width = pnlRows.ClientSize.Width;
            }
            if (btnShowMore.Visible)
                btnShowMore.Width = pnlRows.ClientSize.Width - 32;
        }

        private void StartCreate()
        {
            creating = true;
            selectedUserID = 0;
            HighlightCard(0);

            lblAccountName.Text = "New account";
            lblAccountStatus.Text = "Fill in the details, then create the account.";
            txtBoxFullName.Text = "";
            txtBoxIDNumber.Text = "";
            cboRole.SelectedItem = "Student";
            cboCourse.SelectedIndex = -1;
            txtBoxContact.Text = "";
            txtBoxEmail.Text = "";
            lblAvatar.Text = "+";

            lblPasswordInfo.Text = "A temporary password is made when you create the account.";
            btnResetPassword.Visible = false;
            lblResetHelp.Text = "Give it to the owner. They must change it on their first login.";
            lblResetHelp.Top = btnResetPassword.Top;
            lblActivityInfo.Text = "No activity yet.";
            btnActivityLog.Visible = false;

            btnDeactivate.Visible = false;
            btnSave.Text = "Create account";
            btnSave.Icon = FaIcon.UserPlus;
            txtBoxFullName.Focus();
        }

        private void SetCourse(string course)
        {
            if (course.Length == 0)
            {
                cboCourse.SelectedIndex = -1;
                return;
            }
            if (!cboCourse.Items.Contains(course))
                cboCourse.Items.Add(course);
            cboCourse.SelectedItem = course;
        }

        private static string Plural(int count, string word)
        {
            return count.ToString() + " " + word + (count == 1 ? "" : "s");
        }

        private static string ShortDate(DateTime date)
        {
            if (date.Year == AppClock.Today.Year)
                return date.ToString("MMM d");
            return date.ToString("MMM d, yyyy");
        }

        private static string WhenText(DateTime time)
        {
            if (time.Date == AppClock.Today)
                return "today " + time.ToString("h:mm tt");
            if (time.Date == AppClock.Today.AddDays(-1))
                return "yesterday " + time.ToString("h:mm tt");
            return ShortDate(time);
        }

        private void card_Click(object sender, EventArgs e)
        {
            AccountRowCard card = (AccountRowCard)sender;
            try
            {
                ShowAccount(card.UserID);
            }
            catch (SqlException ex)
            {
                ShowError("The account could not be loaded.\n\n" + ex.Message);
            }
        }

        private void chipFilter_SelectedChanged(object sender, EventArgs e)
        {
            Chip chip = (Chip)sender;
            if (!chip.Selected || IsDesignMode)
                return;

            filter = chip.Tag.ToString();
            LayoutChips();
            try
            {
                LoadAccounts();
            }
            catch (SqlException ex)
            {
                ShowError("The accounts could not be loaded.\n\n" + ex.Message);
            }
        }

        private void txtBoxSearch_TextChanged(object sender, EventArgs e)
        {
            if (IsDesignMode || accounts == null)
                return;
            try
            {
                LoadAccounts();
            }
            catch (SqlException ex)
            {
                ShowError("The accounts could not be loaded.\n\n" + ex.Message);
            }
        }

        private void btnShowMore_Click(object sender, EventArgs e)
        {
            shownCount = Math.Min(shownCount + PageSize, accounts.Rows.Count);
            DisplayAccounts();
        }

        private void txtBoxFullName_TextChanged(object sender, EventArgs e)
        {
            // While creating, the avatar shows the initials as they are typed
            if (!creating)
                return;
            User user = new User();
            user.FullName = txtBoxFullName.Text;
            lblAvatar.Text = txtBoxFullName.Text.Trim().Length == 0 ? "+" : user.Initials;
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            StartCreate();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string fullName = txtBoxFullName.Text.Trim();
            string idNumber = txtBoxIDNumber.Text.Trim();
            string role = cboRole.SelectedIndex >= 0 ? cboRole.SelectedItem.ToString() : "";
            string course = cboCourse.SelectedIndex >= 0 ? cboCourse.SelectedItem.ToString() : "";
            int me = Session.CurrentUser.UserID;

            try
            {
                if (creating)
                {
                    string password = UserRepository.NewTemporaryPassword();
                    int newID = UserRepository.CreateAccount(idNumber, fullName, role, course,
                        txtBoxContact.Text.Trim(), txtBoxEmail.Text.Trim(), password, me);
                    MessageBox.Show(this, "Created the account of " + fullName + ".\n\nTemporary password: " + password +
                        "\n\nGive it to the owner. They must change it on their first login.",
                        "iFOUND", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    selectedUserID = newID;
                    creating = false;
                }
                else
                {
                    UserRepository.UpdateAccount(selectedUserID, idNumber, fullName, role, course,
                        txtBoxContact.Text.Trim(), txtBoxEmail.Text.Trim(), me);
                    MessageBox.Show(this, "Saved the changes to the account of " + fullName + ".",
                        "iFOUND", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                RefreshPage();
            }
            catch (InvalidInputException ex)
            {
                ShowError(ex.Message);
            }
            catch (SqlException ex)
            {
                ShowError("The account could not be saved.\n\n" + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // Cancel on a new account goes back to the account that was open before
            if (creating && accounts != null && accounts.Rows.Count > 0)
            {
                ShowAccount(Convert.ToInt32(accounts.Rows[0]["UserID"]));
                return;
            }
            GoTo("AdminHome");
        }

        private void btnResetPassword_Click(object sender, EventArgs e)
        {
            string name = lblAccountName.Text;
            DialogResult answer = MessageBox.Show(this, "Reset the password of " + name + "?\n\nThe old password stops working right away.",
                "iFOUND", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes)
                return;

            try
            {
                string password = UserRepository.NewTemporaryPassword();
                UserRepository.ResetPassword(selectedUserID, password, Session.CurrentUser.UserID);
                MessageBox.Show(this, "New temporary password for " + name + ": " + password +
                    "\n\nGive it to the owner. They must change it on their next login.",
                    "iFOUND", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ShowAccount(selectedUserID);
            }
            catch (InvalidInputException ex)
            {
                ShowError(ex.Message);
                RefreshPage();
            }
            catch (SqlException ex)
            {
                ShowError("The password could not be reset.\n\n" + ex.Message);
            }
        }

        private void btnDeactivate_Click(object sender, EventArgs e)
        {
            string name = lblAccountName.Text;
            try
            {
                if (selectedIsActive)
                {
                    DialogResult answer = MessageBox.Show(this, "Deactivate the account of " + name + "?\n\n" +
                        "They can't log in anymore, and their open claims are withdrawn.",
                        "iFOUND", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (answer != DialogResult.Yes)
                        return;
                    UserRepository.Deactivate(selectedUserID, Session.CurrentUser.UserID);
                }
                else
                {
                    UserRepository.Reactivate(selectedUserID, Session.CurrentUser.UserID);
                }
                RefreshPage();
            }
            catch (InvalidInputException ex)
            {
                ShowError(ex.Message);
                RefreshPage();
            }
            catch (SqlException ex)
            {
                // usp_DeactivateUser sends messages written for the user
                ShowError(ex.Message);
            }
        }

        private void btnActivityLog_Click(object sender, EventArgs e)
        {
            GoTo("ActivityLog", lblAccountName.Text);
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            if (dlgOpenClassList.ShowDialog(this) != DialogResult.OK)
                return;

            DataTable rows = new DataTable();
            rows.Columns.Add("LineNumber", typeof(int));
            rows.Columns.Add("IDNumber");
            rows.Columns.Add("FullName");
            rows.Columns.Add("CourseOrDept");
            rows.Columns.Add("ContactNumber");
            rows.Columns.Add("Email");
            rows.Columns.Add("TempPassword");

            try
            {
                // IT1811 files and streams: read the class list one line at a time
                using (StreamReader reader = new StreamReader(dlgOpenClassList.FileName, ClassListEncoding(dlgOpenClassList.FileName)))
                {
                    string line;
                    int lineNumber = 0;
                    while ((line = reader.ReadLine()) != null)
                    {
                        lineNumber++;
                        if (line.Trim().Length == 0)
                            continue;
                        if (lineNumber == 1 && line.StartsWith("IDNumber", StringComparison.OrdinalIgnoreCase))
                            continue;

                        string[] parts = SplitCsvLine(line);
                        if (string.Join("", parts).Trim().Length == 0)
                            continue;
                        if (parts.Length != 5)
                            throw new InvalidInputException("Line " + lineNumber.ToString() + ": expected 5 values " +
                                "(IDNumber, FullName, CourseOrDept, ContactNumber, Email) but found " + parts.Length.ToString() +
                                ".\n\nNothing was imported. Fix the file and try again.");

                        rows.Rows.Add(lineNumber, StudentNumber(parts[0].Trim()), parts[1].Trim(), parts[2].Trim(),
                            parts[3].Trim(), parts[4].Trim(), UserRepository.NewTemporaryPassword());
                    }
                }

                if (rows.Rows.Count == 0)
                    throw new InvalidInputException("The file has no students in it.");

                int count = UserRepository.ImportStudents(rows, Session.CurrentUser.UserID);
                MessageBox.Show(this, "Created " + count.ToString() + " student accounts.\n\n" +
                    "Next, save the list of temporary passwords so you can give them out.",
                    "iFOUND", MessageBoxButtons.OK, MessageBoxIcon.Information);
                SavePasswords(rows);

                txtBoxSearch.Text = "";
                chipAll.Selected = true;
                RefreshPage();
            }
            catch (InvalidInputException ex)
            {
                ShowError(ex.Message);
            }
            catch (IOException ex)
            {
                ShowError("The file could not be read.\n\n" + ex.Message);
            }
            catch (SqlException ex)
            {
                ShowError("The class list could not be imported.\n\n" + ex.Message);
            }
        }

        private void SavePasswords(DataTable rows)
        {
            if (dlgSavePasswords.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                using (StreamWriter writer = new StreamWriter(dlgSavePasswords.FileName, false, new UTF8Encoding(true)))
                {
                    writer.WriteLine("IDNumber,FullName,TemporaryPassword");
                    foreach (DataRow row in rows.Rows)
                        writer.WriteLine(row["IDNumber"].ToString() + "," + CsvField(row["FullName"].ToString()) + "," + row["TempPassword"].ToString());
                }
            }
            catch (IOException ex)
            {
                ShowError("The password list could not be saved.\n\n" + ex.Message);
            }
        }

        // Excel saves either "CSV UTF-8" or plain "CSV" (Windows-1252, ANSI).
        // Bytes that are not valid UTF-8 mean the plain kind, so ñ is read right in both.
        private static Encoding ClassListEncoding(string path)
        {
            try
            {
                new UTF8Encoding(false, true).GetString(File.ReadAllBytes(path));
                return Encoding.UTF8;
            }
            catch (DecoderFallbackException)
            {
                return Encoding.GetEncoding(1252);
            }
        }

        // Excel turns 02000187654 into the number 2000187654, so a short all-digit ID gets its leading zeros back
        private static string StudentNumber(string idNumber)
        {
            if (idNumber.Length == 0 || idNumber.Length >= StudentNumberLength)
                return idNumber;
            foreach (char c in idNumber)
            {
                if (!char.IsDigit(c))
                    return idNumber;
            }
            return idNumber.PadLeft(StudentNumberLength, '0');
        }

        // One CSV line into its values. A value in quotes may hold commas, and "" inside quotes is one quote.
        private static string[] SplitCsvLine(string line)
        {
            List<string> values = new List<string>();
            StringBuilder value = new StringBuilder();
            bool inQuotes = false;
            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (c == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        value.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (c == ',' && !inQuotes)
                {
                    values.Add(value.ToString());
                    value.Length = 0;
                }
                else
                {
                    value.Append(c);
                }
            }
            values.Add(value.ToString());
            return values.ToArray();
        }

        // A name like "Cruz, Ana Marie" is written in quotes so the file still has 3 columns
        private static string CsvField(string text)
        {
            if (text.IndexOf(',') < 0 && text.IndexOf('"') < 0)
                return text;
            return "\"" + text.Replace("\"", "\"\"") + "\"";
        }
    }
}
