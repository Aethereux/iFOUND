namespace iFOUND
{
    partial class SearchForm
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
            this.pnlSearchRing = new iFOUND.Controls.ThemedPanel();
            this.pnlSearchBox = new iFOUND.Controls.ThemedPanel();
            this.iconSearch = new iFOUND.Controls.IconBox();
            this.txtBoxSearch = new iFOUND.Controls.CueTextBox();
            this.lblSearchKey = new iFOUND.Controls.ThemedLabel();
            this.lblAnyScreen = new iFOUND.Controls.ThemedLabel();
            this.btnClear = new iFOUND.Controls.IconBox();
            this.btnFind = new iFOUND.Controls.ActionButton();
            this.iconHelp = new iFOUND.Controls.IconBox();
            this.lblHelp = new iFOUND.Controls.ThemedLabel();
            this.chipAll = new iFOUND.Controls.Chip();
            this.chipItems = new iFOUND.Controls.Chip();
            this.chipClaims = new iFOUND.Controls.Chip();
            this.chipTickets = new iFOUND.Controls.Chip();
            this.chipPeople = new iFOUND.Controls.Chip();
            this.lblResultCount = new iFOUND.Controls.ThemedLabel();
            this.lblResultText = new iFOUND.Controls.ThemedLabel();
            this.pnlResults = new iFOUND.Controls.ThemedPanel();
            this.cardItems = new iFOUND.Controls.ThemedPanel();
            this.iconItems = new iFOUND.Controls.IconBox();
            this.lblItemsTitle = new iFOUND.Controls.ThemedLabel();
            this.lblItemsCount = new iFOUND.Controls.ThemedLabel();
            this.btnOpenItems = new iFOUND.Controls.ActionButton();
            this.pnlItemRows = new iFOUND.Controls.ThemedPanel();
            this.emptyItems = new iFOUND.Controls.SearchEmptyRow();
            this.cardTickets = new iFOUND.Controls.ThemedPanel();
            this.iconTickets = new iFOUND.Controls.IconBox();
            this.lblTicketsTitle = new iFOUND.Controls.ThemedLabel();
            this.lblTicketsCount = new iFOUND.Controls.ThemedLabel();
            this.pnlTicketRows = new iFOUND.Controls.ThemedPanel();
            this.emptyTickets = new iFOUND.Controls.SearchEmptyRow();
            this.cardClaims = new iFOUND.Controls.ThemedPanel();
            this.iconClaims = new iFOUND.Controls.IconBox();
            this.lblClaimsTitle = new iFOUND.Controls.ThemedLabel();
            this.lblClaimsCount = new iFOUND.Controls.ThemedLabel();
            this.btnOpenClaims = new iFOUND.Controls.ActionButton();
            this.pnlClaimRows = new iFOUND.Controls.ThemedPanel();
            this.emptyClaims = new iFOUND.Controls.SearchEmptyRow();
            this.cardPeople = new iFOUND.Controls.ThemedPanel();
            this.iconPeople = new iFOUND.Controls.IconBox();
            this.lblPeopleTitle = new iFOUND.Controls.ThemedLabel();
            this.lblPeopleCount = new iFOUND.Controls.ThemedLabel();
            this.pnlPeopleRows = new iFOUND.Controls.ThemedPanel();
            this.emptyPeople = new iFOUND.Controls.SearchEmptyRow();
            this.cardNoResults = new iFOUND.Controls.ThemedPanel();
            this.emptyResults = new iFOUND.Controls.EmptyState();
            this.pnlFooterLine = new iFOUND.Controls.ThemedPanel();
            this.iconTip = new iFOUND.Controls.IconBox();
            this.lblTipStart = new iFOUND.Controls.ThemedLabel();
            this.lblTipKey = new iFOUND.Controls.ThemedLabel();
            this.lblTipEnd = new iFOUND.Controls.ThemedLabel();
            this.pnlSearchRing.SuspendLayout();
            this.pnlSearchBox.SuspendLayout();
            this.pnlResults.SuspendLayout();
            this.cardItems.SuspendLayout();
            this.cardTickets.SuspendLayout();
            this.cardClaims.SuspendLayout();
            this.cardPeople.SuspendLayout();
            this.cardNoResults.SuspendLayout();
            this.SuspendLayout();
            //
            // lblContext
            //
            this.lblContext.AutoSize = true;
            this.lblContext.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblContext.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblContext.Location = new System.Drawing.Point(24, 20);
            this.lblContext.Name = "lblContext";
            this.lblContext.Size = new System.Drawing.Size(271, 19);
            this.lblContext.TabIndex = 0;
            this.lblContext.Text = "Items, claims, tickets and people in one place";
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Rubik SemiBold", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTitle.Location = new System.Drawing.Point(24, 37);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(217, 37);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Search everything";
            //
            // pnlSearchRing
            //
            this.pnlSearchRing.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlSearchRing.BackRole = iFOUND.UI.ColorRole.Sel;
            this.pnlSearchRing.Controls.Add(this.pnlSearchBox);
            this.pnlSearchRing.CornerRadius = 7;
            this.pnlSearchRing.Location = new System.Drawing.Point(21, 80);
            this.pnlSearchRing.Name = "pnlSearchRing";
            this.pnlSearchRing.Size = new System.Drawing.Size(1122, 54);
            this.pnlSearchRing.TabIndex = 2;
            //
            // pnlSearchBox
            //
            this.pnlSearchBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlSearchBox.BackRole = iFOUND.UI.ColorRole.InputBg;
            this.pnlSearchBox.BorderRole = iFOUND.UI.ColorRole.Pri;
            this.pnlSearchBox.BorderWidth = 2F;
            this.pnlSearchBox.Controls.Add(this.iconSearch);
            this.pnlSearchBox.Controls.Add(this.txtBoxSearch);
            this.pnlSearchBox.Controls.Add(this.lblSearchKey);
            this.pnlSearchBox.Controls.Add(this.lblAnyScreen);
            this.pnlSearchBox.Controls.Add(this.btnClear);
            this.pnlSearchBox.CornerRadius = 4;
            this.pnlSearchBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.pnlSearchBox.Location = new System.Drawing.Point(3, 3);
            this.pnlSearchBox.Name = "pnlSearchBox";
            this.pnlSearchBox.Size = new System.Drawing.Size(1116, 48);
            this.pnlSearchBox.TabIndex = 0;
            //
            // iconSearch
            //
            this.iconSearch.ForeRole = iFOUND.UI.ColorRole.Pri;
            this.iconSearch.Icon = iFOUND.UI.FaIcon.MagnifyingGlass;
            this.iconSearch.Location = new System.Drawing.Point(16, 2);
            this.iconSearch.Name = "iconSearch";
            this.iconSearch.Size = new System.Drawing.Size(20, 44);
            this.iconSearch.TabIndex = 0;
            //
            // txtBoxSearch
            //
            this.txtBoxSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtBoxSearch.Font = new System.Drawing.Font("Rubik SemiBold", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtBoxSearch.Location = new System.Drawing.Point(46, 13);
            this.txtBoxSearch.Name = "txtBoxSearch";
            this.txtBoxSearch.Placeholder = "Item number, name, locker, student number, claim or ticket";
            this.txtBoxSearch.Size = new System.Drawing.Size(850, 21);
            this.txtBoxSearch.TabIndex = 1;
            this.txtBoxSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtBoxSearch_KeyDown);
            //
            // lblSearchKey
            //
            this.lblSearchKey.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSearchKey.AutoSize = true;
            this.lblSearchKey.BackRole = iFOUND.UI.ColorRole.Surface2;
            this.lblSearchKey.BorderRole = iFOUND.UI.ColorRole.Line;
            this.lblSearchKey.CornerRadius = 4;
            this.lblSearchKey.Font = new System.Drawing.Font("Rubik SemiBold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSearchKey.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblSearchKey.Location = new System.Drawing.Point(906, 13);
            this.lblSearchKey.Name = "lblSearchKey";
            this.lblSearchKey.Padding = new System.Windows.Forms.Padding(9, 1, 9, 1);
            this.lblSearchKey.Size = new System.Drawing.Size(52, 21);
            this.lblSearchKey.TabIndex = 2;
            this.lblSearchKey.Text = "Ctrl+F";
            //
            // lblAnyScreen
            //
            this.lblAnyScreen.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAnyScreen.AutoSize = true;
            this.lblAnyScreen.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblAnyScreen.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblAnyScreen.Location = new System.Drawing.Point(965, 15);
            this.lblAnyScreen.Name = "lblAnyScreen";
            this.lblAnyScreen.Size = new System.Drawing.Size(93, 18);
            this.lblAnyScreen.TabIndex = 3;
            this.lblAnyScreen.Text = "from any screen";
            //
            // btnClear
            //
            this.btnClear.AccessibleName = "Clear search";
            this.btnClear.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClear.BackRole = iFOUND.UI.ColorRole.Surface2;
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.Icon = iFOUND.UI.FaIcon.Xmark;
            this.btnClear.IconSize = 14F;
            this.btnClear.Location = new System.Drawing.Point(1072, 7);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(34, 34);
            this.btnClear.TabIndex = 4;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            //
            // btnFind
            //
            this.btnFind.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFind.Icon = iFOUND.UI.FaIcon.MagnifyingGlass;
            this.btnFind.Location = new System.Drawing.Point(1150, 83);
            this.btnFind.Name = "btnFind";
            this.btnFind.Size = new System.Drawing.Size(96, 48);
            this.btnFind.TabIndex = 3;
            this.btnFind.Text = "Find";
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            //
            // iconHelp
            //
            this.iconHelp.Icon = iFOUND.UI.FaIcon.CircleInfo;
            this.iconHelp.IconSize = 13.5F;
            this.iconHelp.Location = new System.Drawing.Point(24, 141);
            this.iconHelp.Name = "iconHelp";
            this.iconHelp.Size = new System.Drawing.Size(14, 19);
            this.iconHelp.TabIndex = 4;
            //
            // lblHelp
            //
            this.lblHelp.AutoSize = true;
            this.lblHelp.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblHelp.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblHelp.Location = new System.Drawing.Point(45, 141);
            this.lblHelp.Name = "lblHelp";
            this.lblHelp.Size = new System.Drawing.Size(521, 19);
            this.lblHelp.TabIndex = 5;
            this.lblHelp.Text = "Search by item number, name, locker, student number, claim number, or ticket number.";
            //
            // chipAll
            //
            this.chipAll.BoldWhenSelected = true;
            this.chipAll.CountPill = true;
            this.chipAll.CountText = "6";
            this.chipAll.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.chipAll.GroupName = "results";
            this.chipAll.Location = new System.Drawing.Point(24, 174);
            this.chipAll.Name = "chipAll";
            this.chipAll.Selected = true;
            this.chipAll.Size = new System.Drawing.Size(126, 36);
            this.chipAll.TabIndex = 6;
            this.chipAll.Text = "Everything";
            this.chipAll.SelectedChanged += new System.EventHandler(this.chip_SelectedChanged);
            //
            // chipItems
            //
            this.chipItems.BoldWhenSelected = true;
            this.chipItems.CountPill = true;
            this.chipItems.CountText = "2";
            this.chipItems.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.chipItems.GroupName = "results";
            this.chipItems.Location = new System.Drawing.Point(159, 174);
            this.chipItems.Name = "chipItems";
            this.chipItems.Size = new System.Drawing.Size(91, 36);
            this.chipItems.TabIndex = 7;
            this.chipItems.Text = "Items";
            this.chipItems.SelectedChanged += new System.EventHandler(this.chip_SelectedChanged);
            //
            // chipClaims
            //
            this.chipClaims.BoldWhenSelected = true;
            this.chipClaims.CountPill = true;
            this.chipClaims.CountText = "3";
            this.chipClaims.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.chipClaims.GroupName = "results";
            this.chipClaims.Location = new System.Drawing.Point(259, 174);
            this.chipClaims.Name = "chipClaims";
            this.chipClaims.Size = new System.Drawing.Size(98, 36);
            this.chipClaims.TabIndex = 8;
            this.chipClaims.Text = "Claims";
            this.chipClaims.SelectedChanged += new System.EventHandler(this.chip_SelectedChanged);
            //
            // chipTickets
            //
            this.chipTickets.BoldWhenSelected = true;
            this.chipTickets.CountPill = true;
            this.chipTickets.CountText = "1";
            this.chipTickets.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.chipTickets.GroupName = "results";
            this.chipTickets.Location = new System.Drawing.Point(366, 174);
            this.chipTickets.Name = "chipTickets";
            this.chipTickets.Size = new System.Drawing.Size(100, 36);
            this.chipTickets.TabIndex = 9;
            this.chipTickets.Text = "Tickets";
            this.chipTickets.SelectedChanged += new System.EventHandler(this.chip_SelectedChanged);
            //
            // chipPeople
            //
            this.chipPeople.BoldWhenSelected = true;
            this.chipPeople.CountPill = true;
            this.chipPeople.CountText = "0";
            this.chipPeople.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.chipPeople.GroupName = "results";
            this.chipPeople.Location = new System.Drawing.Point(475, 174);
            this.chipPeople.Name = "chipPeople";
            this.chipPeople.Size = new System.Drawing.Size(99, 36);
            this.chipPeople.TabIndex = 10;
            this.chipPeople.Text = "People";
            this.chipPeople.SelectedChanged += new System.EventHandler(this.chip_SelectedChanged);
            //
            // lblResultCount
            //
            this.lblResultCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblResultCount.AutoSize = true;
            this.lblResultCount.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblResultCount.Location = new System.Drawing.Point(1109, 182);
            this.lblResultCount.Name = "lblResultCount";
            this.lblResultCount.Size = new System.Drawing.Size(97, 20);
            this.lblResultCount.TabIndex = 11;
            this.lblResultCount.Text = "6 results for";
            //
            // lblResultText
            //
            this.lblResultText.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblResultText.AutoSize = true;
            this.lblResultText.Font = new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblResultText.Location = new System.Drawing.Point(1210, 182);
            this.lblResultText.Name = "lblResultText";
            this.lblResultText.Size = new System.Drawing.Size(36, 20);
            this.lblResultText.TabIndex = 12;
            this.lblResultText.Text = "L-03";
            //
            // pnlResults
            //
            this.pnlResults.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlResults.AutoScroll = true;
            this.pnlResults.BackRole = iFOUND.UI.ColorRole.Bg;
            this.pnlResults.Controls.Add(this.cardItems);
            this.pnlResults.Controls.Add(this.cardTickets);
            this.pnlResults.Controls.Add(this.cardClaims);
            this.pnlResults.Controls.Add(this.cardPeople);
            this.pnlResults.Controls.Add(this.cardNoResults);
            this.pnlResults.Location = new System.Drawing.Point(24, 224);
            this.pnlResults.Name = "pnlResults";
            this.pnlResults.Size = new System.Drawing.Size(1222, 478);
            this.pnlResults.TabIndex = 13;
            this.pnlResults.Resize += new System.EventHandler(this.pnlResults_Resize);
            //
            // cardItems
            //
            this.cardItems.BorderRole = iFOUND.UI.ColorRole.Line;
            this.cardItems.Controls.Add(this.iconItems);
            this.cardItems.Controls.Add(this.lblItemsTitle);
            this.cardItems.Controls.Add(this.lblItemsCount);
            this.cardItems.Controls.Add(this.btnOpenItems);
            this.cardItems.Controls.Add(this.pnlItemRows);
            this.cardItems.Controls.Add(this.emptyItems);
            this.cardItems.CornerRadius = 4;
            this.cardItems.Location = new System.Drawing.Point(0, 0);
            this.cardItems.Name = "cardItems";
            this.cardItems.Size = new System.Drawing.Size(604, 167);
            this.cardItems.TabIndex = 0;
            //
            // iconItems
            //
            this.iconItems.Icon = iFOUND.UI.FaIcon.BoxesStacked;
            this.iconItems.IconSize = 14F;
            this.iconItems.Location = new System.Drawing.Point(17, 12);
            this.iconItems.Name = "iconItems";
            this.iconItems.Size = new System.Drawing.Size(16, 19);
            this.iconItems.TabIndex = 0;
            //
            // lblItemsTitle
            //
            this.lblItemsTitle.AutoSize = true;
            this.lblItemsTitle.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblItemsTitle.Location = new System.Drawing.Point(41, 10);
            this.lblItemsTitle.Name = "lblItemsTitle";
            this.lblItemsTitle.Size = new System.Drawing.Size(44, 24);
            this.lblItemsTitle.TabIndex = 1;
            this.lblItemsTitle.Text = "Items";
            //
            // lblItemsCount
            //
            this.lblItemsCount.AutoSize = true;
            this.lblItemsCount.BackRole = iFOUND.UI.ColorRole.Surface2;
            this.lblItemsCount.BorderRole = iFOUND.UI.ColorRole.Line;
            this.lblItemsCount.CornerRadius = 4;
            this.lblItemsCount.Font = new System.Drawing.Font("Rubik SemiBold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblItemsCount.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblItemsCount.Location = new System.Drawing.Point(93, 12);
            this.lblItemsCount.Name = "lblItemsCount";
            this.lblItemsCount.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.lblItemsCount.Size = new System.Drawing.Size(22, 19);
            this.lblItemsCount.TabIndex = 2;
            this.lblItemsCount.Text = "2";
            //
            // btnOpenItems
            //
            this.btnOpenItems.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOpenItems.Font = new System.Drawing.Font("Rubik Medium", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnOpenItems.Kind = iFOUND.Controls.ButtonKind.Link;
            this.btnOpenItems.Location = new System.Drawing.Point(467, 10);
            this.btnOpenItems.Name = "btnOpenItems";
            this.btnOpenItems.Size = new System.Drawing.Size(120, 24);
            this.btnOpenItems.TabIndex = 3;
            this.btnOpenItems.Text = "Open all items";
            this.btnOpenItems.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnOpenItems.Click += new System.EventHandler(this.btnOpenItems_Click);
            //
            // pnlItemRows
            //
            this.pnlItemRows.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlItemRows.Location = new System.Drawing.Point(1, 42);
            this.pnlItemRows.Name = "pnlItemRows";
            this.pnlItemRows.Size = new System.Drawing.Size(602, 124);
            this.pnlItemRows.TabIndex = 4;
            //
            // emptyItems
            //
            this.emptyItems.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.emptyItems.Icon = iFOUND.UI.FaIcon.Box;
            this.emptyItems.IconRegular = false;
            this.emptyItems.Location = new System.Drawing.Point(1, 42);
            this.emptyItems.Message = "Try an item number, a name, or a locker.";
            this.emptyItems.Name = "emptyItems";
            this.emptyItems.Size = new System.Drawing.Size(602, 68);
            this.emptyItems.TabIndex = 5;
            this.emptyItems.Title = "No items match.";
            this.emptyItems.Visible = false;
            //
            // cardTickets
            //
            this.cardTickets.BorderRole = iFOUND.UI.ColorRole.Line;
            this.cardTickets.Controls.Add(this.iconTickets);
            this.cardTickets.Controls.Add(this.lblTicketsTitle);
            this.cardTickets.Controls.Add(this.lblTicketsCount);
            this.cardTickets.Controls.Add(this.pnlTicketRows);
            this.cardTickets.Controls.Add(this.emptyTickets);
            this.cardTickets.CornerRadius = 4;
            this.cardTickets.Location = new System.Drawing.Point(0, 181);
            this.cardTickets.Name = "cardTickets";
            this.cardTickets.Size = new System.Drawing.Size(604, 105);
            this.cardTickets.TabIndex = 1;
            //
            // iconTickets
            //
            this.iconTickets.Icon = iFOUND.UI.FaIcon.Ticket;
            this.iconTickets.IconSize = 14F;
            this.iconTickets.Location = new System.Drawing.Point(17, 12);
            this.iconTickets.Name = "iconTickets";
            this.iconTickets.Size = new System.Drawing.Size(16, 19);
            this.iconTickets.TabIndex = 0;
            //
            // lblTicketsTitle
            //
            this.lblTicketsTitle.AutoSize = true;
            this.lblTicketsTitle.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTicketsTitle.Location = new System.Drawing.Point(41, 10);
            this.lblTicketsTitle.Name = "lblTicketsTitle";
            this.lblTicketsTitle.Size = new System.Drawing.Size(57, 24);
            this.lblTicketsTitle.TabIndex = 1;
            this.lblTicketsTitle.Text = "Tickets";
            //
            // lblTicketsCount
            //
            this.lblTicketsCount.AutoSize = true;
            this.lblTicketsCount.BackRole = iFOUND.UI.ColorRole.Surface2;
            this.lblTicketsCount.BorderRole = iFOUND.UI.ColorRole.Line;
            this.lblTicketsCount.CornerRadius = 4;
            this.lblTicketsCount.Font = new System.Drawing.Font("Rubik SemiBold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTicketsCount.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblTicketsCount.Location = new System.Drawing.Point(106, 12);
            this.lblTicketsCount.Name = "lblTicketsCount";
            this.lblTicketsCount.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.lblTicketsCount.Size = new System.Drawing.Size(21, 19);
            this.lblTicketsCount.TabIndex = 2;
            this.lblTicketsCount.Text = "1";
            //
            // pnlTicketRows
            //
            this.pnlTicketRows.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlTicketRows.Location = new System.Drawing.Point(1, 42);
            this.pnlTicketRows.Name = "pnlTicketRows";
            this.pnlTicketRows.Size = new System.Drawing.Size(602, 62);
            this.pnlTicketRows.TabIndex = 3;
            //
            // emptyTickets
            //
            this.emptyTickets.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.emptyTickets.Icon = iFOUND.UI.FaIcon.Ticket;
            this.emptyTickets.IconRegular = false;
            this.emptyTickets.Location = new System.Drawing.Point(1, 42);
            this.emptyTickets.Message = "Try a ticket number or a student’s name.";
            this.emptyTickets.Name = "emptyTickets";
            this.emptyTickets.Size = new System.Drawing.Size(602, 68);
            this.emptyTickets.TabIndex = 4;
            this.emptyTickets.Title = "No tickets match.";
            this.emptyTickets.Visible = false;
            //
            // cardClaims
            //
            this.cardClaims.BorderRole = iFOUND.UI.ColorRole.Line;
            this.cardClaims.Controls.Add(this.iconClaims);
            this.cardClaims.Controls.Add(this.lblClaimsTitle);
            this.cardClaims.Controls.Add(this.lblClaimsCount);
            this.cardClaims.Controls.Add(this.btnOpenClaims);
            this.cardClaims.Controls.Add(this.pnlClaimRows);
            this.cardClaims.Controls.Add(this.emptyClaims);
            this.cardClaims.CornerRadius = 4;
            this.cardClaims.Location = new System.Drawing.Point(618, 0);
            this.cardClaims.Name = "cardClaims";
            this.cardClaims.Size = new System.Drawing.Size(604, 229);
            this.cardClaims.TabIndex = 2;
            //
            // iconClaims
            //
            this.iconClaims.Icon = iFOUND.UI.FaIcon.UserCheck;
            this.iconClaims.IconSize = 14F;
            this.iconClaims.Location = new System.Drawing.Point(17, 12);
            this.iconClaims.Name = "iconClaims";
            this.iconClaims.Size = new System.Drawing.Size(18, 19);
            this.iconClaims.TabIndex = 0;
            //
            // lblClaimsTitle
            //
            this.lblClaimsTitle.AutoSize = true;
            this.lblClaimsTitle.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblClaimsTitle.Location = new System.Drawing.Point(42, 10);
            this.lblClaimsTitle.Name = "lblClaimsTitle";
            this.lblClaimsTitle.Size = new System.Drawing.Size(53, 24);
            this.lblClaimsTitle.TabIndex = 1;
            this.lblClaimsTitle.Text = "Claims";
            //
            // lblClaimsCount
            //
            this.lblClaimsCount.AutoSize = true;
            this.lblClaimsCount.BackRole = iFOUND.UI.ColorRole.Surface2;
            this.lblClaimsCount.BorderRole = iFOUND.UI.ColorRole.Line;
            this.lblClaimsCount.CornerRadius = 4;
            this.lblClaimsCount.Font = new System.Drawing.Font("Rubik SemiBold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblClaimsCount.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblClaimsCount.Location = new System.Drawing.Point(103, 12);
            this.lblClaimsCount.Name = "lblClaimsCount";
            this.lblClaimsCount.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.lblClaimsCount.Size = new System.Drawing.Size(22, 19);
            this.lblClaimsCount.TabIndex = 2;
            this.lblClaimsCount.Text = "3";
            //
            // btnOpenClaims
            //
            this.btnOpenClaims.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOpenClaims.Font = new System.Drawing.Font("Rubik Medium", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnOpenClaims.Kind = iFOUND.Controls.ButtonKind.Link;
            this.btnOpenClaims.Location = new System.Drawing.Point(447, 10);
            this.btnOpenClaims.Name = "btnOpenClaims";
            this.btnOpenClaims.Size = new System.Drawing.Size(140, 24);
            this.btnOpenClaims.TabIndex = 3;
            this.btnOpenClaims.Text = "Open all claims";
            this.btnOpenClaims.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnOpenClaims.Click += new System.EventHandler(this.btnOpenClaims_Click);
            //
            // pnlClaimRows
            //
            this.pnlClaimRows.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlClaimRows.Location = new System.Drawing.Point(1, 42);
            this.pnlClaimRows.Name = "pnlClaimRows";
            this.pnlClaimRows.Size = new System.Drawing.Size(602, 186);
            this.pnlClaimRows.TabIndex = 4;
            //
            // emptyClaims
            //
            this.emptyClaims.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.emptyClaims.Icon = iFOUND.UI.FaIcon.FileSignature;
            this.emptyClaims.IconRegular = false;
            this.emptyClaims.Location = new System.Drawing.Point(1, 42);
            this.emptyClaims.Message = "Try a claim number, a student’s name, or a locker.";
            this.emptyClaims.Name = "emptyClaims";
            this.emptyClaims.Size = new System.Drawing.Size(602, 68);
            this.emptyClaims.TabIndex = 5;
            this.emptyClaims.Title = "No claims match.";
            this.emptyClaims.Visible = false;
            //
            // cardPeople
            //
            this.cardPeople.BorderRole = iFOUND.UI.ColorRole.Line;
            this.cardPeople.Controls.Add(this.iconPeople);
            this.cardPeople.Controls.Add(this.lblPeopleTitle);
            this.cardPeople.Controls.Add(this.lblPeopleCount);
            this.cardPeople.Controls.Add(this.pnlPeopleRows);
            this.cardPeople.Controls.Add(this.emptyPeople);
            this.cardPeople.CornerRadius = 4;
            this.cardPeople.Location = new System.Drawing.Point(618, 243);
            this.cardPeople.Name = "cardPeople";
            this.cardPeople.Size = new System.Drawing.Size(604, 111);
            this.cardPeople.TabIndex = 3;
            //
            // iconPeople
            //
            this.iconPeople.Icon = iFOUND.UI.FaIcon.Users;
            this.iconPeople.IconSize = 14F;
            this.iconPeople.Location = new System.Drawing.Point(17, 12);
            this.iconPeople.Name = "iconPeople";
            this.iconPeople.Size = new System.Drawing.Size(18, 19);
            this.iconPeople.TabIndex = 0;
            //
            // lblPeopleTitle
            //
            this.lblPeopleTitle.AutoSize = true;
            this.lblPeopleTitle.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPeopleTitle.Location = new System.Drawing.Point(42, 10);
            this.lblPeopleTitle.Name = "lblPeopleTitle";
            this.lblPeopleTitle.Size = new System.Drawing.Size(54, 24);
            this.lblPeopleTitle.TabIndex = 1;
            this.lblPeopleTitle.Text = "People";
            //
            // lblPeopleCount
            //
            this.lblPeopleCount.AutoSize = true;
            this.lblPeopleCount.BackRole = iFOUND.UI.ColorRole.Surface2;
            this.lblPeopleCount.BorderRole = iFOUND.UI.ColorRole.Line;
            this.lblPeopleCount.CornerRadius = 4;
            this.lblPeopleCount.Font = new System.Drawing.Font("Rubik SemiBold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPeopleCount.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblPeopleCount.Location = new System.Drawing.Point(104, 12);
            this.lblPeopleCount.Name = "lblPeopleCount";
            this.lblPeopleCount.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.lblPeopleCount.Size = new System.Drawing.Size(22, 19);
            this.lblPeopleCount.TabIndex = 2;
            this.lblPeopleCount.Text = "0";
            //
            // pnlPeopleRows
            //
            this.pnlPeopleRows.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlPeopleRows.Location = new System.Drawing.Point(1, 42);
            this.pnlPeopleRows.Name = "pnlPeopleRows";
            this.pnlPeopleRows.Size = new System.Drawing.Size(602, 62);
            this.pnlPeopleRows.TabIndex = 3;
            this.pnlPeopleRows.Visible = false;
            //
            // emptyPeople
            //
            this.emptyPeople.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.emptyPeople.Location = new System.Drawing.Point(1, 42);
            this.emptyPeople.Message = "To find a person, search a name or a student number.";
            this.emptyPeople.Name = "emptyPeople";
            this.emptyPeople.Size = new System.Drawing.Size(602, 68);
            this.emptyPeople.TabIndex = 4;
            this.emptyPeople.Title = "No people match L-03.";
            //
            // cardNoResults
            //
            this.cardNoResults.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cardNoResults.BorderRole = iFOUND.UI.ColorRole.Line;
            this.cardNoResults.Controls.Add(this.emptyResults);
            this.cardNoResults.CornerRadius = 4;
            this.cardNoResults.Location = new System.Drawing.Point(0, 0);
            this.cardNoResults.Name = "cardNoResults";
            this.cardNoResults.Padding = new System.Windows.Forms.Padding(1);
            this.cardNoResults.Size = new System.Drawing.Size(1222, 300);
            this.cardNoResults.TabIndex = 4;
            this.cardNoResults.Visible = false;
            //
            // emptyResults
            //
            this.emptyResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.emptyResults.ButtonIcon = iFOUND.UI.FaIcon.Xmark;
            this.emptyResults.ButtonText = "Clear search";
            this.emptyResults.Icon = iFOUND.UI.FaIcon.MagnifyingGlass;
            this.emptyResults.IconRole = iFOUND.UI.ColorRole.Ink2;
            this.emptyResults.IconSize = 40F;
            this.emptyResults.Location = new System.Drawing.Point(1, 1);
            this.emptyResults.Message = "Check the spelling, or search by item number, locker, or student number.";
            this.emptyResults.Name = "emptyResults";
            this.emptyResults.Size = new System.Drawing.Size(1220, 298);
            this.emptyResults.TabIndex = 0;
            this.emptyResults.Title = "No results for “umbrela”";
            this.emptyResults.ButtonClick += new System.EventHandler(this.emptyResults_ButtonClick);
            //
            // pnlFooterLine
            //
            this.pnlFooterLine.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlFooterLine.BackRole = iFOUND.UI.ColorRole.Line;
            this.pnlFooterLine.Location = new System.Drawing.Point(24, 716);
            this.pnlFooterLine.Name = "pnlFooterLine";
            this.pnlFooterLine.Size = new System.Drawing.Size(1222, 1);
            this.pnlFooterLine.TabIndex = 14;
            //
            // iconTip
            //
            this.iconTip.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.iconTip.Icon = iFOUND.UI.FaIcon.Lightbulb;
            this.iconTip.IconRegular = true;
            this.iconTip.IconSize = 13.5F;
            this.iconTip.Location = new System.Drawing.Point(24, 729);
            this.iconTip.Name = "iconTip";
            this.iconTip.Size = new System.Drawing.Size(11, 19);
            this.iconTip.TabIndex = 15;
            //
            // lblTipStart
            //
            this.lblTipStart.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTipStart.AutoSize = true;
            this.lblTipStart.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTipStart.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblTipStart.Location = new System.Drawing.Point(42, 729);
            this.lblTipStart.Name = "lblTipStart";
            this.lblTipStart.Size = new System.Drawing.Size(59, 19);
            this.lblTipStart.TabIndex = 16;
            this.lblTipStart.Text = "Tip: press";
            //
            // lblTipKey
            //
            this.lblTipKey.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTipKey.AutoSize = true;
            this.lblTipKey.BackRole = iFOUND.UI.ColorRole.Surface2;
            this.lblTipKey.BorderRole = iFOUND.UI.ColorRole.Line;
            this.lblTipKey.CornerRadius = 4;
            this.lblTipKey.Font = new System.Drawing.Font("Rubik SemiBold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTipKey.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblTipKey.Location = new System.Drawing.Point(105, 728);
            this.lblTipKey.Name = "lblTipKey";
            this.lblTipKey.Padding = new System.Windows.Forms.Padding(9, 1, 9, 1);
            this.lblTipKey.Size = new System.Drawing.Size(33, 21);
            this.lblTipKey.TabIndex = 17;
            this.lblTipKey.Text = "Esc";
            //
            // lblTipEnd
            //
            this.lblTipEnd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTipEnd.AutoSize = true;
            this.lblTipEnd.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTipEnd.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblTipEnd.Location = new System.Drawing.Point(142, 729);
            this.lblTipEnd.Name = "lblTipEnd";
            this.lblTipEnd.Size = new System.Drawing.Size(121, 19);
            this.lblTipEnd.TabIndex = 18;
            this.lblTipEnd.Text = "to clear the search.";
            //
            // SearchForm
            //
            this.ClientSize = new System.Drawing.Size(1270, 768);
            this.Controls.Add(this.lblContext);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pnlSearchRing);
            this.Controls.Add(this.btnFind);
            this.Controls.Add(this.iconHelp);
            this.Controls.Add(this.lblHelp);
            this.Controls.Add(this.chipAll);
            this.Controls.Add(this.chipItems);
            this.Controls.Add(this.chipClaims);
            this.Controls.Add(this.chipTickets);
            this.Controls.Add(this.chipPeople);
            this.Controls.Add(this.lblResultCount);
            this.Controls.Add(this.lblResultText);
            this.Controls.Add(this.pnlResults);
            this.Controls.Add(this.pnlFooterLine);
            this.Controls.Add(this.iconTip);
            this.Controls.Add(this.lblTipStart);
            this.Controls.Add(this.lblTipKey);
            this.Controls.Add(this.lblTipEnd);
            this.Name = "SearchForm";
            this.Text = "Search";
            this.pnlSearchRing.ResumeLayout(false);
            this.pnlSearchBox.ResumeLayout(false);
            this.pnlSearchBox.PerformLayout();
            this.pnlResults.ResumeLayout(false);
            this.cardItems.ResumeLayout(false);
            this.cardItems.PerformLayout();
            this.cardTickets.ResumeLayout(false);
            this.cardTickets.PerformLayout();
            this.cardClaims.ResumeLayout(false);
            this.cardClaims.PerformLayout();
            this.cardPeople.ResumeLayout(false);
            this.cardPeople.PerformLayout();
            this.cardNoResults.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private iFOUND.Controls.ThemedLabel lblContext;
        private iFOUND.Controls.ThemedLabel lblTitle;
        private iFOUND.Controls.ThemedPanel pnlSearchRing;
        private iFOUND.Controls.ThemedPanel pnlSearchBox;
        private iFOUND.Controls.IconBox iconSearch;
        private iFOUND.Controls.CueTextBox txtBoxSearch;
        private iFOUND.Controls.ThemedLabel lblSearchKey;
        private iFOUND.Controls.ThemedLabel lblAnyScreen;
        private iFOUND.Controls.IconBox btnClear;
        private iFOUND.Controls.ActionButton btnFind;
        private iFOUND.Controls.IconBox iconHelp;
        private iFOUND.Controls.ThemedLabel lblHelp;
        private iFOUND.Controls.Chip chipAll;
        private iFOUND.Controls.Chip chipItems;
        private iFOUND.Controls.Chip chipClaims;
        private iFOUND.Controls.Chip chipTickets;
        private iFOUND.Controls.Chip chipPeople;
        private iFOUND.Controls.ThemedLabel lblResultCount;
        private iFOUND.Controls.ThemedLabel lblResultText;
        private iFOUND.Controls.ThemedPanel pnlResults;
        private iFOUND.Controls.ThemedPanel cardItems;
        private iFOUND.Controls.IconBox iconItems;
        private iFOUND.Controls.ThemedLabel lblItemsTitle;
        private iFOUND.Controls.ThemedLabel lblItemsCount;
        private iFOUND.Controls.ActionButton btnOpenItems;
        private iFOUND.Controls.ThemedPanel pnlItemRows;
        private iFOUND.Controls.SearchEmptyRow emptyItems;
        private iFOUND.Controls.ThemedPanel cardTickets;
        private iFOUND.Controls.IconBox iconTickets;
        private iFOUND.Controls.ThemedLabel lblTicketsTitle;
        private iFOUND.Controls.ThemedLabel lblTicketsCount;
        private iFOUND.Controls.ThemedPanel pnlTicketRows;
        private iFOUND.Controls.SearchEmptyRow emptyTickets;
        private iFOUND.Controls.ThemedPanel cardClaims;
        private iFOUND.Controls.IconBox iconClaims;
        private iFOUND.Controls.ThemedLabel lblClaimsTitle;
        private iFOUND.Controls.ThemedLabel lblClaimsCount;
        private iFOUND.Controls.ActionButton btnOpenClaims;
        private iFOUND.Controls.ThemedPanel pnlClaimRows;
        private iFOUND.Controls.SearchEmptyRow emptyClaims;
        private iFOUND.Controls.ThemedPanel cardPeople;
        private iFOUND.Controls.IconBox iconPeople;
        private iFOUND.Controls.ThemedLabel lblPeopleTitle;
        private iFOUND.Controls.ThemedLabel lblPeopleCount;
        private iFOUND.Controls.ThemedPanel pnlPeopleRows;
        private iFOUND.Controls.SearchEmptyRow emptyPeople;
        private iFOUND.Controls.ThemedPanel cardNoResults;
        private iFOUND.Controls.EmptyState emptyResults;
        private iFOUND.Controls.ThemedPanel pnlFooterLine;
        private iFOUND.Controls.IconBox iconTip;
        private iFOUND.Controls.ThemedLabel lblTipStart;
        private iFOUND.Controls.ThemedLabel lblTipKey;
        private iFOUND.Controls.ThemedLabel lblTipEnd;
    }
}
