namespace iFOUND
{
    partial class SignInForm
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
            this.pnlHero = new iFOUND.Controls.ThemedPanel();
            this.pnlBadge = new iFOUND.Controls.ThemedPanel();
            this.logoMark = new iFOUND.Controls.LogoMark();
            this.lblBadge = new iFOUND.Controls.ThemedLabel();
            this.icoPhoto = new iFOUND.Controls.IconBox();
            this.lblPhotoTitle = new iFOUND.Controls.ThemedLabel();
            this.lblPhotoText = new iFOUND.Controls.ThemedLabel();
            this.pnlHeroBottom = new iFOUND.Controls.ThemedPanel();
            this.lblBrandI = new iFOUND.Controls.ThemedLabel();
            this.lblBrandFound = new iFOUND.Controls.ThemedLabel();
            this.lblTagline = new iFOUND.Controls.ThemedLabel();
            this.icoLook = new iFOUND.Controls.IconBox();
            this.lblLook = new iFOUND.Controls.ThemedLabel();
            this.icoReport = new iFOUND.Controls.IconBox();
            this.lblReport = new iFOUND.Controls.ThemedLabel();
            this.icoClaim = new iFOUND.Controls.IconBox();
            this.lblClaim = new iFOUND.Controls.ThemedLabel();
            this.pnlRight = new iFOUND.Controls.ThemedPanel();
            this.btnTheme = new iFOUND.Controls.ActionButton();
            this.pnlForm = new iFOUND.Controls.ThemedPanel();
            this.lblHeading = new iFOUND.Controls.ThemedLabel();
            this.lblSubtitle = new iFOUND.Controls.ThemedLabel();
            this.lblIDNumber = new iFOUND.Controls.ThemedLabel();
            this.txtBoxIDNumber = new iFOUND.Controls.InputBox();
            this.lblPassword = new iFOUND.Controls.ThemedLabel();
            this.txtBoxPassword = new iFOUND.Controls.InputBox();
            this.icoError = new iFOUND.Controls.IconBox();
            this.lblError = new iFOUND.Controls.ThemedLabel();
            this.pnlActions = new iFOUND.Controls.ThemedPanel();
            this.btnSignIn = new iFOUND.Controls.ActionButton();
            this.pnlDivider = new iFOUND.Controls.ThemedPanel();
            this.lblHelp = new iFOUND.Controls.ThemedLabel();
            this.lblDemo = new iFOUND.Controls.ThemedLabel();
            this.lnkAdmin = new iFOUND.Controls.ThemedLabel();
            this.lblDot1 = new iFOUND.Controls.ThemedLabel();
            this.lnkFaculty = new iFOUND.Controls.ThemedLabel();
            this.lblDot2 = new iFOUND.Controls.ThemedLabel();
            this.lnkStudent = new iFOUND.Controls.ThemedLabel();
            this.lblDot3 = new iFOUND.Controls.ThemedLabel();
            this.lnkFirstSignIn = new iFOUND.Controls.ThemedLabel();
            this.pnlHero.SuspendLayout();
            this.pnlBadge.SuspendLayout();
            this.pnlHeroBottom.SuspendLayout();
            this.pnlRight.SuspendLayout();
            this.pnlForm.SuspendLayout();
            this.pnlActions.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlHero
            //
            this.pnlHero.BackRole = iFOUND.UI.ColorRole.HeroPhoto;
            this.pnlHero.Controls.Add(this.pnlBadge);
            this.pnlHero.Controls.Add(this.icoPhoto);
            this.pnlHero.Controls.Add(this.lblPhotoTitle);
            this.pnlHero.Controls.Add(this.lblPhotoText);
            this.pnlHero.Controls.Add(this.pnlHeroBottom);
            this.pnlHero.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHero.Location = new System.Drawing.Point(0, 0);
            this.pnlHero.Name = "pnlHero";
            this.pnlHero.Size = new System.Drawing.Size(866, 768);
            this.pnlHero.TabIndex = 1;
            //
            // pnlBadge
            //
            this.pnlBadge.BackRole = iFOUND.UI.ColorRole.HeroBadge;
            this.pnlBadge.Controls.Add(this.logoMark);
            this.pnlBadge.Controls.Add(this.lblBadge);
            this.pnlBadge.CornerRadius = 4;
            this.pnlBadge.Location = new System.Drawing.Point(24, 20);
            this.pnlBadge.Name = "pnlBadge";
            this.pnlBadge.Size = new System.Drawing.Size(218, 46);
            this.pnlBadge.TabIndex = 0;
            //
            // logoMark
            //
            this.logoMark.Location = new System.Drawing.Point(6, 6);
            this.logoMark.LogoStyle = iFOUND.Controls.LogoStyle.Tile;
            this.logoMark.Name = "logoMark";
            this.logoMark.Size = new System.Drawing.Size(34, 34);
            this.logoMark.TabIndex = 0;
            //
            // lblBadge
            //
            this.lblBadge.AutoSize = true;
            this.lblBadge.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblBadge.Location = new System.Drawing.Point(50, 12);
            this.lblBadge.Name = "lblBadge";
            this.lblBadge.Size = new System.Drawing.Size(158, 22);
            this.lblBadge.TabIndex = 1;
            this.lblBadge.Text = "STI Lost & Found Office";
            //
            // icoPhoto
            //
            this.icoPhoto.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.icoPhoto.ForeRole = iFOUND.UI.ColorRole.HeroPhotoInk;
            this.icoPhoto.Icon = iFOUND.UI.FaIcon.Image;
            this.icoPhoto.IconSize = 40F;
            this.icoPhoto.Location = new System.Drawing.Point(407, 229);
            this.icoPhoto.Name = "icoPhoto";
            this.icoPhoto.Size = new System.Drawing.Size(52, 52);
            this.icoPhoto.TabIndex = 1;
            //
            // lblPhotoTitle
            //
            this.lblPhotoTitle.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblPhotoTitle.Font = new System.Drawing.Font("Rubik Medium", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPhotoTitle.ForeRole = iFOUND.UI.ColorRole.HeroPhotoInk;
            this.lblPhotoTitle.Location = new System.Drawing.Point(283, 279);
            this.lblPhotoTitle.Name = "lblPhotoTitle";
            this.lblPhotoTitle.Size = new System.Drawing.Size(300, 23);
            this.lblPhotoTitle.TabIndex = 2;
            this.lblPhotoTitle.Text = "Campus photo goes here";
            this.lblPhotoTitle.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            //
            // lblPhotoText
            //
            this.lblPhotoText.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblPhotoText.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPhotoText.ForeRole = iFOUND.UI.ColorRole.HeroPhotoInk;
            this.lblPhotoText.LineHeight = 18.4F;
            this.lblPhotoText.Location = new System.Drawing.Point(273, 306);
            this.lblPhotoText.Name = "lblPhotoText";
            this.lblPhotoText.Size = new System.Drawing.Size(320, 40);
            this.lblPhotoText.TabIndex = 3;
            this.lblPhotoText.Text = "For example, students at the Lost & Found desk, or the STI campus entrance";
            this.lblPhotoText.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            //
            // pnlHeroBottom
            //
            this.pnlHeroBottom.BackRole = iFOUND.UI.ColorRole.HeroBg;
            this.pnlHeroBottom.BorderRole = iFOUND.UI.ColorRole.Yellow;
            this.pnlHeroBottom.BorderSides = iFOUND.Controls.BorderSides.Top;
            this.pnlHeroBottom.BorderWidth = 6F;
            this.pnlHeroBottom.Controls.Add(this.lblBrandI);
            this.pnlHeroBottom.Controls.Add(this.lblBrandFound);
            this.pnlHeroBottom.Controls.Add(this.lblTagline);
            this.pnlHeroBottom.Controls.Add(this.icoLook);
            this.pnlHeroBottom.Controls.Add(this.lblLook);
            this.pnlHeroBottom.Controls.Add(this.icoReport);
            this.pnlHeroBottom.Controls.Add(this.lblReport);
            this.pnlHeroBottom.Controls.Add(this.icoClaim);
            this.pnlHeroBottom.Controls.Add(this.lblClaim);
            this.pnlHeroBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlHeroBottom.Location = new System.Drawing.Point(0, 578);
            this.pnlHeroBottom.Name = "pnlHeroBottom";
            this.pnlHeroBottom.Size = new System.Drawing.Size(866, 190);
            this.pnlHeroBottom.TabIndex = 4;
            //
            // lblBrandI
            //
            this.lblBrandI.Font = new System.Drawing.Font("Rubik ExtraBold", 56F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblBrandI.ForeRole = iFOUND.UI.ColorRole.BrandI;
            this.lblBrandI.Location = new System.Drawing.Point(40, 11);
            this.lblBrandI.Name = "lblBrandI";
            this.lblBrandI.Size = new System.Drawing.Size(20, 74);
            this.lblBrandI.TabIndex = 0;
            this.lblBrandI.Text = "i";
            //
            // lblBrandFound
            //
            this.lblBrandFound.Font = new System.Drawing.Font("Rubik ExtraBold", 56F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblBrandFound.ForeRole = iFOUND.UI.ColorRole.BrandFound;
            this.lblBrandFound.Location = new System.Drawing.Point(56, 11);
            this.lblBrandFound.Name = "lblBrandFound";
            this.lblBrandFound.Size = new System.Drawing.Size(200, 74);
            this.lblBrandFound.TabIndex = 1;
            this.lblBrandFound.Text = "FOUND";
            //
            // lblTagline
            //
            this.lblTagline.AutoSize = true;
            this.lblTagline.Font = new System.Drawing.Font("Rubik Medium", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTagline.Location = new System.Drawing.Point(40, 85);
            this.lblTagline.Name = "lblTagline";
            this.lblTagline.Size = new System.Drawing.Size(190, 30);
            this.lblTagline.TabIndex = 2;
            this.lblTagline.Text = "Lost it? We found it.";
            //
            // icoLook
            //
            this.icoLook.BackRole = iFOUND.UI.ColorRole.OfficeBg;
            this.icoLook.ForeRole = iFOUND.UI.ColorRole.OfficeInk;
            this.icoLook.Icon = iFOUND.UI.FaIcon.MagnifyingGlass;
            this.icoLook.IconSize = 14F;
            this.icoLook.Location = new System.Drawing.Point(40, 131);
            this.icoLook.Name = "icoLook";
            this.icoLook.Size = new System.Drawing.Size(32, 32);
            this.icoLook.TabIndex = 3;
            //
            // lblLook
            //
            this.lblLook.LineHeight = 18.9F;
            this.lblLook.Location = new System.Drawing.Point(82, 127);
            this.lblLook.Name = "lblLook";
            this.lblLook.Size = new System.Drawing.Size(211, 40);
            this.lblLook.TabIndex = 4;
            this.lblLook.Text = "Look through what has been turned in";
            //
            // icoReport
            //
            this.icoReport.BackRole = iFOUND.UI.ColorRole.OfficeBg;
            this.icoReport.ForeRole = iFOUND.UI.ColorRole.OfficeInk;
            this.icoReport.Icon = iFOUND.UI.FaIcon.HandHolding;
            this.icoReport.IconSize = 14F;
            this.icoReport.Location = new System.Drawing.Point(307, 131);
            this.icoReport.Name = "icoReport";
            this.icoReport.Size = new System.Drawing.Size(32, 32);
            this.icoReport.TabIndex = 5;
            //
            // lblReport
            //
            this.lblReport.AutoSize = true;
            this.lblReport.Location = new System.Drawing.Point(349, 137);
            this.lblReport.Name = "lblReport";
            this.lblReport.Size = new System.Drawing.Size(178, 20);
            this.lblReport.TabIndex = 6;
            this.lblReport.Text = "Report something you found";
            //
            // icoClaim
            //
            this.icoClaim.BackRole = iFOUND.UI.ColorRole.OfficeBg;
            this.icoClaim.ForeRole = iFOUND.UI.ColorRole.OfficeInk;
            this.icoClaim.Icon = iFOUND.UI.FaIcon.Ticket;
            this.icoClaim.IconSize = 14F;
            this.icoClaim.Location = new System.Drawing.Point(573, 131);
            this.icoClaim.Name = "icoClaim";
            this.icoClaim.Size = new System.Drawing.Size(32, 32);
            this.icoClaim.TabIndex = 7;
            //
            // lblClaim
            //
            this.lblClaim.LineHeight = 18.9F;
            this.lblClaim.Location = new System.Drawing.Point(616, 127);
            this.lblClaim.Name = "lblClaim";
            this.lblClaim.Size = new System.Drawing.Size(220, 40);
            this.lblClaim.TabIndex = 8;
            this.lblClaim.Text = "Claim it, then pick it up with your ID";
            //
            // pnlRight
            //
            this.pnlRight.BackRole = iFOUND.UI.ColorRole.Bg;
            this.pnlRight.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlRight.BorderSides = iFOUND.Controls.BorderSides.Left;
            this.pnlRight.Controls.Add(this.btnTheme);
            this.pnlRight.Controls.Add(this.pnlForm);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlRight.Location = new System.Drawing.Point(866, 0);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(500, 768);
            this.pnlRight.TabIndex = 0;
            //
            // btnTheme
            //
            this.btnTheme.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTheme.Font = new System.Drawing.Font("Rubik Medium", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnTheme.Icon = iFOUND.UI.FaIcon.Moon;
            this.btnTheme.IconGap = 5;
            this.btnTheme.IconSize = 13.5F;
            this.btnTheme.Kind = iFOUND.Controls.ButtonKind.Neutral;
            this.btnTheme.Location = new System.Drawing.Point(366, 20);
            this.btnTheme.Name = "btnTheme";
            this.btnTheme.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnTheme.Size = new System.Drawing.Size(114, 40);
            this.btnTheme.TabIndex = 1;
            this.btnTheme.TabStop = false;
            this.btnTheme.Text = "Dark mode";
            this.btnTheme.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTheme.Click += new System.EventHandler(this.btnTheme_Click);
            //
            // pnlForm
            //
            this.pnlForm.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pnlForm.BackRole = iFOUND.UI.ColorRole.Bg;
            this.pnlForm.Controls.Add(this.lblHeading);
            this.pnlForm.Controls.Add(this.lblSubtitle);
            this.pnlForm.Controls.Add(this.lblIDNumber);
            this.pnlForm.Controls.Add(this.txtBoxIDNumber);
            this.pnlForm.Controls.Add(this.lblPassword);
            this.pnlForm.Controls.Add(this.txtBoxPassword);
            this.pnlForm.Controls.Add(this.icoError);
            this.pnlForm.Controls.Add(this.lblError);
            this.pnlForm.Controls.Add(this.pnlActions);
            this.pnlForm.Location = new System.Drawing.Point(61, 170);
            this.pnlForm.Name = "pnlForm";
            this.pnlForm.Size = new System.Drawing.Size(395, 430);
            this.pnlForm.TabIndex = 0;
            //
            // lblHeading
            //
            this.lblHeading.AutoSize = true;
            this.lblHeading.Font = new System.Drawing.Font("Rubik SemiBold", 28F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblHeading.Location = new System.Drawing.Point(0, 1);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(96, 43);
            this.lblHeading.TabIndex = 5;
            this.lblHeading.Text = "Log in";
            //
            // lblSubtitle
            //
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Nunito Sans", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSubtitle.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblSubtitle.Location = new System.Drawing.Point(0, 44);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(325, 20);
            this.lblSubtitle.TabIndex = 6;
            this.lblSubtitle.Text = "Use the account the Lost & Found Office gave you.";
            //
            // lblIDNumber
            //
            this.lblIDNumber.AutoSize = true;
            this.lblIDNumber.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblIDNumber.Location = new System.Drawing.Point(0, 81);
            this.lblIDNumber.Name = "lblIDNumber";
            this.lblIDNumber.Size = new System.Drawing.Size(196, 22);
            this.lblIDNumber.TabIndex = 7;
            this.lblIDNumber.Text = "Student or employee number";
            //
            // txtBoxIDNumber
            //
            this.txtBoxIDNumber.Font = new System.Drawing.Font("Nunito Sans SemiBold", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtBoxIDNumber.Location = new System.Drawing.Point(0, 106);
            this.txtBoxIDNumber.MaxLength = 20;
            this.txtBoxIDNumber.Name = "txtBoxIDNumber";
            this.txtBoxIDNumber.Size = new System.Drawing.Size(380, 44);
            this.txtBoxIDNumber.TabIndex = 0;
            this.txtBoxIDNumber.TextChanged += new System.EventHandler(this.txtBox_TextChanged);
            //
            // lblPassword
            //
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPassword.Location = new System.Drawing.Point(0, 166);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(66, 22);
            this.lblPassword.TabIndex = 8;
            this.lblPassword.Text = "Password";
            //
            // txtBoxPassword
            //
            this.txtBoxPassword.Font = new System.Drawing.Font("Nunito Sans SemiBold", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtBoxPassword.Location = new System.Drawing.Point(0, 191);
            this.txtBoxPassword.MaxLength = 100;
            this.txtBoxPassword.Name = "txtBoxPassword";
            this.txtBoxPassword.ShowEyeButton = true;
            this.txtBoxPassword.Size = new System.Drawing.Size(380, 44);
            this.txtBoxPassword.TabIndex = 1;
            this.txtBoxPassword.UseSystemPasswordChar = true;
            this.txtBoxPassword.TextChanged += new System.EventHandler(this.txtBox_TextChanged);
            //
            // icoError
            //
            this.icoError.ForeRole = iFOUND.UI.ColorRole.Bad;
            this.icoError.Icon = iFOUND.UI.FaIcon.CircleExclamation;
            this.icoError.IconSize = 13F;
            this.icoError.Location = new System.Drawing.Point(-1, 238);
            this.icoError.Name = "icoError";
            this.icoError.Size = new System.Drawing.Size(15, 19);
            this.icoError.TabIndex = 9;
            this.icoError.Visible = false;
            //
            // lblError
            //
            this.lblError.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblError.ForeRole = iFOUND.UI.ColorRole.Bad;
            this.lblError.LineHeight = 18.2F;
            this.lblError.Location = new System.Drawing.Point(20, 239);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(360, 38);
            this.lblError.TabIndex = 10;
            this.lblError.Text = "That password doesn’t match. Check Caps Lock, or ask the Lost & Found Office to reset it.";
            this.lblError.Visible = false;
            //
            // pnlActions
            //
            this.pnlActions.BackRole = iFOUND.UI.ColorRole.Bg;
            this.pnlActions.Controls.Add(this.btnSignIn);
            this.pnlActions.Controls.Add(this.pnlDivider);
            this.pnlActions.Controls.Add(this.lblHelp);
            this.pnlActions.Controls.Add(this.lblDemo);
            this.pnlActions.Controls.Add(this.lnkAdmin);
            this.pnlActions.Controls.Add(this.lblDot1);
            this.pnlActions.Controls.Add(this.lnkFaculty);
            this.pnlActions.Controls.Add(this.lblDot2);
            this.pnlActions.Controls.Add(this.lnkStudent);
            this.pnlActions.Controls.Add(this.lblDot3);
            this.pnlActions.Controls.Add(this.lnkFirstSignIn);
            this.pnlActions.Location = new System.Drawing.Point(0, 253);
            this.pnlActions.Name = "pnlActions";
            this.pnlActions.Size = new System.Drawing.Size(395, 175);
            this.pnlActions.TabIndex = 2;
            //
            // btnSignIn
            //
            this.btnSignIn.Font = new System.Drawing.Font("Rubik SemiBold", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnSignIn.Icon = iFOUND.UI.FaIcon.RightToBracket;
            this.btnSignIn.IconGap = 4;
            this.btnSignIn.IconSize = 15F;
            this.btnSignIn.Location = new System.Drawing.Point(0, 0);
            this.btnSignIn.Name = "btnSignIn";
            this.btnSignIn.Size = new System.Drawing.Size(380, 44);
            this.btnSignIn.TabIndex = 0;
            this.btnSignIn.Text = "Log in";
            this.btnSignIn.Click += new System.EventHandler(this.btnSignIn_Click);
            //
            // pnlDivider
            //
            this.pnlDivider.BackRole = iFOUND.UI.ColorRole.Line;
            this.pnlDivider.Location = new System.Drawing.Point(0, 62);
            this.pnlDivider.Name = "pnlDivider";
            this.pnlDivider.Size = new System.Drawing.Size(380, 1);
            this.pnlDivider.TabIndex = 1;
            //
            // lblHelp
            //
            this.lblHelp.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblHelp.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblHelp.LineHeight = 19.6F;
            this.lblHelp.Location = new System.Drawing.Point(0, 76);
            this.lblHelp.Name = "lblHelp";
            this.lblHelp.Size = new System.Drawing.Size(395, 60);
            this.lblHelp.TabIndex = 2;
            this.lblHelp.Text = "No account yet? Accounts are made by the Lost & Found Office. Bring your school ID to get one. Forgot your password? The office can reset it.";
            //
            // lblDemo
            //
            this.lblDemo.AutoSize = true;
            this.lblDemo.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblDemo.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblDemo.Location = new System.Drawing.Point(0, 149);
            this.lblDemo.Name = "lblDemo";
            this.lblDemo.Size = new System.Drawing.Size(86, 18);
            this.lblDemo.TabIndex = 3;
            this.lblDemo.Text = "Demo: open as";
            //
            // lnkAdmin
            //
            this.lnkAdmin.AutoSize = true;
            this.lnkAdmin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lnkAdmin.Font = new System.Drawing.Font("Nunito Sans", 13F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Pixel);
            this.lnkAdmin.ForeRole = iFOUND.UI.ColorRole.Link;
            this.lnkAdmin.Location = new System.Drawing.Point(91, 149);
            this.lnkAdmin.Name = "lnkAdmin";
            this.lnkAdmin.Size = new System.Drawing.Size(42, 18);
            this.lnkAdmin.TabIndex = 4;
            this.lnkAdmin.Text = "Admin";
            this.lnkAdmin.Click += new System.EventHandler(this.lnkAdmin_Click);
            //
            // lblDot1
            //
            this.lblDot1.AutoSize = true;
            this.lblDot1.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblDot1.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblDot1.Location = new System.Drawing.Point(137, 149);
            this.lblDot1.Name = "lblDot1";
            this.lblDot1.Size = new System.Drawing.Size(5, 18);
            this.lblDot1.TabIndex = 5;
            this.lblDot1.Text = "·";
            //
            // lnkFaculty
            //
            this.lnkFaculty.AutoSize = true;
            this.lnkFaculty.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lnkFaculty.Font = new System.Drawing.Font("Nunito Sans", 13F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Pixel);
            this.lnkFaculty.ForeRole = iFOUND.UI.ColorRole.Link;
            this.lnkFaculty.Location = new System.Drawing.Point(146, 149);
            this.lnkFaculty.Name = "lnkFaculty";
            this.lnkFaculty.Size = new System.Drawing.Size(46, 18);
            this.lnkFaculty.TabIndex = 6;
            this.lnkFaculty.Text = "Faculty";
            this.lnkFaculty.Click += new System.EventHandler(this.lnkFaculty_Click);
            //
            // lblDot2
            //
            this.lblDot2.AutoSize = true;
            this.lblDot2.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblDot2.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblDot2.Location = new System.Drawing.Point(196, 149);
            this.lblDot2.Name = "lblDot2";
            this.lblDot2.Size = new System.Drawing.Size(5, 18);
            this.lblDot2.TabIndex = 7;
            this.lblDot2.Text = "·";
            //
            // lnkStudent
            //
            this.lnkStudent.AutoSize = true;
            this.lnkStudent.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lnkStudent.Font = new System.Drawing.Font("Nunito Sans", 13F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Pixel);
            this.lnkStudent.ForeRole = iFOUND.UI.ColorRole.Link;
            this.lnkStudent.Location = new System.Drawing.Point(205, 149);
            this.lnkStudent.Name = "lnkStudent";
            this.lnkStudent.Size = new System.Drawing.Size(50, 18);
            this.lnkStudent.TabIndex = 8;
            this.lnkStudent.Text = "Student";
            this.lnkStudent.Click += new System.EventHandler(this.lnkStudent_Click);
            //
            // lblDot3
            //
            this.lblDot3.AutoSize = true;
            this.lblDot3.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblDot3.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblDot3.Location = new System.Drawing.Point(259, 149);
            this.lblDot3.Name = "lblDot3";
            this.lblDot3.Size = new System.Drawing.Size(5, 18);
            this.lblDot3.TabIndex = 9;
            this.lblDot3.Text = "·";
            //
            // lnkFirstSignIn
            //
            this.lnkFirstSignIn.AutoSize = true;
            this.lnkFirstSignIn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lnkFirstSignIn.Font = new System.Drawing.Font("Nunito Sans", 13F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Pixel);
            this.lnkFirstSignIn.ForeRole = iFOUND.UI.ColorRole.Link;
            this.lnkFirstSignIn.Location = new System.Drawing.Point(268, 149);
            this.lnkFirstSignIn.Name = "lnkFirstSignIn";
            this.lnkFirstSignIn.Size = new System.Drawing.Size(73, 18);
            this.lnkFirstSignIn.TabIndex = 10;
            this.lnkFirstSignIn.Text = "First login";
            this.lnkFirstSignIn.Click += new System.EventHandler(this.lnkFirstSignIn_Click);
            //
            // SignInForm
            //
            this.AcceptButton = this.btnSignIn;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1366, 768);
            this.Controls.Add(this.pnlHero);
            this.Controls.Add(this.pnlRight);
            this.Font = new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.MinimumSize = new System.Drawing.Size(1024, 680);
            this.Name = "SignInForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Log in - iFOUND";
            this.Load += new System.EventHandler(this.SignInForm_Load);
            this.pnlHero.ResumeLayout(false);
            this.pnlBadge.ResumeLayout(false);
            this.pnlBadge.PerformLayout();
            this.pnlHeroBottom.ResumeLayout(false);
            this.pnlHeroBottom.PerformLayout();
            this.pnlRight.ResumeLayout(false);
            this.pnlForm.ResumeLayout(false);
            this.pnlForm.PerformLayout();
            this.pnlActions.ResumeLayout(false);
            this.pnlActions.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private iFOUND.Controls.ThemedPanel pnlHero;
        private iFOUND.Controls.ThemedPanel pnlBadge;
        private iFOUND.Controls.LogoMark logoMark;
        private iFOUND.Controls.ThemedLabel lblBadge;
        private iFOUND.Controls.IconBox icoPhoto;
        private iFOUND.Controls.ThemedLabel lblPhotoTitle;
        private iFOUND.Controls.ThemedLabel lblPhotoText;
        private iFOUND.Controls.ThemedPanel pnlHeroBottom;
        private iFOUND.Controls.ThemedLabel lblBrandI;
        private iFOUND.Controls.ThemedLabel lblBrandFound;
        private iFOUND.Controls.ThemedLabel lblTagline;
        private iFOUND.Controls.IconBox icoLook;
        private iFOUND.Controls.ThemedLabel lblLook;
        private iFOUND.Controls.IconBox icoReport;
        private iFOUND.Controls.ThemedLabel lblReport;
        private iFOUND.Controls.IconBox icoClaim;
        private iFOUND.Controls.ThemedLabel lblClaim;
        private iFOUND.Controls.ThemedPanel pnlRight;
        private iFOUND.Controls.ActionButton btnTheme;
        private iFOUND.Controls.ThemedPanel pnlForm;
        private iFOUND.Controls.ThemedLabel lblHeading;
        private iFOUND.Controls.ThemedLabel lblSubtitle;
        private iFOUND.Controls.ThemedLabel lblIDNumber;
        private iFOUND.Controls.InputBox txtBoxIDNumber;
        private iFOUND.Controls.ThemedLabel lblPassword;
        private iFOUND.Controls.InputBox txtBoxPassword;
        private iFOUND.Controls.IconBox icoError;
        private iFOUND.Controls.ThemedLabel lblError;
        private iFOUND.Controls.ThemedPanel pnlActions;
        private iFOUND.Controls.ActionButton btnSignIn;
        private iFOUND.Controls.ThemedPanel pnlDivider;
        private iFOUND.Controls.ThemedLabel lblHelp;
        private iFOUND.Controls.ThemedLabel lblDemo;
        private iFOUND.Controls.ThemedLabel lnkAdmin;
        private iFOUND.Controls.ThemedLabel lblDot1;
        private iFOUND.Controls.ThemedLabel lnkFaculty;
        private iFOUND.Controls.ThemedLabel lblDot2;
        private iFOUND.Controls.ThemedLabel lnkStudent;
        private iFOUND.Controls.ThemedLabel lblDot3;
        private iFOUND.Controls.ThemedLabel lnkFirstSignIn;
    }
}
