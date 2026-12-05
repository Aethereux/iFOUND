using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using iFOUND.Controls;
using iFOUND.Data;
using iFOUND.UI;

namespace iFOUND
{
    // Shown after sign-in while Users.MustChangePassword is 1. OK = password changed, Cancel = signed out.
    public partial class FirstLoginForm : Form
    {
        private bool triedSave = false;

        public FirstLoginForm()
        {
            InitializeComponent();
            Theme.ThemeChanged += Theme_ThemeChanged;
        }

        private void FirstLoginForm_Load(object sender, EventArgs e)
        {
            // Small screens get a maximized window (the screenshot tool places the window itself)
            Rectangle work = Screen.FromControl(this).WorkingArea;
            if (StartPosition == FormStartPosition.CenterScreen && (Width > work.Width || Height > work.Height))
                WindowState = FormWindowState.Maximized;

            Theme.ApplyToWindow(this);
            ShowThemeButton();

            User user = Session.CurrentUser;
            if (user != null)
            {
                lblWelcome.Text = "Welcome to iFOUND, " + user.FirstName;
                lblSignedIn.Text = "Logged in as " + user.IDNumber;
            }
            CheckRules();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Theme.ApplyToWindow(this);
        }

        // Updates the three rules under the boxes and returns true when all of them pass
        private bool CheckRules()
        {
            string password = txtBoxNewPassword.Text;
            bool started = triedSave || password.Length > 0 || txtBoxConfirm.Text.Length > 0;

            bool longEnough = password.Length >= 8;
            bool hasNumber = false;
            foreach (char c in password)
            {
                if (char.IsDigit(c))
                    hasNumber = true;
            }
            bool matches = password.Length > 0 && password == txtBoxConfirm.Text;

            ShowRule(icoRule1, lblRule1, longEnough, started);
            ShowRule(icoRule2, lblRule2, hasNumber, started);
            ShowRule(icoRule3, lblRule3, matches, started);
            lblRule3.Text = matches ? "Passwords match" : "Passwords don’t match yet";
            txtBoxConfirm.HasError = txtBoxConfirm.Text.Length > 0 && !matches;
            return longEnough && hasNumber && matches;
        }

        // Grey dot before anything is typed, green check when done, red cross when not
        private void ShowRule(IconBox icon, ThemedLabel label, bool done, bool started)
        {
            ColorRole color = !started ? ColorRole.Ink2 : (done ? ColorRole.OkText : ColorRole.Bad);
            icon.ForeRole = color;
            label.ForeRole = color;
            if (!started)
            {
                icon.Icon = FaIcon.Circle;
                icon.IconSize = 6F;
            }
            else
            {
                icon.Icon = done ? FaIcon.Check : FaIcon.Xmark;
                icon.IconSize = 14F;
            }
            FontStyle style = started && !done ? FontStyle.Bold : FontStyle.Regular;
            if (label.Font.Style != style)
                label.Font = new Font(AppFonts.Nunito, 14F, style, GraphicsUnit.Pixel);
        }

        private void txtBoxPassword_TextChanged(object sender, EventArgs e)
        {
            if (CheckRules())
            {
                icoStatus.Visible = false;
                lblStatus.Visible = false;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            triedSave = true;
            try
            {
                if (!CheckRules())
                    throw new InvalidInputException("Fix the items in red first");

                string problem = PasswordHelper.CheckStrength(txtBoxNewPassword.Text);
                if (problem != null)
                    throw new InvalidInputException(problem);

                int userID = Session.CurrentUser.UserID;
                if (UserRepository.CheckPassword(userID, txtBoxNewPassword.Text))
                    throw new InvalidInputException("Pick a password that is different from the temporary one.");

                UserRepository.ChangePassword(userID, txtBoxNewPassword.Text);
                Session.CurrentUser.MustChangePassword = false;
                DialogResult = DialogResult.OK;
            }
            catch (InvalidInputException ex)
            {
                lblStatus.Text = ex.Message;
                icoStatus.Visible = true;
                lblStatus.Visible = true;
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "The database had a problem saving your password.\n\n" + ex.Message, "iFOUND",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTheme_Click(object sender, EventArgs e)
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

        private void Theme_ThemeChanged(object sender, EventArgs e)
        {
            Theme.ApplyToWindow(this);
            ShowThemeButton();
        }

        private void ShowThemeButton()
        {
            if (Theme.IsDark)
            {
                btnTheme.Text = "Light mode";
                btnTheme.Icon = FaIcon.Sun;
                btnTheme.Padding = new Padding(12, 0, 0, 0);
                btnTheme.IconGap = 6;
                btnTheme.Width = 121;
            }
            else
            {
                btnTheme.Text = "Dark mode";
                btnTheme.Icon = FaIcon.Moon;
                btnTheme.Padding = new Padding(10, 0, 0, 0);
                btnTheme.IconGap = 5;
                btnTheme.Width = 114;
            }
            btnTheme.Left = pnlPage.Width - 20 - btnTheme.Width;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            Theme.ThemeChanged -= Theme_ThemeChanged;
            base.OnFormClosed(e);
        }
    }
}
