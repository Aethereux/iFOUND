namespace iFOUND
{
    partial class LogItemForm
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
            this.pnlInfo = new iFOUND.Controls.ThemedPanel();
            this.iconInfo = new iFOUND.Controls.IconBox();
            this.lblInfo = new iFOUND.Controls.MarkupLabel();
            this.pnlForm = new iFOUND.Controls.ThemedPanel();
            this.pnlPhoto = new iFOUND.Controls.ThemedPanel();
            this.picPhoto = new iFOUND.Controls.PhotoBox();
            this.lblPhotoTitle = new iFOUND.Controls.ThemedLabel();
            this.lblPhotoHint = new iFOUND.Controls.ThemedLabel();
            this.btnChoosePhoto = new iFOUND.Controls.ActionButton();
            this.lblItemName = new iFOUND.Controls.ThemedLabel();
            this.txtBoxItemName = new iFOUND.Controls.InputBox();
            this.lblCategory = new iFOUND.Controls.ThemedLabel();
            this.cboCategory = new iFOUND.Controls.ThemedComboBox();
            this.lblFoundAt = new iFOUND.Controls.ThemedLabel();
            this.cboLocation = new iFOUND.Controls.ThemedComboBox();
            this.lblDateFound = new iFOUND.Controls.ThemedLabel();
            this.txtBoxDateFound = new iFOUND.Controls.DateBox();
            this.lblPublic = new iFOUND.Controls.ThemedLabel();
            this.txtBoxPublic = new iFOUND.Controls.InputBox();
            this.iconHiddenLock = new iFOUND.Controls.IconBox();
            this.lblHidden = new iFOUND.Controls.ThemedLabel();
            this.lblHiddenNote = new iFOUND.Controls.ThemedLabel();
            this.txtBoxHidden = new iFOUND.Controls.InputBox();
            this.lblSerial = new iFOUND.Controls.ThemedLabel();
            this.lblSerialNote = new iFOUND.Controls.ThemedLabel();
            this.txtBoxSerial = new iFOUND.Controls.InputBox();
            this.lblTurnedInBy = new iFOUND.Controls.ThemedLabel();
            this.txtBoxTurnedInBy = new iFOUND.Controls.InputBox();
            this.lblTurnedInID = new iFOUND.Controls.ThemedLabel();
            this.txtBoxTurnedInID = new iFOUND.Controls.InputBox();
            this.pnlLocker = new iFOUND.Controls.ThemedPanel();
            this.lblLockerTitle = new iFOUND.Controls.ThemedLabel();
            this.pnlLockerGrid = new iFOUND.Controls.ThemedPanel();
            this.pnlSwatchEmpty = new iFOUND.Controls.ThemedPanel();
            this.lblLegendEmpty = new iFOUND.Controls.ThemedLabel();
            this.pnlSwatchUsed = new iFOUND.Controls.ThemedPanel();
            this.lblLegendUsed = new iFOUND.Controls.ThemedLabel();
            this.pnlSwatchChosen = new iFOUND.Controls.ThemedPanel();
            this.lblLegendChosen = new iFOUND.Controls.ThemedLabel();
            this.lblDrawerNote = new iFOUND.Controls.MarkupLabel();
            this.pnlLockerLine = new iFOUND.Controls.ThemedPanel();
            this.lblSummary = new iFOUND.Controls.MarkupLabel();
            this.chkPrintTag = new iFOUND.Controls.ThemedCheckBox();
            this.pnlFooterLine = new iFOUND.Controls.ThemedPanel();
            this.btnCancel = new iFOUND.Controls.ActionButton();
            this.btnSave = new iFOUND.Controls.ActionButton();
            this.openPhotoDialog = new System.Windows.Forms.OpenFileDialog();
            this.printTagDocument = new System.Drawing.Printing.PrintDocument();
            this.pnlInfo.SuspendLayout();
            this.pnlForm.SuspendLayout();
            this.pnlPhoto.SuspendLayout();
            this.pnlLocker.SuspendLayout();
            this.SuspendLayout();
            //
            // lblContext
            //
            this.lblContext.AutoSize = true;
            this.lblContext.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblContext.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblContext.Location = new System.Drawing.Point(24, 19);
            this.lblContext.Name = "lblContext";
            this.lblContext.Size = new System.Drawing.Size(236, 18);
            this.lblContext.TabIndex = 0;
            this.lblContext.Text = "Front desk · Someone turned in an item";
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Rubik SemiBold", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTitle.Location = new System.Drawing.Point(24, 37);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(196, 29);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Log a found item";
            //
            // pnlInfo
            //
            this.pnlInfo.BackRole = iFOUND.UI.ColorRole.Sel;
            this.pnlInfo.BorderRole = iFOUND.UI.ColorRole.SelLine;
            this.pnlInfo.Controls.Add(this.iconInfo);
            this.pnlInfo.Controls.Add(this.lblInfo);
            this.pnlInfo.CornerRadius = 4;
            this.pnlInfo.Location = new System.Drawing.Point(24, 83);
            this.pnlInfo.Name = "pnlInfo";
            this.pnlInfo.Size = new System.Drawing.Size(1222, 39);
            this.pnlInfo.TabIndex = 2;
            //
            // iconInfo
            //
            this.iconInfo.ForeRole = iFOUND.UI.ColorRole.Link;
            this.iconInfo.Location = new System.Drawing.Point(15, 12);
            this.iconInfo.Name = "iconInfo";
            this.iconInfo.Size = new System.Drawing.Size(18, 18);
            this.iconInfo.TabIndex = 0;
            //
            // lblInfo
            //
            this.lblInfo.Location = new System.Drawing.Point(42, 9);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(1160, 20);
            this.lblInfo.TabIndex = 1;
            this.lblInfo.Text = "Someone turned in an item? Add a photo and the details, then choose a locker.";
            //
            // pnlForm
            //
            this.pnlForm.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlForm.Controls.Add(this.pnlPhoto);
            this.pnlForm.Controls.Add(this.lblItemName);
            this.pnlForm.Controls.Add(this.txtBoxItemName);
            this.pnlForm.Controls.Add(this.lblCategory);
            this.pnlForm.Controls.Add(this.cboCategory);
            this.pnlForm.Controls.Add(this.lblFoundAt);
            this.pnlForm.Controls.Add(this.cboLocation);
            this.pnlForm.Controls.Add(this.lblDateFound);
            this.pnlForm.Controls.Add(this.txtBoxDateFound);
            this.pnlForm.Controls.Add(this.lblPublic);
            this.pnlForm.Controls.Add(this.txtBoxPublic);
            this.pnlForm.Controls.Add(this.iconHiddenLock);
            this.pnlForm.Controls.Add(this.lblHidden);
            this.pnlForm.Controls.Add(this.lblHiddenNote);
            this.pnlForm.Controls.Add(this.txtBoxHidden);
            this.pnlForm.Controls.Add(this.lblSerial);
            this.pnlForm.Controls.Add(this.lblSerialNote);
            this.pnlForm.Controls.Add(this.txtBoxSerial);
            this.pnlForm.Controls.Add(this.lblTurnedInBy);
            this.pnlForm.Controls.Add(this.txtBoxTurnedInBy);
            this.pnlForm.Controls.Add(this.lblTurnedInID);
            this.pnlForm.Controls.Add(this.txtBoxTurnedInID);
            this.pnlForm.CornerRadius = 4;
            this.pnlForm.Location = new System.Drawing.Point(24, 136);
            this.pnlForm.Name = "pnlForm";
            this.pnlForm.Size = new System.Drawing.Size(858, 394);
            this.pnlForm.TabIndex = 3;
            //
            // pnlPhoto
            //
            this.pnlPhoto.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlPhoto.BorderWidth = 1.5F;
            this.pnlPhoto.Controls.Add(this.picPhoto);
            this.pnlPhoto.Controls.Add(this.lblPhotoTitle);
            this.pnlPhoto.Controls.Add(this.lblPhotoHint);
            this.pnlPhoto.Controls.Add(this.btnChoosePhoto);
            this.pnlPhoto.CornerRadius = 4;
            this.pnlPhoto.DashedBorder = true;
            this.pnlPhoto.Location = new System.Drawing.Point(17, 15);
            this.pnlPhoto.Name = "pnlPhoto";
            this.pnlPhoto.Size = new System.Drawing.Size(824, 63);
            this.pnlPhoto.TabIndex = 0;
            //
            // picPhoto
            //
            this.picPhoto.IconRegular = true;
            this.picPhoto.IconSize = 18F;
            this.picPhoto.Location = new System.Drawing.Point(13, 9);
            this.picPhoto.Name = "picPhoto";
            this.picPhoto.Size = new System.Drawing.Size(44, 44);
            this.picPhoto.TabIndex = 0;
            //
            // lblPhotoTitle
            //
            this.lblPhotoTitle.AutoSize = true;
            this.lblPhotoTitle.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPhotoTitle.Location = new System.Drawing.Point(72, 12);
            this.lblPhotoTitle.Name = "lblPhotoTitle";
            this.lblPhotoTitle.Size = new System.Drawing.Size(117, 17);
            this.lblPhotoTitle.TabIndex = 1;
            this.lblPhotoTitle.Text = "Photo of the item";
            //
            // lblPhotoHint
            //
            this.lblPhotoHint.AutoEllipsis = true;
            this.lblPhotoHint.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPhotoHint.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblPhotoHint.Location = new System.Drawing.Point(72, 31);
            this.lblPhotoHint.Name = "lblPhotoHint";
            this.lblPhotoHint.Size = new System.Drawing.Size(570, 18);
            this.lblPhotoHint.TabIndex = 2;
            this.lblPhotoHint.Text = "No photo yet. Choose a JPG or PNG file.";
            //
            // btnChoosePhoto
            //
            this.btnChoosePhoto.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnChoosePhoto.Icon = iFOUND.UI.FaIcon.FolderOpen;
            this.btnChoosePhoto.Kind = iFOUND.Controls.ButtonKind.Neutral;
            this.btnChoosePhoto.Location = new System.Drawing.Point(664, 11);
            this.btnChoosePhoto.Name = "btnChoosePhoto";
            this.btnChoosePhoto.Size = new System.Drawing.Size(147, 40);
            this.btnChoosePhoto.TabIndex = 3;
            this.btnChoosePhoto.Text = "Choose photo";
            this.btnChoosePhoto.Click += new System.EventHandler(this.btnChoosePhoto_Click);
            //
            // lblItemName
            //
            this.lblItemName.AutoSize = true;
            this.lblItemName.Font = new System.Drawing.Font("Rubik Medium", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblItemName.Location = new System.Drawing.Point(17, 86);
            this.lblItemName.Name = "lblItemName";
            this.lblItemName.Size = new System.Drawing.Size(67, 16);
            this.lblItemName.TabIndex = 1;
            this.lblItemName.Text = "What is it?";
            //
            // txtBoxItemName
            //
            this.txtBoxItemName.Location = new System.Drawing.Point(17, 108);
            this.txtBoxItemName.MaxLength = 100;
            this.txtBoxItemName.Name = "txtBoxItemName";
            this.txtBoxItemName.Size = new System.Drawing.Size(405, 40);
            this.txtBoxItemName.TabIndex = 2;
            //
            // lblCategory
            //
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Rubik Medium", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCategory.Location = new System.Drawing.Point(436, 86);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(60, 16);
            this.lblCategory.TabIndex = 3;
            this.lblCategory.Text = "Category";
            //
            // cboCategory
            //
            this.cboCategory.ItemHeight = 34;
            this.cboCategory.Location = new System.Drawing.Point(436, 108);
            this.cboCategory.Name = "cboCategory";
            this.cboCategory.Placeholder = "Choose a category";
            this.cboCategory.Size = new System.Drawing.Size(405, 40);
            this.cboCategory.TabIndex = 4;
            this.cboCategory.SelectedIndexChanged += new System.EventHandler(this.cboCategory_SelectedIndexChanged);
            //
            // lblFoundAt
            //
            this.lblFoundAt.AutoSize = true;
            this.lblFoundAt.Font = new System.Drawing.Font("Rubik Medium", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblFoundAt.Location = new System.Drawing.Point(17, 157);
            this.lblFoundAt.Name = "lblFoundAt";
            this.lblFoundAt.Size = new System.Drawing.Size(131, 16);
            this.lblFoundAt.TabIndex = 5;
            this.lblFoundAt.Text = "Where was it found?";
            //
            // cboLocation
            //
            this.cboLocation.ItemHeight = 34;
            this.cboLocation.Location = new System.Drawing.Point(17, 179);
            this.cboLocation.Name = "cboLocation";
            this.cboLocation.Placeholder = "Choose a place";
            this.cboLocation.Size = new System.Drawing.Size(405, 40);
            this.cboLocation.TabIndex = 6;
            //
            // lblDateFound
            //
            this.lblDateFound.AutoSize = true;
            this.lblDateFound.Font = new System.Drawing.Font("Rubik Medium", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblDateFound.Location = new System.Drawing.Point(436, 157);
            this.lblDateFound.Name = "lblDateFound";
            this.lblDateFound.Size = new System.Drawing.Size(126, 16);
            this.lblDateFound.TabIndex = 7;
            this.lblDateFound.Text = "When was it found?";
            //
            // txtBoxDateFound
            //
            this.txtBoxDateFound.Location = new System.Drawing.Point(436, 179);
            this.txtBoxDateFound.MaxLength = 25;
            this.txtBoxDateFound.Name = "txtBoxDateFound";
            this.txtBoxDateFound.ShowTime = true;
            this.txtBoxDateFound.Size = new System.Drawing.Size(405, 40);
            this.txtBoxDateFound.TabIndex = 8;
            //
            // lblPublic
            //
            this.lblPublic.AutoSize = true;
            this.lblPublic.Font = new System.Drawing.Font("Rubik Medium", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPublic.Location = new System.Drawing.Point(17, 228);
            this.lblPublic.Name = "lblPublic";
            this.lblPublic.Size = new System.Drawing.Size(191, 16);
            this.lblPublic.TabIndex = 10;
            this.lblPublic.Text = "Description everyone can see";
            //
            // txtBoxPublic
            //
            this.txtBoxPublic.Font = new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtBoxPublic.Location = new System.Drawing.Point(17, 250);
            this.txtBoxPublic.MaxLength = 500;
            this.txtBoxPublic.Multiline = true;
            this.txtBoxPublic.Name = "txtBoxPublic";
            this.txtBoxPublic.Padding = new System.Windows.Forms.Padding(9, 0, 12, 0);
            this.txtBoxPublic.Size = new System.Drawing.Size(405, 56);
            this.txtBoxPublic.TabIndex = 11;
            //
            // iconHiddenLock
            //
            this.iconHiddenLock.Icon = iFOUND.UI.FaIcon.Lock;
            this.iconHiddenLock.IconSize = 13.5F;
            this.iconHiddenLock.Location = new System.Drawing.Point(435, 228);
            this.iconHiddenLock.Name = "iconHiddenLock";
            this.iconHiddenLock.Size = new System.Drawing.Size(14, 20);
            this.iconHiddenLock.TabIndex = 12;
            //
            // lblHidden
            //
            this.lblHidden.AutoSize = true;
            this.lblHidden.Font = new System.Drawing.Font("Rubik Medium", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblHidden.Location = new System.Drawing.Point(452, 228);
            this.lblHidden.Name = "lblHidden";
            this.lblHidden.Size = new System.Drawing.Size(245, 16);
            this.lblHidden.TabIndex = 13;
            this.lblHidden.Text = "Hidden details for checking the owner";
            //
            // lblHiddenNote
            //
            this.lblHiddenNote.AutoSize = true;
            this.lblHiddenNote.Font = new System.Drawing.Font("Nunito Sans", 12.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblHiddenNote.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblHiddenNote.Location = new System.Drawing.Point(712, 229);
            this.lblHiddenNote.Name = "lblHiddenNote";
            this.lblHiddenNote.Size = new System.Drawing.Size(105, 17);
            this.lblHiddenNote.TabIndex = 14;
            this.lblHiddenNote.Text = "(only staff see this)";
            //
            // txtBoxHidden
            //
            this.txtBoxHidden.FillRole = iFOUND.UI.ColorRole.Surface2;
            this.txtBoxHidden.Font = new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtBoxHidden.Location = new System.Drawing.Point(436, 251);
            this.txtBoxHidden.MaxLength = 500;
            this.txtBoxHidden.Multiline = true;
            this.txtBoxHidden.Name = "txtBoxHidden";
            this.txtBoxHidden.Padding = new System.Windows.Forms.Padding(9, 0, 12, 0);
            this.txtBoxHidden.Size = new System.Drawing.Size(405, 56);
            this.txtBoxHidden.TabIndex = 15;
            //
            // lblSerial
            //
            this.lblSerial.AutoSize = true;
            this.lblSerial.Font = new System.Drawing.Font("Rubik Medium", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSerial.Location = new System.Drawing.Point(17, 316);
            this.lblSerial.Name = "lblSerial";
            this.lblSerial.Size = new System.Drawing.Size(93, 16);
            this.lblSerial.TabIndex = 16;
            this.lblSerial.Text = "Serial number";
            //
            // lblSerialNote
            //
            this.lblSerialNote.AutoSize = true;
            this.lblSerialNote.Font = new System.Drawing.Font("Nunito Sans", 12.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSerialNote.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblSerialNote.Location = new System.Drawing.Point(116, 317);
            this.lblSerialNote.Name = "lblSerialNote";
            this.lblSerialNote.Size = new System.Drawing.Size(55, 17);
            this.lblSerialNote.TabIndex = 17;
            this.lblSerialNote.Text = "(optional)";
            //
            // txtBoxSerial
            //
            this.txtBoxSerial.Location = new System.Drawing.Point(17, 338);
            this.txtBoxSerial.MaxLength = 50;
            this.txtBoxSerial.Name = "txtBoxSerial";
            this.txtBoxSerial.Placeholder = "If the item has one";
            this.txtBoxSerial.Size = new System.Drawing.Size(265, 40);
            this.txtBoxSerial.TabIndex = 18;
            //
            // lblTurnedInBy
            //
            this.lblTurnedInBy.AutoSize = true;
            this.lblTurnedInBy.Font = new System.Drawing.Font("Rubik Medium", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTurnedInBy.Location = new System.Drawing.Point(296, 316);
            this.lblTurnedInBy.Name = "lblTurnedInBy";
            this.lblTurnedInBy.Size = new System.Drawing.Size(82, 16);
            this.lblTurnedInBy.TabIndex = 19;
            this.lblTurnedInBy.Text = "Turned in by";
            //
            // txtBoxTurnedInBy
            //
            this.txtBoxTurnedInBy.Location = new System.Drawing.Point(296, 338);
            this.txtBoxTurnedInBy.MaxLength = 100;
            this.txtBoxTurnedInBy.Name = "txtBoxTurnedInBy";
            this.txtBoxTurnedInBy.Size = new System.Drawing.Size(265, 40);
            this.txtBoxTurnedInBy.TabIndex = 20;
            //
            // lblTurnedInID
            //
            this.lblTurnedInID.AutoSize = true;
            this.lblTurnedInID.Font = new System.Drawing.Font("Rubik Medium", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTurnedInID.Location = new System.Drawing.Point(576, 316);
            this.lblTurnedInID.Name = "lblTurnedInID";
            this.lblTurnedInID.Size = new System.Drawing.Size(225, 16);
            this.lblTurnedInID.TabIndex = 21;
            this.lblTurnedInID.Text = "Their student or employee number";
            //
            // txtBoxTurnedInID
            //
            this.txtBoxTurnedInID.Location = new System.Drawing.Point(576, 338);
            this.txtBoxTurnedInID.MaxLength = 20;
            this.txtBoxTurnedInID.Name = "txtBoxTurnedInID";
            this.txtBoxTurnedInID.Size = new System.Drawing.Size(265, 40);
            this.txtBoxTurnedInID.TabIndex = 22;
            //
            // pnlLocker
            //
            this.pnlLocker.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlLocker.Controls.Add(this.lblLockerTitle);
            this.pnlLocker.Controls.Add(this.pnlLockerGrid);
            this.pnlLocker.Controls.Add(this.pnlSwatchEmpty);
            this.pnlLocker.Controls.Add(this.lblLegendEmpty);
            this.pnlLocker.Controls.Add(this.pnlSwatchUsed);
            this.pnlLocker.Controls.Add(this.lblLegendUsed);
            this.pnlLocker.Controls.Add(this.pnlSwatchChosen);
            this.pnlLocker.Controls.Add(this.lblLegendChosen);
            this.pnlLocker.Controls.Add(this.lblDrawerNote);
            this.pnlLocker.Controls.Add(this.pnlLockerLine);
            this.pnlLocker.Controls.Add(this.lblSummary);
            this.pnlLocker.Controls.Add(this.chkPrintTag);
            this.pnlLocker.CornerRadius = 4;
            this.pnlLocker.Location = new System.Drawing.Point(896, 136);
            this.pnlLocker.Name = "pnlLocker";
            this.pnlLocker.Size = new System.Drawing.Size(350, 445);
            this.pnlLocker.TabIndex = 4;
            //
            // lblLockerTitle
            //
            this.lblLockerTitle.AutoSize = true;
            this.lblLockerTitle.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblLockerTitle.Location = new System.Drawing.Point(17, 13);
            this.lblLockerTitle.Name = "lblLockerTitle";
            this.lblLockerTitle.Size = new System.Drawing.Size(124, 19);
            this.lblLockerTitle.TabIndex = 0;
            this.lblLockerTitle.Text = "Choose a locker";
            //
            // pnlLockerGrid
            //
            this.pnlLockerGrid.Location = new System.Drawing.Point(17, 44);
            this.pnlLockerGrid.Name = "pnlLockerGrid";
            this.pnlLockerGrid.Size = new System.Drawing.Size(316, 224);
            this.pnlLockerGrid.TabIndex = 1;
            //
            // pnlSwatchEmpty
            //
            this.pnlSwatchEmpty.BorderRole = iFOUND.UI.ColorRole.Ctl;
            this.pnlSwatchEmpty.BorderWidth = 1.5F;
            this.pnlSwatchEmpty.CornerRadius = 2;
            this.pnlSwatchEmpty.DashedBorder = true;
            this.pnlSwatchEmpty.Location = new System.Drawing.Point(17, 280);
            this.pnlSwatchEmpty.Name = "pnlSwatchEmpty";
            this.pnlSwatchEmpty.Size = new System.Drawing.Size(14, 14);
            this.pnlSwatchEmpty.TabIndex = 2;
            //
            // lblLegendEmpty
            //
            this.lblLegendEmpty.AutoSize = true;
            this.lblLegendEmpty.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblLegendEmpty.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblLegendEmpty.Location = new System.Drawing.Point(37, 278);
            this.lblLegendEmpty.Name = "lblLegendEmpty";
            this.lblLegendEmpty.Size = new System.Drawing.Size(38, 18);
            this.lblLegendEmpty.TabIndex = 3;
            this.lblLegendEmpty.Text = "Empty";
            //
            // pnlSwatchUsed
            //
            this.pnlSwatchUsed.BackRole = iFOUND.UI.ColorRole.Surface2;
            this.pnlSwatchUsed.BorderRole = iFOUND.UI.ColorRole.Ctl;
            this.pnlSwatchUsed.BorderWidth = 1.5F;
            this.pnlSwatchUsed.CornerRadius = 2;
            this.pnlSwatchUsed.Location = new System.Drawing.Point(89, 280);
            this.pnlSwatchUsed.Name = "pnlSwatchUsed";
            this.pnlSwatchUsed.Size = new System.Drawing.Size(14, 14);
            this.pnlSwatchUsed.TabIndex = 4;
            //
            // lblLegendUsed
            //
            this.lblLegendUsed.AutoSize = true;
            this.lblLegendUsed.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblLegendUsed.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblLegendUsed.Location = new System.Drawing.Point(108, 278);
            this.lblLegendUsed.Name = "lblLegendUsed";
            this.lblLegendUsed.Size = new System.Drawing.Size(58, 18);
            this.lblLegendUsed.TabIndex = 5;
            this.lblLegendUsed.Text = "Has items";
            //
            // pnlSwatchChosen
            //
            this.pnlSwatchChosen.BackRole = iFOUND.UI.ColorRole.Pri;
            this.pnlSwatchChosen.CornerRadius = 2;
            this.pnlSwatchChosen.Location = new System.Drawing.Point(181, 280);
            this.pnlSwatchChosen.Name = "pnlSwatchChosen";
            this.pnlSwatchChosen.Size = new System.Drawing.Size(14, 14);
            this.pnlSwatchChosen.TabIndex = 6;
            //
            // lblLegendChosen
            //
            this.lblLegendChosen.AutoSize = true;
            this.lblLegendChosen.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblLegendChosen.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblLegendChosen.Location = new System.Drawing.Point(200, 278);
            this.lblLegendChosen.Name = "lblLegendChosen";
            this.lblLegendChosen.Size = new System.Drawing.Size(67, 18);
            this.lblLegendChosen.TabIndex = 7;
            this.lblLegendChosen.Text = "Your choice";
            //
            // lblDrawerNote
            //
            this.lblDrawerNote.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblDrawerNote.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblDrawerNote.LeadingIcon = iFOUND.UI.FaIcon.Lock;
            this.lblDrawerNote.LeadingIconGap = 3;
            this.lblDrawerNote.Location = new System.Drawing.Point(17, 306);
            this.lblDrawerNote.Name = "lblDrawerNote";
            this.lblDrawerNote.Size = new System.Drawing.Size(316, 36);
            this.lblDrawerNote.TabIndex = 8;
            this.lblDrawerNote.Text = "Phones, IDs, keys and wallets go in the locked drawers (D).";
            //
            // pnlLockerLine
            //
            this.pnlLockerLine.BackRole = iFOUND.UI.ColorRole.Line;
            this.pnlLockerLine.Location = new System.Drawing.Point(17, 352);
            this.pnlLockerLine.Name = "pnlLockerLine";
            this.pnlLockerLine.Size = new System.Drawing.Size(316, 1);
            this.pnlLockerLine.TabIndex = 9;
            //
            // lblSummary
            //
            this.lblSummary.LineSpacing = -1;
            this.lblSummary.Location = new System.Drawing.Point(17, 362);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(316, 40);
            this.lblSummary.TabIndex = 10;
            this.lblSummary.Text = "Choose a locker for this item.";
            //
            // chkPrintTag
            //
            this.chkPrintTag.Checked = true;
            this.chkPrintTag.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkPrintTag.Location = new System.Drawing.Point(17, 409);
            this.chkPrintTag.Name = "chkPrintTag";
            this.chkPrintTag.Size = new System.Drawing.Size(300, 24);
            this.chkPrintTag.TabIndex = 11;
            this.chkPrintTag.TextGap = 6;
            this.chkPrintTag.Text = "Print a tag to stick on the item";
            //
            // pnlFooterLine
            //
            this.pnlFooterLine.BackRole = iFOUND.UI.ColorRole.Line;
            this.pnlFooterLine.Location = new System.Drawing.Point(24, 697);
            this.pnlFooterLine.Name = "pnlFooterLine";
            this.pnlFooterLine.Size = new System.Drawing.Size(1222, 1);
            this.pnlFooterLine.TabIndex = 5;
            //
            // btnCancel
            //
            this.btnCancel.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnCancel.Kind = iFOUND.Controls.ButtonKind.Neutral;
            this.btnCancel.Location = new System.Drawing.Point(1028, 710);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(80, 42);
            this.btnCancel.TabIndex = 6;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            //
            // btnSave
            //
            this.btnSave.Icon = iFOUND.UI.FaIcon.FloppyDisk;
            this.btnSave.Location = new System.Drawing.Point(1118, 710);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(128, 42);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "Save item";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // openPhotoDialog
            //
            this.openPhotoDialog.Filter = "Photos (*.jpg; *.jpeg; *.png)|*.jpg;*.jpeg;*.png";
            this.openPhotoDialog.Title = "Choose a photo of the item";
            //
            // printTagDocument
            //
            this.printTagDocument.DocumentName = "iFOUND item tag";
            this.printTagDocument.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printTagDocument_PrintPage);
            //
            // LogItemForm
            //
            this.ClientSize = new System.Drawing.Size(1270, 768);
            this.Controls.Add(this.lblContext);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pnlInfo);
            this.Controls.Add(this.pnlForm);
            this.Controls.Add(this.pnlLocker);
            this.Controls.Add(this.pnlFooterLine);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Name = "LogItemForm";
            this.Text = "Log a found item";
            this.pnlInfo.ResumeLayout(false);
            this.pnlForm.ResumeLayout(false);
            this.pnlForm.PerformLayout();
            this.pnlPhoto.ResumeLayout(false);
            this.pnlPhoto.PerformLayout();
            this.pnlLocker.ResumeLayout(false);
            this.pnlLocker.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private iFOUND.Controls.ThemedLabel lblContext;
        private iFOUND.Controls.ThemedLabel lblTitle;
        private iFOUND.Controls.ThemedPanel pnlInfo;
        private iFOUND.Controls.IconBox iconInfo;
        private iFOUND.Controls.MarkupLabel lblInfo;
        private iFOUND.Controls.ThemedPanel pnlForm;
        private iFOUND.Controls.ThemedPanel pnlPhoto;
        private iFOUND.Controls.PhotoBox picPhoto;
        private iFOUND.Controls.ThemedLabel lblPhotoTitle;
        private iFOUND.Controls.ThemedLabel lblPhotoHint;
        private iFOUND.Controls.ActionButton btnChoosePhoto;
        private iFOUND.Controls.ThemedLabel lblItemName;
        private iFOUND.Controls.InputBox txtBoxItemName;
        private iFOUND.Controls.ThemedLabel lblCategory;
        private iFOUND.Controls.ThemedComboBox cboCategory;
        private iFOUND.Controls.ThemedLabel lblFoundAt;
        private iFOUND.Controls.ThemedComboBox cboLocation;
        private iFOUND.Controls.ThemedLabel lblDateFound;
        private iFOUND.Controls.DateBox txtBoxDateFound;
        private iFOUND.Controls.ThemedLabel lblPublic;
        private iFOUND.Controls.InputBox txtBoxPublic;
        private iFOUND.Controls.IconBox iconHiddenLock;
        private iFOUND.Controls.ThemedLabel lblHidden;
        private iFOUND.Controls.ThemedLabel lblHiddenNote;
        private iFOUND.Controls.InputBox txtBoxHidden;
        private iFOUND.Controls.ThemedLabel lblSerial;
        private iFOUND.Controls.ThemedLabel lblSerialNote;
        private iFOUND.Controls.InputBox txtBoxSerial;
        private iFOUND.Controls.ThemedLabel lblTurnedInBy;
        private iFOUND.Controls.InputBox txtBoxTurnedInBy;
        private iFOUND.Controls.ThemedLabel lblTurnedInID;
        private iFOUND.Controls.InputBox txtBoxTurnedInID;
        private iFOUND.Controls.ThemedPanel pnlLocker;
        private iFOUND.Controls.ThemedLabel lblLockerTitle;
        private iFOUND.Controls.ThemedPanel pnlLockerGrid;
        private iFOUND.Controls.ThemedPanel pnlSwatchEmpty;
        private iFOUND.Controls.ThemedLabel lblLegendEmpty;
        private iFOUND.Controls.ThemedPanel pnlSwatchUsed;
        private iFOUND.Controls.ThemedLabel lblLegendUsed;
        private iFOUND.Controls.ThemedPanel pnlSwatchChosen;
        private iFOUND.Controls.ThemedLabel lblLegendChosen;
        private iFOUND.Controls.MarkupLabel lblDrawerNote;
        private iFOUND.Controls.ThemedPanel pnlLockerLine;
        private iFOUND.Controls.MarkupLabel lblSummary;
        private iFOUND.Controls.ThemedCheckBox chkPrintTag;
        private iFOUND.Controls.ThemedPanel pnlFooterLine;
        private iFOUND.Controls.ActionButton btnCancel;
        private iFOUND.Controls.ActionButton btnSave;
        private System.Windows.Forms.OpenFileDialog openPhotoDialog;
        private System.Drawing.Printing.PrintDocument printTagDocument;
    }
}
