using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using iFOUND.Controls;
using iFOUND.Data;
using iFOUND.UI;

namespace iFOUND
{
    // First window of the app. Program.cs opens the main window when this returns OK.
    public partial class SignInForm : Form
    {
        private bool errorShown = false;

        public SignInForm()
        {
            InitializeComponent();
            Theme.ThemeChanged += Theme_ThemeChanged;
            // The link continues the sentence, so it starts where the text ends
            lnkTerms.Left = lblTermsLead.Left + lblTermsLead.PreferredWidth + 4;
        }

        private void SignInForm_Load(object sender, EventArgs e)
        {
            // Small screens get a maximized window (the screenshot tool places the window itself)
            Rectangle work = Screen.FromControl(this).WorkingArea;
            if (StartPosition == FormStartPosition.CenterScreen && (Width > work.Width || Height > work.Height))
                WindowState = FormWindowState.Maximized;

            Theme.ApplyToWindow(this);
            ShowThemeButton();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Theme.ApplyToWindow(this);
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtBoxIDNumber.Text.Trim().Length == 0)
                    throw new InvalidInputException("Type your student or employee number.");
                if (txtBoxPassword.Text.Length == 0)
                    throw new InvalidInputException("Type your password.");

                Session.CurrentUser = UserRepository.SignIn(txtBoxIDNumber.Text.Trim(), txtBoxPassword.Text);
                DialogResult = DialogResult.OK;
            }
            catch (InvalidInputException ex)
            {
                ShowSignInError(ex.Message);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "The database had a problem logging you in.\n\n" + ex.Message, "iFOUND",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // The message goes under the password box, and the buttons below move down to make room
        private void ShowSignInError(string message)
        {
            lblError.Text = message;
            if (!errorShown)
            {
                errorShown = true;
                icoError.Visible = true;
                lblError.Visible = true;
                pnlActions.Top += 36;
                pnlForm.Height += 36;
                pnlForm.Top -= 18;
            }

            bool numberMissing = txtBoxIDNumber.Text.Trim().Length == 0;
            txtBoxIDNumber.HasError = numberMissing;
            txtBoxPassword.HasError = !numberMissing;
            if (numberMissing)
            {
                txtBoxIDNumber.Focus();
            }
            else
            {
                txtBoxPassword.Focus();
                txtBoxPassword.SelectAll();
            }
        }

        private void HideSignInError()
        {
            txtBoxIDNumber.HasError = false;
            txtBoxPassword.HasError = false;
            if (!errorShown)
                return;
            errorShown = false;
            icoError.Visible = false;
            lblError.Visible = false;
            pnlActions.Top -= 36;
            pnlForm.Height -= 36;
            pnlForm.Top += 18;
        }

        private void txtBox_TextChanged(object sender, EventArgs e)
        {
            HideSignInError();
        }

        // Demo links fill in one of the sample accounts from the seed data
        private void lnkAdmin_Click(object sender, EventArgs e)
        {
            FillDemoAccount("EMP-0201");
        }

        private void lnkFaculty_Click(object sender, EventArgs e)
        {
            FillDemoAccount("EMP-0214");
        }

        private void lnkStudent_Click(object sender, EventArgs e)
        {
            FillDemoAccount("02000187654");
        }

        // Paolo Sy has never signed in, so he still has the temporary password
        private void lnkFirstSignIn_Click(object sender, EventArgs e)
        {
            FillDemoAccount("02000191122");
        }

        private void lnkTerms_Click(object sender, EventArgs e)
        {
            using (TermsDialog dialog = new TermsDialog())
                DialogHost.ShowModal(this, dialog);
        }

        private void FillDemoAccount(string idNumber)
        {
            txtBoxIDNumber.Text = idNumber;
            txtBoxPassword.Text = "";
            txtBoxPassword.Focus();
        }

        private void btnTheme_Click(object sender, EventArgs e)
        {
            Theme.SetDark(!Theme.IsDark);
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
            btnTheme.Left = pnlRight.Width - 20 - btnTheme.Width;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            Theme.ThemeChanged -= Theme_ThemeChanged;
            base.OnFormClosed(e);
        }
    }
}
