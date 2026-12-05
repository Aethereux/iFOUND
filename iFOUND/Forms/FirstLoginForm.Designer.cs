namespace iFOUND
{
    partial class FirstLoginForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlPage = new iFOUND.Controls.ThemedPanel();
            this.btnTheme = new iFOUND.Controls.ActionButton();
            this.pnlCard = new iFOUND.Controls.ThemedPanel();
            this.logoMark = new iFOUND.Controls.LogoMark();
            this.lblBrandI = new iFOUND.Controls.ThemedLabel();
            this.lblBrandFound = new iFOUND.Controls.ThemedLabel();
            this.lblOffice = new iFOUND.Controls.ThemedLabel();
            this.lblWelcome = new iFOUND.Controls.ThemedLabel();
            this.lblIntro = new iFOUND.Controls.ThemedLabel();
            this.lblNewPassword = new iFOUND.Controls.ThemedLabel();
            this.txtBoxNewPassword = new iFOUND.Controls.InputBox();
            this.lblConfirm = new iFOUND.Controls.ThemedLabel();
            this.txtBoxConfirm = new iFOUND.Controls.InputBox();
            this.pnlRules = new iFOUND.Controls.ThemedPanel();
            this.icoRule1 = new iFOUND.Controls.IconBox();
            this.lblRule1 = new iFOUND.Controls.ThemedLabel();
            this.icoRule2 = new iFOUND.Controls.IconBox();
            this.lblRule2 = new iFOUND.Controls.ThemedLabel();
            this.icoRule3 = new iFOUND.Controls.IconBox();
            this.lblRule3 = new iFOUND.Controls.ThemedLabel();
            this.btnSave = new iFOUND.Controls.ActionButton();
            this.icoStatus = new iFOUND.Controls.IconBox();
            this.lblStatus = new iFOUND.Controls.ThemedLabel();
            this.pnlDivider = new iFOUND.Controls.ThemedPanel();
            this.lblSignedIn = new iFOUND.Controls.ThemedLabel();
            this.btnSignOut = new iFOUND.Controls.ActionButton();
            this.pnlPage.SuspendLayout();
            this.pnlCard.SuspendLayout();
            this.pnlRules.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlPage
            //
            this.pnlPage.BackRole = iFOUND.UI.ColorRole.Bg;
            this.pnlPage.Controls.Add(this.btnTheme);
            this.pnlPage.Controls.Add(this.pnlCard);
            this.pnlPage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPage.Location = new System.Drawing.Point(0, 0);
            this.pnlPage.Name = "pnlPage";
            this.pnlPage.Size = new System.Drawing.Size(1366, 768);
            this.pnlPage.TabIndex = 0;
            //
            // btnTheme
            //
            this.btnTheme.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTheme.Font = new System.Drawing.Font("Rubik Medium", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnTheme.Icon = iFOUND.UI.FaIcon.Moon;
            this.btnTheme.IconGap = 5;
            this.btnTheme.IconSize = 13.5F;
            this.btnTheme.Kind = iFOUND.Controls.ButtonKind.Neutral;
            this.btnTheme.Location = new System.Drawing.Point(1232, 20);
            this.btnTheme.Name = "btnTheme";
            this.btnTheme.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnTheme.Size = new System.Drawing.Size(114, 40);
            this.btnTheme.TabIndex = 1;
            this.btnTheme.TabStop = false;
            this.btnTheme.Text = "Dark mode";
            this.btnTheme.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTheme.Click += new System.EventHandler(this.btnTheme_Click);
            //
            // pnlCard
            //
            this.pnlCard.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pnlCard.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlCard.Controls.Add(this.logoMark);
            this.pnlCard.Controls.Add(this.lblBrandI);
            this.pnlCard.Controls.Add(this.lblBrandFound);
            this.pnlCard.Controls.Add(this.lblOffice);
            this.pnlCard.Controls.Add(this.lblWelcome);
            this.pnlCard.Controls.Add(this.lblIntro);
            this.pnlCard.Controls.Add(this.lblNewPassword);
            this.pnlCard.Controls.Add(this.txtBoxNewPassword);
            this.pnlCard.Controls.Add(this.lblConfirm);
            this.pnlCard.Controls.Add(this.txtBoxConfirm);
            this.pnlCard.Controls.Add(this.pnlRules);
            this.pnlCard.Controls.Add(this.btnSave);
            this.pnlCard.Controls.Add(this.icoStatus);
            this.pnlCard.Controls.Add(this.lblStatus);
            this.pnlCard.Controls.Add(this.pnlDivider);
            this.pnlCard.Controls.Add(this.lblSignedIn);
            this.pnlCard.Controls.Add(this.btnSignOut);
            this.pnlCard.CornerRadius = 4;
            this.pnlCard.Location = new System.Drawing.Point(453, 79);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(460, 610);
            this.pnlCard.TabIndex = 0;
            //
            // logoMark
            //
            this.logoMark.Location = new System.Drawing.Point(31, 27);
            this.logoMark.LogoStyle = iFOUND.Controls.LogoStyle.Tile;
            this.logoMark.Name = "logoMark";
            this.logoMark.Size = new System.Drawing.Size(36, 36);
            this.logoMark.TabIndex = 6;
            //
            // lblBrandI
            //
            this.lblBrandI.AutoSize = true;
            this.lblBrandI.Font = new System.Drawing.Font("Rubik ExtraBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblBrandI.ForeRole = iFOUND.UI.ColorRole.BrandI;
            this.lblBrandI.Location = new System.Drawing.Point(77, 24);
            this.lblBrandI.Name = "lblBrandI";
            this.lblBrandI.Size = new System.Drawing.Size(6, 25);
            this.lblBrandI.TabIndex = 7;
            this.lblBrandI.Text = "i";
            //
            // lblBrandFound
            //
            this.lblBrandFound.AutoSize = true;
            this.lblBrandFound.Font = new System.Drawing.Font("Rubik ExtraBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblBrandFound.ForeRole = iFOUND.UI.ColorRole.BrandFound;
            this.lblBrandFound.Location = new System.Drawing.Point(82, 24);
            this.lblBrandFound.Name = "lblBrandFound";
            this.lblBrandFound.Size = new System.Drawing.Size(58, 25);
            this.lblBrandFound.TabIndex = 8;
            this.lblBrandFound.Text = "FOUND";
            //
            // lblOffice
            //
            this.lblOffice.AutoSize = true;
            this.lblOffice.Font = new System.Drawing.Font("Nunito Sans", 12.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblOffice.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblOffice.Location = new System.Drawing.Point(76, 45);
            this.lblOffice.Name = "lblOffice";
            this.lblOffice.Size = new System.Drawing.Size(132, 17);
            this.lblOffice.TabIndex = 9;
            this.lblOffice.Text = "STI Lost & Found Office";
            //
            // lblWelcome
            //
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Rubik SemiBold", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblWelcome.Location = new System.Drawing.Point(31, 77);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(262, 34);
            this.lblWelcome.TabIndex = 10;
            this.lblWelcome.Text = "Welcome to iFOUND, Ana";
            //
            // lblIntro
            //
            this.lblIntro.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblIntro.LineHeight = 20.3F;
            this.lblIntro.Location = new System.Drawing.Point(31, 111);
            this.lblIntro.Name = "lblIntro";
            this.lblIntro.Size = new System.Drawing.Size(398, 42);
            this.lblIntro.TabIndex = 11;
            this.lblIntro.Text = "For your safety, set your own password before you continue. The Lost & Found Office gave you a temporary one.";
            //
            // lblNewPassword
            //
            this.lblNewPassword.AutoSize = true;
            this.lblNewPassword.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblNewPassword.Location = new System.Drawing.Point(31, 166);
            this.lblNewPassword.Name = "lblNewPassword";
            this.lblNewPassword.Size = new System.Drawing.Size(98, 22);
            this.lblNewPassword.TabIndex = 12;
            this.lblNewPassword.Text = "New password";
            //
            // txtBoxNewPassword
            //
            this.txtBoxNewPassword.Font = new System.Drawing.Font("Nunito Sans SemiBold", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtBoxNewPassword.Location = new System.Drawing.Point(31, 191);
            this.txtBoxNewPassword.MaxLength = 100;
            this.txtBoxNewPassword.Name = "txtBoxNewPassword";
            this.txtBoxNewPassword.ShowEyeButton = true;
            this.txtBoxNewPassword.Size = new System.Drawing.Size(398, 44);
            this.txtBoxNewPassword.TabIndex = 0;
            this.txtBoxNewPassword.UseSystemPasswordChar = true;
            this.txtBoxNewPassword.TextChanged += new System.EventHandler(this.txtBoxPassword_TextChanged);
            //
            // lblConfirm
            //
            this.lblConfirm.AutoSize = true;
            this.lblConfirm.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblConfirm.Location = new System.Drawing.Point(31, 248);
            this.lblConfirm.Name = "lblConfirm";
            this.lblConfirm.Size = new System.Drawing.Size(153, 22);
            this.lblConfirm.TabIndex = 13;
            this.lblConfirm.Text = "Confirm new password";
            //
            // txtBoxConfirm
            //
            this.txtBoxConfirm.Font = new System.Drawing.Font("Nunito Sans SemiBold", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtBoxConfirm.HasError = true;
            this.txtBoxConfirm.Location = new System.Drawing.Point(31, 274);
            this.txtBoxConfirm.MaxLength = 100;
            this.txtBoxConfirm.Name = "txtBoxConfirm";
            this.txtBoxConfirm.ShowEyeButton = true;
            this.txtBoxConfirm.Size = new System.Drawing.Size(398, 44);
            this.txtBoxConfirm.TabIndex = 1;
            this.txtBoxConfirm.UseSystemPasswordChar = true;
            this.txtBoxConfirm.TextChanged += new System.EventHandler(this.txtBoxPassword_TextChanged);
            //
            // pnlRules
            //
            this.pnlRules.BackRole = iFOUND.UI.ColorRole.Surface2;
            this.pnlRules.Controls.Add(this.icoRule1);
            this.pnlRules.Controls.Add(this.lblRule1);
            this.pnlRules.Controls.Add(this.icoRule2);
            this.pnlRules.Controls.Add(this.lblRule2);
            this.pnlRules.Controls.Add(this.icoRule3);
            this.pnlRules.Controls.Add(this.lblRule3);
            this.pnlRules.CornerRadius = 4;
            this.pnlRules.Location = new System.Drawing.Point(31, 334);
            this.pnlRules.Name = "pnlRules";
            this.pnlRules.Size = new System.Drawing.Size(398, 97);
            this.pnlRules.TabIndex = 14;
            //
            // icoRule1
            //
            this.icoRule1.ForeRole = iFOUND.UI.ColorRole.OkText;
            this.icoRule1.Icon = iFOUND.UI.FaIcon.Check;
            this.icoRule1.IconSize = 14F;
            this.icoRule1.Location = new System.Drawing.Point(12, 12);
            this.icoRule1.Name = "icoRule1";
            this.icoRule1.Size = new System.Drawing.Size(20, 20);
            this.icoRule1.TabIndex = 0;
            //
            // lblRule1
            //
            this.lblRule1.AutoSize = true;
            this.lblRule1.ForeRole = iFOUND.UI.ColorRole.OkText;
            this.lblRule1.Location = new System.Drawing.Point(40, 11);
            this.lblRule1.Name = "lblRule1";
            this.lblRule1.Size = new System.Drawing.Size(130, 20);
            this.lblRule1.TabIndex = 1;
            this.lblRule1.Text = "At least 8 characters";
            //
            // icoRule2
            //
            this.icoRule2.ForeRole = iFOUND.UI.ColorRole.OkText;
            this.icoRule2.Icon = iFOUND.UI.FaIcon.Check;
            this.icoRule2.IconSize = 14F;
            this.icoRule2.Location = new System.Drawing.Point(12, 39);
            this.icoRule2.Name = "icoRule2";
            this.icoRule2.Size = new System.Drawing.Size(20, 20);
            this.icoRule2.TabIndex = 2;
            //
            // lblRule2
            //
            this.lblRule2.AutoSize = true;
            this.lblRule2.ForeRole = iFOUND.UI.ColorRole.OkText;
            this.lblRule2.Location = new System.Drawing.Point(40, 38);
            this.lblRule2.Name = "lblRule2";
            this.lblRule2.Size = new System.Drawing.Size(88, 20);
            this.lblRule2.TabIndex = 3;
            this.lblRule2.Text = "Has a number";
            //
            // icoRule3
            //
            this.icoRule3.ForeRole = iFOUND.UI.ColorRole.Bad;
            this.icoRule3.Icon = iFOUND.UI.FaIcon.Xmark;
            this.icoRule3.IconSize = 14F;
            this.icoRule3.Location = new System.Drawing.Point(12, 66);
            this.icoRule3.Name = "icoRule3";
            this.icoRule3.Size = new System.Drawing.Size(20, 20);
            this.icoRule3.TabIndex = 4;
            //
            // lblRule3
            //
            this.lblRule3.AutoSize = true;
            this.lblRule3.Font = new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblRule3.ForeRole = iFOUND.UI.ColorRole.Bad;
            this.lblRule3.Location = new System.Drawing.Point(40, 65);
            this.lblRule3.Name = "lblRule3";
            this.lblRule3.Size = new System.Drawing.Size(176, 20);
            this.lblRule3.TabIndex = 5;
            this.lblRule3.Text = "Passwords don’t match yet";
            //
            // btnSave
            //
            this.btnSave.Font = new System.Drawing.Font("Rubik SemiBold", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnSave.Icon = iFOUND.UI.FaIcon.FloppyDisk;
            this.btnSave.IconGap = 2;
            this.btnSave.IconSize = 15F;
            this.btnSave.Location = new System.Drawing.Point(31, 447);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(398, 44);
            this.btnSave.TabIndex = 2;
            this.btnSave.Text = "Save password and continue";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // icoStatus
            //
            this.icoStatus.ForeRole = iFOUND.UI.ColorRole.Bad;
            this.icoStatus.Icon = iFOUND.UI.FaIcon.CircleExclamation;
            this.icoStatus.IconSize = 13.5F;
            this.icoStatus.Location = new System.Drawing.Point(30, 499);
            this.icoStatus.Name = "icoStatus";
            this.icoStatus.Size = new System.Drawing.Size(16, 18);
            this.icoStatus.TabIndex = 15;
            this.icoStatus.Visible = false;
            //
            // lblStatus
            //
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblStatus.ForeRole = iFOUND.UI.ColorRole.Bad;
            this.lblStatus.Location = new System.Drawing.Point(50, 498);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(143, 19);
            this.lblStatus.TabIndex = 16;
            this.lblStatus.Text = "Fix the items in red first";
            this.lblStatus.Visible = false;
            //
            // pnlDivider
            //
            this.pnlDivider.BackRole = iFOUND.UI.ColorRole.Line;
            this.pnlDivider.Location = new System.Drawing.Point(31, 534);
            this.pnlDivider.Name = "pnlDivider";
            this.pnlDivider.Size = new System.Drawing.Size(398, 1);
            this.pnlDivider.TabIndex = 17;
            //
            // lblSignedIn
            //
            this.lblSignedIn.AutoSize = true;
            this.lblSignedIn.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSignedIn.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblSignedIn.Location = new System.Drawing.Point(31, 557);
            this.lblSignedIn.Name = "lblSignedIn";
            this.lblSignedIn.Size = new System.Drawing.Size(160, 18);
            this.lblSignedIn.TabIndex = 18;
            this.lblSignedIn.Text = "Logged in as 02000187654";
            //
            // btnSignOut
            //
            this.btnSignOut.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnSignOut.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnSignOut.Icon = iFOUND.UI.FaIcon.RightFromBracket;
            this.btnSignOut.IconGap = 6;
            this.btnSignOut.Kind = iFOUND.Controls.ButtonKind.Neutral;
            this.btnSignOut.Location = new System.Drawing.Point(321, 547);
            this.btnSignOut.Name = "btnSignOut";
            this.btnSignOut.Padding = new System.Windows.Forms.Padding(13, 0, 0, 0);
            this.btnSignOut.Size = new System.Drawing.Size(108, 40);
            this.btnSignOut.TabIndex = 3;
            this.btnSignOut.Text = "Log out";
            this.btnSignOut.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // FirstLoginForm
            //
            this.AcceptButton = this.btnSave;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1366, 768);
            this.Controls.Add(this.pnlPage);
            this.Font = new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.MinimumSize = new System.Drawing.Size(800, 700);
            this.Name = "FirstLoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Set your password - iFOUND";
            this.Load += new System.EventHandler(this.FirstLoginForm_Load);
            this.pnlPage.ResumeLayout(false);
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            this.pnlRules.ResumeLayout(false);
            this.pnlRules.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private iFOUND.Controls.ThemedPanel pnlPage;
        private iFOUND.Controls.ActionButton btnTheme;
        private iFOUND.Controls.ThemedPanel pnlCard;
        private iFOUND.Controls.LogoMark logoMark;
        private iFOUND.Controls.ThemedLabel lblBrandI;
        private iFOUND.Controls.ThemedLabel lblBrandFound;
        private iFOUND.Controls.ThemedLabel lblOffice;
        private iFOUND.Controls.ThemedLabel lblWelcome;
        private iFOUND.Controls.ThemedLabel lblIntro;
        private iFOUND.Controls.ThemedLabel lblNewPassword;
        private iFOUND.Controls.InputBox txtBoxNewPassword;
        private iFOUND.Controls.ThemedLabel lblConfirm;
        private iFOUND.Controls.InputBox txtBoxConfirm;
        private iFOUND.Controls.ThemedPanel pnlRules;
        private iFOUND.Controls.IconBox icoRule1;
        private iFOUND.Controls.ThemedLabel lblRule1;
        private iFOUND.Controls.IconBox icoRule2;
        private iFOUND.Controls.ThemedLabel lblRule2;
        private iFOUND.Controls.IconBox icoRule3;
        private iFOUND.Controls.ThemedLabel lblRule3;
        private iFOUND.Controls.ActionButton btnSave;
        private iFOUND.Controls.IconBox icoStatus;
        private iFOUND.Controls.ThemedLabel lblStatus;
        private iFOUND.Controls.ThemedPanel pnlDivider;
        private iFOUND.Controls.ThemedLabel lblSignedIn;
        private iFOUND.Controls.ActionButton btnSignOut;
    }
}
