using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using iFOUND.Controls;
using iFOUND.Data;
using iFOUND.UI;

namespace iFOUND
{
    public partial class AccountSettingsForm : PageForm
    {
        private string savedTheme = "System";

        // Designer sizes, so a bigger window keeps the footer at the bottom and the theme choices in one row
        private int designHeight;
        private Control[] footer;
        private int[] footerTops;
        private Control[] themeOptions;
        private int[] themeOptionWidths;
        private Control[] themeParts;
        private int[] themePartLefts;

        public AccountSettingsForm()
        {
            InitializeComponent();

            designHeight = ClientSize.Height;
            footer = new Control[] { pnlFooterLine, lblSaveMessage, btnCancel, btnSave };
            footerTops = new int[footer.Length];
            for (int i = 0; i < footer.Length; i++)
                footerTops[i] = footer[i].Top;
            themeOptions = new Control[] { pnlLight, pnlDark, pnlSystem };
            themeOptionWidths = new int[themeOptions.Length];
            for (int i = 0; i < themeOptions.Length; i++)
                themeOptionWidths[i] = themeOptions[i].Width;
            themeParts = new Control[] { rdoLight, icoLight, lblLight, rdoDark, icoDark, lblDark, rdoSystem, icoSystem, lblSystem };
            themePartLefts = new int[themeParts.Length];
            for (int i = 0; i < themeParts.Length; i++)
                themePartLefts[i] = themeParts[i].Left;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (themeParts != null)
                FitToWindow();
        }

        // Runs after the page has been widened to the window
        private void FitToWindow()
        {
            int extraHeight = Math.Max(0, ClientSize.Height - designHeight);
            for (int i = 0; i < footer.Length; i++)
                footer[i].Top = footerTops[i] + extraHeight;
            btnCancel.Left = btnSave.Left - 10 - btnCancel.Width;

            // The three theme choices share the row in their designed proportions, 8px apart
            int left = pnlLight.Left;
            int right = pnlAppearance.ClientSize.Width - left;
            int designTotal = 0;
            foreach (int width in themeOptionWidths)
                designTotal += width;
            int total = right - left - 8 * (themeOptions.Length - 1);
            for (int i = 0; i < themeOptions.Length; i++)
            {
                themeOptions[i].Left = left;
                if (i == themeOptions.Length - 1)
                    themeOptions[i].Width = right - left;
                else
                    themeOptions[i].Width = themeOptionWidths[i] * total / designTotal;
                left = themeOptions[i].Right + 8;
            }

            // Each choice keeps its radio, icon and name centered
            for (int i = 0; i < themeParts.Length; i++)
            {
                int option = Array.IndexOf(themeOptions, themeParts[i].Parent);
                themeParts[i].Left = themePartLefts[i] + (themeOptions[option].Width - themeOptionWidths[option]) / 2;
            }
        }

        public override void OnPageShown(object data)
        {
            if (IsDesignMode)
                return;
            LoadAccount();
        }

        public override void RefreshPage()
        {
            if (IsDesignMode)
                return;
            LoadAccount();
        }

        private void LoadAccount()
        {
            DataRow row;
            try
            {
                row = UserRepository.GetMyAccount(Session.CurrentUser.UserID);
            }
            catch (SqlException ex)
            {
                ShowError("Your account details could not be loaded.\n\n" + ex.Message);
                return;
            }
            if (row == null)
                return;
            DisplayAccount(row);
        }

        private void DisplayAccount(DataRow row)
        {
            string context = row["FullName"] + " · " + row["Role"];
            if (row["LastSignIn"] != DBNull.Value)
                context += " · Last login " + WhenText(Convert.ToDateTime(row["LastSignIn"]));
            lblContext.Text = context;

            lblFullName.Text = row["FullName"].ToString();
            lblStudentNo.Text = row["IDNumber"].ToString();
            bool student = row["Role"].ToString() == "Student";
            lblStudentNoCaption.Text = student ? "Student number" : "Employee number";
            lblCourseCaption.Text = student ? "Course" : "Department";

            // Only an admin can change these, in Accounts
            ShowLocked(lblCourse, row["CourseOrDept"]);
            ShowLocked(lblContact, row["ContactNumber"]);
            ShowLocked(lblEmail, row["Email"]);

            txtBoxCurrent.Text = "";
            txtBoxNew.Text = "";
            txtBoxConfirm.Text = "";
            ShowRules();

            savedTheme = row["Theme"].ToString();
            rdoLight.Checked = savedTheme == "Light";
            rdoDark.Checked = savedTheme == "Dark";
            rdoSystem.Checked = savedTheme != "Light" && savedTheme != "Dark";
            ShowThemeChoice();

            ClearErrors();
            lblSaveMessage.Text = "";
        }

        private void ShowLocked(ThemedLabel label, object value)
        {
            string text = value == DBNull.Value ? "" : value.ToString().Trim();
            label.Text = text.Length > 0 ? text : "Not added";
            label.ForeRole = text.Length > 0 ? ColorRole.Ink : ColorRole.Ink2;
        }

        private string WhenText(DateTime time)
        {
            if (time.Date == AppClock.Today)
                return "today, " + time.ToString("h:mm tt");
            if (time.Date == AppClock.Today.AddDays(-1))
                return "yesterday, " + time.ToString("h:mm tt");
            return time.ToString("MMM d, yyyy, h:mm tt");
        }

