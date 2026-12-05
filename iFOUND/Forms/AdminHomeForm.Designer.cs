namespace iFOUND
{
    partial class AdminHomeForm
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
            this.lblDate = new iFOUND.Controls.ThemedLabel();
            this.lblGreeting = new iFOUND.Controls.ThemedLabel();
            this.pnlSearch = new iFOUND.Controls.ThemedPanel();
            this.iconSearch = new iFOUND.Controls.IconBox();
            this.txtBoxSearch = new iFOUND.Controls.CueTextBox();
            this.lblSearchKey = new iFOUND.Controls.ThemedLabel();
            this.pnlReviewTile = new iFOUND.Controls.ThemedPanel();
            this.iconReview = new iFOUND.Controls.IconBox();
            this.lblReviewTitle = new iFOUND.Controls.ThemedLabel();
            this.lblReviewSub = new iFOUND.Controls.ThemedLabel();
            this.iconReviewArrow = new iFOUND.Controls.IconBox();
            this.pnlAccountTile = new iFOUND.Controls.ThemedPanel();
            this.iconAccount = new iFOUND.Controls.IconBox();
            this.lblAccountTitle = new iFOUND.Controls.ThemedLabel();
            this.lblAccountSub = new iFOUND.Controls.ThemedLabel();
            this.iconAccountArrow = new iFOUND.Controls.IconBox();
            this.statInOffice = new iFOUND.Controls.StatCard();
            this.statReady = new iFOUND.Controls.StatCard();
            this.statReturned = new iFOUND.Controls.StatCard();
            this.statNotTurnedIn = new iFOUND.Controls.StatCard();
            this.pnlOldest = new iFOUND.Controls.ThemedPanel();
            this.lblOldestTitle = new iFOUND.Controls.ThemedLabel();
            this.lblOldestSub = new iFOUND.Controls.ThemedLabel();
            this.pnlOldestLine = new iFOUND.Controls.ThemedPanel();
            this.lblOldestEmpty = new iFOUND.Controls.ThemedLabel();
            this.pnlOldestRows = new iFOUND.Controls.ThemedPanel();
            this.pnlPickups = new iFOUND.Controls.ThemedPanel();
            this.lblPickupsTitle = new iFOUND.Controls.ThemedLabel();
            this.lblPickupsCount = new iFOUND.Controls.ThemedLabel();
            this.lblPickupsSub = new iFOUND.Controls.ThemedLabel();
            this.pnlPickupsLine = new iFOUND.Controls.ThemedPanel();
            this.lblPickupsEmpty = new iFOUND.Controls.ThemedLabel();
            this.pnlPickupRows = new iFOUND.Controls.ThemedPanel();
            this.pnlToday = new iFOUND.Controls.ThemedPanel();
            this.lblTodayTitle = new iFOUND.Controls.ThemedLabel();
            this.lblTodaySub = new iFOUND.Controls.ThemedLabel();
            this.btnFullLog = new iFOUND.Controls.ActionButton();
            this.pnlTodayLine = new iFOUND.Controls.ThemedPanel();
            this.lblTodayEmpty = new iFOUND.Controls.ThemedLabel();
            this.pnlTodayRows = new iFOUND.Controls.ThemedPanel();
            this.pnlSearch.SuspendLayout();
            this.pnlReviewTile.SuspendLayout();
            this.pnlAccountTile.SuspendLayout();
            this.pnlOldest.SuspendLayout();
            this.pnlPickups.SuspendLayout();
            this.pnlToday.SuspendLayout();
            this.SuspendLayout();
            //
            // lblDate
            //
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblDate.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblDate.Location = new System.Drawing.Point(24, 20);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(165, 18);
            this.lblDate.TabIndex = 0;
            this.lblDate.Text = "Tuesday, December 2, 2026";
            //
            // lblGreeting
            //
            this.lblGreeting.AutoSize = true;
            this.lblGreeting.Font = new System.Drawing.Font("Rubik SemiBold", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblGreeting.Location = new System.Drawing.Point(24, 37);
            this.lblGreeting.Name = "lblGreeting";
            this.lblGreeting.Size = new System.Drawing.Size(345, 29);
            this.lblGreeting.TabIndex = 1;
            this.lblGreeting.Text = "Good afternoon, R. Villanueva";
            //
            // pnlSearch
            //
            this.pnlSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlSearch.BackRole = iFOUND.UI.ColorRole.InputBg;
            this.pnlSearch.BorderRole = iFOUND.UI.ColorRole.Ctl;
            this.pnlSearch.BorderWidth = 1.5F;
            this.pnlSearch.Controls.Add(this.iconSearch);
            this.pnlSearch.Controls.Add(this.txtBoxSearch);
            this.pnlSearch.Controls.Add(this.lblSearchKey);
            this.pnlSearch.CornerRadius = 4;
            this.pnlSearch.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.pnlSearch.Location = new System.Drawing.Point(746, 27);
            this.pnlSearch.Name = "pnlSearch";
            this.pnlSearch.Size = new System.Drawing.Size(500, 42);
            this.pnlSearch.TabIndex = 2;
            this.pnlSearch.Click += new System.EventHandler(this.pnlSearch_Click);
            //
            // iconSearch
            //
            this.iconSearch.Icon = iFOUND.UI.FaIcon.MagnifyingGlass;
            this.iconSearch.IconSize = 15F;
            this.iconSearch.Location = new System.Drawing.Point(15, 2);
            this.iconSearch.Name = "iconSearch";
            this.iconSearch.Size = new System.Drawing.Size(16, 38);
            this.iconSearch.TabIndex = 0;
            this.iconSearch.Click += new System.EventHandler(this.pnlSearch_Click);
            //
            // txtBoxSearch
            //
            this.txtBoxSearch.Font = new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtBoxSearch.Location = new System.Drawing.Point(39, 11);
            this.txtBoxSearch.Name = "txtBoxSearch";
            this.txtBoxSearch.Placeholder = "Search items, claims, tickets, people, lockers";
            this.txtBoxSearch.Size = new System.Drawing.Size(388, 20);
            this.txtBoxSearch.TabIndex = 1;
            this.txtBoxSearch.Enter += new System.EventHandler(this.txtBoxSearch_Enter);
            this.txtBoxSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtBoxSearch_KeyDown);
            this.txtBoxSearch.Leave += new System.EventHandler(this.txtBoxSearch_Leave);
            //
            // lblSearchKey
            //
            this.lblSearchKey.AutoSize = true;
            this.lblSearchKey.BackRole = iFOUND.UI.ColorRole.Surface2;
            this.lblSearchKey.BorderRole = iFOUND.UI.ColorRole.Line;
            this.lblSearchKey.CornerRadius = 4;
            this.lblSearchKey.Font = new System.Drawing.Font("Rubik SemiBold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSearchKey.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblSearchKey.Location = new System.Drawing.Point(438, 9);
            this.lblSearchKey.Name = "lblSearchKey";
            this.lblSearchKey.Padding = new System.Windows.Forms.Padding(9, 1, 9, 1);
            this.lblSearchKey.Size = new System.Drawing.Size(52, 21);
            this.lblSearchKey.TabIndex = 2;
            this.lblSearchKey.Text = "Ctrl+F";
            this.lblSearchKey.Click += new System.EventHandler(this.pnlSearch_Click);
            //
            // pnlReviewTile
            //
            this.pnlReviewTile.BackRole = iFOUND.UI.ColorRole.Yellow;
            this.pnlReviewTile.Controls.Add(this.iconReview);
            this.pnlReviewTile.Controls.Add(this.lblReviewTitle);
            this.pnlReviewTile.Controls.Add(this.lblReviewSub);
            this.pnlReviewTile.Controls.Add(this.iconReviewArrow);
            this.pnlReviewTile.CornerRadius = 4;
            this.pnlReviewTile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlReviewTile.Location = new System.Drawing.Point(24, 83);
            this.pnlReviewTile.Name = "pnlReviewTile";
            this.pnlReviewTile.Size = new System.Drawing.Size(604, 92);
            this.pnlReviewTile.TabIndex = 4;
            this.pnlReviewTile.Click += new System.EventHandler(this.pnlReviewTile_Click);
            //
            // iconReview
            //
            this.iconReview.BackRole = iFOUND.UI.ColorRole.YellowInk;
            this.iconReview.ForeRole = iFOUND.UI.ColorRole.Yellow;
            this.iconReview.Icon = iFOUND.UI.FaIcon.UserCheck;
            this.iconReview.IconSize = 20F;
            this.iconReview.Location = new System.Drawing.Point(18, 22);
            this.iconReview.Name = "iconReview";
            this.iconReview.Size = new System.Drawing.Size(48, 48);
            this.iconReview.TabIndex = 0;
            this.iconReview.Click += new System.EventHandler(this.pnlReviewTile_Click);
            //
            // lblReviewTitle
            //
            this.lblReviewTitle.AutoSize = true;
            this.lblReviewTitle.Font = new System.Drawing.Font("Rubik SemiBold", 19F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblReviewTitle.ForeRole = iFOUND.UI.ColorRole.YellowInk;
            this.lblReviewTitle.Location = new System.Drawing.Point(82, 21);
            this.lblReviewTitle.Name = "lblReviewTitle";
            this.lblReviewTitle.Size = new System.Drawing.Size(238, 23);
            this.lblReviewTitle.TabIndex = 1;
            this.lblReviewTitle.Text = "5 claims need your review";
            this.lblReviewTitle.Click += new System.EventHandler(this.pnlReviewTile_Click);
            //
            // lblReviewSub
            //
            this.lblReviewSub.AutoSize = true;
            this.lblReviewSub.ForeRole = iFOUND.UI.ColorRole.YellowInk;
            this.lblReviewSub.Location = new System.Drawing.Point(82, 49);
            this.lblReviewSub.Name = "lblReviewSub";
            this.lblReviewSub.Size = new System.Drawing.Size(186, 19);
            this.lblReviewSub.TabIndex = 2;
            this.lblReviewSub.Text = "The oldest has waited 3 days.";
            this.lblReviewSub.Click += new System.EventHandler(this.pnlReviewTile_Click);
            //
            // iconReviewArrow
            //
            this.iconReviewArrow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.iconReviewArrow.ForeRole = iFOUND.UI.ColorRole.YellowInk;
            this.iconReviewArrow.Icon = iFOUND.UI.FaIcon.ArrowRight;
            this.iconReviewArrow.IconSize = 18F;
            this.iconReviewArrow.Location = new System.Drawing.Point(569, 37);
            this.iconReviewArrow.Name = "iconReviewArrow";
            this.iconReviewArrow.Size = new System.Drawing.Size(18, 18);
            this.iconReviewArrow.TabIndex = 3;
            this.iconReviewArrow.Click += new System.EventHandler(this.pnlReviewTile_Click);
            //
            // pnlAccountTile
            //
            this.pnlAccountTile.BackRole = iFOUND.UI.ColorRole.Pri;
            this.pnlAccountTile.Controls.Add(this.iconAccount);
            this.pnlAccountTile.Controls.Add(this.lblAccountTitle);
            this.pnlAccountTile.Controls.Add(this.lblAccountSub);
            this.pnlAccountTile.Controls.Add(this.iconAccountArrow);
            this.pnlAccountTile.CornerRadius = 4;
            this.pnlAccountTile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlAccountTile.Location = new System.Drawing.Point(642, 83);
            this.pnlAccountTile.Name = "pnlAccountTile";
            this.pnlAccountTile.Size = new System.Drawing.Size(604, 92);
            this.pnlAccountTile.TabIndex = 5;
            this.pnlAccountTile.Click += new System.EventHandler(this.pnlAccountTile_Click);
            //
            // iconAccount
            //
            this.iconAccount.BackRole = iFOUND.UI.ColorRole.PriSoft;
            this.iconAccount.ForeRole = iFOUND.UI.ColorRole.PriInk;
            this.iconAccount.Icon = iFOUND.UI.FaIcon.UserPlus;
            this.iconAccount.IconSize = 20F;
            this.iconAccount.Location = new System.Drawing.Point(18, 22);
            this.iconAccount.Name = "iconAccount";
            this.iconAccount.Size = new System.Drawing.Size(48, 48);
            this.iconAccount.TabIndex = 0;
            this.iconAccount.Click += new System.EventHandler(this.pnlAccountTile_Click);
            //
            // lblAccountTitle
            //
            this.lblAccountTitle.AutoSize = true;
            this.lblAccountTitle.Font = new System.Drawing.Font("Rubik SemiBold", 19F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblAccountTitle.ForeRole = iFOUND.UI.ColorRole.PriInk;
            this.lblAccountTitle.Location = new System.Drawing.Point(82, 21);
            this.lblAccountTitle.Name = "lblAccountTitle";
            this.lblAccountTitle.Size = new System.Drawing.Size(171, 23);
            this.lblAccountTitle.TabIndex = 1;
            this.lblAccountTitle.Text = "Create an account";
            this.lblAccountTitle.Click += new System.EventHandler(this.pnlAccountTile_Click);
            //
            // lblAccountSub
            //
            this.lblAccountSub.AutoSize = true;
            this.lblAccountSub.ForeRole = iFOUND.UI.ColorRole.PriInk;
            this.lblAccountSub.Location = new System.Drawing.Point(82, 49);
            this.lblAccountSub.Name = "lblAccountSub";
            this.lblAccountSub.Size = new System.Drawing.Size(395, 19);
            this.lblAccountSub.TabIndex = 2;
            this.lblAccountSub.Text = "For a student, faculty, or admin. You can also import a class list.";
            this.lblAccountSub.Click += new System.EventHandler(this.pnlAccountTile_Click);
            //
            // iconAccountArrow
            //
            this.iconAccountArrow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.iconAccountArrow.ForeRole = iFOUND.UI.ColorRole.PriInk;
            this.iconAccountArrow.Icon = iFOUND.UI.FaIcon.ArrowRight;
            this.iconAccountArrow.IconSize = 18F;
            this.iconAccountArrow.Location = new System.Drawing.Point(569, 37);
            this.iconAccountArrow.Name = "iconAccountArrow";
            this.iconAccountArrow.Size = new System.Drawing.Size(18, 18);
            this.iconAccountArrow.TabIndex = 3;
            this.iconAccountArrow.Click += new System.EventHandler(this.pnlAccountTile_Click);
            //
            // statInOffice
            //
            this.statInOffice.Caption = "waiting for their owners";
            this.statInOffice.Location = new System.Drawing.Point(333, 189);
            this.statInOffice.Name = "statInOffice";
            this.statInOffice.Number = "48";
            this.statInOffice.Size = new System.Drawing.Size(296, 69);
            this.statInOffice.TabIndex = 7;
            this.statInOffice.Click += new System.EventHandler(this.statInOffice_Click);
            //
            // statReady
            //
            this.statReady.Caption = "owners can collect now";
            this.statReady.Location = new System.Drawing.Point(641, 189);
            this.statReady.Name = "statReady";
            this.statReady.Number = "2";
            this.statReady.Size = new System.Drawing.Size(297, 69);
            this.statReady.Status = iFOUND.Controls.TagStatus.ReadyPickup;
            this.statReady.TabIndex = 8;
            this.statReady.Click += new System.EventHandler(this.statReady_Click);
            //
            // statReturned
            //
            this.statReturned.Caption = "given back to owners";
            this.statReturned.Location = new System.Drawing.Point(950, 189);
            this.statReturned.Name = "statReturned";
            this.statReturned.Number = "18";
            this.statReturned.Size = new System.Drawing.Size(296, 69);
            this.statReturned.Status = iFOUND.Controls.TagStatus.Returned;
            this.statReturned.TabIndex = 9;
            this.statReturned.Click += new System.EventHandler(this.statReturned_Click);
            //
            // statNotTurnedIn
            //
            this.statNotTurnedIn.Caption = "students still have these";
            this.statNotTurnedIn.Location = new System.Drawing.Point(24, 189);
            this.statNotTurnedIn.Name = "statNotTurnedIn";
            this.statNotTurnedIn.Number = "3";
            this.statNotTurnedIn.Size = new System.Drawing.Size(297, 69);
            this.statNotTurnedIn.Status = iFOUND.Controls.TagStatus.NotTurnedIn;
            this.statNotTurnedIn.TabIndex = 6;
            this.statNotTurnedIn.Click += new System.EventHandler(this.statNotTurnedIn_Click);
            //
            // pnlOldest
            //
            this.pnlOldest.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlOldest.Controls.Add(this.lblOldestTitle);
            this.pnlOldest.Controls.Add(this.lblOldestSub);
            this.pnlOldest.Controls.Add(this.pnlOldestLine);
            this.pnlOldest.Controls.Add(this.lblOldestEmpty);
            this.pnlOldest.Controls.Add(this.pnlOldestRows);
            this.pnlOldest.CornerRadius = 4;
            this.pnlOldest.Location = new System.Drawing.Point(24, 272);
            this.pnlOldest.Name = "pnlOldest";
            this.pnlOldest.Size = new System.Drawing.Size(604, 258);
            this.pnlOldest.TabIndex = 10;
            //
            // lblOldestTitle
            //
            this.lblOldestTitle.AutoSize = true;
            this.lblOldestTitle.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblOldestTitle.Location = new System.Drawing.Point(17, 11);
            this.lblOldestTitle.Name = "lblOldestTitle";
            this.lblOldestTitle.Size = new System.Drawing.Size(175, 19);
            this.lblOldestTitle.TabIndex = 0;
            this.lblOldestTitle.Text = "Unclaimed the longest";
            //
            // lblOldestSub
            //
            this.lblOldestSub.AutoSize = true;
            this.lblOldestSub.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblOldestSub.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblOldestSub.Location = new System.Drawing.Point(17, 33);
            this.lblOldestSub.Name = "lblOldestSub";
            this.lblOldestSub.Size = new System.Drawing.Size(279, 18);
            this.lblOldestSub.TabIndex = 1;
            this.lblOldestSub.Text = "Items move to archive after 60 days in the office.";
            //
            // pnlOldestLine
            //
            this.pnlOldestLine.BackRole = iFOUND.UI.ColorRole.Line;
            this.pnlOldestLine.Location = new System.Drawing.Point(1, 64);
            this.pnlOldestLine.Name = "pnlOldestLine";
            this.pnlOldestLine.Size = new System.Drawing.Size(602, 1);
            this.pnlOldestLine.TabIndex = 2;
            //
            // lblOldestEmpty
            //
            this.lblOldestEmpty.AutoSize = true;
            this.lblOldestEmpty.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblOldestEmpty.Location = new System.Drawing.Point(17, 81);
            this.lblOldestEmpty.Name = "lblOldestEmpty";
            this.lblOldestEmpty.Size = new System.Drawing.Size(226, 19);
            this.lblOldestEmpty.TabIndex = 3;
            this.lblOldestEmpty.Text = "No items are waiting in the office.";
            this.lblOldestEmpty.Visible = false;
            //
            // pnlOldestRows
            //
            this.pnlOldestRows.Location = new System.Drawing.Point(1, 65);
            this.pnlOldestRows.Name = "pnlOldestRows";
            this.pnlOldestRows.Size = new System.Drawing.Size(602, 192);
            this.pnlOldestRows.TabIndex = 4;
            //
            // pnlPickups
            //
            this.pnlPickups.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlPickups.Controls.Add(this.lblPickupsTitle);
            this.pnlPickups.Controls.Add(this.lblPickupsCount);
            this.pnlPickups.Controls.Add(this.lblPickupsSub);
            this.pnlPickups.Controls.Add(this.pnlPickupsLine);
            this.pnlPickups.Controls.Add(this.lblPickupsEmpty);
            this.pnlPickups.Controls.Add(this.pnlPickupRows);
            this.pnlPickups.CornerRadius = 4;
            this.pnlPickups.Location = new System.Drawing.Point(24, 544);
            this.pnlPickups.Name = "pnlPickups";
            this.pnlPickups.Size = new System.Drawing.Size(604, 204);
            this.pnlPickups.TabIndex = 11;
            //
            // lblPickupsTitle
            //
            this.lblPickupsTitle.AutoSize = true;
            this.lblPickupsTitle.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPickupsTitle.Location = new System.Drawing.Point(17, 11);
            this.lblPickupsTitle.Name = "lblPickupsTitle";
            this.lblPickupsTitle.Size = new System.Drawing.Size(201, 19);
            this.lblPickupsTitle.TabIndex = 0;
            this.lblPickupsTitle.Text = "Owners coming to pick up";
            //
            // lblPickupsCount
            //
            this.lblPickupsCount.AutoSize = true;
            this.lblPickupsCount.BackRole = iFOUND.UI.ColorRole.Surface2;
            this.lblPickupsCount.BorderRole = iFOUND.UI.ColorRole.Line;
            this.lblPickupsCount.CornerRadius = 4;
            this.lblPickupsCount.Font = new System.Drawing.Font("Rubik SemiBold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPickupsCount.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblPickupsCount.Location = new System.Drawing.Point(226, 13);
            this.lblPickupsCount.Name = "lblPickupsCount";
            this.lblPickupsCount.Padding = new System.Windows.Forms.Padding(7, 1, 7, 1);
            this.lblPickupsCount.Size = new System.Drawing.Size(23, 18);
            this.lblPickupsCount.TabIndex = 1;
            this.lblPickupsCount.Text = "2";
            //
            // lblPickupsSub
            //
            this.lblPickupsSub.AutoSize = true;
            this.lblPickupsSub.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPickupsSub.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblPickupsSub.Location = new System.Drawing.Point(17, 33);
            this.lblPickupsSub.Name = "lblPickupsSub";
            this.lblPickupsSub.Size = new System.Drawing.Size(317, 18);
            this.lblPickupsSub.TabIndex = 2;
            this.lblPickupsSub.Text = "Their claims are approved and they have a claim ticket.";
            //
            // pnlPickupsLine
            //
            this.pnlPickupsLine.BackRole = iFOUND.UI.ColorRole.Line;
            this.pnlPickupsLine.Location = new System.Drawing.Point(1, 64);
            this.pnlPickupsLine.Name = "pnlPickupsLine";
            this.pnlPickupsLine.Size = new System.Drawing.Size(602, 1);
            this.pnlPickupsLine.TabIndex = 3;
            //
            // lblPickupsEmpty
            //
            this.lblPickupsEmpty.AutoSize = true;
            this.lblPickupsEmpty.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblPickupsEmpty.Location = new System.Drawing.Point(17, 81);
            this.lblPickupsEmpty.Name = "lblPickupsEmpty";
            this.lblPickupsEmpty.Size = new System.Drawing.Size(270, 19);
            this.lblPickupsEmpty.TabIndex = 4;
            this.lblPickupsEmpty.Text = "No approved claims are waiting for pickup.";
            this.lblPickupsEmpty.Visible = false;
            //
            // pnlPickupRows
            //
            this.pnlPickupRows.AutoScroll = true;
            this.pnlPickupRows.Location = new System.Drawing.Point(1, 65);
            this.pnlPickupRows.Name = "pnlPickupRows";
            this.pnlPickupRows.Size = new System.Drawing.Size(602, 138);
            this.pnlPickupRows.TabIndex = 5;
            //
            // pnlToday
            //
            this.pnlToday.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlToday.Controls.Add(this.lblTodayTitle);
            this.pnlToday.Controls.Add(this.lblTodaySub);
            this.pnlToday.Controls.Add(this.btnFullLog);
            this.pnlToday.Controls.Add(this.pnlTodayLine);
            this.pnlToday.Controls.Add(this.lblTodayEmpty);
            this.pnlToday.Controls.Add(this.pnlTodayRows);
            this.pnlToday.CornerRadius = 4;
            this.pnlToday.Location = new System.Drawing.Point(642, 272);
            this.pnlToday.Name = "pnlToday";
            this.pnlToday.Size = new System.Drawing.Size(604, 476);
            this.pnlToday.TabIndex = 12;
            //
            // lblTodayTitle
            //
            this.lblTodayTitle.AutoSize = true;
            this.lblTodayTitle.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTodayTitle.Location = new System.Drawing.Point(17, 11);
            this.lblTodayTitle.Name = "lblTodayTitle";
            this.lblTodayTitle.Size = new System.Drawing.Size(170, 19);
            this.lblTodayTitle.TabIndex = 0;
            this.lblTodayTitle.Text = "What happened today";
            //
            // lblTodaySub
            //
            this.lblTodaySub.AutoSize = true;
            this.lblTodaySub.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTodaySub.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblTodaySub.Location = new System.Drawing.Point(17, 33);
            this.lblTodaySub.Name = "lblTodaySub";
            this.lblTodaySub.Size = new System.Drawing.Size(67, 18);
            this.lblTodaySub.TabIndex = 1;
            this.lblTodaySub.Text = "Latest first";
            //
            // btnFullLog
            //
            this.btnFullLog.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFullLog.Font = new System.Drawing.Font("Rubik Medium", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnFullLog.Icon = iFOUND.UI.FaIcon.ArrowRight;
            this.btnFullLog.IconAfterText = true;
            this.btnFullLog.IconGap = 4;
            this.btnFullLog.IconSize = 12F;
            this.btnFullLog.Kind = iFOUND.Controls.ButtonKind.Link;
            this.btnFullLog.Location = new System.Drawing.Point(450, 22);
            this.btnFullLog.Name = "btnFullLog";
            this.btnFullLog.Size = new System.Drawing.Size(140, 24);
            this.btnFullLog.TabIndex = 2;
            this.btnFullLog.Text = "Full activity log";
            this.btnFullLog.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnFullLog.Click += new System.EventHandler(this.btnFullLog_Click);
            //
            // pnlTodayLine
            //
            this.pnlTodayLine.BackRole = iFOUND.UI.ColorRole.Line;
            this.pnlTodayLine.Location = new System.Drawing.Point(1, 64);
            this.pnlTodayLine.Name = "pnlTodayLine";
            this.pnlTodayLine.Size = new System.Drawing.Size(602, 1);
            this.pnlTodayLine.TabIndex = 3;
            //
            // lblTodayEmpty
            //
            this.lblTodayEmpty.AutoSize = true;
            this.lblTodayEmpty.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblTodayEmpty.Location = new System.Drawing.Point(17, 81);
            this.lblTodayEmpty.Name = "lblTodayEmpty";
            this.lblTodayEmpty.Size = new System.Drawing.Size(213, 19);
            this.lblTodayEmpty.TabIndex = 4;
            this.lblTodayEmpty.Text = "Nothing has happened yet today.";
            this.lblTodayEmpty.Visible = false;
            //
            // pnlTodayRows
            //
            this.pnlTodayRows.Location = new System.Drawing.Point(1, 65);
            this.pnlTodayRows.Name = "pnlTodayRows";
            this.pnlTodayRows.Size = new System.Drawing.Size(602, 410);
            this.pnlTodayRows.TabIndex = 5;
            //
            // AdminHomeForm
            //
            this.ClientSize = new System.Drawing.Size(1270, 768);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.lblGreeting);
            this.Controls.Add(this.pnlSearch);
            this.Controls.Add(this.pnlReviewTile);
            this.Controls.Add(this.pnlAccountTile);
            this.Controls.Add(this.statNotTurnedIn);
            this.Controls.Add(this.statInOffice);
            this.Controls.Add(this.statReady);
            this.Controls.Add(this.statReturned);
            this.Controls.Add(this.pnlOldest);
            this.Controls.Add(this.pnlPickups);
            this.Controls.Add(this.pnlToday);
            this.Name = "AdminHomeForm";
            this.Text = "Home";
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            this.pnlReviewTile.ResumeLayout(false);
            this.pnlReviewTile.PerformLayout();
            this.pnlAccountTile.ResumeLayout(false);
            this.pnlAccountTile.PerformLayout();
            this.pnlOldest.ResumeLayout(false);
            this.pnlOldest.PerformLayout();
            this.pnlPickups.ResumeLayout(false);
            this.pnlPickups.PerformLayout();
            this.pnlToday.ResumeLayout(false);
            this.pnlToday.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private iFOUND.Controls.ThemedLabel lblDate;
        private iFOUND.Controls.ThemedLabel lblGreeting;
        private iFOUND.Controls.ThemedPanel pnlSearch;
        private iFOUND.Controls.IconBox iconSearch;
        private iFOUND.Controls.CueTextBox txtBoxSearch;
        private iFOUND.Controls.ThemedLabel lblSearchKey;
        private iFOUND.Controls.ThemedPanel pnlReviewTile;
        private iFOUND.Controls.IconBox iconReview;
        private iFOUND.Controls.ThemedLabel lblReviewTitle;
        private iFOUND.Controls.ThemedLabel lblReviewSub;
        private iFOUND.Controls.IconBox iconReviewArrow;
        private iFOUND.Controls.ThemedPanel pnlAccountTile;
        private iFOUND.Controls.IconBox iconAccount;
        private iFOUND.Controls.ThemedLabel lblAccountTitle;
        private iFOUND.Controls.ThemedLabel lblAccountSub;
        private iFOUND.Controls.IconBox iconAccountArrow;
        private iFOUND.Controls.StatCard statInOffice;
        private iFOUND.Controls.StatCard statReady;
        private iFOUND.Controls.StatCard statReturned;
        private iFOUND.Controls.StatCard statNotTurnedIn;
        private iFOUND.Controls.ThemedPanel pnlOldest;
        private iFOUND.Controls.ThemedLabel lblOldestTitle;
        private iFOUND.Controls.ThemedLabel lblOldestSub;
        private iFOUND.Controls.ThemedPanel pnlOldestLine;
        private iFOUND.Controls.ThemedLabel lblOldestEmpty;
        private iFOUND.Controls.ThemedPanel pnlOldestRows;
        private iFOUND.Controls.ThemedPanel pnlPickups;
        private iFOUND.Controls.ThemedLabel lblPickupsTitle;
        private iFOUND.Controls.ThemedLabel lblPickupsCount;
        private iFOUND.Controls.ThemedLabel lblPickupsSub;
        private iFOUND.Controls.ThemedPanel pnlPickupsLine;
        private iFOUND.Controls.ThemedLabel lblPickupsEmpty;
        private iFOUND.Controls.ThemedPanel pnlPickupRows;
        private iFOUND.Controls.ThemedPanel pnlToday;
        private iFOUND.Controls.ThemedLabel lblTodayTitle;
        private iFOUND.Controls.ThemedLabel lblTodaySub;
        private iFOUND.Controls.ActionButton btnFullLog;
        private iFOUND.Controls.ThemedPanel pnlTodayLine;
        private iFOUND.Controls.ThemedLabel lblTodayEmpty;
        private iFOUND.Controls.ThemedPanel pnlTodayRows;
    }
}
