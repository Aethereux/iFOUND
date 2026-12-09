namespace iFOUND
{
    partial class ReportsForm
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
            this.lblPeriod = new iFOUND.Controls.ThemedLabel();
            this.cboPeriod = new iFOUND.Controls.ThemedComboBox();
            this.btnPrint = new iFOUND.Controls.ActionButton();
            this.btnSavePdf = new iFOUND.Controls.ActionButton();
            this.pnlLogged = new iFOUND.Controls.ThemedPanel();
            this.lblLoggedValue = new iFOUND.Controls.ThemedLabel();
            this.lblLogged = new iFOUND.Controls.ThemedLabel();
            this.pnlReturned = new iFOUND.Controls.ThemedPanel();
            this.lblReturnedValue = new iFOUND.Controls.ThemedLabel();
            this.lblReturned = new iFOUND.Controls.ThemedLabel();
            this.pnlRate = new iFOUND.Controls.ThemedPanel();
            this.lblRateHelper = new iFOUND.Controls.ThemedLabel();
            this.lblRateValue = new iFOUND.Controls.ThemedLabel();
            this.lblRate = new iFOUND.Controls.ThemedLabel();
            this.pnlAverage = new iFOUND.Controls.ThemedPanel();
            this.lblAverageHelper = new iFOUND.Controls.ThemedLabel();
            this.lblAverageValue = new iFOUND.Controls.ThemedLabel();
            this.lblAverage = new iFOUND.Controls.ThemedLabel();
            this.pnlCategories = new iFOUND.Controls.ThemedPanel();
            this.lblNoCategories = new iFOUND.Controls.ThemedLabel();
            this.chartCategories = new iFOUND.Controls.BarChart();
            this.lblCategoriesNote = new iFOUND.Controls.ThemedLabel();
            this.lblCategoriesTitle = new iFOUND.Controls.ThemedLabel();
            this.pnlPlaces = new iFOUND.Controls.ThemedPanel();
            this.lblNoPlaces = new iFOUND.Controls.ThemedLabel();
            this.chartPlaces = new iFOUND.Controls.BarChart();
            this.lblPlacesNote = new iFOUND.Controls.ThemedLabel();
            this.lblPlacesTitle = new iFOUND.Controls.ThemedLabel();
            this.pnlAttention = new iFOUND.Controls.ThemedPanel();
            this.btnSeeItems = new iFOUND.Controls.ActionButton();
            this.lblAttentionText = new iFOUND.Controls.ThemedLabel();
            this.pnlArchiveChip = new iFOUND.Controls.ThemedPanel();
            this.lblArchiveChip = new iFOUND.Controls.ThemedLabel();
            this.iconArchive = new iFOUND.Controls.IconBox();
            this.lblAttentionTitle = new iFOUND.Controls.ThemedLabel();
            this.pnlHowWeCount = new iFOUND.Controls.ThemedPanel();
            this.lblHowText = new iFOUND.Controls.ThemedLabel();
            this.lblHowTitle = new iFOUND.Controls.ThemedLabel();
            this.printDocument = new System.Drawing.Printing.PrintDocument();
            this.printDialog = new System.Windows.Forms.PrintDialog();
            this.savePdfDialog = new System.Windows.Forms.SaveFileDialog();
            this.pnlLogged.SuspendLayout();
            this.pnlReturned.SuspendLayout();
            this.pnlRate.SuspendLayout();
            this.pnlAverage.SuspendLayout();
            this.pnlCategories.SuspendLayout();
            this.pnlPlaces.SuspendLayout();
            this.pnlAttention.SuspendLayout();
            this.pnlArchiveChip.SuspendLayout();
            this.pnlHowWeCount.SuspendLayout();
            this.SuspendLayout();
            //
            // lblContext
            //
            this.lblContext.AutoSize = true;
            this.lblContext.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblContext.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblContext.Location = new System.Drawing.Point(24, 20);
            this.lblContext.Name = "lblContext";
            this.lblContext.Size = new System.Drawing.Size(120, 18);
            this.lblContext.TabIndex = 0;
            this.lblContext.Text = "For the last 30 days";
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Rubik SemiBold", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTitle.Location = new System.Drawing.Point(24, 37);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(94, 29);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Statistics";
            //
            // lblPeriod
            //
            this.lblPeriod.AutoSize = true;
            this.lblPeriod.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPeriod.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblPeriod.Location = new System.Drawing.Point(24, 94);
            this.lblPeriod.Name = "lblPeriod";
            this.lblPeriod.Size = new System.Drawing.Size(43, 17);
            this.lblPeriod.TabIndex = 2;
            this.lblPeriod.Text = "Period";
            //
            // cboPeriod
            //
            this.cboPeriod.ItemHeight = 34;
            this.cboPeriod.Items.AddRange(new object[] {
            "Last 7 days",
            "Last 30 days",
            "This school year"});
            this.cboPeriod.Location = new System.Drawing.Point(78, 83);
            this.cboPeriod.Name = "cboPeriod";
            this.cboPeriod.Size = new System.Drawing.Size(200, 40);
            this.cboPeriod.TabIndex = 3;
            this.cboPeriod.SelectedIndexChanged += new System.EventHandler(this.cboPeriod_SelectedIndexChanged);
            //
            // btnPrint
            //
            this.btnPrint.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnPrint.Icon = iFOUND.UI.FaIcon.Print;
            this.btnPrint.Kind = iFOUND.Controls.ButtonKind.Neutral;
            this.btnPrint.Location = new System.Drawing.Point(1012, 83);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(90, 40);
            this.btnPrint.TabIndex = 4;
            this.btnPrint.Text = "Print";
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            //
            // btnSavePdf
            //
            this.btnSavePdf.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnSavePdf.Icon = iFOUND.UI.FaIcon.FileArrowDown;
            this.btnSavePdf.Kind = iFOUND.Controls.ButtonKind.Neutral;
            this.btnSavePdf.Location = new System.Drawing.Point(1112, 83);
            this.btnSavePdf.Name = "btnSavePdf";
            this.btnSavePdf.Size = new System.Drawing.Size(134, 40);
            this.btnSavePdf.TabIndex = 5;
            this.btnSavePdf.Text = "Save as PDF";
            this.btnSavePdf.Click += new System.EventHandler(this.btnSavePdf_Click);
            //
            // pnlLogged
            //
            this.pnlLogged.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlLogged.Controls.Add(this.lblLoggedValue);
            this.pnlLogged.Controls.Add(this.lblLogged);
            this.pnlLogged.CornerRadius = 4;
            this.pnlLogged.Location = new System.Drawing.Point(24, 137);
            this.pnlLogged.Name = "pnlLogged";
            this.pnlLogged.Size = new System.Drawing.Size(296, 80);
            this.pnlLogged.TabIndex = 6;
            //
            // lblLoggedValue
            //
            this.lblLoggedValue.AutoSize = true;
            this.lblLoggedValue.Font = new System.Drawing.Font("Rubik SemiBold", 26F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblLoggedValue.Location = new System.Drawing.Point(16, 31);
            this.lblLoggedValue.Name = "lblLoggedValue";
            this.lblLoggedValue.Size = new System.Drawing.Size(34, 31);
            this.lblLoggedValue.TabIndex = 1;
            this.lblLoggedValue.Text = "34";
            //
            // lblLogged
            //
            this.lblLogged.AutoSize = true;
            this.lblLogged.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblLogged.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblLogged.Location = new System.Drawing.Point(16, 12);
            this.lblLogged.Name = "lblLogged";
            this.lblLogged.Size = new System.Drawing.Size(120, 18);
            this.lblLogged.TabIndex = 0;
            this.lblLogged.Text = "Found items logged";
            //
            // pnlReturned
            //
            this.pnlReturned.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlReturned.Controls.Add(this.lblReturnedValue);
            this.pnlReturned.Controls.Add(this.lblReturned);
            this.pnlReturned.CornerRadius = 4;
            this.pnlReturned.Location = new System.Drawing.Point(333, 137);
            this.pnlReturned.Name = "pnlReturned";
            this.pnlReturned.Size = new System.Drawing.Size(296, 80);
            this.pnlReturned.TabIndex = 7;
            //
            // lblReturnedValue
            //
            this.lblReturnedValue.AutoSize = true;
            this.lblReturnedValue.Font = new System.Drawing.Font("Rubik SemiBold", 26F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblReturnedValue.Location = new System.Drawing.Point(16, 31);
            this.lblReturnedValue.Name = "lblReturnedValue";
            this.lblReturnedValue.Size = new System.Drawing.Size(32, 31);
            this.lblReturnedValue.TabIndex = 1;
            this.lblReturnedValue.Text = "18";
            //
            // lblReturned
            //
            this.lblReturned.AutoSize = true;
            this.lblReturned.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblReturned.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblReturned.Location = new System.Drawing.Point(16, 12);
            this.lblReturned.Name = "lblReturned";
            this.lblReturned.Size = new System.Drawing.Size(120, 18);
            this.lblReturned.TabIndex = 0;
            this.lblReturned.Text = "Returned to owners";
            //
            // pnlRate
            //
            this.pnlRate.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlRate.Controls.Add(this.lblRateHelper);
            this.pnlRate.Controls.Add(this.lblRateValue);
            this.pnlRate.Controls.Add(this.lblRate);
            this.pnlRate.CornerRadius = 4;
            this.pnlRate.Location = new System.Drawing.Point(641, 137);
            this.pnlRate.Name = "pnlRate";
            this.pnlRate.Size = new System.Drawing.Size(297, 80);
            this.pnlRate.TabIndex = 8;
            //
            // lblRateHelper
            //
            this.lblRateHelper.AutoSize = true;
            this.lblRateHelper.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblRateHelper.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblRateHelper.Location = new System.Drawing.Point(79, 43);
            this.lblRateHelper.Name = "lblRateHelper";
            this.lblRateHelper.Size = new System.Drawing.Size(51, 18);
            this.lblRateHelper.TabIndex = 2;
            this.lblRateHelper.Text = "18 of 34";
            //
            // lblRateValue
            //
            this.lblRateValue.Font = new System.Drawing.Font("Rubik SemiBold", 26F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblRateValue.Location = new System.Drawing.Point(16, 31);
            this.lblRateValue.Name = "lblRateValue";
            this.lblRateValue.Size = new System.Drawing.Size(55, 31);
            this.lblRateValue.TabIndex = 1;
            this.lblRateValue.Text = "53%";
            //
            // lblRate
            //
            this.lblRate.AutoSize = true;
            this.lblRate.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblRate.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblRate.Location = new System.Drawing.Point(16, 12);
            this.lblRate.Name = "lblRate";
            this.lblRate.Size = new System.Drawing.Size(72, 18);
            this.lblRate.TabIndex = 0;
            this.lblRate.Text = "Return rate";
            //
            // pnlAverage
            //
            this.pnlAverage.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlAverage.Controls.Add(this.lblAverageHelper);
            this.pnlAverage.Controls.Add(this.lblAverageValue);
            this.pnlAverage.Controls.Add(this.lblAverage);
            this.pnlAverage.CornerRadius = 4;
            this.pnlAverage.Location = new System.Drawing.Point(950, 137);
            this.pnlAverage.Name = "pnlAverage";
            this.pnlAverage.Size = new System.Drawing.Size(296, 80);
            this.pnlAverage.TabIndex = 9;
            //
            // lblAverageHelper
            //
            this.lblAverageHelper.AutoSize = true;
            this.lblAverageHelper.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblAverageHelper.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblAverageHelper.Location = new System.Drawing.Point(64, 43);
            this.lblAverageHelper.Name = "lblAverageHelper";
            this.lblAverageHelper.Size = new System.Drawing.Size(29, 18);
            this.lblAverageHelper.TabIndex = 2;
            this.lblAverageHelper.Text = "days";
            //
            // lblAverageValue
            //
            this.lblAverageValue.Font = new System.Drawing.Font("Rubik SemiBold", 26F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblAverageValue.Location = new System.Drawing.Point(16, 31);
            this.lblAverageValue.Name = "lblAverageValue";
            this.lblAverageValue.Size = new System.Drawing.Size(40, 31);
            this.lblAverageValue.TabIndex = 1;
            this.lblAverageValue.Text = "4.2";
            //
            // lblAverage
            //
            this.lblAverage.AutoSize = true;
            this.lblAverage.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblAverage.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblAverage.Location = new System.Drawing.Point(16, 12);
            this.lblAverage.Name = "lblAverage";
            this.lblAverage.Size = new System.Drawing.Size(167, 18);
            this.lblAverage.TabIndex = 0;
            this.lblAverage.Text = "Average days until returned";
            //
            // pnlCategories
            //
            this.pnlCategories.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlCategories.Controls.Add(this.lblNoCategories);
            this.pnlCategories.Controls.Add(this.chartCategories);
            this.pnlCategories.Controls.Add(this.lblCategoriesNote);
            this.pnlCategories.Controls.Add(this.lblCategoriesTitle);
            this.pnlCategories.CornerRadius = 4;
            this.pnlCategories.Location = new System.Drawing.Point(24, 231);
            this.pnlCategories.Name = "pnlCategories";
            this.pnlCategories.Size = new System.Drawing.Size(491, 358);
            this.pnlCategories.TabIndex = 10;
            //
            // lblNoCategories
            //
            this.lblNoCategories.AutoSize = true;
            this.lblNoCategories.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblNoCategories.Location = new System.Drawing.Point(16, 68);
            this.lblNoCategories.Name = "lblNoCategories";
            this.lblNoCategories.Size = new System.Drawing.Size(230, 19);
            this.lblNoCategories.TabIndex = 3;
            this.lblNoCategories.Text = "No items were logged in this period.";
            this.lblNoCategories.Visible = false;
            //
            // chartCategories
            //
            this.chartCategories.Location = new System.Drawing.Point(16, 68);
            this.chartCategories.Name = "chartCategories";
            this.chartCategories.Size = new System.Drawing.Size(459, 274);
            this.chartCategories.TabIndex = 2;
            //
            // lblCategoriesNote
            //
            this.lblCategoriesNote.AutoSize = true;
            this.lblCategoriesNote.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCategoriesNote.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblCategoriesNote.Location = new System.Drawing.Point(16, 38);
            this.lblCategoriesNote.Name = "lblCategoriesNote";
            this.lblCategoriesNote.Size = new System.Drawing.Size(245, 18);
            this.lblCategoriesNote.TabIndex = 1;
            this.lblCategoriesNote.Text = "Items logged in the last 30 days (34 in all)";
            //
            // lblCategoriesTitle
            //
            this.lblCategoriesTitle.AutoSize = true;
            this.lblCategoriesTitle.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCategoriesTitle.Location = new System.Drawing.Point(16, 16);
            this.lblCategoriesTitle.Name = "lblCategoriesTitle";
            this.lblCategoriesTitle.Size = new System.Drawing.Size(190, 19);
            this.lblCategoriesTitle.TabIndex = 0;
            this.lblCategoriesTitle.Text = "Found items by category";
            //
            // pnlPlaces
            //
            this.pnlPlaces.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlPlaces.Controls.Add(this.lblNoPlaces);
            this.pnlPlaces.Controls.Add(this.chartPlaces);
            this.pnlPlaces.Controls.Add(this.lblPlacesNote);
            this.pnlPlaces.Controls.Add(this.lblPlacesTitle);
            this.pnlPlaces.CornerRadius = 4;
            this.pnlPlaces.Location = new System.Drawing.Point(531, 231);
            this.pnlPlaces.Name = "pnlPlaces";
            this.pnlPlaces.Size = new System.Drawing.Size(427, 352);
            this.pnlPlaces.TabIndex = 11;
            //
            // lblNoPlaces
            //
            this.lblNoPlaces.AutoSize = true;
            this.lblNoPlaces.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblNoPlaces.Location = new System.Drawing.Point(16, 68);
            this.lblNoPlaces.Name = "lblNoPlaces";
            this.lblNoPlaces.Size = new System.Drawing.Size(230, 19);
            this.lblNoPlaces.TabIndex = 3;
            this.lblNoPlaces.Text = "No items were logged in this period.";
            this.lblNoPlaces.Visible = false;
            //
            // chartPlaces
            //
            this.chartPlaces.ChartStyle = iFOUND.Controls.BarChartStyle.Ranked;
            this.chartPlaces.Location = new System.Drawing.Point(16, 68);
            this.chartPlaces.Name = "chartPlaces";
            this.chartPlaces.RowHeight = 45;
            this.chartPlaces.Size = new System.Drawing.Size(395, 270);
            this.chartPlaces.TabIndex = 2;
            //
            // lblPlacesNote
            //
            this.lblPlacesNote.AutoSize = true;
            this.lblPlacesNote.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPlacesNote.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblPlacesNote.Location = new System.Drawing.Point(16, 38);
            this.lblPlacesNote.Name = "lblPlacesNote";
            this.lblPlacesNote.Size = new System.Drawing.Size(194, 18);
            this.lblPlacesNote.TabIndex = 1;
            this.lblPlacesNote.Text = "Places, most items first (34 in all)";
            //
            // lblPlacesTitle
            //
            this.lblPlacesTitle.AutoSize = true;
            this.lblPlacesTitle.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPlacesTitle.Location = new System.Drawing.Point(16, 16);
            this.lblPlacesTitle.Name = "lblPlacesTitle";
            this.lblPlacesTitle.Size = new System.Drawing.Size(176, 19);
            this.lblPlacesTitle.TabIndex = 0;
            this.lblPlacesTitle.Text = "Where items are found";
            //
            // pnlAttention
            //
            this.pnlAttention.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlAttention.Controls.Add(this.btnSeeItems);
            this.pnlAttention.Controls.Add(this.lblAttentionText);
            this.pnlAttention.Controls.Add(this.pnlArchiveChip);
            this.pnlAttention.Controls.Add(this.lblAttentionTitle);
            this.pnlAttention.CornerRadius = 4;
            this.pnlAttention.Location = new System.Drawing.Point(974, 231);
            this.pnlAttention.Name = "pnlAttention";
            this.pnlAttention.Size = new System.Drawing.Size(272, 224);
            this.pnlAttention.TabIndex = 12;
            //
            // btnSeeItems
            //
            this.btnSeeItems.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnSeeItems.Icon = iFOUND.UI.FaIcon.ArrowRight;
            this.btnSeeItems.IconAfterText = true;
            this.btnSeeItems.Kind = iFOUND.Controls.ButtonKind.Neutral;
            this.btnSeeItems.Location = new System.Drawing.Point(16, 167);
            this.btnSeeItems.Name = "btnSeeItems";
            this.btnSeeItems.Size = new System.Drawing.Size(120, 40);
            this.btnSeeItems.TabIndex = 3;
            this.btnSeeItems.Text = "See items";
            this.btnSeeItems.Click += new System.EventHandler(this.btnSeeItems_Click);
            //
            // lblAttentionText
            //
            this.lblAttentionText.AutoSize = true;
            this.lblAttentionText.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblAttentionText.Location = new System.Drawing.Point(16, 100);
            this.lblAttentionText.LineHeight = 18.9F;
            this.lblAttentionText.MaximumSize = new System.Drawing.Size(236, 0);
            this.lblAttentionText.Name = "lblAttentionText";
            this.lblAttentionText.Size = new System.Drawing.Size(236, 57);
            this.lblAttentionText.TabIndex = 2;
            this.lblAttentionText.Text = "Gray hoodie, size M on Dec 5 and Blue lunch box on Dec 8. Check them before they move to the archive.";
            //
            // pnlArchiveChip
            //
            this.pnlArchiveChip.BackRole = iFOUND.UI.ColorRole.Yellow;
            this.pnlArchiveChip.Controls.Add(this.lblArchiveChip);
            this.pnlArchiveChip.Controls.Add(this.iconArchive);
            this.pnlArchiveChip.CornerRadius = 4;
            this.pnlArchiveChip.Location = new System.Drawing.Point(16, 46);
            this.pnlArchiveChip.Name = "pnlArchiveChip";
            this.pnlArchiveChip.Size = new System.Drawing.Size(238, 44);
            this.pnlArchiveChip.TabIndex = 1;
            //
            // lblArchiveChip
            //
            this.lblArchiveChip.AutoSize = true;
            this.lblArchiveChip.Font = new System.Drawing.Font("Rubik SemiBold", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblArchiveChip.ForeRole = iFOUND.UI.ColorRole.YellowInk;
            this.lblArchiveChip.LineHeight = 16.9F;
            this.lblArchiveChip.Location = new System.Drawing.Point(32, 5);
            this.lblArchiveChip.MaximumSize = new System.Drawing.Size(206, 0);
            this.lblArchiveChip.Name = "lblArchiveChip";
            this.lblArchiveChip.Size = new System.Drawing.Size(190, 32);
            this.lblArchiveChip.TabIndex = 1;
            this.lblArchiveChip.Text = "2 items reach 60 days in the next 7 days";
            //
            // iconArchive
            //
            this.iconArchive.ForeRole = iFOUND.UI.ColorRole.YellowInk;
            this.iconArchive.Icon = iFOUND.UI.FaIcon.BoxArchive;
            this.iconArchive.IconSize = 13.5F;
            this.iconArchive.Location = new System.Drawing.Point(10, 14);
            this.iconArchive.Name = "iconArchive";
            this.iconArchive.Size = new System.Drawing.Size(16, 16);
            this.iconArchive.TabIndex = 0;
            //
            // lblAttentionTitle
            //
            this.lblAttentionTitle.AutoSize = true;
            this.lblAttentionTitle.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblAttentionTitle.Location = new System.Drawing.Point(16, 16);
            this.lblAttentionTitle.Name = "lblAttentionTitle";
            this.lblAttentionTitle.Size = new System.Drawing.Size(126, 19);
            this.lblAttentionTitle.TabIndex = 0;
            this.lblAttentionTitle.Text = "Needs attention";
            //
            // pnlHowWeCount
            //
            this.pnlHowWeCount.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlHowWeCount.Controls.Add(this.lblHowText);
            this.pnlHowWeCount.Controls.Add(this.lblHowTitle);
            this.pnlHowWeCount.CornerRadius = 4;
            this.pnlHowWeCount.Location = new System.Drawing.Point(974, 471);
            this.pnlHowWeCount.Name = "pnlHowWeCount";
            this.pnlHowWeCount.Size = new System.Drawing.Size(272, 135);
            this.pnlHowWeCount.TabIndex = 13;
            //
            // lblHowText
            //
            this.lblHowText.AutoSize = true;
            this.lblHowText.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblHowText.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblHowText.LineHeight = 18.9F;
            this.lblHowText.Location = new System.Drawing.Point(16, 42);
            this.lblHowText.MaximumSize = new System.Drawing.Size(240, 0);
            this.lblHowText.Name = "lblHowText";
            this.lblHowText.Size = new System.Drawing.Size(238, 72);
            this.lblHowText.TabIndex = 1;
            this.lblHowText.Text = "Items logged by the office in the chosen period. Returned means the owner signed a release slip. Days are counted from logging to give back.";
            //
            // lblHowTitle
            //
            this.lblHowTitle.AutoSize = true;
            this.lblHowTitle.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblHowTitle.Location = new System.Drawing.Point(16, 16);
            this.lblHowTitle.Name = "lblHowTitle";
            this.lblHowTitle.Size = new System.Drawing.Size(106, 19);
            this.lblHowTitle.TabIndex = 0;
            this.lblHowTitle.Text = "How we count";
            //
            // printDocument
            //
            this.printDocument.DocumentName = "iFOUND report";
            this.printDocument.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument_PrintPage);
            //
            // printDialog
            //
            this.printDialog.Document = this.printDocument;
            this.printDialog.UseEXDialog = true;
            //
            // savePdfDialog
            //
            this.savePdfDialog.DefaultExt = "pdf";
            this.savePdfDialog.Filter = "PDF files (*.pdf)|*.pdf";
            this.savePdfDialog.Title = "Save the report as PDF";
            //
            // ReportsForm
            //
            this.AutoScroll = true;
            this.AutoScrollMargin = new System.Drawing.Size(0, 20);
            this.ClientSize = new System.Drawing.Size(1270, 768);
            this.Controls.Add(this.pnlHowWeCount);
            this.Controls.Add(this.pnlAttention);
            this.Controls.Add(this.pnlPlaces);
            this.Controls.Add(this.pnlCategories);
            this.Controls.Add(this.pnlAverage);
            this.Controls.Add(this.pnlRate);
            this.Controls.Add(this.pnlReturned);
            this.Controls.Add(this.pnlLogged);
            this.Controls.Add(this.btnSavePdf);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.cboPeriod);
            this.Controls.Add(this.lblPeriod);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblContext);
            this.Name = "ReportsForm";
            this.Text = "Statistics";
            this.Resize += new System.EventHandler(this.ReportsForm_Resize);
            this.pnlLogged.ResumeLayout(false);
            this.pnlLogged.PerformLayout();
            this.pnlReturned.ResumeLayout(false);
            this.pnlReturned.PerformLayout();
            this.pnlRate.ResumeLayout(false);
            this.pnlRate.PerformLayout();
            this.pnlAverage.ResumeLayout(false);
            this.pnlAverage.PerformLayout();
            this.pnlCategories.ResumeLayout(false);
            this.pnlCategories.PerformLayout();
            this.pnlPlaces.ResumeLayout(false);
            this.pnlPlaces.PerformLayout();
            this.pnlAttention.ResumeLayout(false);
            this.pnlAttention.PerformLayout();
            this.pnlArchiveChip.ResumeLayout(false);
            this.pnlArchiveChip.PerformLayout();
            this.pnlHowWeCount.ResumeLayout(false);
            this.pnlHowWeCount.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private iFOUND.Controls.ThemedLabel lblContext;
        private iFOUND.Controls.ThemedLabel lblTitle;
        private iFOUND.Controls.ThemedLabel lblPeriod;
        private iFOUND.Controls.ThemedComboBox cboPeriod;
        private iFOUND.Controls.ActionButton btnPrint;
        private iFOUND.Controls.ActionButton btnSavePdf;
        private iFOUND.Controls.ThemedPanel pnlLogged;
        private iFOUND.Controls.ThemedLabel lblLogged;
        private iFOUND.Controls.ThemedLabel lblLoggedValue;
        private iFOUND.Controls.ThemedPanel pnlReturned;
        private iFOUND.Controls.ThemedLabel lblReturned;
        private iFOUND.Controls.ThemedLabel lblReturnedValue;
        private iFOUND.Controls.ThemedPanel pnlRate;
        private iFOUND.Controls.ThemedLabel lblRate;
        private iFOUND.Controls.ThemedLabel lblRateValue;
        private iFOUND.Controls.ThemedLabel lblRateHelper;
        private iFOUND.Controls.ThemedPanel pnlAverage;
        private iFOUND.Controls.ThemedLabel lblAverage;
        private iFOUND.Controls.ThemedLabel lblAverageValue;
        private iFOUND.Controls.ThemedLabel lblAverageHelper;
        private iFOUND.Controls.ThemedPanel pnlCategories;
        private iFOUND.Controls.ThemedLabel lblCategoriesTitle;
        private iFOUND.Controls.ThemedLabel lblCategoriesNote;
        private iFOUND.Controls.BarChart chartCategories;
        private iFOUND.Controls.ThemedLabel lblNoCategories;
        private iFOUND.Controls.ThemedPanel pnlPlaces;
        private iFOUND.Controls.ThemedLabel lblPlacesTitle;
        private iFOUND.Controls.ThemedLabel lblPlacesNote;
        private iFOUND.Controls.BarChart chartPlaces;
        private iFOUND.Controls.ThemedLabel lblNoPlaces;
        private iFOUND.Controls.ThemedPanel pnlAttention;
        private iFOUND.Controls.ThemedLabel lblAttentionTitle;
        private iFOUND.Controls.ThemedPanel pnlArchiveChip;
        private iFOUND.Controls.IconBox iconArchive;
        private iFOUND.Controls.ThemedLabel lblArchiveChip;
        private iFOUND.Controls.ThemedLabel lblAttentionText;
        private iFOUND.Controls.ActionButton btnSeeItems;
        private iFOUND.Controls.ThemedPanel pnlHowWeCount;
        private iFOUND.Controls.ThemedLabel lblHowTitle;
        private iFOUND.Controls.ThemedLabel lblHowText;
        private System.Drawing.Printing.PrintDocument printDocument;
        private System.Windows.Forms.PrintDialog printDialog;
        private System.Windows.Forms.SaveFileDialog savePdfDialog;
    }
}
