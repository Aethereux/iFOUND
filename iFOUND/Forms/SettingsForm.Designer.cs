namespace iFOUND
{
    partial class SettingsForm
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
            this.pnlRules = new iFOUND.Controls.ThemedPanel();
            this.lblMaxClaimsUnit = new iFOUND.Controls.ThemedLabel();
            this.txtBoxMaxClaims = new iFOUND.Controls.InputBox();
            this.lblMaxClaims = new iFOUND.Controls.ThemedLabel();
            this.lblTicketDaysUnit = new iFOUND.Controls.ThemedLabel();
            this.txtBoxTicketDays = new iFOUND.Controls.InputBox();
            this.lblTicketDays = new iFOUND.Controls.ThemedLabel();
            this.lblArchiveDaysUnit = new iFOUND.Controls.ThemedLabel();
            this.txtBoxArchiveDays = new iFOUND.Controls.InputBox();
            this.lblArchiveDays = new iFOUND.Controls.ThemedLabel();
            this.lblRulesTitle = new iFOUND.Controls.ThemedLabel();
            this.pnlHours = new iFOUND.Controls.ThemedPanel();
            this.lblHoursHelp = new iFOUND.Controls.ThemedLabel();
            this.txtBoxOfficeHours = new iFOUND.Controls.InputBox();
            this.lblOfficeHours = new iFOUND.Controls.ThemedLabel();
            this.lblHoursTitle = new iFOUND.Controls.ThemedLabel();
            this.pnlLockers = new iFOUND.Controls.ThemedPanel();
            this.lblLockersHelp = new iFOUND.Controls.ThemedLabel();
            this.iconLock = new iFOUND.Controls.IconBox();
            this.txtBoxDrawers = new iFOUND.Controls.InputBox();
            this.lblDrawers = new iFOUND.Controls.ThemedLabel();
            this.txtBoxLockers = new iFOUND.Controls.InputBox();
            this.lblLockers = new iFOUND.Controls.ThemedLabel();
            this.lblLockersTitle = new iFOUND.Controls.ThemedLabel();
            this.pnlCategories = new iFOUND.Controls.ThemedPanel();
            this.btnAddCategory = new iFOUND.Controls.ActionButton();
            this.txtBoxNewCategory = new iFOUND.Controls.InputBox();
            this.pnlCategoryChips = new iFOUND.Controls.ThemedPanel();
            this.lblCategoriesTitle = new iFOUND.Controls.ThemedLabel();
            this.pnlPlaces = new iFOUND.Controls.ThemedPanel();
            this.btnAddPlace = new iFOUND.Controls.ActionButton();
            this.txtBoxNewPlace = new iFOUND.Controls.InputBox();
            this.pnlPlaceChips = new iFOUND.Controls.ThemedPanel();
            this.lblPlacesTitle = new iFOUND.Controls.ThemedLabel();
            this.pnlFooter = new iFOUND.Controls.ThemedPanel();
            this.btnSave = new iFOUND.Controls.ActionButton();
            this.btnCancel = new iFOUND.Controls.ActionButton();
            this.lblFooterNote = new iFOUND.Controls.ThemedLabel();
            this.iconLog = new iFOUND.Controls.IconBox();
            this.pnlRules.SuspendLayout();
            this.pnlHours.SuspendLayout();
            this.pnlLockers.SuspendLayout();
            this.pnlCategories.SuspendLayout();
            this.pnlPlaces.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();
            //
            // lblContext
            //
            this.lblContext.AutoSize = true;
            this.lblContext.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblContext.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblContext.Location = new System.Drawing.Point(24, 20);
            this.lblContext.Name = "lblContext";
            this.lblContext.Size = new System.Drawing.Size(239, 19);
            this.lblContext.TabIndex = 0;
            this.lblContext.Text = "Rules and lists used by the whole office";
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Rubik SemiBold", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTitle.Location = new System.Drawing.Point(24, 37);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(100, 29);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Settings";
            //
            // pnlRules
            //
            this.pnlRules.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlRules.Controls.Add(this.lblMaxClaimsUnit);
            this.pnlRules.Controls.Add(this.txtBoxMaxClaims);
            this.pnlRules.Controls.Add(this.lblMaxClaims);
            this.pnlRules.Controls.Add(this.lblTicketDaysUnit);
            this.pnlRules.Controls.Add(this.txtBoxTicketDays);
            this.pnlRules.Controls.Add(this.lblTicketDays);
            this.pnlRules.Controls.Add(this.lblArchiveDaysUnit);
            this.pnlRules.Controls.Add(this.txtBoxArchiveDays);
            this.pnlRules.Controls.Add(this.lblArchiveDays);
            this.pnlRules.Controls.Add(this.lblRulesTitle);
            this.pnlRules.CornerRadius = 4;
            this.pnlRules.Location = new System.Drawing.Point(24, 83);
            this.pnlRules.Name = "pnlRules";
            this.pnlRules.Size = new System.Drawing.Size(604, 195);
            this.pnlRules.TabIndex = 2;
            //
            // lblMaxClaimsUnit
            //
            this.lblMaxClaimsUnit.AutoSize = true;
            this.lblMaxClaimsUnit.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblMaxClaimsUnit.Location = new System.Drawing.Point(503, 150);
            this.lblMaxClaimsUnit.Name = "lblMaxClaimsUnit";
            this.lblMaxClaimsUnit.Size = new System.Drawing.Size(75, 19);
            this.lblMaxClaimsUnit.TabIndex = 9;
            this.lblMaxClaimsUnit.Text = "open claims";
            //
            // txtBoxMaxClaims
            //
            this.txtBoxMaxClaims.Font = new System.Drawing.Font("Rubik SemiBold", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtBoxMaxClaims.Location = new System.Drawing.Point(421, 140);
            this.txtBoxMaxClaims.MaxLength = 3;
            this.txtBoxMaxClaims.Name = "txtBoxMaxClaims";
            this.txtBoxMaxClaims.Padding = new System.Windows.Forms.Padding(8, 0, 24, 0);
            this.txtBoxMaxClaims.Size = new System.Drawing.Size(72, 40);
            this.txtBoxMaxClaims.TabIndex = 8;
            this.txtBoxMaxClaims.Text = "3";
            this.txtBoxMaxClaims.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            //
            // lblMaxClaims
            //
            this.lblMaxClaims.AutoSize = true;
            this.lblMaxClaims.Location = new System.Drawing.Point(17, 150);
            this.lblMaxClaims.Name = "lblMaxClaims";
            this.lblMaxClaims.Size = new System.Drawing.Size(178, 19);
            this.lblMaxClaims.TabIndex = 7;
            this.lblMaxClaims.Text = "Each student can have up to";
            //
            // lblTicketDaysUnit
            //
            this.lblTicketDaysUnit.AutoSize = true;
            this.lblTicketDaysUnit.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblTicketDaysUnit.Location = new System.Drawing.Point(503, 102);
            this.lblTicketDaysUnit.Name = "lblTicketDaysUnit";
            this.lblTicketDaysUnit.Size = new System.Drawing.Size(31, 19);
            this.lblTicketDaysUnit.TabIndex = 6;
            this.lblTicketDaysUnit.Text = "days";
            //
            // txtBoxTicketDays
            //
            this.txtBoxTicketDays.Font = new System.Drawing.Font("Rubik SemiBold", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtBoxTicketDays.Location = new System.Drawing.Point(421, 92);
            this.txtBoxTicketDays.MaxLength = 3;
            this.txtBoxTicketDays.Name = "txtBoxTicketDays";
            this.txtBoxTicketDays.Padding = new System.Windows.Forms.Padding(8, 0, 24, 0);
            this.txtBoxTicketDays.Size = new System.Drawing.Size(72, 40);
            this.txtBoxTicketDays.TabIndex = 5;
            this.txtBoxTicketDays.Text = "7";
            this.txtBoxTicketDays.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            //
            // lblTicketDays
            //
            this.lblTicketDays.AutoSize = true;
            this.lblTicketDays.Location = new System.Drawing.Point(17, 102);
            this.lblTicketDays.Name = "lblTicketDays";
            this.lblTicketDays.Size = new System.Drawing.Size(158, 19);
            this.lblTicketDays.TabIndex = 4;
            this.lblTicketDays.Text = "Claim tickets expire after";
            //
            // lblArchiveDaysUnit
            //
            this.lblArchiveDaysUnit.AutoSize = true;
            this.lblArchiveDaysUnit.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblArchiveDaysUnit.Location = new System.Drawing.Point(503, 54);
            this.lblArchiveDaysUnit.Name = "lblArchiveDaysUnit";
            this.lblArchiveDaysUnit.Size = new System.Drawing.Size(31, 19);
            this.lblArchiveDaysUnit.TabIndex = 3;
            this.lblArchiveDaysUnit.Text = "days";
            //
            // txtBoxArchiveDays
            //
            this.txtBoxArchiveDays.Font = new System.Drawing.Font("Rubik SemiBold", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtBoxArchiveDays.Location = new System.Drawing.Point(421, 44);
            this.txtBoxArchiveDays.MaxLength = 3;
            this.txtBoxArchiveDays.Name = "txtBoxArchiveDays";
            this.txtBoxArchiveDays.Padding = new System.Windows.Forms.Padding(8, 0, 24, 0);
            this.txtBoxArchiveDays.Size = new System.Drawing.Size(72, 40);
            this.txtBoxArchiveDays.TabIndex = 2;
            this.txtBoxArchiveDays.Text = "60";
            this.txtBoxArchiveDays.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            //
            // lblArchiveDays
            //
            this.lblArchiveDays.AutoSize = true;
            this.lblArchiveDays.Location = new System.Drawing.Point(17, 54);
            this.lblArchiveDays.Name = "lblArchiveDays";
            this.lblArchiveDays.Size = new System.Drawing.Size(262, 19);
            this.lblArchiveDays.TabIndex = 1;
            this.lblArchiveDays.Text = "Move unclaimed items to the archive after";
            //
            // lblRulesTitle
            //
            this.lblRulesTitle.AutoSize = true;
            this.lblRulesTitle.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblRulesTitle.Location = new System.Drawing.Point(17, 13);
            this.lblRulesTitle.Name = "lblRulesTitle";
            this.lblRulesTitle.Size = new System.Drawing.Size(44, 19);
            this.lblRulesTitle.TabIndex = 0;
            this.lblRulesTitle.Text = "Rules";
            //
            // pnlHours
            //
            this.pnlHours.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlHours.Controls.Add(this.lblHoursHelp);
            this.pnlHours.Controls.Add(this.txtBoxOfficeHours);
            this.pnlHours.Controls.Add(this.lblOfficeHours);
            this.pnlHours.Controls.Add(this.lblHoursTitle);
            this.pnlHours.CornerRadius = 4;
            this.pnlHours.Location = new System.Drawing.Point(24, 292);
            this.pnlHours.Name = "pnlHours";
            this.pnlHours.Size = new System.Drawing.Size(604, 145);
            this.pnlHours.TabIndex = 3;
            //
            // lblHoursHelp
            //
            this.lblHoursHelp.AutoSize = true;
            this.lblHoursHelp.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblHoursHelp.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblHoursHelp.Location = new System.Drawing.Point(17, 112);
            this.lblHoursHelp.Name = "lblHoursHelp";
            this.lblHoursHelp.Size = new System.Drawing.Size(257, 18);
            this.lblHoursHelp.TabIndex = 3;
            this.lblHoursHelp.Text = "Shown on claim tickets and the login page";
            //
            // txtBoxOfficeHours
            //
            this.txtBoxOfficeHours.Font = new System.Drawing.Font("Nunito Sans SemiBold", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtBoxOfficeHours.Location = new System.Drawing.Point(17, 64);
            this.txtBoxOfficeHours.MaxLength = 200;
            this.txtBoxOfficeHours.Name = "txtBoxOfficeHours";
            this.txtBoxOfficeHours.Size = new System.Drawing.Size(570, 40);
            this.txtBoxOfficeHours.TabIndex = 2;
            this.txtBoxOfficeHours.Text = "Mon to Fri, 8:00 AM to 5:00 PM";
            //
            // lblOfficeHours
            //
            this.lblOfficeHours.AutoSize = true;
            this.lblOfficeHours.Font = new System.Drawing.Font("Rubik Medium", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblOfficeHours.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblOfficeHours.Location = new System.Drawing.Point(17, 42);
            this.lblOfficeHours.Name = "lblOfficeHours";
            this.lblOfficeHours.Size = new System.Drawing.Size(97, 16);
            this.lblOfficeHours.TabIndex = 1;
            this.lblOfficeHours.Text = "Days and times";
            //
            // lblHoursTitle
            //
            this.lblHoursTitle.AutoSize = true;
            this.lblHoursTitle.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblHoursTitle.Location = new System.Drawing.Point(17, 13);
            this.lblHoursTitle.Name = "lblHoursTitle";
            this.lblHoursTitle.Size = new System.Drawing.Size(95, 19);
            this.lblHoursTitle.TabIndex = 0;
            this.lblHoursTitle.Text = "Office hours";
            //
            // pnlLockers
            //
            this.pnlLockers.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlLockers.Controls.Add(this.lblLockersHelp);
            this.pnlLockers.Controls.Add(this.iconLock);
            this.pnlLockers.Controls.Add(this.txtBoxDrawers);
            this.pnlLockers.Controls.Add(this.lblDrawers);
            this.pnlLockers.Controls.Add(this.txtBoxLockers);
            this.pnlLockers.Controls.Add(this.lblLockers);
            this.pnlLockers.Controls.Add(this.lblLockersTitle);
            this.pnlLockers.CornerRadius = 4;
            this.pnlLockers.Location = new System.Drawing.Point(24, 451);
            this.pnlLockers.Name = "pnlLockers";
            this.pnlLockers.Size = new System.Drawing.Size(604, 173);
            this.pnlLockers.TabIndex = 4;
            //
            // lblLockersHelp
            //
            this.lblLockersHelp.AutoSize = true;
            this.lblLockersHelp.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblLockersHelp.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblLockersHelp.Location = new System.Drawing.Point(35, 140);
            this.lblLockersHelp.Name = "lblLockersHelp";
            this.lblLockersHelp.Size = new System.Drawing.Size(336, 18);
            this.lblLockersHelp.TabIndex = 6;
            this.lblLockersHelp.Text = "Drawers lock. Use them for phones, IDs, keys and wallets.";
            //
            // iconLock
            //
            this.iconLock.Icon = iFOUND.UI.FaIcon.Lock;
            this.iconLock.IconSize = 13F;
            this.iconLock.Location = new System.Drawing.Point(16, 140);
            this.iconLock.Name = "iconLock";
            this.iconLock.Size = new System.Drawing.Size(14, 18);
            this.iconLock.TabIndex = 5;
            //
            // txtBoxDrawers
            //
            this.txtBoxDrawers.Font = new System.Drawing.Font("Rubik SemiBold", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtBoxDrawers.Location = new System.Drawing.Point(515, 92);
            this.txtBoxDrawers.MaxLength = 2;
            this.txtBoxDrawers.Name = "txtBoxDrawers";
            this.txtBoxDrawers.Padding = new System.Windows.Forms.Padding(8, 0, 24, 0);
            this.txtBoxDrawers.Size = new System.Drawing.Size(72, 40);
            this.txtBoxDrawers.TabIndex = 4;
            this.txtBoxDrawers.Text = "4";
            this.txtBoxDrawers.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtBoxDrawers.TextChanged += new System.EventHandler(this.txtBoxDrawers_TextChanged);
            //
            // lblDrawers
            //
            this.lblDrawers.AutoSize = true;
            this.lblDrawers.Location = new System.Drawing.Point(17, 102);
            this.lblDrawers.Name = "lblDrawers";
            this.lblDrawers.Size = new System.Drawing.Size(219, 19);
            this.lblDrawers.TabIndex = 3;
            this.lblDrawers.Text = "Number of drawers (D-01 to D-04)";
            //
            // txtBoxLockers
            //
            this.txtBoxLockers.Font = new System.Drawing.Font("Rubik SemiBold", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtBoxLockers.Location = new System.Drawing.Point(515, 44);
            this.txtBoxLockers.MaxLength = 2;
            this.txtBoxLockers.Name = "txtBoxLockers";
            this.txtBoxLockers.Padding = new System.Windows.Forms.Padding(8, 0, 24, 0);
            this.txtBoxLockers.Size = new System.Drawing.Size(72, 40);
            this.txtBoxLockers.TabIndex = 2;
            this.txtBoxLockers.Text = "16";
            this.txtBoxLockers.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtBoxLockers.TextChanged += new System.EventHandler(this.txtBoxLockers_TextChanged);
            //
            // lblLockers
            //
            this.lblLockers.AutoSize = true;
            this.lblLockers.Location = new System.Drawing.Point(17, 54);
            this.lblLockers.Name = "lblLockers";
            this.lblLockers.Size = new System.Drawing.Size(212, 19);
            this.lblLockers.TabIndex = 1;
            this.lblLockers.Text = "Number of lockers (L-01 to L-16)";
            //
            // lblLockersTitle
            //
            this.lblLockersTitle.AutoSize = true;
            this.lblLockersTitle.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblLockersTitle.Location = new System.Drawing.Point(17, 13);
            this.lblLockersTitle.Name = "lblLockersTitle";
            this.lblLockersTitle.Size = new System.Drawing.Size(150, 19);
            this.lblLockersTitle.TabIndex = 0;
            this.lblLockersTitle.Text = "Lockers and drawers";
            //
            // pnlCategories
            //
            this.pnlCategories.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlCategories.Controls.Add(this.btnAddCategory);
            this.pnlCategories.Controls.Add(this.txtBoxNewCategory);
            this.pnlCategories.Controls.Add(this.pnlCategoryChips);
            this.pnlCategories.Controls.Add(this.lblCategoriesTitle);
            this.pnlCategories.CornerRadius = 4;
            this.pnlCategories.Location = new System.Drawing.Point(642, 83);
            this.pnlCategories.Name = "pnlCategories";
            this.pnlCategories.Size = new System.Drawing.Size(604, 181);
            this.pnlCategories.TabIndex = 5;
            //
            // btnAddCategory
            //
            this.btnAddCategory.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnAddCategory.Icon = iFOUND.UI.FaIcon.Plus;
            this.btnAddCategory.IconGap = 7;
            this.btnAddCategory.Kind = iFOUND.Controls.ButtonKind.Neutral;
            this.btnAddCategory.Location = new System.Drawing.Point(511, 126);
            this.btnAddCategory.Name = "btnAddCategory";
            this.btnAddCategory.Size = new System.Drawing.Size(76, 40);
            this.btnAddCategory.TabIndex = 3;
            this.btnAddCategory.Text = "Add";
            this.btnAddCategory.Click += new System.EventHandler(this.btnAddCategory_Click);
            //
            // txtBoxNewCategory
            //
            this.txtBoxNewCategory.Font = new System.Drawing.Font("Nunito Sans SemiBold", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtBoxNewCategory.Location = new System.Drawing.Point(17, 126);
            this.txtBoxNewCategory.MaxLength = 50;
            this.txtBoxNewCategory.Name = "txtBoxNewCategory";
            this.txtBoxNewCategory.Placeholder = "Add a category";
            this.txtBoxNewCategory.Size = new System.Drawing.Size(486, 40);
            this.txtBoxNewCategory.TabIndex = 2;
            //
            // pnlCategoryChips
            //
            this.pnlCategoryChips.Location = new System.Drawing.Point(17, 44);
            this.pnlCategoryChips.Name = "pnlCategoryChips";
            this.pnlCategoryChips.Size = new System.Drawing.Size(580, 70);
            this.pnlCategoryChips.TabIndex = 1;
            //
            // lblCategoriesTitle
            //
            this.lblCategoriesTitle.AutoSize = true;
            this.lblCategoriesTitle.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCategoriesTitle.Location = new System.Drawing.Point(17, 13);
            this.lblCategoriesTitle.Name = "lblCategoriesTitle";
            this.lblCategoriesTitle.Size = new System.Drawing.Size(86, 19);
            this.lblCategoriesTitle.TabIndex = 0;
            this.lblCategoriesTitle.Text = "Categories";
            //
            // pnlPlaces
            //
            this.pnlPlaces.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlPlaces.Controls.Add(this.btnAddPlace);
            this.pnlPlaces.Controls.Add(this.txtBoxNewPlace);
            this.pnlPlaces.Controls.Add(this.pnlPlaceChips);
            this.pnlPlaces.Controls.Add(this.lblPlacesTitle);
            this.pnlPlaces.CornerRadius = 4;
            this.pnlPlaces.Location = new System.Drawing.Point(642, 278);
            this.pnlPlaces.Name = "pnlPlaces";
            this.pnlPlaces.Size = new System.Drawing.Size(604, 181);
            this.pnlPlaces.TabIndex = 6;
            //
            // btnAddPlace
            //
            this.btnAddPlace.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnAddPlace.Icon = iFOUND.UI.FaIcon.Plus;
            this.btnAddPlace.IconGap = 7;
            this.btnAddPlace.Kind = iFOUND.Controls.ButtonKind.Neutral;
            this.btnAddPlace.Location = new System.Drawing.Point(511, 126);
            this.btnAddPlace.Name = "btnAddPlace";
            this.btnAddPlace.Size = new System.Drawing.Size(76, 40);
            this.btnAddPlace.TabIndex = 3;
            this.btnAddPlace.Text = "Add";
            this.btnAddPlace.Click += new System.EventHandler(this.btnAddPlace_Click);
            //
            // txtBoxNewPlace
            //
            this.txtBoxNewPlace.Font = new System.Drawing.Font("Nunito Sans SemiBold", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtBoxNewPlace.Location = new System.Drawing.Point(17, 126);
            this.txtBoxNewPlace.MaxLength = 100;
            this.txtBoxNewPlace.Name = "txtBoxNewPlace";
            this.txtBoxNewPlace.Placeholder = "Add a place";
            this.txtBoxNewPlace.Size = new System.Drawing.Size(486, 40);
            this.txtBoxNewPlace.TabIndex = 2;
            //
            // pnlPlaceChips
            //
            this.pnlPlaceChips.Location = new System.Drawing.Point(17, 44);
            this.pnlPlaceChips.Name = "pnlPlaceChips";
            this.pnlPlaceChips.Size = new System.Drawing.Size(580, 70);
            this.pnlPlaceChips.TabIndex = 1;
            //
            // lblPlacesTitle
            //
            this.lblPlacesTitle.AutoSize = true;
            this.lblPlacesTitle.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPlacesTitle.Location = new System.Drawing.Point(17, 13);
            this.lblPlacesTitle.Name = "lblPlacesTitle";
            this.lblPlacesTitle.Size = new System.Drawing.Size(125, 19);
            this.lblPlacesTitle.TabIndex = 0;
            this.lblPlacesTitle.Text = "Places on campus";
            //
            // pnlFooter
            //
            this.pnlFooter.BackRole = iFOUND.UI.ColorRole.Bg;
            this.pnlFooter.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlFooter.BorderSides = iFOUND.Controls.BorderSides.Top;
            this.pnlFooter.Controls.Add(this.btnSave);
            this.pnlFooter.Controls.Add(this.btnCancel);
            this.pnlFooter.Controls.Add(this.lblFooterNote);
            this.pnlFooter.Controls.Add(this.iconLog);
            this.pnlFooter.Location = new System.Drawing.Point(24, 697);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1222, 71);
            this.pnlFooter.TabIndex = 7;
            //
            // btnSave
            //
            this.btnSave.Icon = iFOUND.UI.FaIcon.FloppyDisk;
            this.btnSave.Location = new System.Drawing.Point(1068, 13);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(154, 42);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "Save settings";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // btnCancel
            //
            this.btnCancel.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnCancel.Kind = iFOUND.Controls.ButtonKind.Neutral;
            this.btnCancel.Location = new System.Drawing.Point(978, 13);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(80, 42);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            //
            // lblFooterNote
            //
            this.lblFooterNote.AutoSize = true;
            this.lblFooterNote.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblFooterNote.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblFooterNote.Location = new System.Drawing.Point(20, 24);
            this.lblFooterNote.Name = "lblFooterNote";
            this.lblFooterNote.Size = new System.Drawing.Size(242, 19);
            this.lblFooterNote.TabIndex = 1;
            this.lblFooterNote.Text = "Every change is saved in the activity log.";
            //
            // iconLog
            //
            this.iconLog.Icon = iFOUND.UI.FaIcon.ClockRotateLeft;
            this.iconLog.IconSize = 13.5F;
            this.iconLog.Location = new System.Drawing.Point(0, 24);
            this.iconLog.Name = "iconLog";
            this.iconLog.Size = new System.Drawing.Size(14, 19);
            this.iconLog.TabIndex = 0;
            //
            // SettingsForm
            //
            this.ClientSize = new System.Drawing.Size(1270, 768);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlPlaces);
            this.Controls.Add(this.pnlCategories);
            this.Controls.Add(this.pnlLockers);
            this.Controls.Add(this.pnlHours);
            this.Controls.Add(this.pnlRules);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblContext);
            this.Name = "SettingsForm";
            this.Text = "Settings";
            this.Resize += new System.EventHandler(this.SettingsForm_Resize);
            this.pnlRules.ResumeLayout(false);
            this.pnlRules.PerformLayout();
            this.pnlHours.ResumeLayout(false);
            this.pnlHours.PerformLayout();
            this.pnlLockers.ResumeLayout(false);
            this.pnlLockers.PerformLayout();
            this.pnlCategories.ResumeLayout(false);
            this.pnlCategories.PerformLayout();
            this.pnlPlaces.ResumeLayout(false);
            this.pnlPlaces.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private iFOUND.Controls.ThemedLabel lblContext;
        private iFOUND.Controls.ThemedLabel lblTitle;
        private iFOUND.Controls.ThemedPanel pnlRules;
        private iFOUND.Controls.ThemedLabel lblRulesTitle;
        private iFOUND.Controls.ThemedLabel lblArchiveDays;
        private iFOUND.Controls.InputBox txtBoxArchiveDays;
        private iFOUND.Controls.ThemedLabel lblArchiveDaysUnit;
        private iFOUND.Controls.ThemedLabel lblTicketDays;
        private iFOUND.Controls.InputBox txtBoxTicketDays;
        private iFOUND.Controls.ThemedLabel lblTicketDaysUnit;
        private iFOUND.Controls.ThemedLabel lblMaxClaims;
        private iFOUND.Controls.InputBox txtBoxMaxClaims;
        private iFOUND.Controls.ThemedLabel lblMaxClaimsUnit;
        private iFOUND.Controls.ThemedPanel pnlHours;
        private iFOUND.Controls.ThemedLabel lblHoursTitle;
        private iFOUND.Controls.ThemedLabel lblOfficeHours;
        private iFOUND.Controls.InputBox txtBoxOfficeHours;
        private iFOUND.Controls.ThemedLabel lblHoursHelp;
        private iFOUND.Controls.ThemedPanel pnlLockers;
        private iFOUND.Controls.ThemedLabel lblLockersTitle;
        private iFOUND.Controls.ThemedLabel lblLockers;
        private iFOUND.Controls.InputBox txtBoxLockers;
        private iFOUND.Controls.ThemedLabel lblDrawers;
        private iFOUND.Controls.InputBox txtBoxDrawers;
        private iFOUND.Controls.IconBox iconLock;
        private iFOUND.Controls.ThemedLabel lblLockersHelp;
        private iFOUND.Controls.ThemedPanel pnlCategories;
        private iFOUND.Controls.ThemedLabel lblCategoriesTitle;
        private iFOUND.Controls.ThemedPanel pnlCategoryChips;
        private iFOUND.Controls.InputBox txtBoxNewCategory;
        private iFOUND.Controls.ActionButton btnAddCategory;
        private iFOUND.Controls.ThemedPanel pnlPlaces;
        private iFOUND.Controls.ThemedLabel lblPlacesTitle;
        private iFOUND.Controls.ThemedPanel pnlPlaceChips;
        private iFOUND.Controls.InputBox txtBoxNewPlace;
        private iFOUND.Controls.ActionButton btnAddPlace;
        private iFOUND.Controls.ThemedPanel pnlFooter;
        private iFOUND.Controls.IconBox iconLog;
        private iFOUND.Controls.ThemedLabel lblFooterNote;
        private iFOUND.Controls.ActionButton btnCancel;
        private iFOUND.Controls.ActionButton btnSave;
    }
}
