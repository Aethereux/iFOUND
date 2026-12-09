namespace iFOUND
{
    partial class AccountsForm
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
            this.pnlList = new iFOUND.Controls.ThemedPanel();
            this.pnlRows = new iFOUND.Controls.ThemedPanel();
            this.emptyAccounts = new iFOUND.Controls.EmptyState();
            this.btnShowMore = new iFOUND.Controls.ActionButton();
            this.pnlListHeader = new iFOUND.Controls.ThemedPanel();
            this.chipDeactivated = new iFOUND.Controls.Chip();
            this.chipActive = new iFOUND.Controls.Chip();
            this.chipAdmins = new iFOUND.Controls.Chip();
            this.chipFaculty = new iFOUND.Controls.Chip();
            this.chipStudents = new iFOUND.Controls.Chip();
            this.chipAll = new iFOUND.Controls.Chip();
            this.txtBoxSearch = new iFOUND.Controls.InputBox();
            this.btnCreate = new iFOUND.Controls.ActionButton();
            this.btnImport = new iFOUND.Controls.ActionButton();
            this.lblTitle = new iFOUND.Controls.ThemedLabel();
            this.lblContext = new iFOUND.Controls.ThemedLabel();
            this.lblAvatar = new iFOUND.Controls.ThemedLabel();
            this.lblAccountName = new iFOUND.Controls.ThemedLabel();
            this.lblAccountStatus = new iFOUND.Controls.ThemedLabel();
            this.pnlDetails = new iFOUND.Controls.ThemedPanel();
            this.txtBoxEmail = new iFOUND.Controls.InputBox();
            this.lblEmail = new iFOUND.Controls.ThemedLabel();
            this.txtBoxContact = new iFOUND.Controls.InputBox();
            this.lblContact = new iFOUND.Controls.ThemedLabel();
            this.cboCourse = new iFOUND.Controls.ThemedComboBox();
            this.lblCourse = new iFOUND.Controls.ThemedLabel();
            this.cboRole = new iFOUND.Controls.ThemedComboBox();
            this.lblRole = new iFOUND.Controls.ThemedLabel();
            this.txtBoxIDNumber = new iFOUND.Controls.InputBox();
            this.lblIDNumber = new iFOUND.Controls.ThemedLabel();
            this.txtBoxFullName = new iFOUND.Controls.InputBox();
            this.lblFullName = new iFOUND.Controls.ThemedLabel();
            this.lblDetailsTitle = new iFOUND.Controls.ThemedLabel();
            this.pnlPassword = new iFOUND.Controls.ThemedPanel();
            this.lblResetHelp = new iFOUND.Controls.ThemedLabel();
            this.btnResetPassword = new iFOUND.Controls.ActionButton();
            this.lblPasswordInfo = new iFOUND.Controls.ThemedLabel();
            this.lblPasswordTitle = new iFOUND.Controls.ThemedLabel();
            this.pnlActivity = new iFOUND.Controls.ThemedPanel();
            this.btnActivityLog = new iFOUND.Controls.ActionButton();
            this.lblActivityInfo = new iFOUND.Controls.ThemedLabel();
            this.lblActivityTitle = new iFOUND.Controls.ThemedLabel();
            this.pnlFooter = new iFOUND.Controls.ThemedPanel();
            this.btnSave = new iFOUND.Controls.ActionButton();
            this.btnCancel = new iFOUND.Controls.ActionButton();
            this.btnDeactivate = new iFOUND.Controls.ActionButton();
            this.dlgOpenClassList = new System.Windows.Forms.OpenFileDialog();
            this.dlgSavePasswords = new System.Windows.Forms.SaveFileDialog();
            this.pnlList.SuspendLayout();
            this.pnlRows.SuspendLayout();
            this.pnlListHeader.SuspendLayout();
            this.pnlDetails.SuspendLayout();
            this.pnlPassword.SuspendLayout();
            this.pnlActivity.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlList
            //
            this.pnlList.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlList.BorderSides = iFOUND.Controls.BorderSides.Right;
            this.pnlList.Controls.Add(this.pnlRows);
            this.pnlList.Controls.Add(this.pnlListHeader);
            this.pnlList.Location = new System.Drawing.Point(0, 0);
            this.pnlList.Name = "pnlList";
            this.pnlList.Size = new System.Drawing.Size(390, 768);
            this.pnlList.TabIndex = 0;
            //
            // pnlRows
            //
            this.pnlRows.AutoScroll = true;
            this.pnlRows.AutoScrollMargin = new System.Drawing.Size(0, 12);
            this.pnlRows.Controls.Add(this.emptyAccounts);
            this.pnlRows.Controls.Add(this.btnShowMore);
            this.pnlRows.Location = new System.Drawing.Point(0, 270);
            this.pnlRows.Name = "pnlRows";
            this.pnlRows.Size = new System.Drawing.Size(389, 498);
            this.pnlRows.TabIndex = 1;
            //
            // emptyAccounts
            //
            this.emptyAccounts.Icon = iFOUND.UI.FaIcon.MagnifyingGlass;
            this.emptyAccounts.Location = new System.Drawing.Point(0, 40);
            this.emptyAccounts.Message = "Check the spelling, or try the student or employee number.";
            this.emptyAccounts.Name = "emptyAccounts";
            this.emptyAccounts.Size = new System.Drawing.Size(389, 220);
            this.emptyAccounts.TabIndex = 1;
            this.emptyAccounts.Title = "No accounts found";
            this.emptyAccounts.Visible = false;
            //
            // btnShowMore
            //
            this.btnShowMore.Font = new System.Drawing.Font("Rubik Medium", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnShowMore.Icon = iFOUND.UI.FaIcon.ChevronDown;
            this.btnShowMore.IconSize = 12F;
            this.btnShowMore.Kind = iFOUND.Controls.ButtonKind.Neutral;
            this.btnShowMore.Location = new System.Drawing.Point(16, 12);
            this.btnShowMore.Name = "btnShowMore";
            this.btnShowMore.Size = new System.Drawing.Size(357, 40);
            this.btnShowMore.TabIndex = 0;
            this.btnShowMore.Text = "Show more accounts";
            this.btnShowMore.Visible = false;
            this.btnShowMore.Click += new System.EventHandler(this.btnShowMore_Click);
            //
            // pnlListHeader
            //
            this.pnlListHeader.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlListHeader.BorderSides = iFOUND.Controls.BorderSides.Bottom;
            this.pnlListHeader.Controls.Add(this.chipDeactivated);
            this.pnlListHeader.Controls.Add(this.chipActive);
            this.pnlListHeader.Controls.Add(this.chipAdmins);
            this.pnlListHeader.Controls.Add(this.chipFaculty);
            this.pnlListHeader.Controls.Add(this.chipStudents);
            this.pnlListHeader.Controls.Add(this.chipAll);
            this.pnlListHeader.Controls.Add(this.txtBoxSearch);
            this.pnlListHeader.Controls.Add(this.btnCreate);
            this.pnlListHeader.Controls.Add(this.btnImport);
            this.pnlListHeader.Controls.Add(this.lblTitle);
            this.pnlListHeader.Controls.Add(this.lblContext);
            this.pnlListHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlListHeader.Name = "pnlListHeader";
            this.pnlListHeader.Size = new System.Drawing.Size(389, 270);
            this.pnlListHeader.TabIndex = 0;
            //
            // chipDeactivated
            //
            this.chipDeactivated.Font = new System.Drawing.Font("Rubik Medium", 12.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.chipDeactivated.GroupName = "filter";
            this.chipDeactivated.Location = new System.Drawing.Point(188, 223);
            this.chipDeactivated.Name = "chipDeactivated";
            this.chipDeactivated.Size = new System.Drawing.Size(106, 32);
            this.chipDeactivated.TabIndex = 9;
            this.chipDeactivated.Tag = "Deactivated";
            this.chipDeactivated.Text = "Deactivated 3";
            this.chipDeactivated.SelectedChanged += new System.EventHandler(this.chipFilter_SelectedChanged);
            //
            // chipActive
            //
            this.chipActive.Font = new System.Drawing.Font("Rubik Medium", 12.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.chipActive.GroupName = "filter";
            this.chipActive.Location = new System.Drawing.Point(100, 223);
            this.chipActive.Name = "chipActive";
            this.chipActive.Size = new System.Drawing.Size(82, 32);
            this.chipActive.TabIndex = 8;
            this.chipActive.Tag = "Active";
            this.chipActive.Text = "Active 1,215";
            this.chipActive.SelectedChanged += new System.EventHandler(this.chipFilter_SelectedChanged);
            //
            // chipAdmins
            //
            this.chipAdmins.Font = new System.Drawing.Font("Rubik Medium", 12.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.chipAdmins.GroupName = "filter";
            this.chipAdmins.Location = new System.Drawing.Point(16, 223);
            this.chipAdmins.Name = "chipAdmins";
            this.chipAdmins.Size = new System.Drawing.Size(78, 32);
            this.chipAdmins.TabIndex = 7;
            this.chipAdmins.Tag = "Admin";
            this.chipAdmins.Text = "Admins 2";
            this.chipAdmins.SelectedChanged += new System.EventHandler(this.chipFilter_SelectedChanged);
            //
            // chipFaculty
            //
            this.chipFaculty.Font = new System.Drawing.Font("Rubik Medium", 12.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.chipFaculty.GroupName = "filter";
            this.chipFaculty.Location = new System.Drawing.Point(214, 185);
            this.chipFaculty.Name = "chipFaculty";
            this.chipFaculty.Size = new System.Drawing.Size(83, 32);
            this.chipFaculty.TabIndex = 6;
            this.chipFaculty.Tag = "Faculty";
            this.chipFaculty.Text = "Faculty 12";
            this.chipFaculty.SelectedChanged += new System.EventHandler(this.chipFilter_SelectedChanged);
            //
            // chipStudents
            //
            this.chipStudents.Font = new System.Drawing.Font("Rubik Medium", 12.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.chipStudents.GroupName = "filter";
            this.chipStudents.Location = new System.Drawing.Point(94, 185);
            this.chipStudents.Name = "chipStudents";
            this.chipStudents.Size = new System.Drawing.Size(114, 32);
            this.chipStudents.TabIndex = 5;
            this.chipStudents.Tag = "Student";
            this.chipStudents.Text = "Students 1,204";
            this.chipStudents.SelectedChanged += new System.EventHandler(this.chipFilter_SelectedChanged);
            //
            // chipAll
            //
            this.chipAll.Font = new System.Drawing.Font("Rubik SemiBold", 12.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.chipAll.GroupName = "filter";
            this.chipAll.Location = new System.Drawing.Point(16, 185);
            this.chipAll.Name = "chipAll";
            this.chipAll.Selected = true;
            this.chipAll.Size = new System.Drawing.Size(72, 32);
            this.chipAll.TabIndex = 4;
            this.chipAll.Tag = "All";
            this.chipAll.Text = "All 1,218";
            this.chipAll.SelectedChanged += new System.EventHandler(this.chipFilter_SelectedChanged);
            //
            // txtBoxSearch
            //
            this.txtBoxSearch.Icon = iFOUND.UI.FaIcon.MagnifyingGlass;
            this.txtBoxSearch.Location = new System.Drawing.Point(16, 133);
            this.txtBoxSearch.MaxLength = 100;
            this.txtBoxSearch.Name = "txtBoxSearch";
            this.txtBoxSearch.Placeholder = "Search by name or ID number";
            this.txtBoxSearch.Size = new System.Drawing.Size(357, 40);
            this.txtBoxSearch.TabIndex = 3;
            this.txtBoxSearch.TextChanged += new System.EventHandler(this.txtBoxSearch_TextChanged);
            //
            // btnCreate
            //
            this.btnCreate.Font = new System.Drawing.Font("Rubik SemiBold", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnCreate.Icon = iFOUND.UI.FaIcon.UserPlus;
            this.btnCreate.IconGap = 7;
            this.btnCreate.Location = new System.Drawing.Point(216, 81);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(157, 40);
            this.btnCreate.TabIndex = 2;
            this.btnCreate.Text = "Create account";
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            //
            // btnImport
            //
            this.btnImport.Font = new System.Drawing.Font("Rubik Medium", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnImport.Icon = iFOUND.UI.FaIcon.FileImport;
            this.btnImport.IconGap = 7;
            this.btnImport.Kind = iFOUND.Controls.ButtonKind.Neutral;
            this.btnImport.Location = new System.Drawing.Point(16, 81);
            this.btnImport.Name = "btnImport";
            this.btnImport.Size = new System.Drawing.Size(192, 40);
            this.btnImport.TabIndex = 1;
            this.btnImport.Text = "Import class list (CSV)";
            this.btnImport.Click += new System.EventHandler(this.btnImport_Click);
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Rubik SemiBold", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTitle.Location = new System.Drawing.Point(16, 37);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(111, 29);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Accounts";
            //
            // lblContext
            //
            this.lblContext.AutoSize = true;
            this.lblContext.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblContext.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblContext.Location = new System.Drawing.Point(16, 20);
            this.lblContext.Name = "lblContext";
            this.lblContext.Size = new System.Drawing.Size(174, 19);
            this.lblContext.TabIndex = 0;
            this.lblContext.Text = "Students, faculty and admins";
            //
            // lblAvatar
            //
            this.lblAvatar.BackRole = iFOUND.UI.ColorRole.Sel;
            this.lblAvatar.CornerRadius = 4;
            this.lblAvatar.Font = new System.Drawing.Font("Rubik SemiBold", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblAvatar.ForeRole = iFOUND.UI.ColorRole.Link;
            this.lblAvatar.Location = new System.Drawing.Point(414, 20);
            this.lblAvatar.Name = "lblAvatar";
            this.lblAvatar.Size = new System.Drawing.Size(52, 52);
            this.lblAvatar.TabIndex = 1;
            this.lblAvatar.Text = "AL";
            this.lblAvatar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblAccountName
            //
            this.lblAccountName.AutoSize = true;
            this.lblAccountName.Font = new System.Drawing.Font("Rubik SemiBold", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblAccountName.Location = new System.Drawing.Point(480, 20);
            this.lblAccountName.Name = "lblAccountName";
            this.lblAccountName.Size = new System.Drawing.Size(112, 27);
            this.lblAccountName.TabIndex = 2;
            this.lblAccountName.Text = "Ana Lopez";
            //
            // lblAccountStatus
            //
            this.lblAccountStatus.AutoSize = true;
            this.lblAccountStatus.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblAccountStatus.Location = new System.Drawing.Point(480, 50);
            this.lblAccountStatus.Name = "lblAccountStatus";
            this.lblAccountStatus.Size = new System.Drawing.Size(104, 19);
            this.lblAccountStatus.TabIndex = 3;
            this.lblAccountStatus.Text = "Student · Active";
            //
            // pnlDetails
            //
            this.pnlDetails.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlDetails.Controls.Add(this.txtBoxEmail);
            this.pnlDetails.Controls.Add(this.lblEmail);
            this.pnlDetails.Controls.Add(this.txtBoxContact);
            this.pnlDetails.Controls.Add(this.lblContact);
            this.pnlDetails.Controls.Add(this.cboCourse);
            this.pnlDetails.Controls.Add(this.lblCourse);
            this.pnlDetails.Controls.Add(this.cboRole);
            this.pnlDetails.Controls.Add(this.lblRole);
            this.pnlDetails.Controls.Add(this.txtBoxIDNumber);
            this.pnlDetails.Controls.Add(this.lblIDNumber);
            this.pnlDetails.Controls.Add(this.txtBoxFullName);
            this.pnlDetails.Controls.Add(this.lblFullName);
            this.pnlDetails.Controls.Add(this.lblDetailsTitle);
            this.pnlDetails.CornerRadius = 4;
            this.pnlDetails.Location = new System.Drawing.Point(414, 86);
            this.pnlDetails.Name = "pnlDetails";
            this.pnlDetails.Size = new System.Drawing.Size(832, 265);
            this.pnlDetails.TabIndex = 4;
            //
            // txtBoxEmail
            //
            this.txtBoxEmail.Font = new System.Drawing.Font("Nunito Sans SemiBold", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtBoxEmail.Location = new System.Drawing.Point(424, 208);
            this.txtBoxEmail.MaxLength = 100;
            this.txtBoxEmail.Name = "txtBoxEmail";
            this.txtBoxEmail.Size = new System.Drawing.Size(391, 40);
            this.txtBoxEmail.TabIndex = 12;
            //
            // lblEmail
            //
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Rubik Medium", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblEmail.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblEmail.Location = new System.Drawing.Point(424, 186);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(35, 16);
            this.lblEmail.TabIndex = 11;
            this.lblEmail.Text = "Email";
            //
            // txtBoxContact
            //
            this.txtBoxContact.Font = new System.Drawing.Font("Nunito Sans SemiBold", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtBoxContact.Location = new System.Drawing.Point(17, 208);
            this.txtBoxContact.MaxLength = 20;
            this.txtBoxContact.Name = "txtBoxContact";
            this.txtBoxContact.Size = new System.Drawing.Size(391, 40);
            this.txtBoxContact.TabIndex = 10;
            //
            // lblContact
            //
            this.lblContact.AutoSize = true;
            this.lblContact.Font = new System.Drawing.Font("Rubik Medium", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblContact.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblContact.Location = new System.Drawing.Point(17, 186);
            this.lblContact.Name = "lblContact";
            this.lblContact.Size = new System.Drawing.Size(104, 16);
            this.lblContact.TabIndex = 9;
            this.lblContact.Text = "Contact number";
            //
            // cboCourse
            //
            this.cboCourse.ItemHeight = 34;
            this.cboCourse.Items.AddRange(new object[] {
            "BS Accountancy",
            "BS Information Technology",
            "BS Computer Science",
            "BS Hospitality Management",
            "BS Tourism Management",
            "AB Communication",
            "Student Affairs"});
            this.cboCourse.Location = new System.Drawing.Point(424, 136);
            this.cboCourse.Name = "cboCourse";
            this.cboCourse.Placeholder = "Pick a course or department";
            this.cboCourse.Size = new System.Drawing.Size(391, 40);
            this.cboCourse.TabIndex = 8;
            //
            // lblCourse
            //
            this.lblCourse.AutoSize = true;
            this.lblCourse.Font = new System.Drawing.Font("Rubik Medium", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCourse.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblCourse.Location = new System.Drawing.Point(424, 114);
            this.lblCourse.Name = "lblCourse";
            this.lblCourse.Size = new System.Drawing.Size(150, 16);
            this.lblCourse.TabIndex = 7;
            this.lblCourse.Text = "Course or department";
            //
            // cboRole
            //
            this.cboRole.ItemHeight = 34;
            this.cboRole.Items.AddRange(new object[] {
            "Student",
            "Faculty",
            "Admin"});
            this.cboRole.Location = new System.Drawing.Point(17, 136);
            this.cboRole.Name = "cboRole";
            this.cboRole.Size = new System.Drawing.Size(391, 40);
            this.cboRole.TabIndex = 6;
            //
            // lblRole
            //
            this.lblRole.AutoSize = true;
            this.lblRole.Font = new System.Drawing.Font("Rubik Medium", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblRole.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblRole.Location = new System.Drawing.Point(17, 114);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(30, 16);
            this.lblRole.TabIndex = 5;
            this.lblRole.Text = "Role";
            //
            // txtBoxIDNumber
            //
            this.txtBoxIDNumber.Font = new System.Drawing.Font("Nunito Sans SemiBold", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtBoxIDNumber.Location = new System.Drawing.Point(424, 64);
            this.txtBoxIDNumber.MaxLength = 20;
            this.txtBoxIDNumber.Name = "txtBoxIDNumber";
            this.txtBoxIDNumber.Size = new System.Drawing.Size(391, 40);
            this.txtBoxIDNumber.TabIndex = 4;
            //
            // lblIDNumber
            //
            this.lblIDNumber.AutoSize = true;
            this.lblIDNumber.Font = new System.Drawing.Font("Rubik Medium", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblIDNumber.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblIDNumber.Location = new System.Drawing.Point(424, 42);
            this.lblIDNumber.Name = "lblIDNumber";
            this.lblIDNumber.Size = new System.Drawing.Size(182, 16);
            this.lblIDNumber.TabIndex = 3;
            this.lblIDNumber.Text = "Student or employee number";
            //
            // txtBoxFullName
            //
            this.txtBoxFullName.Font = new System.Drawing.Font("Nunito Sans SemiBold", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtBoxFullName.Location = new System.Drawing.Point(17, 64);
            this.txtBoxFullName.MaxLength = 100;
            this.txtBoxFullName.Name = "txtBoxFullName";
            this.txtBoxFullName.Size = new System.Drawing.Size(391, 40);
            this.txtBoxFullName.TabIndex = 2;
            this.txtBoxFullName.TextChanged += new System.EventHandler(this.txtBoxFullName_TextChanged);
            //
            // lblFullName
            //
            this.lblFullName.AutoSize = true;
            this.lblFullName.Font = new System.Drawing.Font("Rubik Medium", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblFullName.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblFullName.Location = new System.Drawing.Point(17, 42);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(60, 16);
            this.lblFullName.TabIndex = 1;
            this.lblFullName.Text = "Full name";
            //
            // lblDetailsTitle
            //
            this.lblDetailsTitle.AutoSize = true;
            this.lblDetailsTitle.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblDetailsTitle.Location = new System.Drawing.Point(17, 13);
            this.lblDetailsTitle.Name = "lblDetailsTitle";
            this.lblDetailsTitle.Size = new System.Drawing.Size(123, 19);
            this.lblDetailsTitle.TabIndex = 0;
            this.lblDetailsTitle.Text = "Account details";
            //
            // pnlPassword
            //
            this.pnlPassword.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlPassword.Controls.Add(this.lblResetHelp);
            this.pnlPassword.Controls.Add(this.btnResetPassword);
            this.pnlPassword.Controls.Add(this.lblPasswordInfo);
            this.pnlPassword.Controls.Add(this.lblPasswordTitle);
            this.pnlPassword.CornerRadius = 4;
            this.pnlPassword.Location = new System.Drawing.Point(414, 365);
            this.pnlPassword.Name = "pnlPassword";
            this.pnlPassword.Size = new System.Drawing.Size(409, 166);
            this.pnlPassword.TabIndex = 5;
            //
            // lblResetHelp
            //
            this.lblResetHelp.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblResetHelp.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblResetHelp.Location = new System.Drawing.Point(17, 115);
            this.lblResetHelp.Name = "lblResetHelp";
            this.lblResetHelp.Size = new System.Drawing.Size(375, 36);
            this.lblResetHelp.TabIndex = 3;
            this.lblResetHelp.Text = "Gives a temporary password. It must be changed at the next login.";
            //
            // btnResetPassword
            //
            this.btnResetPassword.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnResetPassword.Icon = iFOUND.UI.FaIcon.Key;
            this.btnResetPassword.Kind = iFOUND.Controls.ButtonKind.Neutral;
            this.btnResetPassword.Location = new System.Drawing.Point(17, 67);
            this.btnResetPassword.Name = "btnResetPassword";
            this.btnResetPassword.Size = new System.Drawing.Size(159, 40);
            this.btnResetPassword.TabIndex = 2;
            this.btnResetPassword.Text = "Reset password";
            this.btnResetPassword.Click += new System.EventHandler(this.btnResetPassword_Click);
            //
            // lblPasswordInfo
            //
            this.lblPasswordInfo.AutoSize = true;
            this.lblPasswordInfo.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblPasswordInfo.Location = new System.Drawing.Point(17, 37);
            this.lblPasswordInfo.Name = "lblPasswordInfo";
            this.lblPasswordInfo.Size = new System.Drawing.Size(251, 19);
            this.lblPasswordInfo.TabIndex = 1;
            this.lblPasswordInfo.Text = "Last changed Nov 3. Set by the student.";
            //
            // lblPasswordTitle
            //
            this.lblPasswordTitle.AutoSize = true;
            this.lblPasswordTitle.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPasswordTitle.Location = new System.Drawing.Point(17, 13);
            this.lblPasswordTitle.Name = "lblPasswordTitle";
            this.lblPasswordTitle.Size = new System.Drawing.Size(77, 19);
            this.lblPasswordTitle.TabIndex = 0;
            this.lblPasswordTitle.Text = "Password";
            //
            // pnlActivity
            //
            this.pnlActivity.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlActivity.Controls.Add(this.btnActivityLog);
            this.pnlActivity.Controls.Add(this.lblActivityInfo);
            this.pnlActivity.Controls.Add(this.lblActivityTitle);
            this.pnlActivity.CornerRadius = 4;
            this.pnlActivity.Location = new System.Drawing.Point(837, 365);
            this.pnlActivity.Name = "pnlActivity";
            this.pnlActivity.Size = new System.Drawing.Size(409, 166);
            this.pnlActivity.TabIndex = 6;
            //
            // btnActivityLog
            //
            this.btnActivityLog.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Pixel);
            this.btnActivityLog.Icon = iFOUND.UI.FaIcon.ArrowRight;
            this.btnActivityLog.IconAfterText = true;
            this.btnActivityLog.IconGap = 7;
            this.btnActivityLog.IconSize = 12F;
            this.btnActivityLog.Kind = iFOUND.Controls.ButtonKind.Link;
            this.btnActivityLog.Location = new System.Drawing.Point(17, 68);
            this.btnActivityLog.Name = "btnActivityLog";
            this.btnActivityLog.Size = new System.Drawing.Size(260, 20);
            this.btnActivityLog.TabIndex = 2;
            this.btnActivityLog.Text = "See their actions in the activity log";
            this.btnActivityLog.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnActivityLog.Click += new System.EventHandler(this.btnActivityLog_Click);
            //
            // lblActivityInfo
            //
            this.lblActivityInfo.AutoSize = true;
            this.lblActivityInfo.Location = new System.Drawing.Point(17, 37);
            this.lblActivityInfo.Name = "lblActivityInfo";
            this.lblActivityInfo.Size = new System.Drawing.Size(294, 19);
            this.lblActivityInfo.TabIndex = 1;
            this.lblActivityInfo.Text = "4 claims · 3 reports · last login today 1:12 PM";
            //
            // lblActivityTitle
            //
            this.lblActivityTitle.AutoSize = true;
            this.lblActivityTitle.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblActivityTitle.Location = new System.Drawing.Point(17, 13);
            this.lblActivityTitle.Name = "lblActivityTitle";
            this.lblActivityTitle.Size = new System.Drawing.Size(61, 19);
            this.lblActivityTitle.TabIndex = 0;
            this.lblActivityTitle.Text = "Activity";
            //
            // pnlFooter
            //
            this.pnlFooter.BackRole = iFOUND.UI.ColorRole.Bg;
            this.pnlFooter.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlFooter.BorderSides = iFOUND.Controls.BorderSides.Top;
            this.pnlFooter.Controls.Add(this.btnSave);
            this.pnlFooter.Controls.Add(this.btnCancel);
            this.pnlFooter.Controls.Add(this.btnDeactivate);
            this.pnlFooter.Location = new System.Drawing.Point(414, 697);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(832, 71);
            this.pnlFooter.TabIndex = 7;
            //
            // btnSave
            //
            this.btnSave.Icon = iFOUND.UI.FaIcon.FloppyDisk;
            this.btnSave.Location = new System.Drawing.Point(677, 13);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(155, 42);
            this.btnSave.TabIndex = 2;
            this.btnSave.Text = "Save changes";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // btnCancel
            //
            this.btnCancel.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnCancel.Kind = iFOUND.Controls.ButtonKind.Neutral;
            this.btnCancel.Location = new System.Drawing.Point(587, 13);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(80, 42);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            //
            // btnDeactivate
            //
            this.btnDeactivate.Icon = iFOUND.UI.FaIcon.UserSlash;
            this.btnDeactivate.Kind = iFOUND.Controls.ButtonKind.Decline;
            this.btnDeactivate.Location = new System.Drawing.Point(0, 13);
            this.btnDeactivate.Name = "btnDeactivate";
            this.btnDeactivate.Size = new System.Drawing.Size(194, 42);
            this.btnDeactivate.TabIndex = 0;
            this.btnDeactivate.Text = "Deactivate account";
            this.btnDeactivate.Click += new System.EventHandler(this.btnDeactivate_Click);
            //
            // dlgOpenClassList
            //
            this.dlgOpenClassList.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
            this.dlgOpenClassList.Title = "Import class list";
            //
            // dlgSavePasswords
            //
            this.dlgSavePasswords.DefaultExt = "csv";
            this.dlgSavePasswords.FileName = "TemporaryPasswords.csv";
            this.dlgSavePasswords.Filter = "CSV files (*.csv)|*.csv";
            this.dlgSavePasswords.Title = "Save the temporary passwords";
            //
            // AccountsForm
            //
            this.ClientSize = new System.Drawing.Size(1270, 768);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlActivity);
            this.Controls.Add(this.pnlPassword);
            this.Controls.Add(this.pnlDetails);
            this.Controls.Add(this.lblAccountStatus);
            this.Controls.Add(this.lblAccountName);
            this.Controls.Add(this.lblAvatar);
            this.Controls.Add(this.pnlList);
            this.Name = "AccountsForm";
            this.Text = "Accounts";
            this.Resize += new System.EventHandler(this.AccountsForm_Resize);
            this.pnlList.ResumeLayout(false);
            this.pnlRows.ResumeLayout(false);
            this.pnlListHeader.ResumeLayout(false);
            this.pnlListHeader.PerformLayout();
            this.pnlDetails.ResumeLayout(false);
            this.pnlDetails.PerformLayout();
            this.pnlPassword.ResumeLayout(false);
            this.pnlPassword.PerformLayout();
            this.pnlActivity.ResumeLayout(false);
            this.pnlActivity.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private iFOUND.Controls.ThemedPanel pnlList;
        private iFOUND.Controls.ThemedPanel pnlListHeader;
        private iFOUND.Controls.ThemedLabel lblContext;
        private iFOUND.Controls.ThemedLabel lblTitle;
        private iFOUND.Controls.ActionButton btnImport;
        private iFOUND.Controls.ActionButton btnCreate;
        private iFOUND.Controls.InputBox txtBoxSearch;
        private iFOUND.Controls.Chip chipAll;
        private iFOUND.Controls.Chip chipStudents;
        private iFOUND.Controls.Chip chipFaculty;
        private iFOUND.Controls.Chip chipAdmins;
        private iFOUND.Controls.Chip chipActive;
        private iFOUND.Controls.Chip chipDeactivated;
        private iFOUND.Controls.ThemedPanel pnlRows;
        private iFOUND.Controls.ActionButton btnShowMore;
        private iFOUND.Controls.EmptyState emptyAccounts;
        private iFOUND.Controls.ThemedLabel lblAvatar;
        private iFOUND.Controls.ThemedLabel lblAccountName;
        private iFOUND.Controls.ThemedLabel lblAccountStatus;
        private iFOUND.Controls.ThemedPanel pnlDetails;
        private iFOUND.Controls.ThemedLabel lblDetailsTitle;
        private iFOUND.Controls.ThemedLabel lblFullName;
        private iFOUND.Controls.InputBox txtBoxFullName;
        private iFOUND.Controls.ThemedLabel lblIDNumber;
        private iFOUND.Controls.InputBox txtBoxIDNumber;
        private iFOUND.Controls.ThemedLabel lblRole;
        private iFOUND.Controls.ThemedComboBox cboRole;
        private iFOUND.Controls.ThemedLabel lblCourse;
        private iFOUND.Controls.ThemedComboBox cboCourse;
        private iFOUND.Controls.ThemedLabel lblContact;
        private iFOUND.Controls.InputBox txtBoxContact;
        private iFOUND.Controls.ThemedLabel lblEmail;
        private iFOUND.Controls.InputBox txtBoxEmail;
        private iFOUND.Controls.ThemedPanel pnlPassword;
        private iFOUND.Controls.ThemedLabel lblPasswordTitle;
        private iFOUND.Controls.ThemedLabel lblPasswordInfo;
        private iFOUND.Controls.ActionButton btnResetPassword;
        private iFOUND.Controls.ThemedLabel lblResetHelp;
        private iFOUND.Controls.ThemedPanel pnlActivity;
        private iFOUND.Controls.ThemedLabel lblActivityTitle;
        private iFOUND.Controls.ThemedLabel lblActivityInfo;
        private iFOUND.Controls.ActionButton btnActivityLog;
        private iFOUND.Controls.ThemedPanel pnlFooter;
        private iFOUND.Controls.ActionButton btnDeactivate;
        private iFOUND.Controls.ActionButton btnCancel;
        private iFOUND.Controls.ActionButton btnSave;
        private System.Windows.Forms.OpenFileDialog dlgOpenClassList;
        private System.Windows.Forms.SaveFileDialog dlgSavePasswords;
    }
}
