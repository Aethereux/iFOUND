namespace iFOUND
{
    partial class MyTicketsForm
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
            this.pnlListHeader = new iFOUND.Controls.ThemedPanel();
            this.lblListContext = new iFOUND.Controls.ThemedLabel();
            this.lblListTitle = new iFOUND.Controls.ThemedLabel();
            this.txtBoxSearch = new iFOUND.Controls.InputBox();
            this.lblShow = new iFOUND.Controls.ThemedLabel();
            this.cboStatus = new iFOUND.Controls.ThemedComboBox();
            this.lblNoResults = new iFOUND.Controls.ThemedLabel();
            this.pnlClaims = new iFOUND.Controls.ThemedPanel();
            this.pnlListFooter = new iFOUND.Controls.ThemedPanel();
            this.icoFooterInfo = new iFOUND.Controls.IconBox();
            this.lblOpenClaims = new iFOUND.Controls.ThemedLabel();
            this.lblContext = new iFOUND.Controls.ThemedLabel();
            this.lblTitle = new iFOUND.Controls.ThemedLabel();
            this.pnlTicket = new iFOUND.Controls.ThemedPanel();
            this.pnlTicketHead = new iFOUND.Controls.ThemedPanel();
            this.logoTicket = new iFOUND.Controls.LogoMark();
            this.lblTicketBrand = new iFOUND.Controls.ThemedLabel();
            this.lblTicketOffice = new iFOUND.Controls.ThemedLabel();
            this.lblTicketNoCaption = new iFOUND.Controls.ThemedLabel();
            this.lblTicketNumber = new iFOUND.Controls.ThemedLabel();
            this.pnlTicketDivider = new iFOUND.Controls.ThemedPanel();
            this.lblItemCaption = new iFOUND.Controls.ThemedLabel();
            this.lblTicketItem = new iFOUND.Controls.ThemedLabel();
            this.lblForCaption = new iFOUND.Controls.ThemedLabel();
            this.lblTicketFor = new iFOUND.Controls.ThemedLabel();
            this.lblPickUpCaption = new iFOUND.Controls.ThemedLabel();
            this.lblTicketPickUp = new iFOUND.Controls.ThemedLabel();
            this.pnlShowId = new iFOUND.Controls.ThemedPanel();
            this.icoShowId = new iFOUND.Controls.IconBox();
            this.lblShowId = new iFOUND.Controls.ThemedLabel();
            this.pnlExpiryNote = new iFOUND.Controls.ThemedPanel();
            this.icoClock = new iFOUND.Controls.IconBox();
            this.lblExpiry1 = new iFOUND.Controls.ThemedLabel();
            this.lblExpiryDate = new iFOUND.Controls.ThemedLabel();
            this.lblExpiry2 = new iFOUND.Controls.ThemedLabel();
            this.lblExpiry3 = new iFOUND.Controls.ThemedLabel();
            this.btnSavePdf = new iFOUND.Controls.ActionButton();
            this.pnlProgress = new iFOUND.Controls.ThemedPanel();
            this.lblProgressTitle = new iFOUND.Controls.ThemedLabel();
            this.pnlSteps = new iFOUND.Controls.ThemedPanel();
            this.emptyClaims = new iFOUND.Controls.EmptyState();
            this.printTicket = new System.Drawing.Printing.PrintDocument();
            this.dlgSavePdf = new System.Windows.Forms.SaveFileDialog();
            this.pnlList.SuspendLayout();
            this.pnlListHeader.SuspendLayout();
            this.pnlListFooter.SuspendLayout();
            this.pnlTicket.SuspendLayout();
            this.pnlTicketHead.SuspendLayout();
            this.pnlShowId.SuspendLayout();
            this.pnlExpiryNote.SuspendLayout();
            this.pnlProgress.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlList
            //
            this.pnlList.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlList.BorderSides = iFOUND.Controls.BorderSides.Right;
            this.pnlList.Controls.Add(this.pnlListHeader);
            this.pnlList.Controls.Add(this.lblNoResults);
            this.pnlList.Controls.Add(this.pnlClaims);
            this.pnlList.Controls.Add(this.pnlListFooter);
            this.pnlList.Location = new System.Drawing.Point(0, 0);
            this.pnlList.Name = "pnlList";
            this.pnlList.Size = new System.Drawing.Size(340, 768);
            this.pnlList.TabIndex = 0;
            //
            // pnlListHeader
            //
            this.pnlListHeader.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlListHeader.BorderSides = iFOUND.Controls.BorderSides.Bottom;
            this.pnlListHeader.Controls.Add(this.lblListContext);
            this.pnlListHeader.Controls.Add(this.lblListTitle);
            this.pnlListHeader.Controls.Add(this.txtBoxSearch);
            this.pnlListHeader.Controls.Add(this.lblShow);
            this.pnlListHeader.Controls.Add(this.cboStatus);
            this.pnlListHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlListHeader.Name = "pnlListHeader";
            this.pnlListHeader.Size = new System.Drawing.Size(339, 187);
            this.pnlListHeader.TabIndex = 0;
            //
            // lblListContext
            //
            this.lblListContext.AutoSize = true;
            this.lblListContext.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblListContext.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblListContext.Location = new System.Drawing.Point(16, 19);
            this.lblListContext.Name = "lblListContext";
            this.lblListContext.Size = new System.Drawing.Size(150, 18);
            this.lblListContext.TabIndex = 0;
            this.lblListContext.Text = "Items you said are yours";
            //
            // lblListTitle
            //
            this.lblListTitle.AutoSize = true;
            this.lblListTitle.Font = new System.Drawing.Font("Rubik SemiBold", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblListTitle.Location = new System.Drawing.Point(16, 37);
            this.lblListTitle.Name = "lblListTitle";
            this.lblListTitle.Size = new System.Drawing.Size(113, 29);
            this.lblListTitle.TabIndex = 1;
            this.lblListTitle.Text = "My claims";
            //
            // txtBoxSearch
            //
            this.txtBoxSearch.Font = new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtBoxSearch.Icon = iFOUND.UI.FaIcon.MagnifyingGlass;
            this.txtBoxSearch.Location = new System.Drawing.Point(16, 83);
            this.txtBoxSearch.Name = "txtBoxSearch";
            this.txtBoxSearch.Placeholder = "Search by item, claim or ticket number";
            this.txtBoxSearch.Size = new System.Drawing.Size(307, 40);
            this.txtBoxSearch.TabIndex = 2;
            this.txtBoxSearch.TextChanged += new System.EventHandler(this.txtBoxSearch_TextChanged);
            //
            // lblShow
            //
            this.lblShow.AutoSize = true;
            this.lblShow.Font = new System.Drawing.Font("Rubik Medium", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblShow.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblShow.Location = new System.Drawing.Point(16, 143);
            this.lblShow.Name = "lblShow";
            this.lblShow.Size = new System.Drawing.Size(36, 16);
            this.lblShow.TabIndex = 3;
            this.lblShow.Text = "Show";
            //
            // cboStatus
            //
            this.cboStatus.ItemHeight = 34;
            this.cboStatus.Items.AddRange(new object[] {
            "All",
            "Under review",
            "Ready for pickup",
            "Returned",
            "Closed"});
            this.cboStatus.Location = new System.Drawing.Point(64, 131);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(259, 40);
            this.cboStatus.TabIndex = 4;
            this.cboStatus.SelectedIndexChanged += new System.EventHandler(this.cboStatus_SelectedIndexChanged);
            //
            // lblNoResults
            //
            this.lblNoResults.AutoSize = true;
            this.lblNoResults.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblNoResults.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblNoResults.Location = new System.Drawing.Point(16, 203);
            this.lblNoResults.Name = "lblNoResults";
            this.lblNoResults.Size = new System.Drawing.Size(230, 18);
            this.lblNoResults.TabIndex = 1;
            this.lblNoResults.Text = "No claims match your search.";
            this.lblNoResults.Visible = false;
            //
            // pnlClaims
            //
            this.pnlClaims.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlClaims.AutoScroll = true;
            this.pnlClaims.Location = new System.Drawing.Point(0, 187);
            this.pnlClaims.Name = "pnlClaims";
            this.pnlClaims.Size = new System.Drawing.Size(339, 538);
            this.pnlClaims.TabIndex = 2;
            //
            // pnlListFooter
            //
            this.pnlListFooter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlListFooter.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlListFooter.BorderSides = iFOUND.Controls.BorderSides.Top;
            this.pnlListFooter.Controls.Add(this.icoFooterInfo);
            this.pnlListFooter.Controls.Add(this.lblOpenClaims);
            this.pnlListFooter.Location = new System.Drawing.Point(0, 725);
            this.pnlListFooter.Name = "pnlListFooter";
            this.pnlListFooter.Size = new System.Drawing.Size(339, 43);
            this.pnlListFooter.TabIndex = 3;
            //
            // icoFooterInfo
            //
            this.icoFooterInfo.IconSize = 13F;
            this.icoFooterInfo.Location = new System.Drawing.Point(15, 14);
            this.icoFooterInfo.Name = "icoFooterInfo";
            this.icoFooterInfo.Size = new System.Drawing.Size(16, 16);
            this.icoFooterInfo.TabIndex = 0;
            //
            // lblOpenClaims
            //
            this.lblOpenClaims.AutoSize = true;
            this.lblOpenClaims.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblOpenClaims.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblOpenClaims.Location = new System.Drawing.Point(37, 13);
            this.lblOpenClaims.Name = "lblOpenClaims";
            this.lblOpenClaims.Size = new System.Drawing.Size(165, 18);
            this.lblOpenClaims.TabIndex = 1;
            this.lblOpenClaims.Text = "You have 1 of 3 open claims.";
            //
            // lblContext
            //
            this.lblContext.AutoSize = true;
            this.lblContext.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblContext.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblContext.Location = new System.Drawing.Point(364, 19);
            this.lblContext.Name = "lblContext";
            this.lblContext.Size = new System.Drawing.Size(250, 18);
            this.lblContext.TabIndex = 1;
            this.lblContext.Text = "Claim CL-2026-0031 · sent Nov 28, 3:42 PM";
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Rubik SemiBold", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTitle.Location = new System.Drawing.Point(364, 37);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(233, 29);
            this.lblTitle.TabIndex = 2;
            this.lblTitle.Text = "Casio fx-991ES Plus";
            //
            // pnlTicket
            //
            this.pnlTicket.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlTicket.Controls.Add(this.pnlTicketHead);
            this.pnlTicket.Controls.Add(this.lblTicketNoCaption);
            this.pnlTicket.Controls.Add(this.lblTicketNumber);
            this.pnlTicket.Controls.Add(this.pnlTicketDivider);
            this.pnlTicket.Controls.Add(this.lblItemCaption);
            this.pnlTicket.Controls.Add(this.lblTicketItem);
            this.pnlTicket.Controls.Add(this.lblForCaption);
            this.pnlTicket.Controls.Add(this.lblTicketFor);
            this.pnlTicket.Controls.Add(this.lblPickUpCaption);
            this.pnlTicket.Controls.Add(this.lblTicketPickUp);
            this.pnlTicket.Controls.Add(this.pnlShowId);
            this.pnlTicket.CornerRadius = 4;
            this.pnlTicket.Location = new System.Drawing.Point(364, 83);
            this.pnlTicket.Name = "pnlTicket";
            this.pnlTicket.Size = new System.Drawing.Size(480, 292);
            this.pnlTicket.TabIndex = 3;
            //
            // pnlTicketHead
            //
            this.pnlTicketHead.BackRole = iFOUND.UI.ColorRole.StiBlue;
            this.pnlTicketHead.Controls.Add(this.logoTicket);
            this.pnlTicketHead.Controls.Add(this.lblTicketBrand);
            this.pnlTicketHead.Controls.Add(this.lblTicketOffice);
            this.pnlTicketHead.Location = new System.Drawing.Point(1, 1);
            this.pnlTicketHead.Name = "pnlTicketHead";
            this.pnlTicketHead.Size = new System.Drawing.Size(478, 60);
            this.pnlTicketHead.TabIndex = 0;
            //
            // logoTicket
            //
            this.logoTicket.Location = new System.Drawing.Point(16, 12);
            this.logoTicket.Name = "logoTicket";
            this.logoTicket.Size = new System.Drawing.Size(36, 36);
            this.logoTicket.TabIndex = 0;
            //
            // lblTicketBrand
            //
            this.lblTicketBrand.AutoSize = true;
            this.lblTicketBrand.Font = new System.Drawing.Font("Rubik ExtraBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTicketBrand.ForeRole = iFOUND.UI.ColorRole.White;
            this.lblTicketBrand.Location = new System.Drawing.Point(64, 10);
            this.lblTicketBrand.Name = "lblTicketBrand";
            this.lblTicketBrand.Size = new System.Drawing.Size(175, 19);
            this.lblTicketBrand.TabIndex = 1;
            this.lblTicketBrand.Text = "iFOUND · Claim Ticket";
            //
            // lblTicketOffice
            //
            this.lblTicketOffice.AutoSize = true;
            this.lblTicketOffice.Font = new System.Drawing.Font("Nunito Sans", 12.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTicketOffice.ForeRole = iFOUND.UI.ColorRole.White;
            this.lblTicketOffice.Location = new System.Drawing.Point(64, 31);
            this.lblTicketOffice.Name = "lblTicketOffice";
            this.lblTicketOffice.Size = new System.Drawing.Size(132, 17);
            this.lblTicketOffice.TabIndex = 2;
            this.lblTicketOffice.Text = "STI Lost & Found Office";
            //
            // lblTicketNoCaption
            //
            this.lblTicketNoCaption.AutoSize = true;
            this.lblTicketNoCaption.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTicketNoCaption.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblTicketNoCaption.Location = new System.Drawing.Point(17, 75);
            this.lblTicketNoCaption.Name = "lblTicketNoCaption";
            this.lblTicketNoCaption.Size = new System.Drawing.Size(85, 18);
            this.lblTicketNoCaption.TabIndex = 1;
            this.lblTicketNoCaption.Text = "Ticket number";
            //
            // lblTicketNumber
            //
            this.lblTicketNumber.AutoSize = true;
            this.lblTicketNumber.Font = new System.Drawing.Font("Rubik", 34F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblTicketNumber.ForeRole = iFOUND.UI.ColorRole.Link;
            this.lblTicketNumber.Location = new System.Drawing.Point(16, 89);
            this.lblTicketNumber.Name = "lblTicketNumber";
            this.lblTicketNumber.Size = new System.Drawing.Size(250, 41);
            this.lblTicketNumber.TabIndex = 2;
            this.lblTicketNumber.Text = "CT-2026-0031";
            //
            // pnlTicketDivider
            //
            this.pnlTicketDivider.Location = new System.Drawing.Point(17, 144);
            this.pnlTicketDivider.Name = "pnlTicketDivider";
            this.pnlTicketDivider.Size = new System.Drawing.Size(446, 2);
            this.pnlTicketDivider.TabIndex = 3;
            this.pnlTicketDivider.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlTicketDivider_Paint);
            //
            // lblItemCaption
            //
            this.lblItemCaption.AutoSize = true;
            this.lblItemCaption.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblItemCaption.Location = new System.Drawing.Point(17, 157);
            this.lblItemCaption.Name = "lblItemCaption";
            this.lblItemCaption.Size = new System.Drawing.Size(31, 19);
            this.lblItemCaption.TabIndex = 4;
            this.lblItemCaption.Text = "Item";
            //
            // lblTicketItem
            //
            this.lblTicketItem.AutoSize = true;
            this.lblTicketItem.Font = new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblTicketItem.Location = new System.Drawing.Point(119, 157);
            this.lblTicketItem.Name = "lblTicketItem";
            this.lblTicketItem.Size = new System.Drawing.Size(200, 19);
            this.lblTicketItem.TabIndex = 5;
            this.lblTicketItem.Text = "Casio fx-991ES Plus (LF-0141)";
            //
            // lblForCaption
            //
            this.lblForCaption.AutoSize = true;
            this.lblForCaption.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblForCaption.Location = new System.Drawing.Point(17, 182);
            this.lblForCaption.Name = "lblForCaption";
            this.lblForCaption.Size = new System.Drawing.Size(24, 19);
            this.lblForCaption.TabIndex = 6;
            this.lblForCaption.Text = "For";
            //
            // lblTicketFor
            //
            this.lblTicketFor.AutoSize = true;
            this.lblTicketFor.Font = new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblTicketFor.Location = new System.Drawing.Point(119, 182);
            this.lblTicketFor.Name = "lblTicketFor";
            this.lblTicketFor.Size = new System.Drawing.Size(168, 19);
            this.lblTicketFor.TabIndex = 7;
            this.lblTicketFor.Text = "Ana Lopez, 02000187654";
            //
            // lblPickUpCaption
            //
            this.lblPickUpCaption.AutoSize = true;
            this.lblPickUpCaption.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblPickUpCaption.Location = new System.Drawing.Point(17, 207);
            this.lblPickUpCaption.Name = "lblPickUpCaption";
            this.lblPickUpCaption.Size = new System.Drawing.Size(66, 19);
            this.lblPickUpCaption.TabIndex = 8;
            this.lblPickUpCaption.Text = "Pick up by";
            //
            // lblTicketPickUp
            //
            this.lblTicketPickUp.AutoSize = true;
            this.lblTicketPickUp.Font = new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblTicketPickUp.Location = new System.Drawing.Point(119, 207);
            this.lblTicketPickUp.Name = "lblTicketPickUp";
            this.lblTicketPickUp.Size = new System.Drawing.Size(143, 19);
            this.lblTicketPickUp.TabIndex = 9;
            this.lblTicketPickUp.Text = "Dec 9, 2026, 5:00 PM";
            //
            // pnlShowId
            //
            this.pnlShowId.BackRole = iFOUND.UI.ColorRole.Surface2;
            this.pnlShowId.Controls.Add(this.icoShowId);
            this.pnlShowId.Controls.Add(this.lblShowId);
            this.pnlShowId.CornerRadius = 4;
            this.pnlShowId.Location = new System.Drawing.Point(17, 238);
            this.pnlShowId.Name = "pnlShowId";
            this.pnlShowId.Size = new System.Drawing.Size(446, 37);
            this.pnlShowId.TabIndex = 10;
            //
            // icoShowId
            //
            this.icoShowId.ForeRole = iFOUND.UI.ColorRole.Link;
            this.icoShowId.Icon = iFOUND.UI.FaIcon.IdCard;
            this.icoShowId.IconSize = 13.5F;
            this.icoShowId.Location = new System.Drawing.Point(11, 10);
            this.icoShowId.Name = "icoShowId";
            this.icoShowId.Size = new System.Drawing.Size(18, 18);
            this.icoShowId.TabIndex = 0;
            //
            // lblShowId
            //
            this.lblShowId.AutoSize = true;
            this.lblShowId.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblShowId.Location = new System.Drawing.Point(37, 8);
            this.lblShowId.Name = "lblShowId";
            this.lblShowId.Size = new System.Drawing.Size(290, 18);
            this.lblShowId.TabIndex = 1;
            this.lblShowId.Text = "Show this ticket and your school ID at the office.";
            //
            // pnlExpiryNote
            //
            this.pnlExpiryNote.BackRole = iFOUND.UI.ColorRole.ExpiredBg;
            this.pnlExpiryNote.Controls.Add(this.icoClock);
            this.pnlExpiryNote.Controls.Add(this.lblExpiry1);
            this.pnlExpiryNote.Controls.Add(this.lblExpiryDate);
            this.pnlExpiryNote.Controls.Add(this.lblExpiry2);
            this.pnlExpiryNote.Controls.Add(this.lblExpiry3);
            this.pnlExpiryNote.CornerRadius = 4;
            this.pnlExpiryNote.Location = new System.Drawing.Point(364, 385);
            this.pnlExpiryNote.Name = "pnlExpiryNote";
            this.pnlExpiryNote.Size = new System.Drawing.Size(480, 58);
            this.pnlExpiryNote.TabIndex = 4;
            //
            // icoClock
            //
            this.icoClock.ForeRole = iFOUND.UI.ColorRole.ExpiredInk;
            this.icoClock.Icon = iFOUND.UI.FaIcon.Clock;
            this.icoClock.IconSize = 13.5F;
            this.icoClock.Location = new System.Drawing.Point(11, 12);
            this.icoClock.Name = "icoClock";
            this.icoClock.Size = new System.Drawing.Size(18, 18);
            this.icoClock.TabIndex = 0;
            //
            // lblExpiry1
            //
            this.lblExpiry1.AutoSize = true;
            this.lblExpiry1.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblExpiry1.ForeRole = iFOUND.UI.ColorRole.ExpiredInk;
            this.lblExpiry1.Location = new System.Drawing.Point(39, 10);
            this.lblExpiry1.Name = "lblExpiry1";
            this.lblExpiry1.Size = new System.Drawing.Size(147, 18);
            this.lblExpiry1.TabIndex = 1;
            this.lblExpiry1.Text = "If you don’t pick it up by";
            //
            // lblExpiryDate
            //
            this.lblExpiryDate.AutoSize = true;
            this.lblExpiryDate.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblExpiryDate.ForeRole = iFOUND.UI.ColorRole.ExpiredInk;
            this.lblExpiryDate.Location = new System.Drawing.Point(190, 10);
            this.lblExpiryDate.Name = "lblExpiryDate";
            this.lblExpiryDate.Size = new System.Drawing.Size(92, 18);
            this.lblExpiryDate.TabIndex = 2;
            this.lblExpiryDate.Text = "Dec 9, 5:00 PM";
            //
            // lblExpiry2
            //
            this.lblExpiry2.AutoSize = true;
            this.lblExpiry2.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblExpiry2.ForeRole = iFOUND.UI.ColorRole.ExpiredInk;
            this.lblExpiry2.Location = new System.Drawing.Point(282, 10);
            this.lblExpiry2.Name = "lblExpiry2";
            this.lblExpiry2.Size = new System.Drawing.Size(118, 18);
            this.lblExpiry2.TabIndex = 3;
            this.lblExpiry2.Text = ", the ticket expires";
            //
            // lblExpiry3
            //
            this.lblExpiry3.AutoSize = true;
            this.lblExpiry3.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblExpiry3.ForeRole = iFOUND.UI.ColorRole.ExpiredInk;
            this.lblExpiry3.Location = new System.Drawing.Point(39, 29);
            this.lblExpiry3.Name = "lblExpiry3";
            this.lblExpiry3.Size = new System.Drawing.Size(240, 18);
            this.lblExpiry3.TabIndex = 4;
            this.lblExpiry3.Text = "and the next person’s claim is reviewed.";
            //
            // btnSavePdf
            //
            this.btnSavePdf.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnSavePdf.Icon = iFOUND.UI.FaIcon.FileArrowDown;
            this.btnSavePdf.Kind = iFOUND.Controls.ButtonKind.Neutral;
            this.btnSavePdf.Location = new System.Drawing.Point(364, 453);
            this.btnSavePdf.Name = "btnSavePdf";
            this.btnSavePdf.Size = new System.Drawing.Size(177, 42);
            this.btnSavePdf.TabIndex = 5;
            this.btnSavePdf.Text = "Save ticket as PDF";
            this.btnSavePdf.Click += new System.EventHandler(this.btnSavePdf_Click);
            //
            // pnlProgress
            //
            this.pnlProgress.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlProgress.Controls.Add(this.lblProgressTitle);
            this.pnlProgress.Controls.Add(this.pnlSteps);
            this.pnlProgress.CornerRadius = 4;
            this.pnlProgress.Location = new System.Drawing.Point(860, 83);
            this.pnlProgress.Name = "pnlProgress";
            this.pnlProgress.Size = new System.Drawing.Size(386, 300);
            this.pnlProgress.TabIndex = 6;
            //
            // lblProgressTitle
            //
            this.lblProgressTitle.AutoSize = true;
            this.lblProgressTitle.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblProgressTitle.Location = new System.Drawing.Point(16, 15);
            this.lblProgressTitle.Name = "lblProgressTitle";
            this.lblProgressTitle.Size = new System.Drawing.Size(150, 19);
            this.lblProgressTitle.TabIndex = 0;
            this.lblProgressTitle.Text = "Where your claim is";
            //
            // pnlSteps
            //
            this.pnlSteps.Location = new System.Drawing.Point(7, 50);
            this.pnlSteps.Name = "pnlSteps";
            this.pnlSteps.Size = new System.Drawing.Size(372, 233);
            this.pnlSteps.TabIndex = 1;
            //
            // emptyClaims
            //
            this.emptyClaims.ButtonText = "See found items";
            this.emptyClaims.Icon = iFOUND.UI.FaIcon.Ticket;
            this.emptyClaims.IconRole = iFOUND.UI.ColorRole.Ink2;
            this.emptyClaims.IconSize = 40F;
            this.emptyClaims.Location = new System.Drawing.Point(595, 220);
            this.emptyClaims.Message = "When you say a found item is yours, your claim and its ticket show up here.";
            this.emptyClaims.Name = "emptyClaims";
            this.emptyClaims.Size = new System.Drawing.Size(420, 240);
            this.emptyClaims.TabIndex = 7;
            this.emptyClaims.Title = "No claims yet";
            this.emptyClaims.Visible = false;
            this.emptyClaims.ButtonClick += new System.EventHandler(this.emptyClaims_ButtonClick);
            //
            // printTicket
            //
            this.printTicket.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printTicket_PrintPage);
            //
            // dlgSavePdf
            //
            this.dlgSavePdf.DefaultExt = "pdf";
            this.dlgSavePdf.Filter = "PDF file (*.pdf)|*.pdf";
            this.dlgSavePdf.Title = "Save ticket as PDF";
            //
            // MyTicketsForm
            //
            this.ClientSize = new System.Drawing.Size(1270, 768);
            this.Controls.Add(this.pnlList);
            this.Controls.Add(this.lblContext);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pnlTicket);
            this.Controls.Add(this.pnlExpiryNote);
            this.Controls.Add(this.btnSavePdf);
            this.Controls.Add(this.pnlProgress);
            this.Controls.Add(this.emptyClaims);
            this.Name = "MyTicketsForm";
            this.Text = "My claims";
            this.pnlList.ResumeLayout(false);
            this.pnlListHeader.ResumeLayout(false);
            this.pnlListHeader.PerformLayout();
            this.pnlListFooter.ResumeLayout(false);
            this.pnlListFooter.PerformLayout();
            this.pnlTicket.ResumeLayout(false);
            this.pnlTicket.PerformLayout();
            this.pnlTicketHead.ResumeLayout(false);
            this.pnlTicketHead.PerformLayout();
            this.pnlShowId.ResumeLayout(false);
            this.pnlShowId.PerformLayout();
            this.pnlExpiryNote.ResumeLayout(false);
            this.pnlExpiryNote.PerformLayout();
            this.pnlProgress.ResumeLayout(false);
            this.pnlProgress.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private iFOUND.Controls.ThemedPanel pnlList;
        private iFOUND.Controls.ThemedPanel pnlListHeader;
        private iFOUND.Controls.ThemedLabel lblListContext;
        private iFOUND.Controls.ThemedLabel lblListTitle;
        private iFOUND.Controls.InputBox txtBoxSearch;
        private iFOUND.Controls.ThemedLabel lblShow;
        private iFOUND.Controls.ThemedComboBox cboStatus;
        private iFOUND.Controls.ThemedLabel lblNoResults;
        private iFOUND.Controls.ThemedPanel pnlClaims;
        private iFOUND.Controls.ThemedPanel pnlListFooter;
        private iFOUND.Controls.IconBox icoFooterInfo;
        private iFOUND.Controls.ThemedLabel lblOpenClaims;
        private iFOUND.Controls.ThemedLabel lblContext;
        private iFOUND.Controls.ThemedLabel lblTitle;
        private iFOUND.Controls.ThemedPanel pnlTicket;
        private iFOUND.Controls.ThemedPanel pnlTicketHead;
        private iFOUND.Controls.LogoMark logoTicket;
        private iFOUND.Controls.ThemedLabel lblTicketBrand;
        private iFOUND.Controls.ThemedLabel lblTicketOffice;
        private iFOUND.Controls.ThemedLabel lblTicketNoCaption;
        private iFOUND.Controls.ThemedLabel lblTicketNumber;
        private iFOUND.Controls.ThemedPanel pnlTicketDivider;
        private iFOUND.Controls.ThemedLabel lblItemCaption;
        private iFOUND.Controls.ThemedLabel lblTicketItem;
        private iFOUND.Controls.ThemedLabel lblForCaption;
        private iFOUND.Controls.ThemedLabel lblTicketFor;
        private iFOUND.Controls.ThemedLabel lblPickUpCaption;
        private iFOUND.Controls.ThemedLabel lblTicketPickUp;
        private iFOUND.Controls.ThemedPanel pnlShowId;
        private iFOUND.Controls.IconBox icoShowId;
        private iFOUND.Controls.ThemedLabel lblShowId;
        private iFOUND.Controls.ThemedPanel pnlExpiryNote;
        private iFOUND.Controls.IconBox icoClock;
        private iFOUND.Controls.ThemedLabel lblExpiry1;
        private iFOUND.Controls.ThemedLabel lblExpiryDate;
        private iFOUND.Controls.ThemedLabel lblExpiry2;
        private iFOUND.Controls.ThemedLabel lblExpiry3;
        private iFOUND.Controls.ActionButton btnSavePdf;
        private iFOUND.Controls.ThemedPanel pnlProgress;
        private iFOUND.Controls.ThemedLabel lblProgressTitle;
        private iFOUND.Controls.ThemedPanel pnlSteps;
        private iFOUND.Controls.EmptyState emptyClaims;
        private System.Drawing.Printing.PrintDocument printTicket;
        private System.Windows.Forms.SaveFileDialog dlgSavePdf;
    }
}
