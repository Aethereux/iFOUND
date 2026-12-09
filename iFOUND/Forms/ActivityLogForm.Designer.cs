namespace iFOUND
{
    partial class ActivityLogForm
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
            this.lblSearch = new iFOUND.Controls.ThemedLabel();
            this.txtBoxSearch = new iFOUND.Controls.InputBox();
            this.lblWho = new iFOUND.Controls.ThemedLabel();
            this.cboWho = new iFOUND.Controls.ThemedComboBox();
            this.lblWhat = new iFOUND.Controls.ThemedLabel();
            this.cboWhat = new iFOUND.Controls.ThemedComboBox();
            this.lblDates = new iFOUND.Controls.ThemedLabel();
            this.txtBoxDates = new iFOUND.Controls.InputBox();
            this.btnSaveCsv = new iFOUND.Controls.ActionButton();
            this.pnlTable = new iFOUND.Controls.ThemedPanel();
            this.emptyState = new iFOUND.Controls.EmptyState();
            this.pnlRows = new iFOUND.Controls.ThemedPanel();
            this.pnlHeader = new iFOUND.Controls.ThemedPanel();
            this.lblWhatHeader = new iFOUND.Controls.ThemedLabel();
            this.lblWhoHeader = new iFOUND.Controls.ThemedLabel();
            this.lblWhenHeader = new iFOUND.Controls.ThemedLabel();
            this.pnlFooterLine = new iFOUND.Controls.ThemedPanel();
            this.lblShowing = new iFOUND.Controls.ThemedLabel();
            this.btnPrevious = new iFOUND.Controls.ActionButton();
            this.lblPage = new iFOUND.Controls.ThemedLabel();
            this.btnNext = new iFOUND.Controls.ActionButton();
            this.saveCsvDialog = new System.Windows.Forms.SaveFileDialog();
            this.pnlTable.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            //
            // lblContext
            //
            this.lblContext.AutoSize = true;
            this.lblContext.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblContext.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblContext.Location = new System.Drawing.Point(24, 20);
            this.lblContext.Name = "lblContext";
            this.lblContext.Size = new System.Drawing.Size(227, 18);
            this.lblContext.TabIndex = 0;
            this.lblContext.Text = "Every change in iFOUND, newest first";
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Rubik SemiBold", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTitle.Location = new System.Drawing.Point(24, 37);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(134, 29);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Activity log";
            //
            // lblSearch
            //
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Rubik Medium", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSearch.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblSearch.Location = new System.Drawing.Point(24, 81);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(44, 16);
            this.lblSearch.TabIndex = 2;
            this.lblSearch.Text = "Search";
            //
            // txtBoxSearch
            //
            this.txtBoxSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtBoxSearch.Icon = iFOUND.UI.FaIcon.MagnifyingGlass;
            this.txtBoxSearch.Location = new System.Drawing.Point(24, 103);
            this.txtBoxSearch.Name = "txtBoxSearch";
            this.txtBoxSearch.Placeholder = "Search by item, name or claim number";
            this.txtBoxSearch.Size = new System.Drawing.Size(474, 40);
            this.txtBoxSearch.TabIndex = 3;
            this.txtBoxSearch.TextChanged += new System.EventHandler(this.txtBoxSearch_TextChanged);
            //
            // lblWho
            //
            this.lblWho.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblWho.AutoSize = true;
            this.lblWho.Font = new System.Drawing.Font("Rubik Medium", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblWho.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblWho.Location = new System.Drawing.Point(510, 81);
            this.lblWho.Name = "lblWho";
            this.lblWho.Size = new System.Drawing.Size(30, 16);
            this.lblWho.TabIndex = 4;
            this.lblWho.Text = "Who";
            //
            // cboWho
            //
            this.cboWho.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cboWho.ItemHeight = 34;
            this.cboWho.Location = new System.Drawing.Point(510, 103);
            this.cboWho.Name = "cboWho";
            this.cboWho.Size = new System.Drawing.Size(180, 40);
            this.cboWho.TabIndex = 5;
            this.cboWho.SelectedIndexChanged += new System.EventHandler(this.cboWho_SelectedIndexChanged);
            //
            // lblWhat
            //
            this.lblWhat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblWhat.AutoSize = true;
            this.lblWhat.Font = new System.Drawing.Font("Rubik Medium", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblWhat.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblWhat.Location = new System.Drawing.Point(702, 81);
            this.lblWhat.Name = "lblWhat";
            this.lblWhat.Size = new System.Drawing.Size(32, 16);
            this.lblWhat.TabIndex = 6;
            this.lblWhat.Text = "What";
            //
            // cboWhat
            //
            this.cboWhat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cboWhat.ItemHeight = 34;
            this.cboWhat.Items.AddRange(new object[] {
            "All actions",
            "Logged items",
            "Claims",
            "Gave back",
            "Overrides",
            "Moved to archive",
            "Accounts",
            "Settings"});
            this.cboWhat.Location = new System.Drawing.Point(702, 103);
            this.cboWhat.Name = "cboWhat";
            this.cboWhat.Size = new System.Drawing.Size(180, 40);
            this.cboWhat.TabIndex = 7;
            this.cboWhat.SelectedIndexChanged += new System.EventHandler(this.cboWhat_SelectedIndexChanged);
            //
            // lblDates
            //
            this.lblDates.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDates.AutoSize = true;
            this.lblDates.Font = new System.Drawing.Font("Rubik Medium", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblDates.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblDates.Location = new System.Drawing.Point(894, 81);
            this.lblDates.Name = "lblDates";
            this.lblDates.Size = new System.Drawing.Size(36, 16);
            this.lblDates.TabIndex = 8;
            this.lblDates.Text = "Dates";
            //
            // txtBoxDates
            //
            this.txtBoxDates.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtBoxDates.Cursor = System.Windows.Forms.Cursors.Hand;
            this.txtBoxDates.Icon = iFOUND.UI.FaIcon.Calendar;
            this.txtBoxDates.Location = new System.Drawing.Point(894, 103);
            this.txtBoxDates.Name = "txtBoxDates";
            this.txtBoxDates.ReadOnly = true;
            this.txtBoxDates.Size = new System.Drawing.Size(210, 40);
            this.txtBoxDates.TabIndex = 9;
            this.txtBoxDates.Text = "Dec 1 – Dec 2, 2026";
            this.txtBoxDates.Click += new System.EventHandler(this.txtBoxDates_Click);
            //
            // btnSaveCsv
            //
            this.btnSaveCsv.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSaveCsv.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnSaveCsv.Icon = iFOUND.UI.FaIcon.FileArrowDown;
            this.btnSaveCsv.Kind = iFOUND.Controls.ButtonKind.Neutral;
            this.btnSaveCsv.Location = new System.Drawing.Point(1116, 103);
            this.btnSaveCsv.Name = "btnSaveCsv";
            this.btnSaveCsv.Size = new System.Drawing.Size(130, 40);
            this.btnSaveCsv.TabIndex = 10;
            this.btnSaveCsv.Text = "Save as CSV";
            this.btnSaveCsv.Click += new System.EventHandler(this.btnSaveCsv_Click);
            //
            // pnlTable
            //
            this.pnlTable.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlTable.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlTable.Controls.Add(this.emptyState);
            this.pnlTable.Controls.Add(this.pnlRows);
            this.pnlTable.Controls.Add(this.pnlHeader);
            this.pnlTable.CornerRadius = 4;
            this.pnlTable.Location = new System.Drawing.Point(24, 157);
            this.pnlTable.Name = "pnlTable";
            this.pnlTable.Size = new System.Drawing.Size(1222, 531);
            this.pnlTable.TabIndex = 11;
            //
            // emptyState
            //
            this.emptyState.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.emptyState.Icon = iFOUND.UI.FaIcon.ClockRotateLeft;
            this.emptyState.IconRole = iFOUND.UI.ColorRole.Ink2;
            this.emptyState.IconSize = 40F;
            this.emptyState.Location = new System.Drawing.Point(1, 35);
            this.emptyState.Message = "Nothing matches these filters. Try other words, people or dates.";
            this.emptyState.Name = "emptyState";
            this.emptyState.Size = new System.Drawing.Size(1220, 494);
            this.emptyState.TabIndex = 2;
            this.emptyState.TextWidth = 460;
            this.emptyState.Title = "No activity found";
            this.emptyState.Visible = false;
            //
            // pnlRows
            //
            this.pnlRows.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlRows.AutoScroll = true;
            this.pnlRows.Location = new System.Drawing.Point(1, 35);
            this.pnlRows.Name = "pnlRows";
            this.pnlRows.Size = new System.Drawing.Size(1220, 494);
            this.pnlRows.TabIndex = 1;
            //
            // pnlHeader
            //
            this.pnlHeader.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlHeader.BackRole = iFOUND.UI.ColorRole.Surface2;
            this.pnlHeader.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlHeader.BorderSides = iFOUND.Controls.BorderSides.Bottom;
            this.pnlHeader.Controls.Add(this.lblWhatHeader);
            this.pnlHeader.Controls.Add(this.lblWhoHeader);
            this.pnlHeader.Controls.Add(this.lblWhenHeader);
            this.pnlHeader.Location = new System.Drawing.Point(1, 1);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1220, 34);
            this.pnlHeader.TabIndex = 0;
            //
            // lblWhatHeader
            //
            this.lblWhatHeader.AutoSize = true;
            this.lblWhatHeader.Font = new System.Drawing.Font("Rubik SemiBold", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblWhatHeader.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblWhatHeader.Location = new System.Drawing.Point(390, 7);
            this.lblWhatHeader.Name = "lblWhatHeader";
            this.lblWhatHeader.Size = new System.Drawing.Size(98, 16);
            this.lblWhatHeader.TabIndex = 2;
            this.lblWhatHeader.Text = "What happened";
            //
            // lblWhoHeader
            //
            this.lblWhoHeader.AutoSize = true;
            this.lblWhoHeader.Font = new System.Drawing.Font("Rubik SemiBold", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblWhoHeader.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblWhoHeader.Location = new System.Drawing.Point(162, 7);
            this.lblWhoHeader.Name = "lblWhoHeader";
            this.lblWhoHeader.Size = new System.Drawing.Size(28, 16);
            this.lblWhoHeader.TabIndex = 1;
            this.lblWhoHeader.Text = "Who";
            //
            // lblWhenHeader
            //
            this.lblWhenHeader.AutoSize = true;
            this.lblWhenHeader.Font = new System.Drawing.Font("Rubik SemiBold", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblWhenHeader.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblWhenHeader.Location = new System.Drawing.Point(14, 7);
            this.lblWhenHeader.Name = "lblWhenHeader";
            this.lblWhenHeader.Size = new System.Drawing.Size(36, 16);
            this.lblWhenHeader.TabIndex = 0;
            this.lblWhenHeader.Text = "When";
            //
            // pnlFooterLine
            //
            this.pnlFooterLine.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlFooterLine.BackRole = iFOUND.UI.ColorRole.Line;
            this.pnlFooterLine.Location = new System.Drawing.Point(24, 702);
            this.pnlFooterLine.Name = "pnlFooterLine";
            this.pnlFooterLine.Size = new System.Drawing.Size(1222, 1);
            this.pnlFooterLine.TabIndex = 12;
            //
            // lblShowing
            //
            this.lblShowing.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblShowing.AutoSize = true;
            this.lblShowing.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblShowing.Location = new System.Drawing.Point(24, 724);
            this.lblShowing.Name = "lblShowing";
            this.lblShowing.Size = new System.Drawing.Size(136, 19);
            this.lblShowing.TabIndex = 13;
            this.lblShowing.Text = "Showing 1–50 of 214";
            //
            // btnPrevious
            //
            this.btnPrevious.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPrevious.Enabled = false;
            this.btnPrevious.Icon = iFOUND.UI.FaIcon.ChevronLeft;
            this.btnPrevious.Kind = iFOUND.Controls.ButtonKind.Neutral;
            this.btnPrevious.Location = new System.Drawing.Point(1065, 713);
            this.btnPrevious.Name = "btnPrevious";
            this.btnPrevious.Size = new System.Drawing.Size(40, 40);
            this.btnPrevious.TabIndex = 14;
            this.btnPrevious.Click += new System.EventHandler(this.btnPrevious_Click);
            //
            // lblPage
            //
            this.lblPage.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPage.AutoSize = true;
            this.lblPage.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPage.Location = new System.Drawing.Point(1115, 724);
            this.lblPage.Name = "lblPage";
            this.lblPage.Size = new System.Drawing.Size(81, 17);
            this.lblPage.TabIndex = 15;
            this.lblPage.Text = "Page 1 of 5";
            //
            // btnNext
            //
            this.btnNext.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNext.Icon = iFOUND.UI.FaIcon.ChevronRight;
            this.btnNext.Kind = iFOUND.Controls.ButtonKind.Neutral;
            this.btnNext.Location = new System.Drawing.Point(1206, 713);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(40, 40);
            this.btnNext.TabIndex = 16;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            //
            // saveCsvDialog
            //
            this.saveCsvDialog.DefaultExt = "csv";
            this.saveCsvDialog.Filter = "CSV files (*.csv)|*.csv";
            this.saveCsvDialog.Title = "Save the activity list";
            //
            // ActivityLogForm
            //
            this.ClientSize = new System.Drawing.Size(1270, 768);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.lblPage);
            this.Controls.Add(this.btnPrevious);
            this.Controls.Add(this.lblShowing);
            this.Controls.Add(this.pnlFooterLine);
            this.Controls.Add(this.pnlTable);
            this.Controls.Add(this.btnSaveCsv);
            this.Controls.Add(this.txtBoxDates);
            this.Controls.Add(this.lblDates);
            this.Controls.Add(this.cboWhat);
            this.Controls.Add(this.lblWhat);
            this.Controls.Add(this.cboWho);
            this.Controls.Add(this.lblWho);
            this.Controls.Add(this.txtBoxSearch);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblContext);
            this.Name = "ActivityLogForm";
            this.Text = "Activity log";
            this.Resize += new System.EventHandler(this.ActivityLogForm_Resize);
            this.pnlTable.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private iFOUND.Controls.ThemedLabel lblContext;
        private iFOUND.Controls.ThemedLabel lblTitle;
        private iFOUND.Controls.ThemedLabel lblSearch;
        private iFOUND.Controls.InputBox txtBoxSearch;
        private iFOUND.Controls.ThemedLabel lblWho;
        private iFOUND.Controls.ThemedComboBox cboWho;
        private iFOUND.Controls.ThemedLabel lblWhat;
        private iFOUND.Controls.ThemedComboBox cboWhat;
        private iFOUND.Controls.ThemedLabel lblDates;
        private iFOUND.Controls.InputBox txtBoxDates;
        private iFOUND.Controls.ActionButton btnSaveCsv;
        private iFOUND.Controls.ThemedPanel pnlTable;
        private iFOUND.Controls.ThemedPanel pnlHeader;
        private iFOUND.Controls.ThemedLabel lblWhenHeader;
        private iFOUND.Controls.ThemedLabel lblWhoHeader;
        private iFOUND.Controls.ThemedLabel lblWhatHeader;
        private iFOUND.Controls.ThemedPanel pnlRows;
        private iFOUND.Controls.EmptyState emptyState;
        private iFOUND.Controls.ThemedPanel pnlFooterLine;
        private iFOUND.Controls.ThemedLabel lblShowing;
        private iFOUND.Controls.ActionButton btnPrevious;
        private iFOUND.Controls.ThemedLabel lblPage;
        private iFOUND.Controls.ActionButton btnNext;
        private System.Windows.Forms.SaveFileDialog saveCsvDialog;
    }
}