        private void txtBoxNew_TextChanged(object sender, EventArgs e)
        {
            ShowRules();
        }

        // The two rules under the new password turn green as they are met
        private void ShowRules()
        {
            string password = txtBoxNew.Text;
            bool hasDigit = false;
            foreach (char c in password)
            {
                if (char.IsDigit(c))
                    hasDigit = true;
            }
            ShowRule(icoRuleLength, lblRuleLength, password.Length >= 8);
            ShowRule(icoRuleNumber, lblRuleNumber, hasDigit);
        }

        private void ShowRule(IconBox icon, ThemedLabel label, bool met)
        {
            icon.Icon = met ? FaIcon.CircleCheck : FaIcon.Circle;
            icon.IconRegular = !met;
            icon.ForeRole = met ? ColorRole.OkText : ColorRole.Ink2;
            label.ForeRole = met ? ColorRole.OkText : ColorRole.Ink2;
        }

        private void ThemeOption_Click(object sender, EventArgs e)
        {
            Control option = (Control)sender;
            if (!(option is ThemedPanel))
                option = option.Parent;

            if (option == pnlLight)
                rdoLight.Checked = true;
            else if (option == pnlDark)
                rdoDark.Checked = true;
            else
                rdoSystem.Checked = true;
        }

        // The three options sit in separate boxes, so the radio buttons are kept exclusive here
        private void ThemeOption_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton picked = (RadioButton)sender;
            if (picked.Checked)
            {
                if (picked != rdoLight) rdoLight.Checked = false;
                if (picked != rdoDark) rdoDark.Checked = false;
                if (picked != rdoSystem) rdoSystem.Checked = false;
            }
            ShowThemeChoice();
        }

        private void ShowThemeChoice()
        {
            ShowOption(pnlLight, icoLight, lblLight, rdoLight.Checked);
            ShowOption(pnlDark, icoDark, lblDark, rdoDark.Checked);
            ShowOption(pnlSystem, icoSystem, lblSystem, rdoSystem.Checked);
        }

        private void ShowOption(ThemedPanel option, IconBox icon, ThemedLabel label, bool on)
        {
            option.BackRole = on ? ColorRole.ChipOn : ColorRole.Surface;
            option.BorderRole = on ? ColorRole.ChipOnLine : ColorRole.Ctl;
            icon.ForeRole = on ? ColorRole.ChipOnInk : ColorRole.Ink;
            label.ForeRole = on ? ColorRole.ChipOnInk : ColorRole.Ink;
            label.Font = AppFonts.Get(on ? AppFonts.RubikSemiBold : AppFonts.RubikMedium, 14F);
        }

        private string PickedTheme()
        {
            if (rdoLight.Checked)
                return "Light";
            if (rdoDark.Checked)
                return "Dark";
            return "System";
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            GoTo("StudentHome");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            ClearErrors();
            lblSaveMessage.Text = "";

            string current = txtBoxCurrent.Text;
            string newPassword = txtBoxNew.Text;
            bool changingPassword = current.Length > 0 || newPassword.Length > 0 || txtBoxConfirm.Text.Length > 0;
            int userID = Session.CurrentUser.UserID;

            try
            {
                if (changingPassword)
                {
                    if (current.Length == 0)
                        throw new FieldException(txtBoxCurrent, "Type your current password first.");
                    string problem = PasswordHelper.CheckStrength(newPassword);
                    if (problem != null)
                        throw new FieldException(txtBoxNew, problem);
                    if (txtBoxConfirm.Text != newPassword)
                        throw new FieldException(txtBoxConfirm, "The new passwords don’t match. Type it again.");
                    if (!UserRepository.CheckPassword(userID, current))
                        throw new FieldException(txtBoxCurrent, "That isn’t your current password. Check Caps Lock and try again.");
                }

                if (changingPassword)
                    UserRepository.ChangePassword(userID, newPassword);

                string theme = PickedTheme();
                if (theme != savedTheme)
                {
                    UserRepository.SaveTheme(userID, theme);
                    savedTheme = theme;
                    Session.CurrentUser.Theme = theme;
                    Theme.SetFromSetting(theme);
                }
            }
            catch (FieldException ex)
            {
                ex.Field.HasError = true;
                ex.Field.Focus();
                ShowSaveMessage(ex.Message, false);
                return;
            }
            catch (InvalidInputException ex)
            {
                ShowSaveMessage(ex.Message, false);
                return;
            }
            catch (SqlException ex)
            {
                ShowError("Your changes could not be saved.\n\n" + ex.Message);
                return;
            }

            txtBoxCurrent.Text = "";
            txtBoxNew.Text = "";
            txtBoxConfirm.Text = "";
            ShowSaveMessage(changingPassword ? "Your changes and new password are saved." : "Your changes are saved.", true);
        }

        private void ShowSaveMessage(string message, bool good)
        {
            lblSaveMessage.ForeRole = good ? ColorRole.OkText : ColorRole.Bad;
            lblSaveMessage.Text = message;
        }

        private void ClearErrors()
        {
            txtBoxCurrent.HasError = false;
            txtBoxNew.HasError = false;
            txtBoxConfirm.HasError = false;
        }


        // Carries the field to mark red along with the message
        private class FieldException : Exception
        {
            public InputBox Field;

            public FieldException(InputBox field, string message)
                : base(message)
            {
                Field = field;
            }
        }
    }
}
