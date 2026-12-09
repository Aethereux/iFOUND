namespace iFOUND
{
    partial class AccountSettingsForm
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
            this.lblContext = new iFOUND.Controls.ThemedLabel();
            this.lblTitle = new iFOUND.Controls.ThemedLabel();
            this.pnlDetails = new iFOUND.Controls.ThemedPanel();
            this.lblDetailsTitle = new iFOUND.Controls.ThemedLabel();
            this.lblFullNameCaption = new iFOUND.Controls.ThemedLabel();
            this.pnlFullName = new iFOUND.Controls.ThemedPanel();
            this.lblFullName = new iFOUND.Controls.ThemedLabel();
            this.icoFullNameLock = new iFOUND.Controls.IconBox();
            this.lblStudentNoCaption = new iFOUND.Controls.ThemedLabel();
            this.pnlStudentNo = new iFOUND.Controls.ThemedPanel();
            this.lblStudentNo = new iFOUND.Controls.ThemedLabel();
            this.icoStudentNoLock = new iFOUND.Controls.IconBox();
            this.lblCourseCaption = new iFOUND.Controls.ThemedLabel();
            this.pnlCourse = new iFOUND.Controls.ThemedPanel();
            this.lblCourse = new iFOUND.Controls.ThemedLabel();
            this.icoCourseLock = new iFOUND.Controls.IconBox();
            this.lblContactCaption = new iFOUND.Controls.ThemedLabel();
            this.pnlContact = new iFOUND.Controls.ThemedPanel();
            this.lblContact = new iFOUND.Controls.ThemedLabel();
            this.icoContactLock = new iFOUND.Controls.IconBox();
            this.lblEmailCaption = new iFOUND.Controls.ThemedLabel();
            this.pnlEmail = new iFOUND.Controls.ThemedPanel();
            this.lblEmail = new iFOUND.Controls.ThemedLabel();
            this.icoEmailLock = new iFOUND.Controls.IconBox();
            this.icoDetailsNote = new iFOUND.Controls.IconBox();
            this.lblDetailsNote = new iFOUND.Controls.ThemedLabel();
            this.pnlPassword = new iFOUND.Controls.ThemedPanel();
            this.lblPasswordTitle = new iFOUND.Controls.ThemedLabel();
            this.lblCurrentCaption = new iFOUND.Controls.ThemedLabel();
            this.txtBoxCurrent = new iFOUND.Controls.InputBox();
            this.lblNewCaption = new iFOUND.Controls.ThemedLabel();
            this.txtBoxNew = new iFOUND.Controls.InputBox();
            this.lblConfirmCaption = new iFOUND.Controls.ThemedLabel();
            this.txtBoxConfirm = new iFOUND.Controls.InputBox();
            this.icoRuleLength = new iFOUND.Controls.IconBox();
            this.lblRuleLength = new iFOUND.Controls.ThemedLabel();
            this.icoRuleNumber = new iFOUND.Controls.IconBox();
            this.lblRuleNumber = new iFOUND.Controls.ThemedLabel();
            this.pnlAppearance = new iFOUND.Controls.ThemedPanel();
            this.lblAppearanceTitle = new iFOUND.Controls.ThemedLabel();
            this.pnlLight = new iFOUND.Controls.ThemedPanel();
            this.rdoLight = new iFOUND.Controls.ThemedRadioButton();
            this.icoLight = new iFOUND.Controls.IconBox();
            this.lblLight = new iFOUND.Controls.ThemedLabel();
            this.pnlDark = new iFOUND.Controls.ThemedPanel();
            this.rdoDark = new iFOUND.Controls.ThemedRadioButton();
            this.icoDark = new iFOUND.Controls.IconBox();
            this.lblDark = new iFOUND.Controls.ThemedLabel();
            this.pnlSystem = new iFOUND.Controls.ThemedPanel();
            this.rdoSystem = new iFOUND.Controls.ThemedRadioButton();
            this.icoSystem = new iFOUND.Controls.IconBox();
            this.lblSystem = new iFOUND.Controls.ThemedLabel();
            this.pnlFooterLine = new iFOUND.Controls.ThemedPanel();
            this.lblSaveMessage = new iFOUND.Controls.ThemedLabel();
            this.btnCancel = new iFOUND.Controls.ActionButton();
            this.btnSave = new iFOUND.Controls.ActionButton();
            this.pnlDetails.SuspendLayout();
            this.pnlFullName.SuspendLayout();
            this.pnlStudentNo.SuspendLayout();
            this.pnlCourse.SuspendLayout();
            this.pnlContact.SuspendLayout();
            this.pnlEmail.SuspendLayout();
            this.pnlPassword.SuspendLayout();
            this.pnlAppearance.SuspendLayout();
            this.pnlLight.SuspendLayout();
            this.pnlDark.SuspendLayout();
            this.pnlSystem.SuspendLayout();
            this.SuspendLayout();
            //
            // lblContext
            //
            this.lblContext.AutoSize = true;
            this.lblContext.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblContext.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblContext.Location = new System.Drawing.Point(24, 19);
            this.lblContext.Name = "lblContext";
            this.lblContext.Size = new System.Drawing.Size(296, 18);
            this.lblContext.TabIndex = 0;
            this.lblContext.Text = "Ana Lopez · Student · Last login today, 1:12 PM";
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Rubik SemiBold", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTitle.Location = new System.Drawing.Point(24, 37);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(203, 29);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Account settings";
            //
            // pnlDetails
            //
            this.pnlDetails.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlDetails.Controls.Add(this.lblDetailsTitle);
            this.pnlDetails.Controls.Add(this.lblFullNameCaption);
            this.pnlDetails.Controls.Add(this.pnlFullName);
            this.pnlDetails.Controls.Add(this.lblStudentNoCaption);
            this.pnlDetails.Controls.Add(this.pnlStudentNo);
            this.pnlDetails.Controls.Add(this.lblCourseCaption);
            this.pnlDetails.Controls.Add(this.pnlCourse);
            this.pnlDetails.Controls.Add(this.lblContactCaption);
            this.pnlDetails.Controls.Add(this.pnlContact);
            this.pnlDetails.Controls.Add(this.lblEmailCaption);
            this.pnlDetails.Controls.Add(this.pnlEmail);
            this.pnlDetails.Controls.Add(this.icoDetailsNote);
            this.pnlDetails.Controls.Add(this.lblDetailsNote);
            this.pnlDetails.CornerRadius = 4;
            this.pnlDetails.Location = new System.Drawing.Point(24, 83);
            this.pnlDetails.Name = "pnlDetails";
            this.pnlDetails.Size = new System.Drawing.Size(603, 315);
            this.pnlDetails.TabIndex = 2;
            //
            // lblDetailsTitle
            //
            this.lblDetailsTitle.AutoSize = true;
            this.lblDetailsTitle.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblDetailsTitle.Location = new System.Drawing.Point(17, 15);
            this.lblDetailsTitle.Name = "lblDetailsTitle";
            this.lblDetailsTitle.Size = new System.Drawing.Size(94, 19);
            this.lblDetailsTitle.TabIndex = 0;
            this.lblDetailsTitle.Text = "Your details";
            //
            // lblFullNameCaption
            //
            this.lblFullNameCaption.AutoSize = true;
            this.lblFullNameCaption.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblFullNameCaption.Location = new System.Drawing.Point(17, 46);
            this.lblFullNameCaption.Name = "lblFullNameCaption";
            this.lblFullNameCaption.Size = new System.Drawing.Size(65, 17);
            this.lblFullNameCaption.TabIndex = 1;
            this.lblFullNameCaption.Text = "Full name";
            //
            // pnlFullName
            //
            this.pnlFullName.BackRole = iFOUND.UI.ColorRole.Surface2;
            this.pnlFullName.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlFullName.Controls.Add(this.lblFullName);
            this.pnlFullName.Controls.Add(this.icoFullNameLock);
            this.pnlFullName.CornerRadius = 4;
            this.pnlFullName.Location = new System.Drawing.Point(17, 70);
            this.pnlFullName.Name = "pnlFullName";
            this.pnlFullName.Size = new System.Drawing.Size(279, 42);
            this.pnlFullName.TabIndex = 2;
            //
            // lblFullName
            //
            this.lblFullName.AutoSize = true;
            this.lblFullName.Font = new System.Drawing.Font("Nunito Sans SemiBold", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblFullName.Location = new System.Drawing.Point(13, 11);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(68, 19);
            this.lblFullName.TabIndex = 0;
            this.lblFullName.Text = "Ana Lopez";
            //
            // icoFullNameLock
            //
            this.icoFullNameLock.Icon = iFOUND.UI.FaIcon.Lock;
            this.icoFullNameLock.IconSize = 13F;
            this.icoFullNameLock.Location = new System.Drawing.Point(254, 12);
            this.icoFullNameLock.Name = "icoFullNameLock";
            this.icoFullNameLock.Size = new System.Drawing.Size(14, 18);
            this.icoFullNameLock.TabIndex = 1;
            //
            // lblStudentNoCaption
            //
            this.lblStudentNoCaption.AutoSize = true;
            this.lblStudentNoCaption.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblStudentNoCaption.Location = new System.Drawing.Point(308, 46);
            this.lblStudentNoCaption.Name = "lblStudentNoCaption";
            this.lblStudentNoCaption.Size = new System.Drawing.Size(111, 17);
            this.lblStudentNoCaption.TabIndex = 3;
            this.lblStudentNoCaption.Text = "Student number";
            //
            // pnlStudentNo
            //
            this.pnlStudentNo.BackRole = iFOUND.UI.ColorRole.Surface2;
            this.pnlStudentNo.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlStudentNo.Controls.Add(this.lblStudentNo);
            this.pnlStudentNo.Controls.Add(this.icoStudentNoLock);
            this.pnlStudentNo.CornerRadius = 4;
            this.pnlStudentNo.Location = new System.Drawing.Point(308, 70);
            this.pnlStudentNo.Name = "pnlStudentNo";
            this.pnlStudentNo.Size = new System.Drawing.Size(278, 42);
            this.pnlStudentNo.TabIndex = 4;
            //
            // lblStudentNo
            //
            this.lblStudentNo.AutoSize = true;
            this.lblStudentNo.Font = new System.Drawing.Font("Nunito Sans SemiBold", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblStudentNo.Location = new System.Drawing.Point(13, 11);
            this.lblStudentNo.Name = "lblStudentNo";
            this.lblStudentNo.Size = new System.Drawing.Size(92, 19);
            this.lblStudentNo.TabIndex = 0;
            this.lblStudentNo.Text = "02000187654";
            //
            // icoStudentNoLock
            //
            this.icoStudentNoLock.Icon = iFOUND.UI.FaIcon.Lock;
            this.icoStudentNoLock.IconSize = 13F;
            this.icoStudentNoLock.Location = new System.Drawing.Point(253, 12);
            this.icoStudentNoLock.Name = "icoStudentNoLock";
            this.icoStudentNoLock.Size = new System.Drawing.Size(14, 18);
            this.icoStudentNoLock.TabIndex = 1;
            //
            // lblCourseCaption
            //
            this.lblCourseCaption.AutoSize = true;
            this.lblCourseCaption.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCourseCaption.Location = new System.Drawing.Point(17, 124);
            this.lblCourseCaption.Name = "lblCourseCaption";
            this.lblCourseCaption.Size = new System.Drawing.Size(48, 17);
            this.lblCourseCaption.TabIndex = 5;
            this.lblCourseCaption.Text = "Course";
            //
            // pnlCourse
            //
            this.pnlCourse.BackRole = iFOUND.UI.ColorRole.Surface2;
            this.pnlCourse.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlCourse.Controls.Add(this.lblCourse);
            this.pnlCourse.Controls.Add(this.icoCourseLock);
            this.pnlCourse.CornerRadius = 4;
            this.pnlCourse.Location = new System.Drawing.Point(17, 148);
            this.pnlCourse.Name = "pnlCourse";
            this.pnlCourse.Size = new System.Drawing.Size(569, 42);
            this.pnlCourse.TabIndex = 6;
            //
            // lblCourse
            //
            this.lblCourse.AutoSize = true;
            this.lblCourse.Font = new System.Drawing.Font("Nunito Sans SemiBold", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCourse.Location = new System.Drawing.Point(13, 11);
            this.lblCourse.Name = "lblCourse";
            this.lblCourse.Size = new System.Drawing.Size(100, 19);
            this.lblCourse.TabIndex = 0;
            this.lblCourse.Text = "BS Accountancy";
            //
            // icoCourseLock
            //
            this.icoCourseLock.Icon = iFOUND.UI.FaIcon.Lock;
            this.icoCourseLock.IconSize = 13F;
            this.icoCourseLock.Location = new System.Drawing.Point(544, 12);
            this.icoCourseLock.Name = "icoCourseLock";
            this.icoCourseLock.Size = new System.Drawing.Size(14, 18);
            this.icoCourseLock.TabIndex = 1;
            //
            // lblContactCaption
            //
            this.lblContactCaption.AutoSize = true;
            this.lblContactCaption.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblContactCaption.Location = new System.Drawing.Point(17, 202);
            this.lblContactCaption.Name = "lblContactCaption";
            this.lblContactCaption.Size = new System.Drawing.Size(111, 17);
            this.lblContactCaption.TabIndex = 7;
            this.lblContactCaption.Text = "Contact number";
            //
            // pnlContact
            //
            this.pnlContact.BackRole = iFOUND.UI.ColorRole.Surface2;
            this.pnlContact.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlContact.Controls.Add(this.lblContact);
            this.pnlContact.Controls.Add(this.icoContactLock);
            this.pnlContact.CornerRadius = 4;
            this.pnlContact.Location = new System.Drawing.Point(17, 226);
            this.pnlContact.Name = "pnlContact";
            this.pnlContact.Size = new System.Drawing.Size(279, 42);
            this.pnlContact.TabIndex = 8;
            //
            // lblContact
            //
            this.lblContact.AutoSize = true;
            this.lblContact.Font = new System.Drawing.Font("Nunito Sans SemiBold", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblContact.Location = new System.Drawing.Point(13, 11);
            this.lblContact.Name = "lblContact";
            this.lblContact.Size = new System.Drawing.Size(100, 19);
            this.lblContact.TabIndex = 0;
            this.lblContact.Text = "09453187264";
            //
            // icoContactLock
            //
            this.icoContactLock.Icon = iFOUND.UI.FaIcon.Lock;
            this.icoContactLock.IconSize = 13F;
            this.icoContactLock.Location = new System.Drawing.Point(254, 12);
            this.icoContactLock.Name = "icoContactLock";
            this.icoContactLock.Size = new System.Drawing.Size(14, 18);
            this.icoContactLock.TabIndex = 1;
            //
            // lblEmailCaption
            //
            this.lblEmailCaption.AutoSize = true;
            this.lblEmailCaption.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblEmailCaption.Location = new System.Drawing.Point(308, 202);
            this.lblEmailCaption.Name = "lblEmailCaption";
            this.lblEmailCaption.Size = new System.Drawing.Size(37, 17);
            this.lblEmailCaption.TabIndex = 9;
            this.lblEmailCaption.Text = "Email";
            //
            // pnlEmail
            //
            this.pnlEmail.BackRole = iFOUND.UI.ColorRole.Surface2;
            this.pnlEmail.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlEmail.Controls.Add(this.lblEmail);
            this.pnlEmail.Controls.Add(this.icoEmailLock);
            this.pnlEmail.CornerRadius = 4;
            this.pnlEmail.Location = new System.Drawing.Point(308, 226);
            this.pnlEmail.Name = "pnlEmail";
            this.pnlEmail.Size = new System.Drawing.Size(278, 42);
            this.pnlEmail.TabIndex = 10;
            //
            // lblEmail
            //
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Nunito Sans SemiBold", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblEmail.Location = new System.Drawing.Point(13, 11);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(100, 19);
            this.lblEmail.TabIndex = 0;
            this.lblEmail.Text = "ana.lopez@tarlac.sti.edu.ph";
            //
            // icoEmailLock
            //
            this.icoEmailLock.Icon = iFOUND.UI.FaIcon.Lock;
            this.icoEmailLock.IconSize = 13F;
            this.icoEmailLock.Location = new System.Drawing.Point(253, 12);
            this.icoEmailLock.Name = "icoEmailLock";
            this.icoEmailLock.Size = new System.Drawing.Size(14, 18);
            this.icoEmailLock.TabIndex = 1;
            //
            // icoDetailsNote
            //
            this.icoDetailsNote.IconSize = 13F;
            this.icoDetailsNote.Location = new System.Drawing.Point(17, 282);
            this.icoDetailsNote.Name = "icoDetailsNote";
            this.icoDetailsNote.Size = new System.Drawing.Size(14, 16);
            this.icoDetailsNote.TabIndex = 11;
            //
            // lblDetailsNote
            //
            this.lblDetailsNote.AutoSize = true;
            this.lblDetailsNote.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblDetailsNote.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblDetailsNote.Location = new System.Drawing.Point(38, 280);
            this.lblDetailsNote.Name = "lblDetailsNote";
            this.lblDetailsNote.Size = new System.Drawing.Size(420, 18);
            this.lblDetailsNote.TabIndex = 12;
            this.lblDetailsNote.Text = "Only the office can change these. Ask an admin if something is wrong.";
            //
            // pnlPassword
            //
            this.pnlPassword.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlPassword.Controls.Add(this.lblPasswordTitle);
            this.pnlPassword.Controls.Add(this.lblCurrentCaption);
            this.pnlPassword.Controls.Add(this.txtBoxCurrent);
            this.pnlPassword.Controls.Add(this.lblNewCaption);
            this.pnlPassword.Controls.Add(this.txtBoxNew);
            this.pnlPassword.Controls.Add(this.lblConfirmCaption);
            this.pnlPassword.Controls.Add(this.txtBoxConfirm);
            this.pnlPassword.Controls.Add(this.icoRuleLength);
            this.pnlPassword.Controls.Add(this.lblRuleLength);
            this.pnlPassword.Controls.Add(this.icoRuleNumber);
            this.pnlPassword.Controls.Add(this.lblRuleNumber);
            this.pnlPassword.CornerRadius = 4;
            this.pnlPassword.Location = new System.Drawing.Point(643, 83);
            this.pnlPassword.Name = "pnlPassword";
            this.pnlPassword.Size = new System.Drawing.Size(603, 235);
            this.pnlPassword.TabIndex = 3;
            //
            // lblPasswordTitle
            //
            this.lblPasswordTitle.AutoSize = true;
            this.lblPasswordTitle.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPasswordTitle.Location = new System.Drawing.Point(17, 15);
            this.lblPasswordTitle.Name = "lblPasswordTitle";
            this.lblPasswordTitle.Size = new System.Drawing.Size(139, 19);
            this.lblPasswordTitle.TabIndex = 0;
            this.lblPasswordTitle.Text = "Change password";
            //
            // lblCurrentCaption
            //
            this.lblCurrentCaption.AutoSize = true;
            this.lblCurrentCaption.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCurrentCaption.Location = new System.Drawing.Point(17, 46);
            this.lblCurrentCaption.Name = "lblCurrentCaption";
            this.lblCurrentCaption.Size = new System.Drawing.Size(121, 17);
            this.lblCurrentCaption.TabIndex = 1;
            this.lblCurrentCaption.Text = "Current password";
            //
            // txtBoxCurrent
            //
            this.txtBoxCurrent.Location = new System.Drawing.Point(17, 70);
            this.txtBoxCurrent.MaxLength = 100;
            this.txtBoxCurrent.Name = "txtBoxCurrent";
            this.txtBoxCurrent.ShowEyeButton = true;
            this.txtBoxCurrent.Size = new System.Drawing.Size(569, 42);
            this.txtBoxCurrent.TabIndex = 2;
            this.txtBoxCurrent.UseSystemPasswordChar = true;
            //
            // lblNewCaption
            //
            this.lblNewCaption.AutoSize = true;
            this.lblNewCaption.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblNewCaption.Location = new System.Drawing.Point(17, 122);
            this.lblNewCaption.Name = "lblNewCaption";
            this.lblNewCaption.Size = new System.Drawing.Size(97, 17);
            this.lblNewCaption.TabIndex = 3;
            this.lblNewCaption.Text = "New password";
            //
            // txtBoxNew
            //
            this.txtBoxNew.Location = new System.Drawing.Point(17, 146);
            this.txtBoxNew.MaxLength = 100;
            this.txtBoxNew.Name = "txtBoxNew";
            this.txtBoxNew.ShowEyeButton = true;
            this.txtBoxNew.Size = new System.Drawing.Size(279, 42);
            this.txtBoxNew.TabIndex = 4;
            this.txtBoxNew.UseSystemPasswordChar = true;
            this.txtBoxNew.TextChanged += new System.EventHandler(this.txtBoxNew_TextChanged);
            //
            // lblConfirmCaption
            //
            this.lblConfirmCaption.AutoSize = true;
            this.lblConfirmCaption.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblConfirmCaption.Location = new System.Drawing.Point(308, 122);
            this.lblConfirmCaption.Name = "lblConfirmCaption";
            this.lblConfirmCaption.Size = new System.Drawing.Size(152, 17);
            this.lblConfirmCaption.TabIndex = 5;
            this.lblConfirmCaption.Text = "Confirm new password";
            //
            // txtBoxConfirm
            //
            this.txtBoxConfirm.Location = new System.Drawing.Point(308, 146);
            this.txtBoxConfirm.MaxLength = 100;
            this.txtBoxConfirm.Name = "txtBoxConfirm";
            this.txtBoxConfirm.ShowEyeButton = true;
            this.txtBoxConfirm.Size = new System.Drawing.Size(278, 42);
            this.txtBoxConfirm.TabIndex = 6;
            this.txtBoxConfirm.UseSystemPasswordChar = true;
            //
            // icoRuleLength
            //
            this.icoRuleLength.Icon = iFOUND.UI.FaIcon.Circle;
            this.icoRuleLength.IconRegular = true;
            this.icoRuleLength.IconSize = 13F;
            this.icoRuleLength.Location = new System.Drawing.Point(17, 202);
            this.icoRuleLength.Name = "icoRuleLength";
            this.icoRuleLength.Size = new System.Drawing.Size(13, 16);
            this.icoRuleLength.TabIndex = 7;
            //
            // lblRuleLength
            //
            this.lblRuleLength.AutoSize = true;
            this.lblRuleLength.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblRuleLength.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblRuleLength.Location = new System.Drawing.Point(36, 200);
            this.lblRuleLength.Name = "lblRuleLength";
            this.lblRuleLength.Size = new System.Drawing.Size(121, 18);
            this.lblRuleLength.TabIndex = 8;
            this.lblRuleLength.Text = "At least 8 characters";
            //
            // icoRuleNumber
            //
            this.icoRuleNumber.Icon = iFOUND.UI.FaIcon.Circle;
            this.icoRuleNumber.IconRegular = true;
            this.icoRuleNumber.IconSize = 13F;
            this.icoRuleNumber.Location = new System.Drawing.Point(174, 202);
            this.icoRuleNumber.Name = "icoRuleNumber";
            this.icoRuleNumber.Size = new System.Drawing.Size(13, 16);
            this.icoRuleNumber.TabIndex = 9;
            //
            // lblRuleNumber
            //
            this.lblRuleNumber.AutoSize = true;
            this.lblRuleNumber.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblRuleNumber.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblRuleNumber.Location = new System.Drawing.Point(193, 200);
            this.lblRuleNumber.Name = "lblRuleNumber";
            this.lblRuleNumber.Size = new System.Drawing.Size(119, 18);
            this.lblRuleNumber.TabIndex = 10;
            this.lblRuleNumber.Text = "At least one number";
            //
            // pnlAppearance
            //
            this.pnlAppearance.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlAppearance.Controls.Add(this.lblAppearanceTitle);
            this.pnlAppearance.Controls.Add(this.pnlLight);
            this.pnlAppearance.Controls.Add(this.pnlDark);
            this.pnlAppearance.Controls.Add(this.pnlSystem);
            this.pnlAppearance.CornerRadius = 4;
            this.pnlAppearance.Location = new System.Drawing.Point(643, 334);
            this.pnlAppearance.Name = "pnlAppearance";
            this.pnlAppearance.Size = new System.Drawing.Size(603, 105);
            this.pnlAppearance.TabIndex = 4;
            //
            // lblAppearanceTitle
            //
            this.lblAppearanceTitle.AutoSize = true;
            this.lblAppearanceTitle.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblAppearanceTitle.Location = new System.Drawing.Point(17, 15);
            this.lblAppearanceTitle.Name = "lblAppearanceTitle";
            this.lblAppearanceTitle.Size = new System.Drawing.Size(95, 19);
            this.lblAppearanceTitle.TabIndex = 0;
            this.lblAppearanceTitle.Text = "Appearance";
            //
            // pnlLight
            //
            this.pnlLight.BorderRole = iFOUND.UI.ColorRole.Ctl;
            this.pnlLight.Controls.Add(this.rdoLight);
            this.pnlLight.Controls.Add(this.icoLight);
            this.pnlLight.Controls.Add(this.lblLight);
            this.pnlLight.CornerRadius = 4;
            this.pnlLight.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlLight.Location = new System.Drawing.Point(17, 46);
            this.pnlLight.Name = "pnlLight";
            this.pnlLight.Size = new System.Drawing.Size(159, 42);
            this.pnlLight.TabIndex = 1;
            this.pnlLight.Click += new System.EventHandler(this.ThemeOption_Click);
            //
            // rdoLight
            //
            this.rdoLight.BoxSize = 16;
            this.rdoLight.Location = new System.Drawing.Point(38, 11);
            this.rdoLight.Name = "rdoLight";
            this.rdoLight.Size = new System.Drawing.Size(18, 20);
            this.rdoLight.TabIndex = 0;
            this.rdoLight.TabStop = true;
            this.rdoLight.CheckedChanged += new System.EventHandler(this.ThemeOption_CheckedChanged);
            //
            // icoLight
            //
            this.icoLight.Cursor = System.Windows.Forms.Cursors.Hand;
            this.icoLight.ForeRole = iFOUND.UI.ColorRole.Ink;
            this.icoLight.Icon = iFOUND.UI.FaIcon.Sun;
            this.icoLight.IconSize = 15F;
            this.icoLight.Location = new System.Drawing.Point(61, 11);
            this.icoLight.Name = "icoLight";
            this.icoLight.Size = new System.Drawing.Size(17, 20);
            this.icoLight.TabIndex = 1;
            this.icoLight.Click += new System.EventHandler(this.ThemeOption_Click);
            //
            // lblLight
            //
            this.lblLight.AutoSize = true;
            this.lblLight.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblLight.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblLight.Location = new System.Drawing.Point(84, 11);
            this.lblLight.Name = "lblLight";
            this.lblLight.Size = new System.Drawing.Size(36, 17);
            this.lblLight.TabIndex = 2;
            this.lblLight.Text = "Light";
            this.lblLight.Click += new System.EventHandler(this.ThemeOption_Click);
            //
            // pnlDark
            //
            this.pnlDark.BorderRole = iFOUND.UI.ColorRole.Ctl;
            this.pnlDark.Controls.Add(this.rdoDark);
            this.pnlDark.Controls.Add(this.icoDark);
            this.pnlDark.Controls.Add(this.lblDark);
            this.pnlDark.CornerRadius = 4;
            this.pnlDark.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlDark.Location = new System.Drawing.Point(184, 46);
            this.pnlDark.Name = "pnlDark";
            this.pnlDark.Size = new System.Drawing.Size(151, 42);
            this.pnlDark.TabIndex = 2;
            this.pnlDark.Click += new System.EventHandler(this.ThemeOption_Click);
            //
            // rdoDark
            //
            this.rdoDark.BoxSize = 16;
            this.rdoDark.Location = new System.Drawing.Point(38, 11);
            this.rdoDark.Name = "rdoDark";
            this.rdoDark.Size = new System.Drawing.Size(18, 20);
            this.rdoDark.TabIndex = 0;
            this.rdoDark.TabStop = true;
            this.rdoDark.CheckedChanged += new System.EventHandler(this.ThemeOption_CheckedChanged);
            //
            // icoDark
            //
            this.icoDark.Cursor = System.Windows.Forms.Cursors.Hand;
            this.icoDark.ForeRole = iFOUND.UI.ColorRole.Ink;
            this.icoDark.Icon = iFOUND.UI.FaIcon.Moon;
            this.icoDark.IconSize = 14F;
            this.icoDark.Location = new System.Drawing.Point(61, 11);
            this.icoDark.Name = "icoDark";
            this.icoDark.Size = new System.Drawing.Size(13, 20);
            this.icoDark.TabIndex = 1;
            this.icoDark.Click += new System.EventHandler(this.ThemeOption_Click);
            //
            // lblDark
            //
            this.lblDark.AutoSize = true;
            this.lblDark.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblDark.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblDark.Location = new System.Drawing.Point(80, 11);
            this.lblDark.Name = "lblDark";
            this.lblDark.Size = new System.Drawing.Size(33, 17);
            this.lblDark.TabIndex = 2;
            this.lblDark.Text = "Dark";
            this.lblDark.Click += new System.EventHandler(this.ThemeOption_Click);
            //
            // pnlSystem
            //
            this.pnlSystem.BorderRole = iFOUND.UI.ColorRole.Ctl;
            this.pnlSystem.Controls.Add(this.rdoSystem);
            this.pnlSystem.Controls.Add(this.icoSystem);
            this.pnlSystem.Controls.Add(this.lblSystem);
            this.pnlSystem.CornerRadius = 4;
            this.pnlSystem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlSystem.Location = new System.Drawing.Point(343, 46);
            this.pnlSystem.Name = "pnlSystem";
            this.pnlSystem.Size = new System.Drawing.Size(243, 42);
            this.pnlSystem.TabIndex = 3;
            this.pnlSystem.Click += new System.EventHandler(this.ThemeOption_Click);
            //
            // rdoSystem
            //
            this.rdoSystem.BoxSize = 16;
            this.rdoSystem.Location = new System.Drawing.Point(38, 11);
            this.rdoSystem.Name = "rdoSystem";
            this.rdoSystem.Size = new System.Drawing.Size(18, 20);
            this.rdoSystem.TabIndex = 0;
            this.rdoSystem.TabStop = true;
            this.rdoSystem.CheckedChanged += new System.EventHandler(this.ThemeOption_CheckedChanged);
            //
            // icoSystem
            //
            this.icoSystem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.icoSystem.ForeRole = iFOUND.UI.ColorRole.Ink;
            this.icoSystem.Icon = iFOUND.UI.FaIcon.Desktop;
            this.icoSystem.IconSize = 15F;
            this.icoSystem.Location = new System.Drawing.Point(61, 11);
            this.icoSystem.Name = "icoSystem";
            this.icoSystem.Size = new System.Drawing.Size(19, 20);
            this.icoSystem.TabIndex = 1;
            this.icoSystem.Click += new System.EventHandler(this.ThemeOption_Click);
            //
            // lblSystem
            //
            this.lblSystem.AutoSize = true;
            this.lblSystem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblSystem.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSystem.Location = new System.Drawing.Point(85, 11);
            this.lblSystem.Name = "lblSystem";
            this.lblSystem.Size = new System.Drawing.Size(119, 17);
            this.lblSystem.TabIndex = 2;
            this.lblSystem.Text = "Same as Windows";
            this.lblSystem.Click += new System.EventHandler(this.ThemeOption_Click);
            //
            // pnlFooterLine
            //
            this.pnlFooterLine.BackRole = iFOUND.UI.ColorRole.Line;
            this.pnlFooterLine.Location = new System.Drawing.Point(24, 697);
            this.pnlFooterLine.Name = "pnlFooterLine";
            this.pnlFooterLine.Size = new System.Drawing.Size(1222, 1);
            this.pnlFooterLine.TabIndex = 5;
            //
            // lblSaveMessage
            //
            this.lblSaveMessage.AutoSize = true;
            this.lblSaveMessage.Font = new System.Drawing.Font("Nunito Sans SemiBold", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSaveMessage.ForeRole = iFOUND.UI.ColorRole.OkText;
            this.lblSaveMessage.Location = new System.Drawing.Point(24, 722);
            this.lblSaveMessage.MaximumSize = new System.Drawing.Size(960, 0);
            this.lblSaveMessage.Name = "lblSaveMessage";
            this.lblSaveMessage.Size = new System.Drawing.Size(0, 19);
            this.lblSaveMessage.TabIndex = 6;
            //
            // btnCancel
            //
            this.btnCancel.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnCancel.Kind = iFOUND.Controls.ButtonKind.Neutral;
            this.btnCancel.Location = new System.Drawing.Point(1001, 710);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(80, 42);
            this.btnCancel.TabIndex = 7;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            //
            // btnSave
            //
            this.btnSave.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnSave.Icon = iFOUND.UI.FaIcon.FloppyDisk;
            this.btnSave.Location = new System.Drawing.Point(1091, 710);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(155, 42);
            this.btnSave.TabIndex = 8;
            this.btnSave.Text = "Save changes";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // AccountSettingsForm
            //
            this.ClientSize = new System.Drawing.Size(1270, 768);
            this.Controls.Add(this.lblContext);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pnlDetails);
            this.Controls.Add(this.pnlPassword);
            this.Controls.Add(this.pnlAppearance);
            this.Controls.Add(this.pnlFooterLine);
            this.Controls.Add(this.lblSaveMessage);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Name = "AccountSettingsForm";
            this.Text = "Account settings";
            this.pnlDetails.ResumeLayout(false);
            this.pnlDetails.PerformLayout();
            this.pnlFullName.ResumeLayout(false);
            this.pnlFullName.PerformLayout();
            this.pnlStudentNo.ResumeLayout(false);
            this.pnlStudentNo.PerformLayout();
            this.pnlCourse.ResumeLayout(false);
            this.pnlCourse.PerformLayout();
            this.pnlContact.ResumeLayout(false);
            this.pnlContact.PerformLayout();
            this.pnlEmail.ResumeLayout(false);
            this.pnlEmail.PerformLayout();
            this.pnlPassword.ResumeLayout(false);
            this.pnlPassword.PerformLayout();
            this.pnlAppearance.ResumeLayout(false);
            this.pnlAppearance.PerformLayout();
            this.pnlLight.ResumeLayout(false);
            this.pnlLight.PerformLayout();
            this.pnlDark.ResumeLayout(false);
            this.pnlDark.PerformLayout();
            this.pnlSystem.ResumeLayout(false);
            this.pnlSystem.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private iFOUND.Controls.ThemedLabel lblContext;
        private iFOUND.Controls.ThemedLabel lblTitle;
        private iFOUND.Controls.ThemedPanel pnlDetails;
        private iFOUND.Controls.ThemedLabel lblDetailsTitle;
        private iFOUND.Controls.ThemedLabel lblFullNameCaption;
        private iFOUND.Controls.ThemedPanel pnlFullName;
        private iFOUND.Controls.ThemedLabel lblFullName;
        private iFOUND.Controls.IconBox icoFullNameLock;
        private iFOUND.Controls.ThemedLabel lblStudentNoCaption;
        private iFOUND.Controls.ThemedPanel pnlStudentNo;
        private iFOUND.Controls.ThemedLabel lblStudentNo;
        private iFOUND.Controls.IconBox icoStudentNoLock;
        private iFOUND.Controls.ThemedLabel lblCourseCaption;
        private iFOUND.Controls.ThemedPanel pnlCourse;
        private iFOUND.Controls.ThemedLabel lblCourse;
        private iFOUND.Controls.IconBox icoCourseLock;
        private iFOUND.Controls.ThemedLabel lblContactCaption;
        private iFOUND.Controls.ThemedPanel pnlContact;
        private iFOUND.Controls.ThemedLabel lblContact;
        private iFOUND.Controls.IconBox icoContactLock;
        private iFOUND.Controls.ThemedLabel lblEmailCaption;
        private iFOUND.Controls.ThemedPanel pnlEmail;
        private iFOUND.Controls.ThemedLabel lblEmail;
        private iFOUND.Controls.IconBox icoEmailLock;
        private iFOUND.Controls.IconBox icoDetailsNote;
        private iFOUND.Controls.ThemedLabel lblDetailsNote;
        private iFOUND.Controls.ThemedPanel pnlPassword;
        private iFOUND.Controls.ThemedLabel lblPasswordTitle;
        private iFOUND.Controls.ThemedLabel lblCurrentCaption;
        private iFOUND.Controls.InputBox txtBoxCurrent;
        private iFOUND.Controls.ThemedLabel lblNewCaption;
        private iFOUND.Controls.InputBox txtBoxNew;
        private iFOUND.Controls.ThemedLabel lblConfirmCaption;
        private iFOUND.Controls.InputBox txtBoxConfirm;
        private iFOUND.Controls.IconBox icoRuleLength;
        private iFOUND.Controls.ThemedLabel lblRuleLength;
        private iFOUND.Controls.IconBox icoRuleNumber;
        private iFOUND.Controls.ThemedLabel lblRuleNumber;
        private iFOUND.Controls.ThemedPanel pnlAppearance;
        private iFOUND.Controls.ThemedLabel lblAppearanceTitle;
        private iFOUND.Controls.ThemedPanel pnlLight;
        private iFOUND.Controls.ThemedRadioButton rdoLight;
        private iFOUND.Controls.IconBox icoLight;
        private iFOUND.Controls.ThemedLabel lblLight;
        private iFOUND.Controls.ThemedPanel pnlDark;
        private iFOUND.Controls.ThemedRadioButton rdoDark;
        private iFOUND.Controls.IconBox icoDark;
        private iFOUND.Controls.ThemedLabel lblDark;
        private iFOUND.Controls.ThemedPanel pnlSystem;
        private iFOUND.Controls.ThemedRadioButton rdoSystem;
        private iFOUND.Controls.IconBox icoSystem;
        private iFOUND.Controls.ThemedLabel lblSystem;
        private iFOUND.Controls.ThemedPanel pnlFooterLine;
        private iFOUND.Controls.ThemedLabel lblSaveMessage;
        private iFOUND.Controls.ActionButton btnCancel;
        private iFOUND.Controls.ActionButton btnSave;
    }
}
