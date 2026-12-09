namespace iFOUND
{
    partial class AllItemsForm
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
            this.components = new System.ComponentModel.Container();
            this.pnlList = new iFOUND.Controls.ThemedPanel();
            this.lblContext = new iFOUND.Controls.ThemedLabel();
            this.lblTitle = new iFOUND.Controls.ThemedLabel();
            this.btnSavePdf = new iFOUND.Controls.ActionButton();
            this.btnLogItem = new iFOUND.Controls.ActionButton();
            this.tipButtons = new System.Windows.Forms.ToolTip(this.components);
            this.txtBoxSearch = new iFOUND.Controls.InputBox();
            this.chipAll = new iFOUND.Controls.Chip();
            this.chipInOffice = new iFOUND.Controls.Chip();
            this.chipUnderReview = new iFOUND.Controls.Chip();
            this.chipReadyPickup = new iFOUND.Controls.Chip();
            this.chipReturned = new iFOUND.Controls.Chip();
            this.chipArchived = new iFOUND.Controls.Chip();
            this.lblShowing = new iFOUND.Controls.ThemedLabel();
            this.pnlListTopLine = new iFOUND.Controls.ThemedPanel();
            this.pnlItemsClip = new iFOUND.Controls.ThemedPanel();
            this.pnlItems = new iFOUND.Controls.ThemedPanel();
            this.btnShowMore = new iFOUND.Controls.ActionButton();
            this.emptyItems = new iFOUND.Controls.EmptyState();
            this.pnlDetail = new iFOUND.Controls.ThemedPanel();
            this.pnlPhoto = new iFOUND.Controls.ThemedPanel();
            this.picPhoto = new iFOUND.Controls.PhotoBox();
            this.icoPhoto = new iFOUND.Controls.IconBox();
            this.lblPhoto = new iFOUND.Controls.ThemedLabel();
            this.lblItemContext = new iFOUND.Controls.ThemedLabel();
            this.lblItemName = new iFOUND.Controls.ThemedLabel();
            this.tagItemStatus = new iFOUND.Controls.StatusTag();
            this.pnlKeptIn = new iFOUND.Controls.ThemedPanel();
            this.lblKeptInKey = new iFOUND.Controls.ThemedLabel();
            this.lblKeptIn = new iFOUND.Controls.ThemedLabel();
            this.pnlFoundAt = new iFOUND.Controls.ThemedPanel();
            this.lblFoundAtKey = new iFOUND.Controls.ThemedLabel();
            this.lblFoundAt = new iFOUND.Controls.ThemedLabel();
            this.pnlDays = new iFOUND.Controls.ThemedPanel();
            this.lblDaysKey = new iFOUND.Controls.ThemedLabel();
            this.lblDays = new iFOUND.Controls.ThemedLabel();
            this.pnlClaim = new iFOUND.Controls.ThemedPanel();
            this.icoClaim = new iFOUND.Controls.IconBox();
            this.lblClaim = new iFOUND.Controls.ThemedLabel();
            this.btnOpenClaim = new iFOUND.Controls.ActionButton();
            this.pnlHistory = new iFOUND.Controls.ThemedPanel();
            this.lblHistoryHead = new iFOUND.Controls.ThemedLabel();
            this.pnlHistoryRows = new iFOUND.Controls.ThemedPanel();
            this.pnlFooterLine = new iFOUND.Controls.ThemedPanel();
            this.btnEdit = new iFOUND.Controls.ActionButton();
            this.btnPrintTag = new iFOUND.Controls.ActionButton();
            this.printTagDocument = new System.Drawing.Printing.PrintDocument();
            this.printListDocument = new System.Drawing.Printing.PrintDocument();
            this.saveListPdfDialog = new System.Windows.Forms.SaveFileDialog();
            this.btnArchive = new iFOUND.Controls.ActionButton();
            this.btnGiveBack = new iFOUND.Controls.ActionButton();
            this.lblGiveBackHint = new iFOUND.Controls.ThemedLabel();
            this.pnlList.SuspendLayout();
            this.pnlItemsClip.SuspendLayout();
            this.pnlItems.SuspendLayout();
            this.pnlDetail.SuspendLayout();
            this.pnlPhoto.SuspendLayout();
            this.pnlKeptIn.SuspendLayout();
            this.pnlFoundAt.SuspendLayout();
            this.pnlDays.SuspendLayout();
            this.pnlClaim.SuspendLayout();
            this.pnlHistory.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlList
            //
            this.pnlList.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlList.BorderSides = iFOUND.Controls.BorderSides.Right;
            this.pnlList.Controls.Add(this.pnlItemsClip);
            this.pnlList.Controls.Add(this.pnlListTopLine);
            this.pnlList.Controls.Add(this.lblShowing);
            this.pnlList.Controls.Add(this.chipArchived);
            this.pnlList.Controls.Add(this.chipReturned);
            this.pnlList.Controls.Add(this.chipReadyPickup);
            this.pnlList.Controls.Add(this.chipUnderReview);
            this.pnlList.Controls.Add(this.chipInOffice);
            this.pnlList.Controls.Add(this.chipAll);
            this.pnlList.Controls.Add(this.txtBoxSearch);
            this.pnlList.Controls.Add(this.btnSavePdf);
            this.pnlList.Controls.Add(this.btnLogItem);
            this.pnlList.Controls.Add(this.lblTitle);
            this.pnlList.Controls.Add(this.lblContext);
            this.pnlList.Location = new System.Drawing.Point(0, 0);
            this.pnlList.Name = "pnlList";
            this.pnlList.Size = new System.Drawing.Size(400, 768);
            this.pnlList.TabIndex = 0;
            //
            // lblContext
            //
            this.lblContext.AutoSize = true;
            this.lblContext.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblContext.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblContext.Location = new System.Drawing.Point(16, 19);
            this.lblContext.Name = "lblContext";
            this.lblContext.Size = new System.Drawing.Size(106, 19);
            this.lblContext.TabIndex = 0;
            this.lblContext.Text = "195 items logged";
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Rubik SemiBold", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTitle.Location = new System.Drawing.Point(16, 37);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(103, 29);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "All items";
            //
            // btnSavePdf
            //
            this.btnSavePdf.Font = new System.Drawing.Font("Rubik Medium", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnSavePdf.Icon = iFOUND.UI.FaIcon.FileArrowDown;
            this.btnSavePdf.IconGap = 4;
            this.btnSavePdf.IconSize = 13.5F;
            this.btnSavePdf.Kind = iFOUND.Controls.ButtonKind.Neutral;
            this.btnSavePdf.AccessibleName = "Save list as PDF";
            this.btnSavePdf.Location = new System.Drawing.Point(344, 29);
            this.btnSavePdf.Name = "btnSavePdf";
            this.btnSavePdf.Size = new System.Drawing.Size(40, 40);
            this.btnSavePdf.TabIndex = 3;
            this.btnSavePdf.Text = "";
            this.tipButtons.SetToolTip(this.btnSavePdf, "Save list as PDF");
            this.btnSavePdf.Click += new System.EventHandler(this.btnSavePdf_Click);
            //
            // btnLogItem
            //
            this.btnLogItem.Font = new System.Drawing.Font("Rubik Medium", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnLogItem.Icon = iFOUND.UI.FaIcon.BoxOpen;
            this.btnLogItem.IconGap = 6;
            this.btnLogItem.IconSize = 13.5F;
            this.btnLogItem.Kind = iFOUND.Controls.ButtonKind.PrimaryOutline;
            this.btnLogItem.Location = new System.Drawing.Point(184, 29);
            this.btnLogItem.Name = "btnLogItem";
            this.btnLogItem.Size = new System.Drawing.Size(152, 40);
            this.btnLogItem.TabIndex = 2;
            this.btnLogItem.Text = "Log found item";
            this.tipButtons.SetToolTip(this.btnLogItem, "Someone turned in an item: add it and choose its locker");
            this.btnLogItem.Click += new System.EventHandler(this.btnLogItem_Click);
            //
            // txtBoxSearch
            //
            this.txtBoxSearch.Font = new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtBoxSearch.Icon = iFOUND.UI.FaIcon.MagnifyingGlass;
            this.txtBoxSearch.Location = new System.Drawing.Point(16, 81);
            this.txtBoxSearch.MaxLength = 100;
            this.txtBoxSearch.Name = "txtBoxSearch";
            this.txtBoxSearch.Placeholder = "Search by name, item number, or locker";
            this.txtBoxSearch.Size = new System.Drawing.Size(368, 40);
            this.txtBoxSearch.TabIndex = 3;
            this.txtBoxSearch.TextChanged += new System.EventHandler(this.txtBoxSearch_TextChanged);
            //
            // chipAll
            //
            this.chipAll.BoldWhenSelected = true;
            this.chipAll.CountInline = true;
            this.chipAll.CountText = "195";
            this.chipAll.Font = new System.Drawing.Font("Rubik Medium", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.chipAll.GroupName = "status";
            this.chipAll.Location = new System.Drawing.Point(16, 133);
            this.chipAll.Name = "chipAll";
            this.chipAll.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.chipAll.Selected = true;
            this.chipAll.Size = new System.Drawing.Size(67, 32);
            this.chipAll.TabIndex = 4;
            this.chipAll.Text = "All";
            this.chipAll.SelectedChanged += new System.EventHandler(this.chipStatus_SelectedChanged);
            //
            // chipInOffice
            //
            this.chipInOffice.BoldWhenSelected = true;
            this.chipInOffice.CountInline = true;
            this.chipInOffice.CountText = "48";
            this.chipInOffice.Font = new System.Drawing.Font("Rubik Medium", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.chipInOffice.GroupName = "status";
            this.chipInOffice.Location = new System.Drawing.Point(89, 133);
            this.chipInOffice.Name = "chipInOffice";
            this.chipInOffice.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.chipInOffice.Size = new System.Drawing.Size(119, 32);
            this.chipInOffice.TabIndex = 5;
            this.chipInOffice.Text = "In the office";
            this.chipInOffice.SelectedChanged += new System.EventHandler(this.chipStatus_SelectedChanged);
            //
            // chipUnderReview
            //
            this.chipUnderReview.BoldWhenSelected = true;
            this.chipUnderReview.CountInline = true;
            this.chipUnderReview.CountText = "4";
            this.chipUnderReview.Font = new System.Drawing.Font("Rubik Medium", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.chipUnderReview.GroupName = "status";
            this.chipUnderReview.Location = new System.Drawing.Point(214, 133);
            this.chipUnderReview.Name = "chipUnderReview";
            this.chipUnderReview.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.chipUnderReview.Size = new System.Drawing.Size(156, 32);
            this.chipUnderReview.TabIndex = 6;
            this.chipUnderReview.Text = "Claim under review";
            this.chipUnderReview.SelectedChanged += new System.EventHandler(this.chipStatus_SelectedChanged);
            //
            // chipReadyPickup
            //
            this.chipReadyPickup.BoldWhenSelected = true;
            this.chipReadyPickup.CountInline = true;
            this.chipReadyPickup.CountText = "2";
            this.chipReadyPickup.Font = new System.Drawing.Font("Rubik Medium", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.chipReadyPickup.GroupName = "status";
            this.chipReadyPickup.Location = new System.Drawing.Point(16, 171);
            this.chipReadyPickup.Name = "chipReadyPickup";
            this.chipReadyPickup.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.chipReadyPickup.Size = new System.Drawing.Size(141, 32);
            this.chipReadyPickup.TabIndex = 7;
            this.chipReadyPickup.Text = "Ready for pickup";
            this.chipReadyPickup.SelectedChanged += new System.EventHandler(this.chipStatus_SelectedChanged);
            //
            // chipReturned
            //
            this.chipReturned.BoldWhenSelected = true;
            this.chipReturned.CountInline = true;
            this.chipReturned.CountText = "118";
            this.chipReturned.Font = new System.Drawing.Font("Rubik Medium", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.chipReturned.GroupName = "status";
            this.chipReturned.Location = new System.Drawing.Point(163, 171);
            this.chipReturned.Name = "chipReturned";
            this.chipReturned.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.chipReturned.Size = new System.Drawing.Size(108, 32);
            this.chipReturned.TabIndex = 8;
            this.chipReturned.Text = "Returned";
            this.chipReturned.SelectedChanged += new System.EventHandler(this.chipStatus_SelectedChanged);
            //
            // chipArchived
            //
            this.chipArchived.BoldWhenSelected = true;
            this.chipArchived.CountInline = true;
            this.chipArchived.CountText = "23";
            this.chipArchived.Font = new System.Drawing.Font("Rubik Medium", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.chipArchived.GroupName = "status";
            this.chipArchived.Location = new System.Drawing.Point(277, 171);
            this.chipArchived.Name = "chipArchived";
            this.chipArchived.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.chipArchived.Size = new System.Drawing.Size(100, 32);
            this.chipArchived.TabIndex = 9;
            this.chipArchived.Text = "Archived";
            this.chipArchived.SelectedChanged += new System.EventHandler(this.chipStatus_SelectedChanged);
            //
            // lblShowing
            //
            this.lblShowing.AutoSize = true;
            this.lblShowing.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblShowing.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblShowing.Location = new System.Drawing.Point(16, 215);
            this.lblShowing.Name = "lblShowing";
            this.lblShowing.Size = new System.Drawing.Size(183, 18);
            this.lblShowing.TabIndex = 10;
            this.lblShowing.Text = "Showing 9 of 195 · newest first";
            //
            // pnlListTopLine
            //
            this.pnlListTopLine.BackRole = iFOUND.UI.ColorRole.Line;
            this.pnlListTopLine.Location = new System.Drawing.Point(0, 245);
            this.pnlListTopLine.Name = "pnlListTopLine";
            this.pnlListTopLine.Size = new System.Drawing.Size(399, 1);
            this.pnlListTopLine.TabIndex = 11;
            //
            // pnlItemsClip
            //
            this.pnlItemsClip.Controls.Add(this.pnlItems);
            this.pnlItemsClip.Location = new System.Drawing.Point(0, 246);
            this.pnlItemsClip.Name = "pnlItemsClip";
            this.pnlItemsClip.Size = new System.Drawing.Size(399, 522);
            this.pnlItemsClip.TabIndex = 12;
            //
            // pnlItems
            //
            this.pnlItems.Controls.Add(this.emptyItems);
            this.pnlItems.Controls.Add(this.btnShowMore);
            this.pnlItems.Location = new System.Drawing.Point(0, 0);
            this.pnlItems.Name = "pnlItems";
            this.pnlItems.Size = new System.Drawing.Size(399, 522);
            this.pnlItems.TabIndex = 0;
            //
            // btnShowMore
            //
            this.btnShowMore.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnShowMore.Kind = iFOUND.Controls.ButtonKind.Neutral;
            this.btnShowMore.Location = new System.Drawing.Point(16, 772);
            this.btnShowMore.Name = "btnShowMore";
            this.btnShowMore.Size = new System.Drawing.Size(367, 42);
            this.btnShowMore.TabIndex = 0;
            this.btnShowMore.Text = "Show more";
            this.btnShowMore.Visible = false;
            this.btnShowMore.Click += new System.EventHandler(this.btnShowMore_Click);
            //
            // emptyItems
            //
            this.emptyItems.Icon = iFOUND.UI.FaIcon.MagnifyingGlass;
            this.emptyItems.IconRole = iFOUND.UI.ColorRole.Ink2;
            this.emptyItems.IconSize = 40F;
            this.emptyItems.Location = new System.Drawing.Point(0, 0);
            this.emptyItems.Message = "Try another word, or pick a different status.";
            this.emptyItems.Name = "emptyItems";
            this.emptyItems.Size = new System.Drawing.Size(399, 300);
            this.emptyItems.TextWidth = 320;
            this.emptyItems.TabIndex = 1;
            this.emptyItems.Title = "No items found";
            this.emptyItems.Visible = false;
            this.emptyItems.ButtonClick += new System.EventHandler(this.emptyItems_ButtonClick);
            //
            // pnlDetail
            //
            this.pnlDetail.BackRole = iFOUND.UI.ColorRole.Bg;
            this.pnlDetail.Controls.Add(this.lblGiveBackHint);
            this.pnlDetail.Controls.Add(this.btnGiveBack);
            this.pnlDetail.Controls.Add(this.btnArchive);
            this.pnlDetail.Controls.Add(this.btnPrintTag);
            this.pnlDetail.Controls.Add(this.btnEdit);
            this.pnlDetail.Controls.Add(this.pnlFooterLine);
            this.pnlDetail.Controls.Add(this.pnlHistory);
            this.pnlDetail.Controls.Add(this.pnlClaim);
            this.pnlDetail.Controls.Add(this.pnlDays);
            this.pnlDetail.Controls.Add(this.pnlFoundAt);
            this.pnlDetail.Controls.Add(this.pnlKeptIn);
            this.pnlDetail.Controls.Add(this.tagItemStatus);
            this.pnlDetail.Controls.Add(this.lblItemName);
            this.pnlDetail.Controls.Add(this.lblItemContext);
            this.pnlDetail.Controls.Add(this.pnlPhoto);
            this.pnlDetail.Location = new System.Drawing.Point(400, 0);
            this.pnlDetail.Name = "pnlDetail";
            this.pnlDetail.Size = new System.Drawing.Size(870, 768);
            this.pnlDetail.TabIndex = 1;
            //
            // pnlPhoto
            //
            this.pnlPhoto.BackRole = iFOUND.UI.ColorRole.Photo;
            this.pnlPhoto.Controls.Add(this.picPhoto);
            this.pnlPhoto.Controls.Add(this.lblPhoto);
            this.pnlPhoto.Controls.Add(this.icoPhoto);
            this.pnlPhoto.CornerRadius = 4;
            this.pnlPhoto.Location = new System.Drawing.Point(24, 20);
            this.pnlPhoto.Name = "pnlPhoto";
            this.pnlPhoto.Size = new System.Drawing.Size(822, 130);
            this.pnlPhoto.TabIndex = 0;
            //
            // picPhoto
            //
            this.picPhoto.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picPhoto.Location = new System.Drawing.Point(0, 0);
            this.picPhoto.Name = "picPhoto";
            this.picPhoto.PlaceholderIcon = iFOUND.UI.FaIcon.Camera;
            this.picPhoto.Size = new System.Drawing.Size(822, 130);
            this.picPhoto.TabIndex = 2;
            this.picPhoto.Visible = false;
            //
            // icoPhoto
            //
            this.icoPhoto.Icon = iFOUND.UI.FaIcon.Camera;
            this.icoPhoto.IconSize = 24F;
            this.icoPhoto.Location = new System.Drawing.Point(395, 39);
            this.icoPhoto.Name = "icoPhoto";
            this.icoPhoto.Size = new System.Drawing.Size(32, 28);
            this.icoPhoto.TabIndex = 0;
            //
            // lblPhoto
            //
            this.lblPhoto.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPhoto.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblPhoto.Location = new System.Drawing.Point(311, 70);
            this.lblPhoto.Name = "lblPhoto";
            this.lblPhoto.Size = new System.Drawing.Size(200, 19);
            this.lblPhoto.TabIndex = 1;
            this.lblPhoto.Text = "Item photo";
            this.lblPhoto.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            //
            // lblItemContext
            //
            this.lblItemContext.AutoSize = true;
            this.lblItemContext.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblItemContext.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblItemContext.Location = new System.Drawing.Point(24, 163);
            this.lblItemContext.Name = "lblItemContext";
            this.lblItemContext.Size = new System.Drawing.Size(140, 19);
            this.lblItemContext.TabIndex = 1;
            this.lblItemContext.Text = "Item LF-0142 · Bottles";
            //
            // lblItemName
            //
            this.lblItemName.AutoEllipsis = true;
            this.lblItemName.Font = new System.Drawing.Font("Rubik SemiBold", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblItemName.Location = new System.Drawing.Point(24, 183);
            this.lblItemName.Name = "lblItemName";
            this.lblItemName.Size = new System.Drawing.Size(660, 28);
            this.lblItemName.TabIndex = 2;
            this.lblItemName.Text = "Blue Aquaflask 32oz";
            //
            // tagItemStatus
            //
            this.tagItemStatus.Location = new System.Drawing.Point(718, 164);
            this.tagItemStatus.Name = "tagItemStatus";
            this.tagItemStatus.Size = new System.Drawing.Size(128, 20);
            this.tagItemStatus.Status = iFOUND.Controls.TagStatus.UnderReview;
            this.tagItemStatus.TabIndex = 3;
            this.tagItemStatus.Text = "Claim under review";
            //
            // pnlKeptIn
            //
            this.pnlKeptIn.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlKeptIn.Controls.Add(this.lblKeptIn);
            this.pnlKeptIn.Controls.Add(this.lblKeptInKey);
            this.pnlKeptIn.CornerRadius = 4;
            this.pnlKeptIn.Location = new System.Drawing.Point(24, 226);
            this.pnlKeptIn.Name = "pnlKeptIn";
            this.pnlKeptIn.Size = new System.Drawing.Size(266, 62);
            this.pnlKeptIn.TabIndex = 4;
            //
            // lblKeptInKey
            //
            this.lblKeptInKey.AutoSize = true;
            this.lblKeptInKey.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblKeptInKey.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblKeptInKey.Location = new System.Drawing.Point(15, 11);
            this.lblKeptInKey.Name = "lblKeptInKey";
            this.lblKeptInKey.Size = new System.Drawing.Size(45, 18);
            this.lblKeptInKey.TabIndex = 0;
            this.lblKeptInKey.Text = "Kept in";
            //
            // lblKeptIn
            //
            this.lblKeptIn.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblKeptIn.AutoEllipsis = true;
            this.lblKeptIn.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblKeptIn.Location = new System.Drawing.Point(15, 29);
            this.lblKeptIn.Name = "lblKeptIn";
            this.lblKeptIn.Size = new System.Drawing.Size(238, 22);
            this.lblKeptIn.TabIndex = 1;
            this.lblKeptIn.Text = "Locker L-07";
            //
            // pnlFoundAt
            //
            this.pnlFoundAt.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlFoundAt.Controls.Add(this.lblFoundAt);
            this.pnlFoundAt.Controls.Add(this.lblFoundAtKey);
            this.pnlFoundAt.CornerRadius = 4;
            this.pnlFoundAt.Location = new System.Drawing.Point(302, 226);
            this.pnlFoundAt.Name = "pnlFoundAt";
            this.pnlFoundAt.Size = new System.Drawing.Size(266, 62);
            this.pnlFoundAt.TabIndex = 5;
            //
            // lblFoundAtKey
            //
            this.lblFoundAtKey.AutoSize = true;
            this.lblFoundAtKey.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblFoundAtKey.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblFoundAtKey.Location = new System.Drawing.Point(15, 11);
            this.lblFoundAtKey.Name = "lblFoundAtKey";
            this.lblFoundAtKey.Size = new System.Drawing.Size(55, 18);
            this.lblFoundAtKey.TabIndex = 0;
            this.lblFoundAtKey.Text = "Found at";
            //
            // lblFoundAt
            //
            this.lblFoundAt.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFoundAt.AutoEllipsis = true;
            this.lblFoundAt.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblFoundAt.Location = new System.Drawing.Point(15, 29);
            this.lblFoundAt.Name = "lblFoundAt";
            this.lblFoundAt.Size = new System.Drawing.Size(238, 22);
            this.lblFoundAt.TabIndex = 1;
            this.lblFoundAt.Text = "Library, 2nd floor";
            //
            // pnlDays
            //
            this.pnlDays.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlDays.Controls.Add(this.lblDays);
            this.pnlDays.Controls.Add(this.lblDaysKey);
            this.pnlDays.CornerRadius = 4;
            this.pnlDays.Location = new System.Drawing.Point(580, 226);
            this.pnlDays.Name = "pnlDays";
            this.pnlDays.Size = new System.Drawing.Size(266, 62);
            this.pnlDays.TabIndex = 6;
            //
            // lblDaysKey
            //
            this.lblDaysKey.AutoSize = true;
            this.lblDaysKey.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblDaysKey.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblDaysKey.Location = new System.Drawing.Point(15, 11);
            this.lblDaysKey.Name = "lblDaysKey";
            this.lblDaysKey.Size = new System.Drawing.Size(98, 18);
            this.lblDaysKey.TabIndex = 0;
            this.lblDaysKey.Text = "In the office for";
            //
            // lblDays
            //
            this.lblDays.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDays.AutoEllipsis = true;
            this.lblDays.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblDays.Location = new System.Drawing.Point(15, 29);
            this.lblDays.Name = "lblDays";
            this.lblDays.Size = new System.Drawing.Size(238, 22);
            this.lblDays.TabIndex = 1;
            this.lblDays.Text = "9 of 60 days";
            //
            // pnlClaim
            //
            this.pnlClaim.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlClaim.Controls.Add(this.btnOpenClaim);
            this.pnlClaim.Controls.Add(this.lblClaim);
            this.pnlClaim.Controls.Add(this.icoClaim);
            this.pnlClaim.CornerRadius = 4;
            this.pnlClaim.Location = new System.Drawing.Point(24, 301);
            this.pnlClaim.Name = "pnlClaim";
            this.pnlClaim.Size = new System.Drawing.Size(822, 58);
            this.pnlClaim.TabIndex = 7;
            //
            // icoClaim
            //
            this.icoClaim.Icon = iFOUND.UI.FaIcon.UserCheck;
            this.icoClaim.Location = new System.Drawing.Point(15, 20);
            this.icoClaim.Name = "icoClaim";
            this.icoClaim.Size = new System.Drawing.Size(22, 20);
            this.icoClaim.TabIndex = 0;
            //
            // lblClaim
            //
            this.lblClaim.AutoEllipsis = true;
            this.lblClaim.Location = new System.Drawing.Point(47, 19);
            this.lblClaim.Name = "lblClaim";
            this.lblClaim.Size = new System.Drawing.Size(632, 19);
            this.lblClaim.TabIndex = 1;
            this.lblClaim.Text = "Kim Lim sent a claim for this item (CL-2026-0035). It is waiting for review.";
            //
            // btnOpenClaim
            //
            this.btnOpenClaim.Font = new System.Drawing.Font("Rubik Medium", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnOpenClaim.Icon = iFOUND.UI.FaIcon.ArrowRight;
            this.btnOpenClaim.IconAfterText = true;
            this.btnOpenClaim.IconGap = 3;
            this.btnOpenClaim.IconSize = 12F;
            this.btnOpenClaim.Kind = iFOUND.Controls.ButtonKind.Neutral;
            this.btnOpenClaim.Location = new System.Drawing.Point(691, 10);
            this.btnOpenClaim.Name = "btnOpenClaim";
            this.btnOpenClaim.Size = new System.Drawing.Size(121, 36);
            this.btnOpenClaim.TabIndex = 2;
            this.btnOpenClaim.Text = "Open claim";
            this.btnOpenClaim.Click += new System.EventHandler(this.btnOpenClaim_Click);
            //
            // pnlHistory
            //
            this.pnlHistory.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlHistory.Controls.Add(this.pnlHistoryRows);
            this.pnlHistory.Controls.Add(this.lblHistoryHead);
            this.pnlHistory.CornerRadius = 4;
            this.pnlHistory.Location = new System.Drawing.Point(24, 373);
            this.pnlHistory.Name = "pnlHistory";
            this.pnlHistory.Size = new System.Drawing.Size(822, 128);
            this.pnlHistory.TabIndex = 8;
            //
            // lblHistoryHead
            //
            this.lblHistoryHead.AutoSize = true;
            this.lblHistoryHead.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblHistoryHead.Location = new System.Drawing.Point(17, 11);
            this.lblHistoryHead.Name = "lblHistoryHead";
            this.lblHistoryHead.Size = new System.Drawing.Size(58, 19);
            this.lblHistoryHead.TabIndex = 0;
            this.lblHistoryHead.Text = "History";
            //
            // pnlHistoryRows
            //
            this.pnlHistoryRows.Location = new System.Drawing.Point(17, 41);
            this.pnlHistoryRows.Name = "pnlHistoryRows";
            this.pnlHistoryRows.Size = new System.Drawing.Size(788, 73);
            this.pnlHistoryRows.TabIndex = 1;
            //
            // pnlFooterLine
            //
            this.pnlFooterLine.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlFooterLine.BackRole = iFOUND.UI.ColorRole.Line;
            this.pnlFooterLine.Location = new System.Drawing.Point(24, 677);
            this.pnlFooterLine.Name = "pnlFooterLine";
            this.pnlFooterLine.Size = new System.Drawing.Size(822, 1);
            this.pnlFooterLine.TabIndex = 9;
            //
            // btnEdit
            //
            this.btnEdit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnEdit.Icon = iFOUND.UI.FaIcon.Pen;
            this.btnEdit.Location = new System.Drawing.Point(24, 690);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(136, 42);
            this.btnEdit.TabIndex = 10;
            this.btnEdit.Text = "Edit details";
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            //
            // btnPrintTag
            //
            this.btnPrintTag.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnPrintTag.Font =new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnPrintTag.Icon = iFOUND.UI.FaIcon.Print;
            this.btnPrintTag.Kind = iFOUND.Controls.ButtonKind.Neutral;
            this.btnPrintTag.Location = new System.Drawing.Point(169, 690);
            this.btnPrintTag.Name = "btnPrintTag";
            this.btnPrintTag.Size = new System.Drawing.Size(159, 42);
            this.btnPrintTag.TabIndex = 11;
            this.btnPrintTag.Text = "Print locker tag";
            this.btnPrintTag.Click += new System.EventHandler(this.btnPrintTag_Click);
            //
            // btnArchive
            //
            this.btnArchive.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnArchive.Font =new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnArchive.Icon = iFOUND.UI.FaIcon.BoxArchive;
            this.btnArchive.Kind = iFOUND.Controls.ButtonKind.Neutral;
            this.btnArchive.Location = new System.Drawing.Point(338, 690);
            this.btnArchive.Name = "btnArchive";
            this.btnArchive.Size = new System.Drawing.Size(163, 42);
            this.btnArchive.TabIndex = 12;
            this.btnArchive.Text = "Move to archive";
            this.btnArchive.Click += new System.EventHandler(this.btnArchive_Click);
            //
            // btnGiveBack
            //
            this.btnGiveBack.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGiveBack.Icon =iFOUND.UI.FaIcon.HandHolding;
            this.btnGiveBack.Kind = iFOUND.Controls.ButtonKind.Decline;
            this.btnGiveBack.Location = new System.Drawing.Point(615, 690);
            this.btnGiveBack.Name = "btnGiveBack";
            this.btnGiveBack.Size = new System.Drawing.Size(231, 42);
            this.btnGiveBack.TabIndex = 13;
            this.btnGiveBack.Text = "Give back without a claim";
            this.btnGiveBack.Click += new System.EventHandler(this.btnGiveBack_Click);
            //
            // lblGiveBackHint
            //
            this.lblGiveBackHint.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblGiveBackHint.Font =new System.Drawing.Font("Nunito Sans", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblGiveBackHint.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblGiveBackHint.Location = new System.Drawing.Point(546, 736);
            this.lblGiveBackHint.Name = "lblGiveBackHint";
            this.lblGiveBackHint.Size = new System.Drawing.Size(300, 17);
            this.lblGiveBackHint.TabIndex = 14;
            this.lblGiveBackHint.Text = "Needs a reason. Saved in the activity log.";
            this.lblGiveBackHint.TextAlign = System.Drawing.ContentAlignment.TopRight;
            //
            // printTagDocument
            //
            this.printTagDocument.DocumentName = "iFOUND item tag";
            this.printTagDocument.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printTagDocument_PrintPage);
            //
            // printListDocument
            //
            this.printListDocument.DocumentName = "iFOUND items";
            this.printListDocument.BeginPrint += new System.Drawing.Printing.PrintEventHandler(this.printListDocument_BeginPrint);
            this.printListDocument.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printListDocument_PrintPage);
            //
            // saveListPdfDialog
            //
            this.saveListPdfDialog.DefaultExt = "pdf";
            this.saveListPdfDialog.Filter = "PDF files (*.pdf)|*.pdf";
            this.saveListPdfDialog.Title = "Save the list as PDF";
            //
            // AllItemsForm
            //
            this.ClientSize = new System.Drawing.Size(1270, 768);
            this.Controls.Add(this.pnlDetail);
            this.Controls.Add(this.pnlList);
            this.Name = "AllItemsForm";
            this.Text = "All items";
            this.Resize += new System.EventHandler(this.AllItemsForm_Resize);
            this.pnlList.ResumeLayout(false);
            this.pnlList.PerformLayout();
            this.pnlItemsClip.ResumeLayout(false);
            this.pnlItems.ResumeLayout(false);
            this.pnlDetail.ResumeLayout(false);
            this.pnlDetail.PerformLayout();
            this.pnlPhoto.ResumeLayout(false);
            this.pnlKeptIn.ResumeLayout(false);
            this.pnlKeptIn.PerformLayout();
            this.pnlFoundAt.ResumeLayout(false);
            this.pnlFoundAt.PerformLayout();
            this.pnlDays.ResumeLayout(false);
            this.pnlDays.PerformLayout();
            this.pnlClaim.ResumeLayout(false);
            this.pnlHistory.ResumeLayout(false);
            this.pnlHistory.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private iFOUND.Controls.ThemedPanel pnlList;
        private iFOUND.Controls.ThemedLabel lblContext;
        private iFOUND.Controls.ThemedLabel lblTitle;
        private iFOUND.Controls.ActionButton btnSavePdf;
        private iFOUND.Controls.ActionButton btnLogItem;
        private System.Windows.Forms.ToolTip tipButtons;
        private iFOUND.Controls.InputBox txtBoxSearch;
        private iFOUND.Controls.Chip chipAll;
        private iFOUND.Controls.Chip chipInOffice;
        private iFOUND.Controls.Chip chipUnderReview;
        private iFOUND.Controls.Chip chipReadyPickup;
        private iFOUND.Controls.Chip chipReturned;
        private iFOUND.Controls.Chip chipArchived;
        private iFOUND.Controls.ThemedLabel lblShowing;
        private iFOUND.Controls.ThemedPanel pnlListTopLine;
        private iFOUND.Controls.ThemedPanel pnlItemsClip;
        private iFOUND.Controls.ThemedPanel pnlItems;
        private iFOUND.Controls.ActionButton btnShowMore;
        private iFOUND.Controls.EmptyState emptyItems;
        private iFOUND.Controls.ThemedPanel pnlDetail;
        private iFOUND.Controls.ThemedPanel pnlPhoto;
        private iFOUND.Controls.PhotoBox picPhoto;
        private iFOUND.Controls.IconBox icoPhoto;
        private iFOUND.Controls.ThemedLabel lblPhoto;
        private iFOUND.Controls.ThemedLabel lblItemContext;
        private iFOUND.Controls.ThemedLabel lblItemName;
        private iFOUND.Controls.StatusTag tagItemStatus;
        private iFOUND.Controls.ThemedPanel pnlKeptIn;
        private iFOUND.Controls.ThemedLabel lblKeptInKey;
        private iFOUND.Controls.ThemedLabel lblKeptIn;
        private iFOUND.Controls.ThemedPanel pnlFoundAt;
        private iFOUND.Controls.ThemedLabel lblFoundAtKey;
        private iFOUND.Controls.ThemedLabel lblFoundAt;
        private iFOUND.Controls.ThemedPanel pnlDays;
        private iFOUND.Controls.ThemedLabel lblDaysKey;
        private iFOUND.Controls.ThemedLabel lblDays;
        private iFOUND.Controls.ThemedPanel pnlClaim;
        private iFOUND.Controls.IconBox icoClaim;
        private iFOUND.Controls.ThemedLabel lblClaim;
        private iFOUND.Controls.ActionButton btnOpenClaim;
        private iFOUND.Controls.ThemedPanel pnlHistory;
        private iFOUND.Controls.ThemedLabel lblHistoryHead;
        private iFOUND.Controls.ThemedPanel pnlHistoryRows;
        private iFOUND.Controls.ThemedPanel pnlFooterLine;
        private iFOUND.Controls.ActionButton btnEdit;
        private iFOUND.Controls.ActionButton btnPrintTag;
        private System.Drawing.Printing.PrintDocument printTagDocument;
        private System.Drawing.Printing.PrintDocument printListDocument;
        private System.Windows.Forms.SaveFileDialog saveListPdfDialog;
        private iFOUND.Controls.ActionButton btnArchive;
        private iFOUND.Controls.ActionButton btnGiveBack;
        private iFOUND.Controls.ThemedLabel lblGiveBackHint;
    }
}
