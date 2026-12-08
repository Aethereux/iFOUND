namespace iFOUND
{
    partial class StudentHomeForm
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
            this.pnlTicket = new iFOUND.Controls.ThemedPanel();
            this.icoTicket = new iFOUND.Controls.IconBox();
            this.lblTicket = new iFOUND.Controls.MarkupLabel();
            this.lnkTicket = new iFOUND.Controls.ThemedLabel();
            this.icoTicketArrow = new iFOUND.Controls.IconBox();
            this.pnlMatch = new iFOUND.Controls.ThemedPanel();
            this.icoMatch = new iFOUND.Controls.IconBox();
            this.lblMatch = new iFOUND.Controls.MarkupLabel();
            this.lnkMatch = new iFOUND.Controls.ThemedLabel();
            this.icoMatchArrow = new iFOUND.Controls.IconBox();
            this.pnlReport = new iFOUND.Controls.ThemedPanel();
            this.icoReport = new iFOUND.Controls.IconBox();
            this.lblReport = new iFOUND.Controls.MarkupLabel();
            this.lnkReport = new iFOUND.Controls.ThemedLabel();
            this.icoReportArrow = new iFOUND.Controls.IconBox();
            this.pnlBody = new iFOUND.Controls.ThemedPanel();
            this.pnlLostTile = new iFOUND.Controls.ThemedPanel();
            this.icoLost = new iFOUND.Controls.IconBox();
            this.lblLostTitle = new iFOUND.Controls.ThemedLabel();
            this.lblLostText = new iFOUND.Controls.ThemedLabel();
            this.icoLostArrow = new iFOUND.Controls.IconBox();
            this.pnlFoundTile = new iFOUND.Controls.ThemedPanel();
            this.icoFound = new iFOUND.Controls.IconBox();
            this.lblFoundTitle = new iFOUND.Controls.ThemedLabel();
            this.lblFoundText = new iFOUND.Controls.ThemedLabel();
            this.icoFoundArrow = new iFOUND.Controls.IconBox();
            this.lblFeedTitle = new iFOUND.Controls.ThemedLabel();
            this.txtBoxSearch = new iFOUND.Controls.InputBox();
            this.cboSort = new iFOUND.Controls.ThemedComboBox();
            this.chipEverything = new iFOUND.Controls.Chip();
            this.chipElectronics = new iFOUND.Controls.Chip();
            this.chipBags = new iFOUND.Controls.Chip();
            this.chipBottles = new iFOUND.Controls.Chip();
            this.chipUmbrellas = new iFOUND.Controls.Chip();
            this.pnlItems = new iFOUND.Controls.ThemedPanel();
            this.emptyItems = new iFOUND.Controls.EmptyState();
            this.pnlTicket.SuspendLayout();
            this.pnlMatch.SuspendLayout();
            this.pnlReport.SuspendLayout();
            this.pnlBody.SuspendLayout();
            this.pnlLostTile.SuspendLayout();
            this.pnlFoundTile.SuspendLayout();
            this.pnlItems.SuspendLayout();
            this.SuspendLayout();
            //
            // lblContext
            //
            this.lblContext.AutoSize = true;
            this.lblContext.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblContext.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblContext.Location = new System.Drawing.Point(24, 20);
            this.lblContext.Name = "lblContext";
            this.lblContext.Size = new System.Drawing.Size(270, 18);
            this.lblContext.TabIndex = 0;
            this.lblContext.Text = "Tuesday, Dec 2 · Ana Lopez, BS Accountancy";
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Rubik SemiBold", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTitle.Location = new System.Drawing.Point(24, 37);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(82, 30);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Hi, Ana";
            //
            // pnlTicket
            //
            this.pnlTicket.BackRole = iFOUND.UI.ColorRole.Yellow;
            this.pnlTicket.Controls.Add(this.icoTicket);
            this.pnlTicket.Controls.Add(this.lblTicket);
            this.pnlTicket.Controls.Add(this.lnkTicket);
            this.pnlTicket.Controls.Add(this.icoTicketArrow);
            this.pnlTicket.CornerRadius = 4;
            this.pnlTicket.Location = new System.Drawing.Point(24, 83);
            this.pnlTicket.Name = "pnlTicket";
            this.pnlTicket.Size = new System.Drawing.Size(1222, 39);
            this.pnlTicket.TabIndex = 2;
            //
            // icoTicket
            //
            this.icoTicket.ForeRole = iFOUND.UI.ColorRole.YellowInk;
            this.icoTicket.Icon = iFOUND.UI.FaIcon.Ticket;
            this.icoTicket.IconSize = 17F;
            this.icoTicket.Location = new System.Drawing.Point(14, 1);
            this.icoTicket.Name = "icoTicket";
            this.icoTicket.Size = new System.Drawing.Size(20, 39);
            this.icoTicket.TabIndex = 0;
            //
            // lblTicket
            //
            this.lblTicket.ForeRole = iFOUND.UI.ColorRole.YellowInk;
            this.lblTicket.Location = new System.Drawing.Point(45, 9);
            this.lblTicket.Name = "lblTicket";
            this.lblTicket.Size = new System.Drawing.Size(1040, 19);
            this.lblTicket.TabIndex = 1;
            this.lblTicket.Text = "**Good news: your claim for the Casio calculator was approved.** Pick it up by Dec 9, 5:00 PM. Bring your school ID.";
            //
            // lnkTicket
            //
            this.lnkTicket.AutoSize = true;
            this.lnkTicket.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lnkTicket.Font = new System.Drawing.Font("Rubik SemiBold", 14F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Pixel);
            this.lnkTicket.ForeRole = iFOUND.UI.ColorRole.YellowInk;
            this.lnkTicket.Location = new System.Drawing.Point(1097, 10);
            this.lnkTicket.Name = "lnkTicket";
            this.lnkTicket.Size = new System.Drawing.Size(91, 18);
            this.lnkTicket.TabIndex = 2;
            this.lnkTicket.Text = "See my ticket";
            this.lnkTicket.Click += new System.EventHandler(this.lnkTicket_Click);
            //
            // icoTicketArrow
            //
            this.icoTicketArrow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.icoTicketArrow.ForeRole = iFOUND.UI.ColorRole.YellowInk;
            this.icoTicketArrow.Icon = iFOUND.UI.FaIcon.ArrowRight;
            this.icoTicketArrow.IconSize = 14F;
            this.icoTicketArrow.Location = new System.Drawing.Point(1197, 0);
            this.icoTicketArrow.Name = "icoTicketArrow";
            this.icoTicketArrow.Size = new System.Drawing.Size(12, 39);
            this.icoTicketArrow.TabIndex = 3;
            this.icoTicketArrow.Click += new System.EventHandler(this.lnkTicket_Click);
            //
            // pnlMatch
            //
            this.pnlMatch.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlMatch.Controls.Add(this.icoMatch);
            this.pnlMatch.Controls.Add(this.lblMatch);
            this.pnlMatch.Controls.Add(this.lnkMatch);
            this.pnlMatch.Controls.Add(this.icoMatchArrow);
            this.pnlMatch.CornerRadius = 4;
            this.pnlMatch.Location = new System.Drawing.Point(24, 130);
            this.pnlMatch.Name = "pnlMatch";
            this.pnlMatch.Size = new System.Drawing.Size(1222, 41);
            this.pnlMatch.TabIndex = 3;
            //
            // icoMatch
            //
            this.icoMatch.ForeRole = iFOUND.UI.ColorRole.Link;
            this.icoMatch.IconSize = 17F;
            this.icoMatch.Location = new System.Drawing.Point(15, 4);
            this.icoMatch.Name = "icoMatch";
            this.icoMatch.Size = new System.Drawing.Size(18, 35);
            this.icoMatch.TabIndex = 0;
            //
            // lblMatch
            //
            this.lblMatch.Location = new System.Drawing.Point(45, 10);
            this.lblMatch.Name = "lblMatch";
            this.lblMatch.Size = new System.Drawing.Size(1070, 19);
            this.lblMatch.TabIndex = 1;
            this.lblMatch.Text = "**Possible match for your lost umbrella** — a black umbrella with a wooden handle was turned in at the Canteen.";
            //
            // lnkMatch
            //
            this.lnkMatch.AutoSize = true;
            this.lnkMatch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lnkMatch.Font = new System.Drawing.Font("Rubik SemiBold", 14F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Pixel);
            this.lnkMatch.ForeRole = iFOUND.UI.ColorRole.Link;
            this.lnkMatch.Location = new System.Drawing.Point(1132, 11);
            this.lnkMatch.Name = "lnkMatch";
            this.lnkMatch.Size = new System.Drawing.Size(56, 18);
            this.lnkMatch.TabIndex = 2;
            this.lnkMatch.Text = "Check it";
            this.lnkMatch.Click += new System.EventHandler(this.lnkMatch_Click);
            //
            // icoMatchArrow
            //
            this.icoMatchArrow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.icoMatchArrow.ForeRole = iFOUND.UI.ColorRole.Link;
            this.icoMatchArrow.Icon = iFOUND.UI.FaIcon.ArrowRight;
            this.icoMatchArrow.IconSize = 14F;
            this.icoMatchArrow.Location = new System.Drawing.Point(1197, 1);
            this.icoMatchArrow.Name = "icoMatchArrow";
            this.icoMatchArrow.Size = new System.Drawing.Size(12, 39);
            this.icoMatchArrow.TabIndex = 3;
            this.icoMatchArrow.Click += new System.EventHandler(this.lnkMatch_Click);
            //
            // pnlReport
            //
            this.pnlReport.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlReport.Controls.Add(this.icoReport);
            this.pnlReport.Controls.Add(this.lblReport);
            this.pnlReport.Controls.Add(this.lnkReport);
            this.pnlReport.Controls.Add(this.icoReportArrow);
            this.pnlReport.CornerRadius = 4;
            this.pnlReport.Location = new System.Drawing.Point(24, 179);
            this.pnlReport.Name = "pnlReport";
            this.pnlReport.Size = new System.Drawing.Size(1222, 41);
            this.pnlReport.TabIndex = 4;
            //
            // icoReport
            //
            this.icoReport.ForeRole = iFOUND.UI.ColorRole.Link;
            this.icoReport.Icon = iFOUND.UI.FaIcon.FileLines;
            this.icoReport.IconSize = 17F;
            this.icoReport.Location = new System.Drawing.Point(15, 4);
            this.icoReport.Name = "icoReport";
            this.icoReport.Size = new System.Drawing.Size(18, 35);
            this.icoReport.TabIndex = 0;
            //
            // lblReport
            //
            this.lblReport.Location = new System.Drawing.Point(45, 10);
            this.lblReport.Name = "lblReport";
            this.lblReport.Size = new System.Drawing.Size(1050, 19);
            this.lblReport.TabIndex = 1;
            this.lblReport.Text = "**Bring the pink pencil case to the Lost & Found Office.** The office logs it into a locker when you hand it in (RP-2026-0020).";
            //
            // lnkReport
            //
            this.lnkReport.AutoSize = true;
            this.lnkReport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lnkReport.Font = new System.Drawing.Font("Rubik SemiBold", 14F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Pixel);
            this.lnkReport.ForeRole = iFOUND.UI.ColorRole.Link;
            this.lnkReport.Location = new System.Drawing.Point(1108, 11);
            this.lnkReport.Name = "lnkReport";
            this.lnkReport.Size = new System.Drawing.Size(80, 18);
            this.lnkReport.TabIndex = 2;
            this.lnkReport.Text = "My reports";
            this.lnkReport.Click += new System.EventHandler(this.lnkReport_Click);
            //
            // icoReportArrow
            //
            this.icoReportArrow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.icoReportArrow.ForeRole = iFOUND.UI.ColorRole.Link;
            this.icoReportArrow.Icon = iFOUND.UI.FaIcon.ArrowRight;
            this.icoReportArrow.IconSize = 14F;
            this.icoReportArrow.Location = new System.Drawing.Point(1197, 1);
            this.icoReportArrow.Name = "icoReportArrow";
            this.icoReportArrow.Size = new System.Drawing.Size(12, 39);
            this.icoReportArrow.TabIndex = 3;
            this.icoReportArrow.Click += new System.EventHandler(this.lnkReport_Click);
            //
            // pnlBody
            //
            this.pnlBody.BackRole = iFOUND.UI.ColorRole.Bg;
            this.pnlBody.Controls.Add(this.pnlLostTile);
            this.pnlBody.Controls.Add(this.pnlFoundTile);
            this.pnlBody.Controls.Add(this.lblFeedTitle);
            this.pnlBody.Controls.Add(this.txtBoxSearch);
            this.pnlBody.Controls.Add(this.cboSort);
            this.pnlBody.Controls.Add(this.chipEverything);
            this.pnlBody.Controls.Add(this.chipElectronics);
            this.pnlBody.Controls.Add(this.chipBags);
            this.pnlBody.Controls.Add(this.chipBottles);
            this.pnlBody.Controls.Add(this.chipUmbrellas);
            this.pnlBody.Controls.Add(this.pnlItems);
            this.pnlBody.Location = new System.Drawing.Point(24, 185);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Size = new System.Drawing.Size(1222, 546);
            this.pnlBody.TabIndex = 4;
            //
            // pnlLostTile
            //
            this.pnlLostTile.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlLostTile.Controls.Add(this.icoLost);
            this.pnlLostTile.Controls.Add(this.lblLostTitle);
            this.pnlLostTile.Controls.Add(this.lblLostText);
            this.pnlLostTile.Controls.Add(this.icoLostArrow);
            this.pnlLostTile.CornerRadius = 4;
            this.pnlLostTile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlLostTile.Location = new System.Drawing.Point(0, 0);
            this.pnlLostTile.Name = "pnlLostTile";
            this.pnlLostTile.Size = new System.Drawing.Size(605, 64);
            this.pnlLostTile.TabIndex = 0;
            this.pnlLostTile.Click += new System.EventHandler(this.pnlLostTile_Click);
            //
            // icoLost
            //
            this.icoLost.BackRole = iFOUND.UI.ColorRole.Surface2;
            this.icoLost.ForeRole = iFOUND.UI.ColorRole.Pri;
            this.icoLost.Icon = iFOUND.UI.FaIcon.MagnifyingGlass;
            this.icoLost.IconSize = 18F;
            this.icoLost.Location = new System.Drawing.Point(17, 12);
            this.icoLost.Name = "icoLost";
            this.icoLost.Size = new System.Drawing.Size(40, 40);
            this.icoLost.TabIndex = 0;
            this.icoLost.Click += new System.EventHandler(this.pnlLostTile_Click);
            //
            // lblLostTitle
            //
            this.lblLostTitle.AutoSize = true;
            this.lblLostTitle.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblLostTitle.Location = new System.Drawing.Point(71, 11);
            this.lblLostTitle.Name = "lblLostTitle";
            this.lblLostTitle.Size = new System.Drawing.Size(126, 20);
            this.lblLostTitle.TabIndex = 1;
            this.lblLostTitle.Text = "I lost something";
            this.lblLostTitle.Click += new System.EventHandler(this.pnlLostTile_Click);
            //
            // lblLostText
            //
            this.lblLostText.AutoSize = true;
            this.lblLostText.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblLostText.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblLostText.Location = new System.Drawing.Point(71, 33);
            this.lblLostText.Name = "lblLostText";
            this.lblLostText.Size = new System.Drawing.Size(353, 18);
            this.lblLostText.TabIndex = 2;
            this.lblLostText.Text = "Tell the office what you lost. We’ll let you know if it turns up.";
            this.lblLostText.Click += new System.EventHandler(this.pnlLostTile_Click);
            //
            // icoLostArrow
            //
            this.icoLostArrow.Icon = iFOUND.UI.FaIcon.ArrowRight;
            this.icoLostArrow.IconSize = 15F;
            this.icoLostArrow.Location = new System.Drawing.Point(575, 4);
            this.icoLostArrow.Name = "icoLostArrow";
            this.icoLostArrow.Size = new System.Drawing.Size(14, 58);
            this.icoLostArrow.TabIndex = 3;
            this.icoLostArrow.Click += new System.EventHandler(this.pnlLostTile_Click);
            //
            // pnlFoundTile
            //
            this.pnlFoundTile.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlFoundTile.Controls.Add(this.icoFound);
            this.pnlFoundTile.Controls.Add(this.lblFoundTitle);
            this.pnlFoundTile.Controls.Add(this.lblFoundText);
            this.pnlFoundTile.Controls.Add(this.icoFoundArrow);
            this.pnlFoundTile.CornerRadius = 4;
            this.pnlFoundTile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlFoundTile.Location = new System.Drawing.Point(617, 0);
            this.pnlFoundTile.Name = "pnlFoundTile";
            this.pnlFoundTile.Size = new System.Drawing.Size(605, 64);
            this.pnlFoundTile.TabIndex = 1;
            this.pnlFoundTile.Click += new System.EventHandler(this.pnlFoundTile_Click);
            //
            // icoFound
            //
            this.icoFound.BackRole = iFOUND.UI.ColorRole.Surface2;
            this.icoFound.ForeRole = iFOUND.UI.ColorRole.Pri;
            this.icoFound.Icon = iFOUND.UI.FaIcon.HandHolding;
            this.icoFound.IconSize = 18F;
            this.icoFound.Location = new System.Drawing.Point(17, 12);
            this.icoFound.Name = "icoFound";
            this.icoFound.Size = new System.Drawing.Size(40, 40);
            this.icoFound.TabIndex = 0;
            this.icoFound.Click += new System.EventHandler(this.pnlFoundTile_Click);
            //
            // lblFoundTitle
            //
            this.lblFoundTitle.AutoSize = true;
            this.lblFoundTitle.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblFoundTitle.Location = new System.Drawing.Point(71, 11);
            this.lblFoundTitle.Name = "lblFoundTitle";
            this.lblFoundTitle.Size = new System.Drawing.Size(142, 20);
            this.lblFoundTitle.TabIndex = 1;
            this.lblFoundTitle.Text = "I found something";
            this.lblFoundTitle.Click += new System.EventHandler(this.pnlFoundTile_Click);
            //
            // lblFoundText
            //
            this.lblFoundText.AutoSize = true;
            this.lblFoundText.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblFoundText.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblFoundText.Location = new System.Drawing.Point(71, 33);
            this.lblFoundText.Name = "lblFoundText";
            this.lblFoundText.Size = new System.Drawing.Size(286, 18);
            this.lblFoundText.TabIndex = 2;
            this.lblFoundText.Text = "Report it, then bring it to the Lost & Found Office.";
            this.lblFoundText.Click += new System.EventHandler(this.pnlFoundTile_Click);
            //
            // icoFoundArrow
            //
            this.icoFoundArrow.Icon = iFOUND.UI.FaIcon.ArrowRight;
            this.icoFoundArrow.IconSize = 15F;
            this.icoFoundArrow.Location = new System.Drawing.Point(575, 4);
            this.icoFoundArrow.Name = "icoFoundArrow";
            this.icoFoundArrow.Size = new System.Drawing.Size(14, 58);
            this.icoFoundArrow.TabIndex = 3;
            this.icoFoundArrow.Click += new System.EventHandler(this.pnlFoundTile_Click);
            //
            // lblFeedTitle
            //
            this.lblFeedTitle.AutoSize = true;
            this.lblFeedTitle.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblFeedTitle.Location = new System.Drawing.Point(0, 87);
            this.lblFeedTitle.Name = "lblFeedTitle";
            this.lblFeedTitle.Size = new System.Drawing.Size(138, 20);
            this.lblFeedTitle.TabIndex = 2;
            this.lblFeedTitle.Text = "Found on campus";
            //
            // txtBoxSearch
            //
            this.txtBoxSearch.Font = new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtBoxSearch.Icon = iFOUND.UI.FaIcon.MagnifyingGlass;
            this.txtBoxSearch.Location = new System.Drawing.Point(154, 78);
            this.txtBoxSearch.Name = "txtBoxSearch";
            this.txtBoxSearch.Placeholder = "Search by name, color, or place";
            this.txtBoxSearch.Size = new System.Drawing.Size(340, 40);
            this.txtBoxSearch.TabIndex = 3;
            this.txtBoxSearch.TextChanged += new System.EventHandler(this.txtBoxSearch_TextChanged);
            //
            // cboSort
            //
            this.cboSort.ItemHeight = 34;
            this.cboSort.Items.AddRange(new object[] {
            "Newest first",
            "Oldest first",
            "Name A–Z"});
            this.cboSort.Location = new System.Drawing.Point(504, 78);
            this.cboSort.Name = "cboSort";
            this.cboSort.Size = new System.Drawing.Size(170, 40);
            this.cboSort.TabIndex = 4;
            this.cboSort.SelectedIndexChanged += new System.EventHandler(this.cboSort_SelectedIndexChanged);
            //
            // chipEverything
            //
            this.chipEverything.BoldWhenSelected = true;
            this.chipEverything.Font = new System.Drawing.Font("Rubik Medium", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.chipEverything.GroupName = "category";
            this.chipEverything.Location = new System.Drawing.Point(154, 126);
            this.chipEverything.Name = "chipEverything";
            this.chipEverything.Selected = true;
            this.chipEverything.Size = new System.Drawing.Size(96, 34);
            this.chipEverything.TabIndex = 5;
            this.chipEverything.Text = "Everything";
            this.chipEverything.SelectedChanged += new System.EventHandler(this.chipCategory_SelectedChanged);
            //
            // chipElectronics
            //
            this.chipElectronics.BoldWhenSelected = true;
            this.chipElectronics.Font = new System.Drawing.Font("Rubik Medium", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.chipElectronics.GroupName = "category";
            this.chipElectronics.Location = new System.Drawing.Point(256, 126);
            this.chipElectronics.Name = "chipElectronics";
            this.chipElectronics.Size = new System.Drawing.Size(97, 34);
            this.chipElectronics.TabIndex = 6;
            this.chipElectronics.Text = "Electronics";
            this.chipElectronics.SelectedChanged += new System.EventHandler(this.chipCategory_SelectedChanged);
            //
            // chipBags
            //
            this.chipBags.BoldWhenSelected = true;
            this.chipBags.Font = new System.Drawing.Font("Rubik Medium", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.chipBags.GroupName = "category";
            this.chipBags.Location = new System.Drawing.Point(359, 126);
            this.chipBags.Name = "chipBags";
            this.chipBags.Size = new System.Drawing.Size(58, 34);
            this.chipBags.TabIndex = 7;
            this.chipBags.Text = "Bags";
            this.chipBags.SelectedChanged += new System.EventHandler(this.chipCategory_SelectedChanged);
            //
            // chipBottles
            //
            this.chipBottles.BoldWhenSelected = true;
            this.chipBottles.Font = new System.Drawing.Font("Rubik Medium", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.chipBottles.GroupName = "category";
            this.chipBottles.Location = new System.Drawing.Point(423, 126);
            this.chipBottles.Name = "chipBottles";
            this.chipBottles.Size = new System.Drawing.Size(71, 34);
            this.chipBottles.TabIndex = 8;
            this.chipBottles.Text = "Bottles";
            this.chipBottles.SelectedChanged += new System.EventHandler(this.chipCategory_SelectedChanged);
            //
            // chipUmbrellas
            //
            this.chipUmbrellas.BoldWhenSelected = true;
            this.chipUmbrellas.Font = new System.Drawing.Font("Rubik Medium", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.chipUmbrellas.GroupName = "category";
            this.chipUmbrellas.Location = new System.Drawing.Point(500, 126);
            this.chipUmbrellas.Name = "chipUmbrellas";
            this.chipUmbrellas.Size = new System.Drawing.Size(88, 34);
            this.chipUmbrellas.TabIndex = 9;
            this.chipUmbrellas.Text = "Umbrellas";
            this.chipUmbrellas.SelectedChanged += new System.EventHandler(this.chipCategory_SelectedChanged);
            //
            // pnlItems
            //
            this.pnlItems.BackRole = iFOUND.UI.ColorRole.Bg;
            this.pnlItems.Controls.Add(this.emptyItems);
            this.pnlItems.Location = new System.Drawing.Point(0, 172);
            this.pnlItems.Name = "pnlItems";
            this.pnlItems.Size = new System.Drawing.Size(1222, 374);
            this.pnlItems.TabIndex = 10;
            //
            // emptyItems
            //
            this.emptyItems.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.emptyItems.Icon = iFOUND.UI.FaIcon.MagnifyingGlass;
            this.emptyItems.IconRole = iFOUND.UI.ColorRole.Ink2;
            this.emptyItems.IconSize = 40F;
            this.emptyItems.Location = new System.Drawing.Point(401, 32);
            this.emptyItems.Message = "Items turned in to the Lost & Found Office will show up here.";
            this.emptyItems.Name = "emptyItems";
            this.emptyItems.Size = new System.Drawing.Size(420, 180);
            this.emptyItems.TabIndex = 0;
            this.emptyItems.Title = "No found items right now";
            //
            // StudentHomeForm
            //
            this.AutoScroll = true;
            this.AutoScrollMargin = new System.Drawing.Size(0, 20);
            this.ClientSize = new System.Drawing.Size(1270, 768);
            this.Controls.Add(this.lblContext);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pnlTicket);
            this.Controls.Add(this.pnlMatch);
            this.Controls.Add(this.pnlReport);
            this.Controls.Add(this.pnlBody);
            this.Name = "StudentHomeForm";
            this.Text = "Home";
            this.pnlTicket.ResumeLayout(false);
            this.pnlMatch.ResumeLayout(false);
            this.pnlMatch.PerformLayout();
            this.pnlReport.ResumeLayout(false);
            this.pnlReport.PerformLayout();
            this.pnlBody.ResumeLayout(false);
            this.pnlBody.PerformLayout();
            this.pnlLostTile.ResumeLayout(false);
            this.pnlLostTile.PerformLayout();
            this.pnlFoundTile.ResumeLayout(false);
            this.pnlFoundTile.PerformLayout();
            this.pnlItems.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private iFOUND.Controls.ThemedLabel lblContext;
        private iFOUND.Controls.ThemedLabel lblTitle;
        private iFOUND.Controls.ThemedPanel pnlTicket;
        private iFOUND.Controls.IconBox icoTicket;
        private iFOUND.Controls.MarkupLabel lblTicket;
        private iFOUND.Controls.ThemedLabel lnkTicket;
        private iFOUND.Controls.IconBox icoTicketArrow;
        private iFOUND.Controls.ThemedPanel pnlMatch;
        private iFOUND.Controls.IconBox icoMatch;
        private iFOUND.Controls.MarkupLabel lblMatch;
        private iFOUND.Controls.ThemedLabel lnkMatch;
        private iFOUND.Controls.IconBox icoMatchArrow;
        private iFOUND.Controls.ThemedPanel pnlReport;
        private iFOUND.Controls.IconBox icoReport;
        private iFOUND.Controls.MarkupLabel lblReport;
        private iFOUND.Controls.ThemedLabel lnkReport;
        private iFOUND.Controls.IconBox icoReportArrow;
        private iFOUND.Controls.ThemedPanel pnlBody;
        private iFOUND.Controls.ThemedPanel pnlLostTile;
        private iFOUND.Controls.IconBox icoLost;
        private iFOUND.Controls.ThemedLabel lblLostTitle;
        private iFOUND.Controls.ThemedLabel lblLostText;
        private iFOUND.Controls.IconBox icoLostArrow;
        private iFOUND.Controls.ThemedPanel pnlFoundTile;
        private iFOUND.Controls.IconBox icoFound;
        private iFOUND.Controls.ThemedLabel lblFoundTitle;
        private iFOUND.Controls.ThemedLabel lblFoundText;
        private iFOUND.Controls.IconBox icoFoundArrow;
        private iFOUND.Controls.ThemedLabel lblFeedTitle;
        private iFOUND.Controls.InputBox txtBoxSearch;
        private iFOUND.Controls.ThemedComboBox cboSort;
        private iFOUND.Controls.Chip chipEverything;
        private iFOUND.Controls.Chip chipElectronics;
        private iFOUND.Controls.Chip chipBags;
        private iFOUND.Controls.Chip chipBottles;
        private iFOUND.Controls.Chip chipUmbrellas;
        private iFOUND.Controls.ThemedPanel pnlItems;
        private iFOUND.Controls.EmptyState emptyItems;
    }
}
