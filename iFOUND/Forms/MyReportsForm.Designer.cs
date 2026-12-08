namespace iFOUND
{
    partial class MyReportsForm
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
            this.lblListContext = new iFOUND.Controls.ThemedLabel();
            this.lblListTitle = new iFOUND.Controls.ThemedLabel();
            this.txtBoxSearch = new iFOUND.Controls.InputBox();
            this.chipAll = new iFOUND.Controls.Chip();
            this.chipLost = new iFOUND.Controls.Chip();
            this.chipFound = new iFOUND.Controls.Chip();
            this.chipNotTurnedIn = new iFOUND.Controls.Chip();
            this.lblNoResults = new iFOUND.Controls.ThemedLabel();
            this.pnlReports = new iFOUND.Controls.ThemedPanel();
            this.lblContext = new iFOUND.Controls.ThemedLabel();
            this.lblTitle = new iFOUND.Controls.ThemedLabel();
            this.icoCompareInfo = new iFOUND.Controls.IconBox();
            this.lblCompareInfo = new iFOUND.Controls.ThemedLabel();
            this.pnlYours = new iFOUND.Controls.ThemedPanel();
            this.icoYours = new iFOUND.Controls.IconBox();
            this.lblYoursTitle = new iFOUND.Controls.ThemedLabel();
            this.pnlNoPhoto = new iFOUND.Controls.ThemedPanel();
            this.icoNoPhoto = new iFOUND.Controls.IconBox();
            this.lblNoPhoto = new iFOUND.Controls.ThemedLabel();
            this.picYours = new iFOUND.Controls.PhotoBox();
            this.lblYourReportNoCaption = new iFOUND.Controls.ThemedLabel();
            this.lblYourReportNo = new iFOUND.Controls.ThemedLabel();
            this.lblYourItemCaption = new iFOUND.Controls.ThemedLabel();
            this.lblYourItem = new iFOUND.Controls.ThemedLabel();
            this.lblYourCategoryCaption = new iFOUND.Controls.ThemedLabel();
            this.lblYourCategory = new iFOUND.Controls.ThemedLabel();
            this.lblYourPlaceCaption = new iFOUND.Controls.ThemedLabel();
            this.lblYourPlace = new iFOUND.Controls.ThemedLabel();
            this.lblYourDateCaption = new iFOUND.Controls.ThemedLabel();
            this.lblYourDate = new iFOUND.Controls.ThemedLabel();
            this.pnlTurnedIn = new iFOUND.Controls.ThemedPanel();
            this.icoTurnedIn = new iFOUND.Controls.IconBox();
            this.lblTurnedInTitle = new iFOUND.Controls.ThemedLabel();
            this.pnlItemPhoto = new iFOUND.Controls.ThemedPanel();
            this.icoCamera = new iFOUND.Controls.IconBox();
            this.lblItemPhoto = new iFOUND.Controls.ThemedLabel();
            this.picMatch = new iFOUND.Controls.PhotoBox();
            this.lblMatchItemNoCaption = new iFOUND.Controls.ThemedLabel();
            this.lblMatchItemNo = new iFOUND.Controls.ThemedLabel();
            this.lblMatchItemCaption = new iFOUND.Controls.ThemedLabel();
            this.lblMatchItem = new iFOUND.Controls.ThemedLabel();
            this.lblMatchCategoryCaption = new iFOUND.Controls.ThemedLabel();
            this.lblMatchCategory = new iFOUND.Controls.ThemedLabel();
            this.lblMatchPlaceCaption = new iFOUND.Controls.ThemedLabel();
            this.lblMatchPlace = new iFOUND.Controls.ThemedLabel();
            this.lblMatchDateCaption = new iFOUND.Controls.ThemedLabel();
            this.lblMatchDate = new iFOUND.Controls.ThemedLabel();
            this.lblMatchStatusCaption = new iFOUND.Controls.ThemedLabel();
            this.tagMatchStatus = new iFOUND.Controls.StatusTag();
            this.pnlNoMatch = new iFOUND.Controls.ThemedPanel();
            this.icoNoMatch = new iFOUND.Controls.IconBox();
            this.lblNoMatchTitle = new iFOUND.Controls.ThemedLabel();
            this.lblNoMatchMessage = new iFOUND.Controls.ThemedLabel();
            this.pnlActions = new iFOUND.Controls.ThemedPanel();
            this.btnThisIsMine = new iFOUND.Controls.ActionButton();
            this.btnNotMine = new iFOUND.Controls.ActionButton();
            this.btnSeeClaim = new iFOUND.Controls.ActionButton();
            this.lblActionHint = new iFOUND.Controls.ThemedLabel();
            this.pnlCancelBar = new iFOUND.Controls.ThemedPanel();
            this.btnCancelReport = new iFOUND.Controls.ActionButton();
            this.lblCancelHint = new iFOUND.Controls.ThemedLabel();
            this.emptyReports = new iFOUND.Controls.EmptyState();
            this.pnlList.SuspendLayout();
            this.pnlYours.SuspendLayout();
            this.pnlNoPhoto.SuspendLayout();
            this.pnlTurnedIn.SuspendLayout();
            this.pnlItemPhoto.SuspendLayout();
            this.pnlNoMatch.SuspendLayout();
            this.pnlActions.SuspendLayout();
            this.pnlCancelBar.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlList
            //
            this.pnlList.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlList.BorderSides = iFOUND.Controls.BorderSides.Right;
            this.pnlList.Controls.Add(this.lblListContext);
            this.pnlList.Controls.Add(this.lblListTitle);
            this.pnlList.Controls.Add(this.txtBoxSearch);
            this.pnlList.Controls.Add(this.chipAll);
            this.pnlList.Controls.Add(this.chipLost);
            this.pnlList.Controls.Add(this.chipFound);
            this.pnlList.Controls.Add(this.chipNotTurnedIn);
            this.pnlList.Controls.Add(this.lblNoResults);
            this.pnlList.Controls.Add(this.pnlReports);
            this.pnlList.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlList.Location = new System.Drawing.Point(0, 0);
            this.pnlList.Name = "pnlList";
            this.pnlList.Size = new System.Drawing.Size(360, 768);
            this.pnlList.TabIndex = 0;
            //
            // lblListContext
            //
            this.lblListContext.AutoSize = true;
            this.lblListContext.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblListContext.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblListContext.Location = new System.Drawing.Point(16, 19);
            this.lblListContext.Name = "lblListContext";
            this.lblListContext.Size = new System.Drawing.Size(192, 18);
            this.lblListContext.TabIndex = 0;
            this.lblListContext.Text = "Things you told the office about";
            //
            // lblListTitle
            //
            this.lblListTitle.AutoSize = true;
            this.lblListTitle.Font = new System.Drawing.Font("Rubik SemiBold", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblListTitle.Location = new System.Drawing.Point(16, 37);
            this.lblListTitle.Name = "lblListTitle";
            this.lblListTitle.Size = new System.Drawing.Size(126, 29);
            this.lblListTitle.TabIndex = 1;
            this.lblListTitle.Text = "My reports";
            //
            // txtBoxSearch
            //
            this.txtBoxSearch.Font = new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtBoxSearch.Icon = iFOUND.UI.FaIcon.MagnifyingGlass;
            this.txtBoxSearch.Location = new System.Drawing.Point(16, 83);
            this.txtBoxSearch.Name = "txtBoxSearch";
            this.txtBoxSearch.Placeholder = "Search by item or report number";
            this.txtBoxSearch.Size = new System.Drawing.Size(328, 40);
            this.txtBoxSearch.TabIndex = 2;
            this.txtBoxSearch.TextChanged += new System.EventHandler(this.txtBoxSearch_TextChanged);
            //
            // chipAll
            //
            this.chipAll.BoldWhenSelected = true;
            this.chipAll.Font = new System.Drawing.Font("Rubik Medium", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.chipAll.GroupName = "show";
            this.chipAll.Location = new System.Drawing.Point(16, 131);
            this.chipAll.Name = "chipAll";
            this.chipAll.Selected = true;
            this.chipAll.Size = new System.Drawing.Size(102, 34);
            this.chipAll.TabIndex = 3;
            this.chipAll.Text = "Everything 3";
            this.chipAll.SelectedChanged += new System.EventHandler(this.chip_SelectedChanged);
            //
            // chipLost
            //
            this.chipLost.BoldWhenSelected = true;
            this.chipLost.Font = new System.Drawing.Font("Rubik Medium", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.chipLost.GroupName = "show";
            this.chipLost.Location = new System.Drawing.Point(124, 131);
            this.chipLost.Name = "chipLost";
            this.chipLost.Size = new System.Drawing.Size(67, 34);
            this.chipLost.TabIndex = 4;
            this.chipLost.Text = "I lost 2";
            this.chipLost.SelectedChanged += new System.EventHandler(this.chip_SelectedChanged);
            //
            // chipFound
            //
            this.chipFound.BoldWhenSelected = true;
            this.chipFound.Font = new System.Drawing.Font("Rubik Medium", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.chipFound.GroupName = "show";
            this.chipFound.Location = new System.Drawing.Point(197, 131);
            this.chipFound.Name = "chipFound";
            this.chipFound.Size = new System.Drawing.Size(79, 34);
            this.chipFound.TabIndex = 5;
            this.chipFound.Text = "I found 1";
            this.chipFound.SelectedChanged += new System.EventHandler(this.chip_SelectedChanged);
            //
            // chipNotTurnedIn
            //
            this.chipNotTurnedIn.BoldWhenSelected = true;
            this.chipNotTurnedIn.Font = new System.Drawing.Font("Rubik Medium", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.chipNotTurnedIn.GroupName = "show";
            this.chipNotTurnedIn.Location = new System.Drawing.Point(282, 131);
            this.chipNotTurnedIn.Name = "chipNotTurnedIn";
            this.chipNotTurnedIn.Size = new System.Drawing.Size(124, 34);
            this.chipNotTurnedIn.TabIndex = 6;
            this.chipNotTurnedIn.Text = "Not turned in 3";
            this.chipNotTurnedIn.Visible = false;
            this.chipNotTurnedIn.SelectedChanged += new System.EventHandler(this.chip_SelectedChanged);
            //
            // lblNoResults
            //
            this.lblNoResults.AutoSize = true;
            this.lblNoResults.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblNoResults.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblNoResults.Location = new System.Drawing.Point(16, 179);
            this.lblNoResults.Name = "lblNoResults";
            this.lblNoResults.Size = new System.Drawing.Size(240, 18);
            this.lblNoResults.TabIndex = 6;
            this.lblNoResults.Text = "No reports match your search.";
            this.lblNoResults.Visible = false;
            //
            // pnlReports
            //
            this.pnlReports.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlReports.AutoScroll = true;
            this.pnlReports.Location = new System.Drawing.Point(16, 179);
            this.pnlReports.Name = "pnlReports";
            this.pnlReports.Size = new System.Drawing.Size(328, 569);
            this.pnlReports.TabIndex = 7;
            //
            // lblContext
            //
            this.lblContext.AutoSize = true;
            this.lblContext.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblContext.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblContext.Location = new System.Drawing.Point(384, 19);
            this.lblContext.Name = "lblContext";
            this.lblContext.Size = new System.Drawing.Size(366, 18);
            this.lblContext.TabIndex = 1;
            this.lblContext.Text = "Report RP-2026-0018 · I lost · Black umbrella, wooden handle";
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Rubik SemiBold", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTitle.Location = new System.Drawing.Point(384, 37);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(250, 29);
            this.lblTitle.TabIndex = 2;
            this.lblTitle.Text = "Is this your umbrella?";
            //
            // icoCompareInfo
            //
            this.icoCompareInfo.IconSize = 14F;
            this.icoCompareInfo.Location = new System.Drawing.Point(383, 75);
            this.icoCompareInfo.Name = "icoCompareInfo";
            this.icoCompareInfo.Size = new System.Drawing.Size(16, 16);
            this.icoCompareInfo.TabIndex = 3;
            //
            // lblCompareInfo
            //
            this.lblCompareInfo.AutoSize = true;
            this.lblCompareInfo.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblCompareInfo.Location = new System.Drawing.Point(407, 74);
            this.lblCompareInfo.Name = "lblCompareInfo";
            this.lblCompareInfo.Size = new System.Drawing.Size(674, 19);
            this.lblCompareInfo.TabIndex = 4;
            this.lblCompareInfo.Text = "We compare your report with items turned in: same category and place, found on or after the day you lost it.";
            //
            // pnlYours
            //
            this.pnlYours.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlYours.Controls.Add(this.icoYours);
            this.pnlYours.Controls.Add(this.lblYoursTitle);
            this.pnlYours.Controls.Add(this.pnlNoPhoto);
            this.pnlYours.Controls.Add(this.picYours);
            this.pnlYours.Controls.Add(this.lblYourReportNoCaption);
            this.pnlYours.Controls.Add(this.lblYourReportNo);
            this.pnlYours.Controls.Add(this.lblYourItemCaption);
            this.pnlYours.Controls.Add(this.lblYourItem);
            this.pnlYours.Controls.Add(this.lblYourCategoryCaption);
            this.pnlYours.Controls.Add(this.lblYourCategory);
            this.pnlYours.Controls.Add(this.lblYourPlaceCaption);
            this.pnlYours.Controls.Add(this.lblYourPlace);
            this.pnlYours.Controls.Add(this.lblYourDateCaption);
            this.pnlYours.Controls.Add(this.lblYourDate);
            this.pnlYours.CornerRadius = 4;
            this.pnlYours.Location = new System.Drawing.Point(384, 108);
            this.pnlYours.Name = "pnlYours";
            this.pnlYours.Size = new System.Drawing.Size(423, 342);
            this.pnlYours.TabIndex = 5;
            //
            // icoYours
            //
            this.icoYours.Icon = iFOUND.UI.FaIcon.User;
            this.icoYours.Location = new System.Drawing.Point(16, 17);
            this.icoYours.Name = "icoYours";
            this.icoYours.Size = new System.Drawing.Size(16, 18);
            this.icoYours.TabIndex = 0;
            //
            // lblYoursTitle
            //
            this.lblYoursTitle.AutoSize = true;
            this.lblYoursTitle.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblYoursTitle.Location = new System.Drawing.Point(39, 15);
            this.lblYoursTitle.Name = "lblYoursTitle";
            this.lblYoursTitle.Size = new System.Drawing.Size(144, 19);
            this.lblYoursTitle.TabIndex = 1;
            this.lblYoursTitle.Text = "What you reported";
            //
            // pnlNoPhoto
            //
            this.pnlNoPhoto.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlNoPhoto.BorderWidth = 1.5F;
            this.pnlNoPhoto.Controls.Add(this.icoNoPhoto);
            this.pnlNoPhoto.Controls.Add(this.lblNoPhoto);
            this.pnlNoPhoto.CornerRadius = 4;
            this.pnlNoPhoto.DashedBorder = true;
            this.pnlNoPhoto.Location = new System.Drawing.Point(16, 48);
            this.pnlNoPhoto.Name = "pnlNoPhoto";
            this.pnlNoPhoto.Size = new System.Drawing.Size(389, 113);
            this.pnlNoPhoto.TabIndex = 2;
            //
            // icoNoPhoto
            //
            this.icoNoPhoto.Icon = iFOUND.UI.FaIcon.Umbrella;
            this.icoNoPhoto.IconSize = 24F;
            this.icoNoPhoto.Location = new System.Drawing.Point(181, 31);
            this.icoNoPhoto.Name = "icoNoPhoto";
            this.icoNoPhoto.Size = new System.Drawing.Size(28, 28);
            this.icoNoPhoto.TabIndex = 0;
            //
            // lblNoPhoto
            //
            this.lblNoPhoto.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblNoPhoto.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblNoPhoto.Location = new System.Drawing.Point(0, 61);
            this.lblNoPhoto.Name = "lblNoPhoto";
            this.lblNoPhoto.Size = new System.Drawing.Size(389, 18);
            this.lblNoPhoto.TabIndex = 1;
            this.lblNoPhoto.Text = "No photo added";
            this.lblNoPhoto.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            //
            // picYours
            //
            this.picYours.Location = new System.Drawing.Point(16, 48);
            this.picYours.Name = "picYours";
            this.picYours.Size = new System.Drawing.Size(389, 113);
            this.picYours.TabIndex = 3;
            this.picYours.Visible = false;
            //
            // lblYourReportNoCaption
            //
            this.lblYourReportNoCaption.AutoSize = true;
            this.lblYourReportNoCaption.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblYourReportNoCaption.Location = new System.Drawing.Point(16, 171);
            this.lblYourReportNoCaption.Name = "lblYourReportNoCaption";
            this.lblYourReportNoCaption.Size = new System.Drawing.Size(70, 19);
            this.lblYourReportNoCaption.TabIndex = 4;
            this.lblYourReportNoCaption.Text = "Report no.";
            //
            // lblYourReportNo
            //
            this.lblYourReportNo.AutoSize = true;
            this.lblYourReportNo.Location = new System.Drawing.Point(124, 171);
            this.lblYourReportNo.Name = "lblYourReportNo";
            this.lblYourReportNo.Size = new System.Drawing.Size(94, 19);
            this.lblYourReportNo.TabIndex = 5;
            this.lblYourReportNo.Text = "RP-2026-0018";
            //
            // lblYourItemCaption
            //
            this.lblYourItemCaption.AutoSize = true;
            this.lblYourItemCaption.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblYourItemCaption.Location = new System.Drawing.Point(16, 198);
            this.lblYourItemCaption.Name = "lblYourItemCaption";
            this.lblYourItemCaption.Size = new System.Drawing.Size(31, 19);
            this.lblYourItemCaption.TabIndex = 6;
            this.lblYourItemCaption.Text = "Item";
            //
            // lblYourItem
            //
            this.lblYourItem.AutoSize = true;
            this.lblYourItem.Font = new System.Drawing.Font("Nunito Sans SemiBold", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblYourItem.Location = new System.Drawing.Point(124, 198);
            this.lblYourItem.Name = "lblYourItem";
            this.lblYourItem.Size = new System.Drawing.Size(201, 19);
            this.lblYourItem.TabIndex = 7;
            this.lblYourItem.Text = "Black umbrella, wooden handle";
            //
            // lblYourCategoryCaption
            //
            this.lblYourCategoryCaption.AutoSize = true;
            this.lblYourCategoryCaption.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblYourCategoryCaption.Location = new System.Drawing.Point(16, 225);
            this.lblYourCategoryCaption.Name = "lblYourCategoryCaption";
            this.lblYourCategoryCaption.Size = new System.Drawing.Size(61, 19);
            this.lblYourCategoryCaption.TabIndex = 8;
            this.lblYourCategoryCaption.Text = "Category";
            //
            // lblYourCategory
            //
            this.lblYourCategory.AutoSize = true;
            this.lblYourCategory.Location = new System.Drawing.Point(124, 225);
            this.lblYourCategory.Name = "lblYourCategory";
            this.lblYourCategory.Size = new System.Drawing.Size(73, 19);
            this.lblYourCategory.TabIndex = 9;
            this.lblYourCategory.Text = "Umbrellas";
            //
            // lblYourPlaceCaption
            //
            this.lblYourPlaceCaption.AutoSize = true;
            this.lblYourPlaceCaption.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblYourPlaceCaption.Location = new System.Drawing.Point(16, 252);
            this.lblYourPlaceCaption.Name = "lblYourPlaceCaption";
            this.lblYourPlaceCaption.Size = new System.Drawing.Size(48, 19);
            this.lblYourPlaceCaption.TabIndex = 10;
            this.lblYourPlaceCaption.Text = "Lost at";
            //
            // lblYourPlace
            //
            this.lblYourPlace.AutoSize = true;
            this.lblYourPlace.Location = new System.Drawing.Point(124, 252);
            this.lblYourPlace.Name = "lblYourPlace";
            this.lblYourPlace.Size = new System.Drawing.Size(53, 19);
            this.lblYourPlace.TabIndex = 11;
            this.lblYourPlace.Text = "Canteen";
            //
            // lblYourDateCaption
            //
            this.lblYourDateCaption.AutoSize = true;
            this.lblYourDateCaption.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblYourDateCaption.Location = new System.Drawing.Point(16, 279);
            this.lblYourDateCaption.Name = "lblYourDateCaption";
            this.lblYourDateCaption.Size = new System.Drawing.Size(34, 19);
            this.lblYourDateCaption.TabIndex = 12;
            this.lblYourDateCaption.Text = "Date";
            //
            // lblYourDate
            //
            this.lblYourDate.AutoSize = true;
            this.lblYourDate.Location = new System.Drawing.Point(124, 279);
            this.lblYourDate.Name = "lblYourDate";
            this.lblYourDate.Size = new System.Drawing.Size(48, 19);
            this.lblYourDate.TabIndex = 13;
            this.lblYourDate.Text = "Nov 28";
            //
            // pnlTurnedIn
            //
            this.pnlTurnedIn.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlTurnedIn.Controls.Add(this.icoTurnedIn);
            this.pnlTurnedIn.Controls.Add(this.lblTurnedInTitle);
            this.pnlTurnedIn.Controls.Add(this.pnlItemPhoto);
            this.pnlTurnedIn.Controls.Add(this.picMatch);
            this.pnlTurnedIn.Controls.Add(this.lblMatchItemNoCaption);
            this.pnlTurnedIn.Controls.Add(this.lblMatchItemNo);
            this.pnlTurnedIn.Controls.Add(this.lblMatchItemCaption);
            this.pnlTurnedIn.Controls.Add(this.lblMatchItem);
            this.pnlTurnedIn.Controls.Add(this.lblMatchCategoryCaption);
            this.pnlTurnedIn.Controls.Add(this.lblMatchCategory);
            this.pnlTurnedIn.Controls.Add(this.lblMatchPlaceCaption);
            this.pnlTurnedIn.Controls.Add(this.lblMatchPlace);
            this.pnlTurnedIn.Controls.Add(this.lblMatchDateCaption);
            this.pnlTurnedIn.Controls.Add(this.lblMatchDate);
            this.pnlTurnedIn.Controls.Add(this.lblMatchStatusCaption);
            this.pnlTurnedIn.Controls.Add(this.tagMatchStatus);
            this.pnlTurnedIn.CornerRadius = 4;
            this.pnlTurnedIn.Location = new System.Drawing.Point(823, 108);
            this.pnlTurnedIn.Name = "pnlTurnedIn";
            this.pnlTurnedIn.Size = new System.Drawing.Size(423, 342);
            this.pnlTurnedIn.TabIndex = 6;
            //
            // icoTurnedIn
            //
            this.icoTurnedIn.Icon = iFOUND.UI.FaIcon.BoxOpen;
            this.icoTurnedIn.Location = new System.Drawing.Point(16, 17);
            this.icoTurnedIn.Name = "icoTurnedIn";
            this.icoTurnedIn.Size = new System.Drawing.Size(21, 18);
            this.icoTurnedIn.TabIndex = 0;
            //
            // lblTurnedInTitle
            //
            this.lblTurnedInTitle.AutoSize = true;
            this.lblTurnedInTitle.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTurnedInTitle.Location = new System.Drawing.Point(45, 15);
            this.lblTurnedInTitle.Name = "lblTurnedInTitle";
            this.lblTurnedInTitle.Size = new System.Drawing.Size(150, 19);
            this.lblTurnedInTitle.TabIndex = 1;
            this.lblTurnedInTitle.Text = "What was turned in";
            //
            // pnlItemPhoto
            //
            this.pnlItemPhoto.BackRole = iFOUND.UI.ColorRole.Photo;
            this.pnlItemPhoto.Controls.Add(this.icoCamera);
            this.pnlItemPhoto.Controls.Add(this.lblItemPhoto);
            this.pnlItemPhoto.CornerRadius = 4;
            this.pnlItemPhoto.Location = new System.Drawing.Point(16, 48);
            this.pnlItemPhoto.Name = "pnlItemPhoto";
            this.pnlItemPhoto.Size = new System.Drawing.Size(389, 110);
            this.pnlItemPhoto.TabIndex = 2;
            //
            // icoCamera
            //
            this.icoCamera.Icon = iFOUND.UI.FaIcon.Camera;
            this.icoCamera.IconSize = 24F;
            this.icoCamera.Location = new System.Drawing.Point(181, 29);
            this.icoCamera.Name = "icoCamera";
            this.icoCamera.Size = new System.Drawing.Size(28, 28);
            this.icoCamera.TabIndex = 0;
            //
            // lblItemPhoto
            //
            this.lblItemPhoto.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblItemPhoto.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblItemPhoto.Location = new System.Drawing.Point(0, 61);
            this.lblItemPhoto.Name = "lblItemPhoto";
            this.lblItemPhoto.Size = new System.Drawing.Size(389, 18);
            this.lblItemPhoto.TabIndex = 1;
            this.lblItemPhoto.Text = "Item photo";
            this.lblItemPhoto.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            //
            // picMatch
            //
            this.picMatch.Location = new System.Drawing.Point(16, 48);
            this.picMatch.Name = "picMatch";
            this.picMatch.Size = new System.Drawing.Size(389, 110);
            this.picMatch.TabIndex = 3;
            this.picMatch.Visible = false;
            //
            // lblMatchItemNoCaption
            //
            this.lblMatchItemNoCaption.AutoSize = true;
            this.lblMatchItemNoCaption.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblMatchItemNoCaption.Location = new System.Drawing.Point(16, 169);
            this.lblMatchItemNoCaption.Name = "lblMatchItemNoCaption";
            this.lblMatchItemNoCaption.Size = new System.Drawing.Size(55, 19);
            this.lblMatchItemNoCaption.TabIndex = 4;
            this.lblMatchItemNoCaption.Text = "Item no.";
            //
            // lblMatchItemNo
            //
            this.lblMatchItemNo.AutoSize = true;
            this.lblMatchItemNo.Location = new System.Drawing.Point(124, 169);
            this.lblMatchItemNo.Name = "lblMatchItemNo";
            this.lblMatchItemNo.Size = new System.Drawing.Size(55, 19);
            this.lblMatchItemNo.TabIndex = 5;
            this.lblMatchItemNo.Text = "LF-0144";
            //
            // lblMatchItemCaption
            //
            this.lblMatchItemCaption.AutoSize = true;
            this.lblMatchItemCaption.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblMatchItemCaption.Location = new System.Drawing.Point(16, 196);
            this.lblMatchItemCaption.Name = "lblMatchItemCaption";
            this.lblMatchItemCaption.Size = new System.Drawing.Size(31, 19);
            this.lblMatchItemCaption.TabIndex = 6;
            this.lblMatchItemCaption.Text = "Item";
            //
            // lblMatchItem
            //
            this.lblMatchItem.AutoSize = true;
            this.lblMatchItem.Font = new System.Drawing.Font("Nunito Sans SemiBold", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblMatchItem.Location = new System.Drawing.Point(124, 196);
            this.lblMatchItem.Name = "lblMatchItem";
            this.lblMatchItem.Size = new System.Drawing.Size(201, 19);
            this.lblMatchItem.TabIndex = 7;
            this.lblMatchItem.Text = "Black umbrella, wooden handle";
            //
            // lblMatchCategoryCaption
            //
            this.lblMatchCategoryCaption.AutoSize = true;
            this.lblMatchCategoryCaption.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblMatchCategoryCaption.Location = new System.Drawing.Point(16, 223);
            this.lblMatchCategoryCaption.Name = "lblMatchCategoryCaption";
            this.lblMatchCategoryCaption.Size = new System.Drawing.Size(61, 19);
            this.lblMatchCategoryCaption.TabIndex = 8;
            this.lblMatchCategoryCaption.Text = "Category";
            //
            // lblMatchCategory
            //
            this.lblMatchCategory.AutoSize = true;
            this.lblMatchCategory.Location = new System.Drawing.Point(124, 223);
            this.lblMatchCategory.Name = "lblMatchCategory";
            this.lblMatchCategory.Size = new System.Drawing.Size(73, 19);
            this.lblMatchCategory.TabIndex = 9;
            this.lblMatchCategory.Text = "Umbrellas";
            //
            // lblMatchPlaceCaption
            //
            this.lblMatchPlaceCaption.AutoSize = true;
            this.lblMatchPlaceCaption.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblMatchPlaceCaption.Location = new System.Drawing.Point(16, 250);
            this.lblMatchPlaceCaption.Name = "lblMatchPlaceCaption";
            this.lblMatchPlaceCaption.Size = new System.Drawing.Size(60, 19);
            this.lblMatchPlaceCaption.TabIndex = 10;
            this.lblMatchPlaceCaption.Text = "Found at";
            //
            // lblMatchPlace
            //
            this.lblMatchPlace.AutoSize = true;
            this.lblMatchPlace.Location = new System.Drawing.Point(124, 250);
            this.lblMatchPlace.Name = "lblMatchPlace";
            this.lblMatchPlace.Size = new System.Drawing.Size(53, 19);
            this.lblMatchPlace.TabIndex = 11;
            this.lblMatchPlace.Text = "Canteen";
            //
            // lblMatchDateCaption
            //
            this.lblMatchDateCaption.AutoSize = true;
            this.lblMatchDateCaption.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblMatchDateCaption.Location = new System.Drawing.Point(16, 277);
            this.lblMatchDateCaption.Name = "lblMatchDateCaption";
            this.lblMatchDateCaption.Size = new System.Drawing.Size(34, 19);
            this.lblMatchDateCaption.TabIndex = 12;
            this.lblMatchDateCaption.Text = "Date";
            //
            // lblMatchDate
            //
            this.lblMatchDate.AutoSize = true;
            this.lblMatchDate.Location = new System.Drawing.Point(124, 277);
            this.lblMatchDate.Name = "lblMatchDate";
            this.lblMatchDate.Size = new System.Drawing.Size(48, 19);
            this.lblMatchDate.TabIndex = 13;
            this.lblMatchDate.Text = "Nov 28";
            //
            // lblMatchStatusCaption
            //
            this.lblMatchStatusCaption.AutoSize = true;
            this.lblMatchStatusCaption.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblMatchStatusCaption.Location = new System.Drawing.Point(16, 304);
            this.lblMatchStatusCaption.Name = "lblMatchStatusCaption";
            this.lblMatchStatusCaption.Size = new System.Drawing.Size(42, 19);
            this.lblMatchStatusCaption.TabIndex = 14;
            this.lblMatchStatusCaption.Text = "Status";
            //
            // tagMatchStatus
            //
            this.tagMatchStatus.Location = new System.Drawing.Point(125, 305);
            this.tagMatchStatus.Name = "tagMatchStatus";
            this.tagMatchStatus.Size = new System.Drawing.Size(86, 20);
            this.tagMatchStatus.TabIndex = 15;
            this.tagMatchStatus.Text = "In the office";
            //
            // pnlNoMatch
            //
            this.pnlNoMatch.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlNoMatch.Controls.Add(this.icoNoMatch);
            this.pnlNoMatch.Controls.Add(this.lblNoMatchTitle);
            this.pnlNoMatch.Controls.Add(this.lblNoMatchMessage);
            this.pnlNoMatch.CornerRadius = 4;
            this.pnlNoMatch.Location = new System.Drawing.Point(823, 108);
            this.pnlNoMatch.Name = "pnlNoMatch";
            this.pnlNoMatch.Size = new System.Drawing.Size(423, 342);
            this.pnlNoMatch.TabIndex = 7;
            this.pnlNoMatch.Visible = false;
            //
            // icoNoMatch
            //
            this.icoNoMatch.BackRole = iFOUND.UI.ColorRole.Surface2;
            this.icoNoMatch.Icon = iFOUND.UI.FaIcon.MagnifyingGlass;
            this.icoNoMatch.IconSize = 24F;
            this.icoNoMatch.Location = new System.Drawing.Point(183, 100);
            this.icoNoMatch.Name = "icoNoMatch";
            this.icoNoMatch.Size = new System.Drawing.Size(56, 56);
            this.icoNoMatch.TabIndex = 0;
            //
            // lblNoMatchTitle
            //
            this.lblNoMatchTitle.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblNoMatchTitle.Location = new System.Drawing.Point(0, 170);
            this.lblNoMatchTitle.Name = "lblNoMatchTitle";
            this.lblNoMatchTitle.Size = new System.Drawing.Size(423, 22);
            this.lblNoMatchTitle.TabIndex = 1;
            this.lblNoMatchTitle.Text = "Nothing like it was turned in yet";
            this.lblNoMatchTitle.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            //
            // lblNoMatchMessage
            //
            this.lblNoMatchMessage.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblNoMatchMessage.Location = new System.Drawing.Point(40, 198);
            this.lblNoMatchMessage.Name = "lblNoMatchMessage";
            this.lblNoMatchMessage.Size = new System.Drawing.Size(343, 40);
            this.lblNoMatchMessage.TabIndex = 2;
            this.lblNoMatchMessage.Text = "We check every item the office logs. A possible match shows up here.";
            this.lblNoMatchMessage.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            //
            // pnlActions
            //
            this.pnlActions.BackRole = iFOUND.UI.ColorRole.Bg;
            this.pnlActions.Controls.Add(this.btnNotMine);
            this.pnlActions.Controls.Add(this.btnThisIsMine);
            this.pnlActions.Controls.Add(this.btnSeeClaim);
            this.pnlActions.Controls.Add(this.lblActionHint);
            this.pnlActions.Location = new System.Drawing.Point(384, 464);
            this.pnlActions.Name = "pnlActions";
            this.pnlActions.Size = new System.Drawing.Size(862, 42);
            this.pnlActions.TabIndex = 8;
            //
            // btnThisIsMine
            //
            this.btnThisIsMine.Icon = iFOUND.UI.FaIcon.Hand;
            this.btnThisIsMine.Location = new System.Drawing.Point(123, 0);
            this.btnThisIsMine.Name = "btnThisIsMine";
            this.btnThisIsMine.Size = new System.Drawing.Size(142, 42);
            this.btnThisIsMine.TabIndex = 1;
            this.btnThisIsMine.Text = "This is mine";
            this.btnThisIsMine.Click += new System.EventHandler(this.btnThisIsMine_Click);
            //
            // btnNotMine
            //
            this.btnNotMine.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnNotMine.Icon = iFOUND.UI.FaIcon.Xmark;
            this.btnNotMine.Kind = iFOUND.Controls.ButtonKind.Neutral;
            this.btnNotMine.Location = new System.Drawing.Point(0, 0);
            this.btnNotMine.Name = "btnNotMine";
            this.btnNotMine.Size = new System.Drawing.Size(113, 42);
            this.btnNotMine.TabIndex = 0;
            this.btnNotMine.Text = "Not mine";
            this.btnNotMine.Click += new System.EventHandler(this.btnNotMine_Click);
            //
            // btnSeeClaim
            //
            this.btnSeeClaim.Icon = iFOUND.UI.FaIcon.Ticket;
            this.btnSeeClaim.Location = new System.Drawing.Point(0, 0);
            this.btnSeeClaim.Name = "btnSeeClaim";
            this.btnSeeClaim.Size = new System.Drawing.Size(150, 42);
            this.btnSeeClaim.TabIndex = 2;
            this.btnSeeClaim.Text = "See my claim";
            this.btnSeeClaim.Visible = false;
            this.btnSeeClaim.Click += new System.EventHandler(this.btnSeeClaim_Click);
            //
            // lblActionHint
            //
            this.lblActionHint.AutoSize = true;
            this.lblActionHint.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblActionHint.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblActionHint.Location = new System.Drawing.Point(275, 12);
            this.lblActionHint.Name = "lblActionHint";
            this.lblActionHint.Size = new System.Drawing.Size(405, 18);
            this.lblActionHint.TabIndex = 3;
            this.lblActionHint.Text = "“This is mine” starts a claim. You’ll answer a few questions to prove it.";
            //
            // pnlCancelBar
            //
            this.pnlCancelBar.BackRole = iFOUND.UI.ColorRole.Bg;
            this.pnlCancelBar.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlCancelBar.BorderSides = iFOUND.Controls.BorderSides.Top;
            this.pnlCancelBar.Controls.Add(this.btnCancelReport);
            this.pnlCancelBar.Controls.Add(this.lblCancelHint);
            this.pnlCancelBar.Location = new System.Drawing.Point(384, 693);
            this.pnlCancelBar.Name = "pnlCancelBar";
            this.pnlCancelBar.Size = new System.Drawing.Size(862, 75);
            this.pnlCancelBar.TabIndex = 9;
            //
            // btnCancelReport
            //
            this.btnCancelReport.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnCancelReport.Icon = iFOUND.UI.FaIcon.Ban;
            this.btnCancelReport.Kind = iFOUND.Controls.ButtonKind.Decline;
            this.btnCancelReport.Location = new System.Drawing.Point(0, 15);
            this.btnCancelReport.Name = "btnCancelReport";
            this.btnCancelReport.Size = new System.Drawing.Size(173, 40);
            this.btnCancelReport.TabIndex = 0;
            this.btnCancelReport.Text = "Cancel this report";
            this.btnCancelReport.Click += new System.EventHandler(this.btnCancelReport_Click);
            //
            // lblCancelHint
            //
            this.lblCancelHint.AutoSize = true;
            this.lblCancelHint.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCancelHint.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblCancelHint.Location = new System.Drawing.Point(185, 26);
            this.lblCancelHint.Name = "lblCancelHint";
            this.lblCancelHint.Size = new System.Drawing.Size(272, 18);
            this.lblCancelHint.TabIndex = 1;
            this.lblCancelHint.Text = "Cancel it if you already got your umbrella back.";
            //
            // emptyReports
            //
            this.emptyReports.ButtonText = "Report an item";
            this.emptyReports.Icon = iFOUND.UI.FaIcon.ListCheck;
            this.emptyReports.IconRole = iFOUND.UI.ColorRole.Ink2;
            this.emptyReports.IconSize = 40F;
            this.emptyReports.Location = new System.Drawing.Point(605, 220);
            this.emptyReports.Message = "When you report a lost or found item, it shows up here with any possible matches.";
            this.emptyReports.Name = "emptyReports";
            this.emptyReports.Size = new System.Drawing.Size(420, 240);
            this.emptyReports.TabIndex = 10;
            this.emptyReports.Title = "No reports yet";
            this.emptyReports.Visible = false;
            this.emptyReports.ButtonClick += new System.EventHandler(this.emptyReports_ButtonClick);
            //
            // MyReportsForm
            //
            this.ClientSize = new System.Drawing.Size(1270, 768);
            this.Controls.Add(this.pnlList);
            this.Controls.Add(this.lblContext);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.icoCompareInfo);
            this.Controls.Add(this.lblCompareInfo);
            this.Controls.Add(this.pnlYours);
            this.Controls.Add(this.pnlTurnedIn);
            this.Controls.Add(this.pnlNoMatch);
            this.Controls.Add(this.pnlActions);
            this.Controls.Add(this.pnlCancelBar);
            this.Controls.Add(this.emptyReports);
            this.Name = "MyReportsForm";
            this.Text = "My reports";
            this.pnlList.ResumeLayout(false);
            this.pnlList.PerformLayout();
            this.pnlYours.ResumeLayout(false);
            this.pnlYours.PerformLayout();
            this.pnlNoPhoto.ResumeLayout(false);
            this.pnlTurnedIn.ResumeLayout(false);
            this.pnlTurnedIn.PerformLayout();
            this.pnlItemPhoto.ResumeLayout(false);
            this.pnlNoMatch.ResumeLayout(false);
            this.pnlActions.ResumeLayout(false);
            this.pnlActions.PerformLayout();
            this.pnlCancelBar.ResumeLayout(false);
            this.pnlCancelBar.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private iFOUND.Controls.ThemedPanel pnlList;
        private iFOUND.Controls.ThemedLabel lblListContext;
        private iFOUND.Controls.ThemedLabel lblListTitle;
        private iFOUND.Controls.InputBox txtBoxSearch;
        private iFOUND.Controls.Chip chipAll;
        private iFOUND.Controls.Chip chipLost;
        private iFOUND.Controls.Chip chipFound;
        private iFOUND.Controls.Chip chipNotTurnedIn;
        private iFOUND.Controls.ThemedLabel lblNoResults;
        private iFOUND.Controls.ThemedPanel pnlReports;
        private iFOUND.Controls.ThemedLabel lblContext;
        private iFOUND.Controls.ThemedLabel lblTitle;
        private iFOUND.Controls.IconBox icoCompareInfo;
        private iFOUND.Controls.ThemedLabel lblCompareInfo;
        private iFOUND.Controls.ThemedPanel pnlYours;
        private iFOUND.Controls.IconBox icoYours;
        private iFOUND.Controls.ThemedLabel lblYoursTitle;
        private iFOUND.Controls.ThemedPanel pnlNoPhoto;
        private iFOUND.Controls.IconBox icoNoPhoto;
        private iFOUND.Controls.ThemedLabel lblNoPhoto;
        private iFOUND.Controls.PhotoBox picYours;
        private iFOUND.Controls.ThemedLabel lblYourReportNoCaption;
        private iFOUND.Controls.ThemedLabel lblYourReportNo;
        private iFOUND.Controls.ThemedLabel lblYourItemCaption;
        private iFOUND.Controls.ThemedLabel lblYourItem;
        private iFOUND.Controls.ThemedLabel lblYourCategoryCaption;
        private iFOUND.Controls.ThemedLabel lblYourCategory;
        private iFOUND.Controls.ThemedLabel lblYourPlaceCaption;
        private iFOUND.Controls.ThemedLabel lblYourPlace;
        private iFOUND.Controls.ThemedLabel lblYourDateCaption;
        private iFOUND.Controls.ThemedLabel lblYourDate;
        private iFOUND.Controls.ThemedPanel pnlTurnedIn;
        private iFOUND.Controls.IconBox icoTurnedIn;
        private iFOUND.Controls.ThemedLabel lblTurnedInTitle;
        private iFOUND.Controls.ThemedPanel pnlItemPhoto;
        private iFOUND.Controls.IconBox icoCamera;
        private iFOUND.Controls.ThemedLabel lblItemPhoto;
        private iFOUND.Controls.PhotoBox picMatch;
        private iFOUND.Controls.ThemedLabel lblMatchItemNoCaption;
        private iFOUND.Controls.ThemedLabel lblMatchItemNo;
        private iFOUND.Controls.ThemedLabel lblMatchItemCaption;
        private iFOUND.Controls.ThemedLabel lblMatchItem;
        private iFOUND.Controls.ThemedLabel lblMatchCategoryCaption;
        private iFOUND.Controls.ThemedLabel lblMatchCategory;
        private iFOUND.Controls.ThemedLabel lblMatchPlaceCaption;
        private iFOUND.Controls.ThemedLabel lblMatchPlace;
        private iFOUND.Controls.ThemedLabel lblMatchDateCaption;
        private iFOUND.Controls.ThemedLabel lblMatchDate;
        private iFOUND.Controls.ThemedLabel lblMatchStatusCaption;
        private iFOUND.Controls.StatusTag tagMatchStatus;
        private iFOUND.Controls.ThemedPanel pnlNoMatch;
        private iFOUND.Controls.IconBox icoNoMatch;
        private iFOUND.Controls.ThemedLabel lblNoMatchTitle;
        private iFOUND.Controls.ThemedLabel lblNoMatchMessage;
        private iFOUND.Controls.ThemedPanel pnlActions;
        private iFOUND.Controls.ActionButton btnThisIsMine;
        private iFOUND.Controls.ActionButton btnNotMine;
        private iFOUND.Controls.ActionButton btnSeeClaim;
        private iFOUND.Controls.ThemedLabel lblActionHint;
        private iFOUND.Controls.ThemedPanel pnlCancelBar;
        private iFOUND.Controls.ActionButton btnCancelReport;
        private iFOUND.Controls.ThemedLabel lblCancelHint;
        private iFOUND.Controls.EmptyState emptyReports;
    }
}
