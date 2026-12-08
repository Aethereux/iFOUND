namespace iFOUND
{
    partial class DeskHomeForm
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
            this.pnlLogTile = new iFOUND.Controls.ThemedPanel();
            this.iconLog = new iFOUND.Controls.IconBox();
            this.lblLogTitle = new iFOUND.Controls.ThemedLabel();
            this.lblLogText = new iFOUND.Controls.ThemedLabel();
            this.lblLogKey = new iFOUND.Controls.ThemedLabel();
            this.pnlGiveTile = new iFOUND.Controls.ThemedPanel();
            this.iconGive = new iFOUND.Controls.IconBox();
            this.lblGiveTitle = new iFOUND.Controls.ThemedLabel();
            this.lblGiveText = new iFOUND.Controls.ThemedLabel();
            this.lblGiveKey = new iFOUND.Controls.ThemedLabel();
            this.pnlCountOffice = new iFOUND.Controls.ThemedPanel();
            this.lblOfficeCount = new iFOUND.Controls.ThemedLabel();
            this.lblOfficeCaption = new iFOUND.Controls.ThemedLabel();
            this.pnlCountClaims = new iFOUND.Controls.ThemedPanel();
            this.lblClaimsCount = new iFOUND.Controls.ThemedLabel();
            this.lblClaimsCaption = new iFOUND.Controls.ThemedLabel();
            this.iconClaimsArrow = new iFOUND.Controls.IconBox();
            this.pnlCountPickups = new iFOUND.Controls.ThemedPanel();
            this.lblPickupsCount = new iFOUND.Controls.ThemedLabel();
            this.lblPickupsCaption = new iFOUND.Controls.ThemedLabel();
            this.pnlCountReports = new iFOUND.Controls.ThemedPanel();
            this.lblReportsCount = new iFOUND.Controls.ThemedLabel();
            this.lblReportsCaption = new iFOUND.Controls.ThemedLabel();
            this.pnlPickups = new iFOUND.Controls.ThemedPanel();
            this.lblPickupsTitle = new iFOUND.Controls.ThemedLabel();
            this.lblPickupsHint = new iFOUND.Controls.ThemedLabel();
            this.pnlPickupsLine = new iFOUND.Controls.ThemedPanel();
            this.pnlPickupList = new iFOUND.Controls.ThemedPanel();
            this.emptyPickups = new iFOUND.Controls.EmptyState();
            this.pnlReports = new iFOUND.Controls.ThemedPanel();
            this.lblReportsTitle = new iFOUND.Controls.ThemedLabel();
            this.lblReportsHint = new iFOUND.Controls.ThemedLabel();
            this.pnlReportsLine = new iFOUND.Controls.ThemedPanel();
            this.pnlReportList = new iFOUND.Controls.ThemedPanel();
            this.emptyReports = new iFOUND.Controls.EmptyState();
            this.pnlToday = new iFOUND.Controls.ThemedPanel();
            this.lblTodayTitle = new iFOUND.Controls.ThemedLabel();
            this.btnMyActivity = new iFOUND.Controls.ActionButton();
            this.pnlTodayList = new iFOUND.Controls.ThemedPanel();
            this.lblNoActivity = new iFOUND.Controls.ThemedLabel();
            this.pnlLogTile.SuspendLayout();
            this.pnlGiveTile.SuspendLayout();
            this.pnlCountOffice.SuspendLayout();
            this.pnlCountClaims.SuspendLayout();
            this.pnlCountPickups.SuspendLayout();
            this.pnlCountReports.SuspendLayout();
            this.pnlPickups.SuspendLayout();
            this.pnlPickupList.SuspendLayout();
            this.pnlReports.SuspendLayout();
            this.pnlReportList.SuspendLayout();
            this.pnlToday.SuspendLayout();
            this.pnlTodayList.SuspendLayout();
            this.SuspendLayout();
            //
            // lblContext
            //
            this.lblContext.AutoSize = true;
            this.lblContext.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblContext.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblContext.Location = new System.Drawing.Point(24, 20);
            this.lblContext.Name = "lblContext";
            this.lblContext.Size = new System.Drawing.Size(183, 18);
            this.lblContext.TabIndex = 0;
            this.lblContext.Text = "Front desk · M. Santos on duty";
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Rubik SemiBold", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTitle.Location = new System.Drawing.Point(24, 37);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(285, 29);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "What do you need to do?";
            //
            // pnlLogTile
            //
            this.pnlLogTile.BackRole = iFOUND.UI.ColorRole.Pri;
            this.pnlLogTile.Controls.Add(this.iconLog);
            this.pnlLogTile.Controls.Add(this.lblLogTitle);
            this.pnlLogTile.Controls.Add(this.lblLogText);
            this.pnlLogTile.Controls.Add(this.lblLogKey);
            this.pnlLogTile.CornerRadius = 4;
            this.pnlLogTile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlLogTile.Location = new System.Drawing.Point(24, 85);
            this.pnlLogTile.Name = "pnlLogTile";
            this.pnlLogTile.Size = new System.Drawing.Size(604, 100);
            this.pnlLogTile.TabIndex = 2;
            this.pnlLogTile.Click += new System.EventHandler(this.pnlLogTile_Click);
            //
            // iconLog
            //
            this.iconLog.BackRole = iFOUND.UI.ColorRole.PriSoft;
            this.iconLog.ForeRole = iFOUND.UI.ColorRole.PriInk;
            this.iconLog.Icon = iFOUND.UI.FaIcon.BoxOpen;
            this.iconLog.IconSize = 22F;
            this.iconLog.Location = new System.Drawing.Point(20, 24);
            this.iconLog.Name = "iconLog";
            this.iconLog.Size = new System.Drawing.Size(52, 52);
            this.iconLog.TabIndex = 0;
            this.iconLog.Click += new System.EventHandler(this.pnlLogTile_Click);
            //
            // lblLogTitle
            //
            this.lblLogTitle.AutoSize = true;
            this.lblLogTitle.Font = new System.Drawing.Font("Rubik SemiBold", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblLogTitle.ForeRole = iFOUND.UI.ColorRole.PriInk;
            this.lblLogTitle.Location = new System.Drawing.Point(88, 16);
            this.lblLogTitle.Name = "lblLogTitle";
            this.lblLogTitle.Size = new System.Drawing.Size(163, 24);
            this.lblLogTitle.TabIndex = 1;
            this.lblLogTitle.Text = "Log a found item";
            this.lblLogTitle.Click += new System.EventHandler(this.pnlLogTile_Click);
            //
            // lblLogText
            //
            this.lblLogText.ForeRole = iFOUND.UI.ColorRole.PriInk;
            this.lblLogText.Location = new System.Drawing.Point(88, 44);
            this.lblLogText.Name = "lblLogText";
            this.lblLogText.Size = new System.Drawing.Size(449, 40);
            this.lblLogText.TabIndex = 2;
            this.lblLogText.Text = "Someone turned in an item. Add a photo and details, then choose a locker.";
            this.lblLogText.Click += new System.EventHandler(this.pnlLogTile_Click);
            //
            // lblLogKey
            //
            this.lblLogKey.BorderRole = iFOUND.UI.ColorRole.PriInk;
            this.lblLogKey.BorderWidth = 1.5F;
            this.lblLogKey.CornerRadius = 4;
            this.lblLogKey.Font = new System.Drawing.Font("Rubik SemiBold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblLogKey.ForeRole = iFOUND.UI.ColorRole.PriInk;
            this.lblLogKey.Location = new System.Drawing.Point(553, 40);
            this.lblLogKey.Name = "lblLogKey";
            this.lblLogKey.Size = new System.Drawing.Size(31, 20);
            this.lblLogKey.TabIndex = 3;
            this.lblLogKey.Text = "F2";
            this.lblLogKey.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLogKey.Click += new System.EventHandler(this.pnlLogTile_Click);
            //
            // pnlGiveTile
            //
            this.pnlGiveTile.BackRole = iFOUND.UI.ColorRole.Ok;
            this.pnlGiveTile.Controls.Add(this.iconGive);
            this.pnlGiveTile.Controls.Add(this.lblGiveTitle);
            this.pnlGiveTile.Controls.Add(this.lblGiveText);
            this.pnlGiveTile.Controls.Add(this.lblGiveKey);
            this.pnlGiveTile.CornerRadius = 4;
            this.pnlGiveTile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlGiveTile.Location = new System.Drawing.Point(642, 85);
            this.pnlGiveTile.Name = "pnlGiveTile";
            this.pnlGiveTile.Size = new System.Drawing.Size(604, 100);
            this.pnlGiveTile.TabIndex = 3;
            this.pnlGiveTile.Click += new System.EventHandler(this.pnlGiveTile_Click);
            //
            // iconGive
            //
            this.iconGive.BackRole = iFOUND.UI.ColorRole.OkSoft;
            this.iconGive.ForeRole = iFOUND.UI.ColorRole.OkInk;
            this.iconGive.Icon = iFOUND.UI.FaIcon.HandHoldingHeart;
            this.iconGive.IconSize = 22F;
            this.iconGive.Location = new System.Drawing.Point(20, 24);
            this.iconGive.Name = "iconGive";
            this.iconGive.Size = new System.Drawing.Size(52, 52);
            this.iconGive.TabIndex = 0;
            this.iconGive.Click += new System.EventHandler(this.pnlGiveTile_Click);
            //
            // lblGiveTitle
            //
            this.lblGiveTitle.AutoSize = true;
            this.lblGiveTitle.Font = new System.Drawing.Font("Rubik SemiBold", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblGiveTitle.ForeRole = iFOUND.UI.ColorRole.OkInk;
            this.lblGiveTitle.Location = new System.Drawing.Point(88, 25);
            this.lblGiveTitle.Name = "lblGiveTitle";
            this.lblGiveTitle.Size = new System.Drawing.Size(172, 24);
            this.lblGiveTitle.TabIndex = 1;
            this.lblGiveTitle.Text = "Give an item back";
            this.lblGiveTitle.Click += new System.EventHandler(this.pnlGiveTile_Click);
            //
            // lblGiveText
            //
            this.lblGiveText.ForeRole = iFOUND.UI.ColorRole.OkInk;
            this.lblGiveText.Location = new System.Drawing.Point(88, 53);
            this.lblGiveText.Name = "lblGiveText";
            this.lblGiveText.Size = new System.Drawing.Size(449, 20);
            this.lblGiveText.TabIndex = 2;
            this.lblGiveText.Text = "Enter the claim ticket, check the school ID, print the release slip.";
            this.lblGiveText.Click += new System.EventHandler(this.pnlGiveTile_Click);
            //
            // lblGiveKey
            //
            this.lblGiveKey.BorderRole = iFOUND.UI.ColorRole.OkInk;
            this.lblGiveKey.BorderWidth = 1.5F;
            this.lblGiveKey.CornerRadius = 4;
            this.lblGiveKey.Font = new System.Drawing.Font("Rubik SemiBold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblGiveKey.ForeRole = iFOUND.UI.ColorRole.OkInk;
            this.lblGiveKey.Location = new System.Drawing.Point(553, 40);
            this.lblGiveKey.Name = "lblGiveKey";
            this.lblGiveKey.Size = new System.Drawing.Size(31, 20);
            this.lblGiveKey.TabIndex = 3;
            this.lblGiveKey.Text = "F3";
            this.lblGiveKey.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblGiveKey.Click += new System.EventHandler(this.pnlGiveTile_Click);
            //
            // pnlCountOffice
            //
            this.pnlCountOffice.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlCountOffice.Controls.Add(this.lblOfficeCount);
            this.pnlCountOffice.Controls.Add(this.lblOfficeCaption);
            this.pnlCountOffice.CornerRadius = 4;
            this.pnlCountOffice.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlCountOffice.Location = new System.Drawing.Point(24, 201);
            this.pnlCountOffice.Name = "pnlCountOffice";
            this.pnlCountOffice.Size = new System.Drawing.Size(297, 75);
            this.pnlCountOffice.TabIndex = 4;
            this.pnlCountOffice.Click += new System.EventHandler(this.pnlCountOffice_Click);
            //
            // lblOfficeCount
            //
            this.lblOfficeCount.AutoSize = true;
            this.lblOfficeCount.Font = new System.Drawing.Font("Rubik SemiBold", 26F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblOfficeCount.Location = new System.Drawing.Point(16, 6);
            this.lblOfficeCount.Name = "lblOfficeCount";
            this.lblOfficeCount.Size = new System.Drawing.Size(34, 31);
            this.lblOfficeCount.TabIndex = 0;
            this.lblOfficeCount.Text = "48";
            this.lblOfficeCount.Click += new System.EventHandler(this.pnlCountOffice_Click);
            //
            // lblOfficeCaption
            //
            this.lblOfficeCaption.AutoSize = true;
            this.lblOfficeCaption.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblOfficeCaption.Location = new System.Drawing.Point(16, 42);
            this.lblOfficeCaption.Name = "lblOfficeCaption";
            this.lblOfficeCaption.Size = new System.Drawing.Size(110, 19);
            this.lblOfficeCaption.TabIndex = 1;
            this.lblOfficeCaption.Text = "items in the office";
            this.lblOfficeCaption.Click += new System.EventHandler(this.pnlCountOffice_Click);
            //
            // pnlCountClaims
            //
            this.pnlCountClaims.BackRole = iFOUND.UI.ColorRole.Yellow;
            this.pnlCountClaims.Controls.Add(this.lblClaimsCount);
            this.pnlCountClaims.Controls.Add(this.lblClaimsCaption);
            this.pnlCountClaims.Controls.Add(this.iconClaimsArrow);
            this.pnlCountClaims.CornerRadius = 4;
            this.pnlCountClaims.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlCountClaims.Location = new System.Drawing.Point(333, 201);
            this.pnlCountClaims.Name = "pnlCountClaims";
            this.pnlCountClaims.Size = new System.Drawing.Size(296, 75);
            this.pnlCountClaims.TabIndex = 5;
            this.pnlCountClaims.Click += new System.EventHandler(this.pnlCountClaims_Click);
            //
            // lblClaimsCount
            //
            this.lblClaimsCount.AutoSize = true;
            this.lblClaimsCount.Font = new System.Drawing.Font("Rubik SemiBold", 26F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblClaimsCount.ForeRole = iFOUND.UI.ColorRole.YellowInk;
            this.lblClaimsCount.Location = new System.Drawing.Point(16, 6);
            this.lblClaimsCount.Name = "lblClaimsCount";
            this.lblClaimsCount.Size = new System.Drawing.Size(17, 31);
            this.lblClaimsCount.TabIndex = 0;
            this.lblClaimsCount.Text = "5";
            this.lblClaimsCount.Click += new System.EventHandler(this.pnlCountClaims_Click);
            //
            // lblClaimsCaption
            //
            this.lblClaimsCaption.AutoSize = true;
            this.lblClaimsCaption.Font = new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblClaimsCaption.ForeRole = iFOUND.UI.ColorRole.YellowInk;
            this.lblClaimsCaption.Location = new System.Drawing.Point(16, 42);
            this.lblClaimsCaption.Name = "lblClaimsCaption";
            this.lblClaimsCaption.Size = new System.Drawing.Size(162, 19);
            this.lblClaimsCaption.TabIndex = 1;
            this.lblClaimsCaption.Text = "claims waiting for review";
            this.lblClaimsCaption.Click += new System.EventHandler(this.pnlCountClaims_Click);
            //
            // iconClaimsArrow
            //
            this.iconClaimsArrow.ForeRole = iFOUND.UI.ColorRole.YellowInk;
            this.iconClaimsArrow.Icon = iFOUND.UI.FaIcon.ArrowRight;
            this.iconClaimsArrow.IconSize = 14F;
            this.iconClaimsArrow.Location = new System.Drawing.Point(183, 42);
            this.iconClaimsArrow.Name = "iconClaimsArrow";
            this.iconClaimsArrow.Size = new System.Drawing.Size(14, 19);
            this.iconClaimsArrow.TabIndex = 2;
            this.iconClaimsArrow.Click += new System.EventHandler(this.pnlCountClaims_Click);
            //
            // pnlCountPickups
            //
            this.pnlCountPickups.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlCountPickups.Controls.Add(this.lblPickupsCount);
            this.pnlCountPickups.Controls.Add(this.lblPickupsCaption);
            this.pnlCountPickups.CornerRadius = 4;
            this.pnlCountPickups.Location = new System.Drawing.Point(641, 201);
            this.pnlCountPickups.Name = "pnlCountPickups";
            this.pnlCountPickups.Size = new System.Drawing.Size(297, 75);
            this.pnlCountPickups.TabIndex = 6;
            //
            // lblPickupsCount
            //
            this.lblPickupsCount.AutoSize = true;
            this.lblPickupsCount.Font = new System.Drawing.Font("Rubik SemiBold", 26F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPickupsCount.Location = new System.Drawing.Point(16, 6);
            this.lblPickupsCount.Name = "lblPickupsCount";
            this.lblPickupsCount.Size = new System.Drawing.Size(17, 31);
            this.lblPickupsCount.TabIndex = 0;
            this.lblPickupsCount.Text = "2";
            //
            // lblPickupsCaption
            //
            this.lblPickupsCaption.AutoSize = true;
            this.lblPickupsCaption.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblPickupsCaption.Location = new System.Drawing.Point(16, 42);
            this.lblPickupsCaption.Name = "lblPickupsCaption";
            this.lblPickupsCaption.Size = new System.Drawing.Size(158, 19);
            this.lblPickupsCaption.TabIndex = 1;
            this.lblPickupsCaption.Text = "owners coming to pick up";
            //
            // pnlCountReports
            //
            this.pnlCountReports.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlCountReports.Controls.Add(this.lblReportsCount);
            this.pnlCountReports.Controls.Add(this.lblReportsCaption);
            this.pnlCountReports.CornerRadius = 4;
            this.pnlCountReports.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlCountReports.Location = new System.Drawing.Point(950, 201);
            this.pnlCountReports.Name = "pnlCountReports";
            this.pnlCountReports.Size = new System.Drawing.Size(296, 75);
            this.pnlCountReports.TabIndex = 7;
            this.pnlCountReports.Click += new System.EventHandler(this.pnlCountReports_Click);
            //
            // lblReportsCount
            //
            this.lblReportsCount.AutoSize = true;
            this.lblReportsCount.Font = new System.Drawing.Font("Rubik SemiBold", 26F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblReportsCount.Location = new System.Drawing.Point(16, 6);
            this.lblReportsCount.Name = "lblReportsCount";
            this.lblReportsCount.Size = new System.Drawing.Size(17, 31);
            this.lblReportsCount.TabIndex = 0;
            this.lblReportsCount.Text = "3";
            this.lblReportsCount.Click += new System.EventHandler(this.pnlCountReports_Click);
            //
            // lblReportsCaption
            //
            this.lblReportsCaption.AutoSize = true;
            this.lblReportsCaption.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblReportsCaption.Location = new System.Drawing.Point(16, 42);
            this.lblReportsCaption.Name = "lblReportsCaption";
            this.lblReportsCaption.Size = new System.Drawing.Size(181, 19);
            this.lblReportsCaption.TabIndex = 1;
            this.lblReportsCaption.Text = "found items not yet turned in";
            this.lblReportsCaption.Click += new System.EventHandler(this.pnlCountReports_Click);
            //
            // pnlPickups
            //
            this.pnlPickups.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlPickups.Controls.Add(this.lblPickupsTitle);
            this.pnlPickups.Controls.Add(this.lblPickupsHint);
            this.pnlPickups.Controls.Add(this.pnlPickupsLine);
            this.pnlPickups.Controls.Add(this.pnlPickupList);
            this.pnlPickups.CornerRadius = 4;
            this.pnlPickups.Location = new System.Drawing.Point(24, 292);
            this.pnlPickups.Name = "pnlPickups";
            this.pnlPickups.Size = new System.Drawing.Size(604, 251);
            this.pnlPickups.TabIndex = 8;
            //
            // lblPickupsTitle
            //
            this.lblPickupsTitle.AutoSize = true;
            this.lblPickupsTitle.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPickupsTitle.Location = new System.Drawing.Point(16, 11);
            this.lblPickupsTitle.Name = "lblPickupsTitle";
            this.lblPickupsTitle.Size = new System.Drawing.Size(201, 19);
            this.lblPickupsTitle.TabIndex = 0;
            this.lblPickupsTitle.Text = "Owners coming to pick up";
            //
            // lblPickupsHint
            //
            this.lblPickupsHint.AutoSize = true;
            this.lblPickupsHint.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPickupsHint.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblPickupsHint.Location = new System.Drawing.Point(16, 34);
            this.lblPickupsHint.Name = "lblPickupsHint";
            this.lblPickupsHint.Size = new System.Drawing.Size(330, 18);
            this.lblPickupsHint.TabIndex = 1;
            this.lblPickupsHint.Text = "These claims are approved. The owner has a claim ticket.";
            //
            // pnlPickupsLine
            //
            this.pnlPickupsLine.BackRole = iFOUND.UI.ColorRole.Line;
            this.pnlPickupsLine.Location = new System.Drawing.Point(1, 64);
            this.pnlPickupsLine.Name = "pnlPickupsLine";
            this.pnlPickupsLine.Size = new System.Drawing.Size(602, 1);
            this.pnlPickupsLine.TabIndex = 2;
            //
            // pnlPickupList
            //
            this.pnlPickupList.Controls.Add(this.emptyPickups);
            this.pnlPickupList.Location = new System.Drawing.Point(1, 65);
            this.pnlPickupList.Name = "pnlPickupList";
            this.pnlPickupList.Size = new System.Drawing.Size(602, 182);
            this.pnlPickupList.TabIndex = 3;
            //
            // emptyPickups
            //
            this.emptyPickups.Dock = System.Windows.Forms.DockStyle.Fill;
            this.emptyPickups.Icon = iFOUND.UI.FaIcon.HandHoldingHeart;
            this.emptyPickups.Location = new System.Drawing.Point(0, 0);
            this.emptyPickups.Message = "No approved claims are waiting. Owners with a claim ticket will show up here.";
            this.emptyPickups.Name = "emptyPickups";
            this.emptyPickups.Size = new System.Drawing.Size(602, 182);
            this.emptyPickups.TabIndex = 0;
            this.emptyPickups.Title = "No one to give back to";
            this.emptyPickups.Visible = false;
            //
            // pnlReports
            //
            this.pnlReports.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlReports.Controls.Add(this.lblReportsTitle);
            this.pnlReports.Controls.Add(this.lblReportsHint);
            this.pnlReports.Controls.Add(this.pnlReportsLine);
            this.pnlReports.Controls.Add(this.pnlReportList);
            this.pnlReports.CornerRadius = 4;
            this.pnlReports.Location = new System.Drawing.Point(642, 292);
            this.pnlReports.Name = "pnlReports";
            this.pnlReports.Size = new System.Drawing.Size(604, 251);
            this.pnlReports.TabIndex = 9;
            //
            // lblReportsTitle
            //
            this.lblReportsTitle.AutoSize = true;
            this.lblReportsTitle.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblReportsTitle.Location = new System.Drawing.Point(16, 11);
            this.lblReportsTitle.Name = "lblReportsTitle";
            this.lblReportsTitle.Size = new System.Drawing.Size(230, 19);
            this.lblReportsTitle.TabIndex = 0;
            this.lblReportsTitle.Text = "Found items not yet turned in";
            //
            // lblReportsHint
            //
            this.lblReportsHint.AutoSize = true;
            this.lblReportsHint.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblReportsHint.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblReportsHint.Location = new System.Drawing.Point(16, 34);
            this.lblReportsHint.Name = "lblReportsHint";
            this.lblReportsHint.Size = new System.Drawing.Size(406, 18);
            this.lblReportsHint.TabIndex = 1;
            this.lblReportsHint.Text = "Students reported these. When they bring them in, receive them here.";
            //
            // pnlReportsLine
            //
            this.pnlReportsLine.BackRole = iFOUND.UI.ColorRole.Line;
            this.pnlReportsLine.Location = new System.Drawing.Point(1, 64);
            this.pnlReportsLine.Name = "pnlReportsLine";
            this.pnlReportsLine.Size = new System.Drawing.Size(602, 1);
            this.pnlReportsLine.TabIndex = 2;
            //
            // pnlReportList
            //
            this.pnlReportList.Controls.Add(this.emptyReports);
            this.pnlReportList.Location = new System.Drawing.Point(1, 65);
            this.pnlReportList.Name = "pnlReportList";
            this.pnlReportList.Size = new System.Drawing.Size(602, 182);
            this.pnlReportList.TabIndex = 3;
            //
            // emptyReports
            //
            this.emptyReports.Dock = System.Windows.Forms.DockStyle.Fill;
            this.emptyReports.Icon = iFOUND.UI.FaIcon.BoxOpen;
            this.emptyReports.Location = new System.Drawing.Point(0, 0);
            this.emptyReports.Message = "No student is holding a found item for the office right now.";
            this.emptyReports.Name = "emptyReports";
            this.emptyReports.Size = new System.Drawing.Size(602, 182);
            this.emptyReports.TabIndex = 0;
            this.emptyReports.Title = "Nothing to receive";
            this.emptyReports.Visible = false;
            //
            // pnlToday
            //
            this.pnlToday.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlToday.Controls.Add(this.lblTodayTitle);
            this.pnlToday.Controls.Add(this.btnMyActivity);
            this.pnlToday.Controls.Add(this.pnlTodayList);
            this.pnlToday.CornerRadius = 4;
            this.pnlToday.Location = new System.Drawing.Point(24, 559);
            this.pnlToday.Name = "pnlToday";
            this.pnlToday.Size = new System.Drawing.Size(1222, 108);
            this.pnlToday.TabIndex = 10;
            //
            // lblTodayTitle
            //
            this.lblTodayTitle.AutoSize = true;
            this.lblTodayTitle.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTodayTitle.Location = new System.Drawing.Point(16, 11);
            this.lblTodayTitle.Name = "lblTodayTitle";
            this.lblTodayTitle.Size = new System.Drawing.Size(137, 19);
            this.lblTodayTitle.TabIndex = 0;
            this.lblTodayTitle.Text = "Today at the desk";
            //
            // btnMyActivity
            //
            this.btnMyActivity.Font = new System.Drawing.Font("Rubik Medium", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnMyActivity.Icon = iFOUND.UI.FaIcon.ArrowRight;
            this.btnMyActivity.IconAfterText = true;
            this.btnMyActivity.IconGap = 4;
            this.btnMyActivity.IconSize = 13.5F;
            this.btnMyActivity.Kind = iFOUND.Controls.ButtonKind.Link;
            this.btnMyActivity.Location = new System.Drawing.Point(1088, 13);
            this.btnMyActivity.Name = "btnMyActivity";
            this.btnMyActivity.Size = new System.Drawing.Size(120, 22);
            this.btnMyActivity.TabIndex = 1;
            this.btnMyActivity.Text = "My activity";
            this.btnMyActivity.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnMyActivity.Click += new System.EventHandler(this.btnMyActivity_Click);
            //
            // pnlTodayList
            //
            this.pnlTodayList.Controls.Add(this.lblNoActivity);
            this.pnlTodayList.Location = new System.Drawing.Point(17, 40);
            this.pnlTodayList.Name = "pnlTodayList";
            this.pnlTodayList.Size = new System.Drawing.Size(1188, 56);
            this.pnlTodayList.TabIndex = 2;
            //
            // lblNoActivity
            //
            this.lblNoActivity.AutoSize = true;
            this.lblNoActivity.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblNoActivity.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblNoActivity.Location = new System.Drawing.Point(0, 4);
            this.lblNoActivity.Name = "lblNoActivity";
            this.lblNoActivity.Size = new System.Drawing.Size(279, 18);
            this.lblNoActivity.TabIndex = 0;
            this.lblNoActivity.Text = "Nothing has happened at the desk yet today.";
            this.lblNoActivity.Visible = false;
            //
            // DeskHomeForm
            //
            this.ClientSize = new System.Drawing.Size(1270, 768);
            this.Controls.Add(this.lblContext);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pnlLogTile);
            this.Controls.Add(this.pnlGiveTile);
            this.Controls.Add(this.pnlCountOffice);
            this.Controls.Add(this.pnlCountClaims);
            this.Controls.Add(this.pnlCountPickups);
            this.Controls.Add(this.pnlCountReports);
            this.Controls.Add(this.pnlPickups);
            this.Controls.Add(this.pnlReports);
            this.Controls.Add(this.pnlToday);
            this.Name = "DeskHomeForm";
            this.Text = "Front desk home";
            this.pnlLogTile.ResumeLayout(false);
            this.pnlLogTile.PerformLayout();
            this.pnlGiveTile.ResumeLayout(false);
            this.pnlGiveTile.PerformLayout();
            this.pnlCountOffice.ResumeLayout(false);
            this.pnlCountOffice.PerformLayout();
            this.pnlCountClaims.ResumeLayout(false);
            this.pnlCountClaims.PerformLayout();
            this.pnlCountPickups.ResumeLayout(false);
            this.pnlCountPickups.PerformLayout();
            this.pnlCountReports.ResumeLayout(false);
            this.pnlCountReports.PerformLayout();
            this.pnlPickups.ResumeLayout(false);
            this.pnlPickups.PerformLayout();
            this.pnlPickupList.ResumeLayout(false);
            this.pnlReports.ResumeLayout(false);
            this.pnlReports.PerformLayout();
            this.pnlReportList.ResumeLayout(false);
            this.pnlToday.ResumeLayout(false);
            this.pnlToday.PerformLayout();
            this.pnlTodayList.ResumeLayout(false);
            this.pnlTodayList.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private iFOUND.Controls.ThemedLabel lblContext;
        private iFOUND.Controls.ThemedLabel lblTitle;
        private iFOUND.Controls.ThemedPanel pnlLogTile;
        private iFOUND.Controls.IconBox iconLog;
        private iFOUND.Controls.ThemedLabel lblLogTitle;
        private iFOUND.Controls.ThemedLabel lblLogText;
        private iFOUND.Controls.ThemedLabel lblLogKey;
        private iFOUND.Controls.ThemedPanel pnlGiveTile;
        private iFOUND.Controls.IconBox iconGive;
        private iFOUND.Controls.ThemedLabel lblGiveTitle;
        private iFOUND.Controls.ThemedLabel lblGiveText;
        private iFOUND.Controls.ThemedLabel lblGiveKey;
        private iFOUND.Controls.ThemedPanel pnlCountOffice;
        private iFOUND.Controls.ThemedLabel lblOfficeCount;
        private iFOUND.Controls.ThemedLabel lblOfficeCaption;
        private iFOUND.Controls.ThemedPanel pnlCountClaims;
        private iFOUND.Controls.ThemedLabel lblClaimsCount;
        private iFOUND.Controls.ThemedLabel lblClaimsCaption;
        private iFOUND.Controls.IconBox iconClaimsArrow;
        private iFOUND.Controls.ThemedPanel pnlCountPickups;
        private iFOUND.Controls.ThemedLabel lblPickupsCount;
        private iFOUND.Controls.ThemedLabel lblPickupsCaption;
        private iFOUND.Controls.ThemedPanel pnlCountReports;
        private iFOUND.Controls.ThemedLabel lblReportsCount;
        private iFOUND.Controls.ThemedLabel lblReportsCaption;
        private iFOUND.Controls.ThemedPanel pnlPickups;
        private iFOUND.Controls.ThemedLabel lblPickupsTitle;
        private iFOUND.Controls.ThemedLabel lblPickupsHint;
        private iFOUND.Controls.ThemedPanel pnlPickupsLine;
        private iFOUND.Controls.ThemedPanel pnlPickupList;
        private iFOUND.Controls.EmptyState emptyPickups;
        private iFOUND.Controls.ThemedPanel pnlReports;
        private iFOUND.Controls.ThemedLabel lblReportsTitle;
        private iFOUND.Controls.ThemedLabel lblReportsHint;
        private iFOUND.Controls.ThemedPanel pnlReportsLine;
        private iFOUND.Controls.ThemedPanel pnlReportList;
        private iFOUND.Controls.EmptyState emptyReports;
        private iFOUND.Controls.ThemedPanel pnlToday;
        private iFOUND.Controls.ThemedLabel lblTodayTitle;
        private iFOUND.Controls.ActionButton btnMyActivity;
        private iFOUND.Controls.ThemedPanel pnlTodayList;
        private iFOUND.Controls.ThemedLabel lblNoActivity;
    }
}
