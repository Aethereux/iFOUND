namespace iFOUND
{
    partial class ReportItemForm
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
            this.chipLost = new iFOUND.Controls.Chip();
            this.chipFound = new iFOUND.Controls.Chip();
            this.pnlForm = new iFOUND.Controls.ThemedPanel();
            this.lblName = new iFOUND.Controls.ThemedLabel();
            this.lblNameMark = new iFOUND.Controls.ThemedLabel();
            this.txtBoxName = new iFOUND.Controls.InputBox();
            this.lblDate = new iFOUND.Controls.ThemedLabel();
            this.lblDateMark = new iFOUND.Controls.ThemedLabel();
            this.dateWhen = new iFOUND.Controls.DateBox();
            this.lblTime = new iFOUND.Controls.ThemedLabel();
            this.lblTimeMark = new iFOUND.Controls.ThemedLabel();
            this.txtBoxTime = new iFOUND.Controls.InputBox();
            this.lblCategory = new iFOUND.Controls.ThemedLabel();
            this.lblCategoryMark = new iFOUND.Controls.ThemedLabel();
            this.cboCategory = new iFOUND.Controls.ThemedComboBox();
            this.txtBoxCategoryOther = new iFOUND.Controls.InputBox();
            this.lblWhere = new iFOUND.Controls.ThemedLabel();
            this.lblWhereMark = new iFOUND.Controls.ThemedLabel();
            this.cboWhere = new iFOUND.Controls.ThemedComboBox();
            this.txtBoxWhereOther = new iFOUND.Controls.InputBox();
            this.lblDescribe = new iFOUND.Controls.ThemedLabel();
            this.lblDescribeHint = new iFOUND.Controls.ThemedLabel();
            this.txtBoxDescribe = new iFOUND.Controls.InputBox();
            this.lblPhoto = new iFOUND.Controls.ThemedLabel();
            this.lblPhotoHint = new iFOUND.Controls.ThemedLabel();
            this.btnChoosePhoto = new iFOUND.Controls.ActionButton();
            this.lblPhotoHelp = new iFOUND.Controls.ThemedLabel();
            this.grpWhereNow = new iFOUND.Controls.ThemedGroupBox();
            this.rdoHave = new iFOUND.Controls.ThemedRadioButton();
            this.rdoGave = new iFOUND.Controls.ThemedRadioButton();
            this.lblHandedTo = new iFOUND.Controls.ThemedLabel();
            this.txtBoxHandedTo = new iFOUND.Controls.InputBox();
            this.lblHandedPlace = new iFOUND.Controls.ThemedLabel();
            this.cboHandedPlace = new iFOUND.Controls.ThemedComboBox();
            this.pnlNext = new iFOUND.Controls.ThemedPanel();
            this.lblNextTitle = new iFOUND.Controls.ThemedLabel();
            this.lblStep1 = new iFOUND.Controls.ThemedLabel();
            this.lblStep1Text = new iFOUND.Controls.ThemedLabel();
            this.tagStep1 = new iFOUND.Controls.StatusTag();
            this.lblStep2 = new iFOUND.Controls.ThemedLabel();
            this.lblStep2Text = new iFOUND.Controls.MarkupLabel();
            this.lblStep3 = new iFOUND.Controls.ThemedLabel();
            this.lblStep3Text = new iFOUND.Controls.MarkupLabel();
            this.pnlFooterLine = new iFOUND.Controls.ThemedPanel();
            this.icoPhone = new iFOUND.Controls.IconBox();
            this.lblPhone = new iFOUND.Controls.ThemedLabel();
            this.btnCancel = new iFOUND.Controls.ActionButton();
            this.btnSend = new iFOUND.Controls.ActionButton();
            this.pnlForm.SuspendLayout();
            this.grpWhereNow.SuspendLayout();
            this.pnlNext.SuspendLayout();
            this.SuspendLayout();
            //
            // lblContext
            //
            this.lblContext.AutoSize = true;
            this.lblContext.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblContext.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblContext.Location = new System.Drawing.Point(24, 20);
            this.lblContext.Name = "lblContext";
            this.lblContext.Size = new System.Drawing.Size(310, 18);
            this.lblContext.TabIndex = 0;
            this.lblContext.Text = "Lost or found something on campus? Tell the office.";
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Rubik SemiBold", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTitle.Location = new System.Drawing.Point(24, 37);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(174, 30);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Report an item";
            //
            // chipLost
            //
            this.chipLost.BoldWhenSelected = true;
            this.chipLost.Font = new System.Drawing.Font("Rubik Medium", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.chipLost.GroupName = "type";
            this.chipLost.Icon = iFOUND.UI.FaIcon.MagnifyingGlass;
            this.chipLost.IconGap = 7;
            this.chipLost.IconRole = iFOUND.UI.ColorRole.Ink2;
            this.chipLost.IconSize = 15F;
            this.chipLost.Location = new System.Drawing.Point(24, 83);
            this.chipLost.Name = "chipLost";
            this.chipLost.Size = new System.Drawing.Size(605, 46);
            this.chipLost.TabIndex = 2;
            this.chipLost.Text = "I lost something";
            this.chipLost.SelectedChanged += new System.EventHandler(this.chipType_SelectedChanged);
            //
            // chipFound
            //
            this.chipFound.BoldWhenSelected = true;
            this.chipFound.Font = new System.Drawing.Font("Rubik Medium", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.chipFound.GroupName = "type";
            this.chipFound.Icon = iFOUND.UI.FaIcon.CircleCheck;
            this.chipFound.IconGap = 7;
            this.chipFound.IconRole = iFOUND.UI.ColorRole.Ink2;
            this.chipFound.IconSize = 15F;
            this.chipFound.Location = new System.Drawing.Point(641, 83);
            this.chipFound.Name = "chipFound";
            this.chipFound.Selected = true;
            this.chipFound.Size = new System.Drawing.Size(605, 46);
            this.chipFound.TabIndex = 3;
            this.chipFound.Text = "I found something";
            this.chipFound.SelectedChanged += new System.EventHandler(this.chipType_SelectedChanged);
            //
            // pnlForm
            //
            this.pnlForm.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlForm.Controls.Add(this.lblName);
            this.pnlForm.Controls.Add(this.lblNameMark);
            this.pnlForm.Controls.Add(this.txtBoxName);
            this.pnlForm.Controls.Add(this.lblDate);
            this.pnlForm.Controls.Add(this.lblDateMark);
            this.pnlForm.Controls.Add(this.dateWhen);
            this.pnlForm.Controls.Add(this.lblTime);
            this.pnlForm.Controls.Add(this.lblTimeMark);
            this.pnlForm.Controls.Add(this.txtBoxTime);
            this.pnlForm.Controls.Add(this.lblCategory);
            this.pnlForm.Controls.Add(this.lblCategoryMark);
            this.pnlForm.Controls.Add(this.cboCategory);
            this.pnlForm.Controls.Add(this.txtBoxCategoryOther);
            this.pnlForm.Controls.Add(this.lblWhere);
            this.pnlForm.Controls.Add(this.lblWhereMark);
            this.pnlForm.Controls.Add(this.cboWhere);
            this.pnlForm.Controls.Add(this.txtBoxWhereOther);
            this.pnlForm.Controls.Add(this.lblDescribe);
            this.pnlForm.Controls.Add(this.lblDescribeHint);
            this.pnlForm.Controls.Add(this.txtBoxDescribe);
            this.pnlForm.Controls.Add(this.lblPhoto);
            this.pnlForm.Controls.Add(this.lblPhotoHint);
            this.pnlForm.Controls.Add(this.btnChoosePhoto);
            this.pnlForm.Controls.Add(this.lblPhotoHelp);
            this.pnlForm.CornerRadius = 4;
            this.pnlForm.Location = new System.Drawing.Point(24, 143);
            this.pnlForm.Name = "pnlForm";
            this.pnlForm.Size = new System.Drawing.Size(906, 261);
            this.pnlForm.TabIndex = 4;
            //
            // lblName
            //
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblName.Location = new System.Drawing.Point(17, 13);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(126, 18);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "What did you find?";
            //
            // lblNameMark
            //
            this.lblNameMark.AutoSize = true;
            this.lblNameMark.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblNameMark.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblNameMark.Location = new System.Drawing.Point(145, 15);
            this.lblNameMark.Name = "lblNameMark";
            this.lblNameMark.Size = new System.Drawing.Size(9, 18);
            this.lblNameMark.TabIndex = 1;
            this.lblNameMark.Text = "*";
            //
            // txtBoxName
            //
            this.txtBoxName.Location = new System.Drawing.Point(17, 37);
            this.txtBoxName.MaxLength = 100;
            this.txtBoxName.Name = "txtBoxName";
            this.txtBoxName.Placeholder = "e.g. Pink pencil case";
            this.txtBoxName.Size = new System.Drawing.Size(428, 42);
            this.txtBoxName.TabIndex = 2;
            //
            // lblDate
            //
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblDate.Location = new System.Drawing.Point(461, 13);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(68, 18);
            this.lblDate.TabIndex = 3;
            this.lblDate.Text = "What day?";
            //
            // lblDateMark
            //
            this.lblDateMark.AutoSize = true;
            this.lblDateMark.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblDateMark.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblDateMark.Location = new System.Drawing.Point(531, 15);
            this.lblDateMark.Name = "lblDateMark";
            this.lblDateMark.Size = new System.Drawing.Size(9, 18);
            this.lblDateMark.TabIndex = 4;
            this.lblDateMark.Text = "*";
            //
            // dateWhen
            //
            this.dateWhen.Location = new System.Drawing.Point(461, 37);
            this.dateWhen.Name = "dateWhen";
            this.dateWhen.Size = new System.Drawing.Size(210, 42);
            this.dateWhen.TabIndex = 5;
            //
            // lblTime
            //
            this.lblTime.AutoSize = true;
            this.lblTime.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTime.Location = new System.Drawing.Point(679, 13);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(118, 18);
            this.lblTime.TabIndex = 6;
            this.lblTime.Text = "About what time?";
            //
            // lblTimeMark
            //
            this.lblTimeMark.AutoSize = true;
            this.lblTimeMark.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTimeMark.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblTimeMark.Location = new System.Drawing.Point(799, 15);
            this.lblTimeMark.Name = "lblTimeMark";
            this.lblTimeMark.Size = new System.Drawing.Size(9, 18);
            this.lblTimeMark.TabIndex = 7;
            this.lblTimeMark.Text = "*";
            //
            // txtBoxTime
            //
            this.txtBoxTime.Icon = iFOUND.UI.FaIcon.Clock;
            this.txtBoxTime.Location = new System.Drawing.Point(679, 37);
            this.txtBoxTime.MaxLength = 8;
            this.txtBoxTime.Name = "txtBoxTime";
            this.txtBoxTime.Placeholder = "hh:mm AM";
            this.txtBoxTime.Size = new System.Drawing.Size(210, 42);
            this.txtBoxTime.TabIndex = 8;
            //
            // lblCategory
            //
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCategory.Location = new System.Drawing.Point(17, 87);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(64, 18);
            this.lblCategory.TabIndex = 9;
            this.lblCategory.Text = "Category";
            //
            // lblCategoryMark
            //
            this.lblCategoryMark.AutoSize = true;
            this.lblCategoryMark.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCategoryMark.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblCategoryMark.Location = new System.Drawing.Point(83, 89);
            this.lblCategoryMark.Name = "lblCategoryMark";
            this.lblCategoryMark.Size = new System.Drawing.Size(9, 18);
            this.lblCategoryMark.TabIndex = 10;
            this.lblCategoryMark.Text = "*";
            //
            // cboCategory
            //
            this.cboCategory.Location = new System.Drawing.Point(17, 111);
            this.cboCategory.Name = "cboCategory";
            this.cboCategory.Placeholder = "Choose a category";
            this.cboCategory.Size = new System.Drawing.Size(428, 42);
            this.cboCategory.TabIndex = 11;
            this.cboCategory.SelectedIndexChanged += new System.EventHandler(this.cboOthers_SelectedIndexChanged);
            //
            // txtBoxCategoryOther
            //
            this.txtBoxCategoryOther.Location = new System.Drawing.Point(17, 161);
            this.txtBoxCategoryOther.MaxLength = 50;
            this.txtBoxCategoryOther.Name = "txtBoxCategoryOther";
            this.txtBoxCategoryOther.Placeholder = "What kind of item is it?";
            this.txtBoxCategoryOther.Size = new System.Drawing.Size(428, 42);
            this.txtBoxCategoryOther.TabIndex = 12;
            this.txtBoxCategoryOther.Visible = false;
            //
            // lblWhere
            //
            this.lblWhere.AutoSize = true;
            this.lblWhere.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblWhere.Location = new System.Drawing.Point(461, 87);
            this.lblWhere.Name = "lblWhere";
            this.lblWhere.Size = new System.Drawing.Size(150, 18);
            this.lblWhere.TabIndex = 13;
            this.lblWhere.Text = "Where did you find it?";
            //
            // lblWhereMark
            //
            this.lblWhereMark.AutoSize = true;
            this.lblWhereMark.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblWhereMark.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblWhereMark.Location = new System.Drawing.Point(613, 89);
            this.lblWhereMark.Name = "lblWhereMark";
            this.lblWhereMark.Size = new System.Drawing.Size(9, 18);
            this.lblWhereMark.TabIndex = 14;
            this.lblWhereMark.Text = "*";
            //
            // cboWhere
            //
            this.cboWhere.Location = new System.Drawing.Point(461, 111);
            this.cboWhere.Name = "cboWhere";
            this.cboWhere.Placeholder = "Choose a place";
            this.cboWhere.Size = new System.Drawing.Size(428, 42);
            this.cboWhere.TabIndex = 15;
            this.cboWhere.SelectedIndexChanged += new System.EventHandler(this.cboOthers_SelectedIndexChanged);
            //
            // txtBoxWhereOther
            //
            this.txtBoxWhereOther.Location = new System.Drawing.Point(461, 161);
            this.txtBoxWhereOther.MaxLength = 100;
            this.txtBoxWhereOther.Name = "txtBoxWhereOther";
            this.txtBoxWhereOther.Placeholder = "Type the place";
            this.txtBoxWhereOther.Size = new System.Drawing.Size(428, 42);
            this.txtBoxWhereOther.TabIndex = 16;
            this.txtBoxWhereOther.Visible = false;
            //
            // lblDescribe
            //
            this.lblDescribe.AutoSize = true;
            this.lblDescribe.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblDescribe.Location = new System.Drawing.Point(17, 161);
            this.lblDescribe.Name = "lblDescribe";
            this.lblDescribe.Size = new System.Drawing.Size(74, 18);
            this.lblDescribe.TabIndex = 17;
            this.lblDescribe.Text = "Describe it";
            //
            // lblDescribeHint
            //
            this.lblDescribeHint.AutoSize = true;
            this.lblDescribeHint.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblDescribeHint.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblDescribeHint.Location = new System.Drawing.Point(93, 163);
            this.lblDescribeHint.Name = "lblDescribeHint";
            this.lblDescribeHint.Size = new System.Drawing.Size(134, 18);
            this.lblDescribeHint.TabIndex = 18;
            this.lblDescribeHint.Text = "(everyone can see this)";
            //
            // txtBoxDescribe
            //
            this.txtBoxDescribe.Font = new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtBoxDescribe.Location = new System.Drawing.Point(17, 186);
            this.txtBoxDescribe.MaxLength = 500;
            this.txtBoxDescribe.Multiline = true;
            this.txtBoxDescribe.Name = "txtBoxDescribe";
            this.txtBoxDescribe.Padding = new System.Windows.Forms.Padding(9, 0, 12, 0);
            this.txtBoxDescribe.Size = new System.Drawing.Size(428, 58);
            this.txtBoxDescribe.TabIndex = 19;
            //
            // lblPhoto
            //
            this.lblPhoto.AutoSize = true;
            this.lblPhoto.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPhoto.Location = new System.Drawing.Point(461, 161);
            this.lblPhoto.Name = "lblPhoto";
            this.lblPhoto.Size = new System.Drawing.Size(42, 18);
            this.lblPhoto.TabIndex = 20;
            this.lblPhoto.Text = "Photo";
            //
            // lblPhotoHint
            //
            this.lblPhotoHint.AutoSize = true;
            this.lblPhotoHint.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPhotoHint.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblPhotoHint.Location = new System.Drawing.Point(505, 163);
            this.lblPhotoHint.Name = "lblPhotoHint";
            this.lblPhotoHint.Size = new System.Drawing.Size(9, 18);
            this.lblPhotoHint.TabIndex = 21;
            this.lblPhotoHint.Text = "*";
            //
            // btnChoosePhoto
            //
            this.btnChoosePhoto.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnChoosePhoto.Icon = iFOUND.UI.FaIcon.Camera;
            this.btnChoosePhoto.Kind = iFOUND.Controls.ButtonKind.Neutral;
            this.btnChoosePhoto.Location = new System.Drawing.Point(461, 186);
            this.btnChoosePhoto.Name = "btnChoosePhoto";
            this.btnChoosePhoto.Size = new System.Drawing.Size(157, 40);
            this.btnChoosePhoto.TabIndex = 22;
            this.btnChoosePhoto.Text = "Choose a photo";
            this.btnChoosePhoto.Click += new System.EventHandler(this.btnChoosePhoto_Click);
            //
            // lblPhotoHelp
            //
            this.lblPhotoHelp.AutoEllipsis = true;
            this.lblPhotoHelp.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPhotoHelp.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblPhotoHelp.Location = new System.Drawing.Point(630, 197);
            this.lblPhotoHelp.Name = "lblPhotoHelp";
            this.lblPhotoHelp.Size = new System.Drawing.Size(259, 18);
            this.lblPhotoHelp.TabIndex = 23;
            this.lblPhotoHelp.Text = "No photo chosen · JPG or PNG, up to 5 MB";
            //
            // grpWhereNow
            //
            this.grpWhereNow.Controls.Add(this.rdoHave);
            this.grpWhereNow.Controls.Add(this.rdoGave);
            this.grpWhereNow.Controls.Add(this.lblHandedTo);
            this.grpWhereNow.Controls.Add(this.txtBoxHandedTo);
            this.grpWhereNow.Controls.Add(this.lblHandedPlace);
            this.grpWhereNow.Controls.Add(this.cboHandedPlace);
            this.grpWhereNow.Font = new System.Drawing.Font("Rubik SemiBold", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.grpWhereNow.Location = new System.Drawing.Point(24, 415);
            this.grpWhereNow.Name = "grpWhereNow";
            this.grpWhereNow.Size = new System.Drawing.Size(906, 175);
            this.grpWhereNow.TabIndex = 5;
            this.grpWhereNow.TabStop = false;
            this.grpWhereNow.Text = "Where is the item now?";
            //
            // rdoHave
            //
            this.rdoHave.Checked = true;
            this.rdoHave.Location = new System.Drawing.Point(17, 28);
            this.rdoHave.Name = "rdoHave";
            this.rdoHave.Size = new System.Drawing.Size(600, 30);
            this.rdoHave.TabIndex = 0;
            this.rdoHave.TabStop = true;
            this.rdoHave.Text = "I have it. I will bring it to the Lost & Found Office.";
            this.rdoHave.TextGap = 6;
            this.rdoHave.CheckedChanged += new System.EventHandler(this.rdoWhereNow_CheckedChanged);
            //
            // rdoGave
            //
            this.rdoGave.Location = new System.Drawing.Point(17, 64);
            this.rdoGave.Name = "rdoGave";
            this.rdoGave.Size = new System.Drawing.Size(600, 30);
            this.rdoGave.TabIndex = 1;
            this.rdoGave.Text = "I gave it to someone else.";
            this.rdoGave.TextGap = 6;
            this.rdoGave.CheckedChanged += new System.EventHandler(this.rdoWhereNow_CheckedChanged);
            //
            // lblHandedTo
            //
            this.lblHandedTo.AutoSize = true;
            this.lblHandedTo.Font = new System.Drawing.Font("Rubik Medium", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblHandedTo.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblHandedTo.Location = new System.Drawing.Point(45, 98);
            this.lblHandedTo.Name = "lblHandedTo";
            this.lblHandedTo.Size = new System.Drawing.Size(106, 17);
            this.lblHandedTo.TabIndex = 2;
            this.lblHandedTo.Text = "Who has it now?";
            //
            // txtBoxHandedTo
            //
            this.txtBoxHandedTo.Enabled = false;
            this.txtBoxHandedTo.Font = new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtBoxHandedTo.Location = new System.Drawing.Point(45, 120);
            this.txtBoxHandedTo.MaxLength = 100;
            this.txtBoxHandedTo.Name = "txtBoxHandedTo";
            this.txtBoxHandedTo.Placeholder = "e.g. a teacher or a guard";
            this.txtBoxHandedTo.Size = new System.Drawing.Size(414, 40);
            this.txtBoxHandedTo.TabIndex = 3;
            //
            // lblHandedPlace
            //
            this.lblHandedPlace.AutoSize = true;
            this.lblHandedPlace.Font = new System.Drawing.Font("Rubik Medium", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblHandedPlace.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblHandedPlace.Location = new System.Drawing.Point(475, 97);
            this.lblHandedPlace.Name = "lblHandedPlace";
            this.lblHandedPlace.Size = new System.Drawing.Size(206, 17);
            this.lblHandedPlace.TabIndex = 4;
            this.lblHandedPlace.Text = "Where can the office find them?";
            //
            // cboHandedPlace
            //
            this.cboHandedPlace.Enabled = false;
            this.cboHandedPlace.Font = new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.cboHandedPlace.ItemHeight = 34;
            this.cboHandedPlace.Location = new System.Drawing.Point(475, 120);
            this.cboHandedPlace.Name = "cboHandedPlace";
            this.cboHandedPlace.Placeholder = "Choose a place";
            this.cboHandedPlace.Size = new System.Drawing.Size(414, 40);
            this.cboHandedPlace.TabIndex = 5;
            //
            // pnlNext
            //
            this.pnlNext.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlNext.Controls.Add(this.lblNextTitle);
            this.pnlNext.Controls.Add(this.lblStep1);
            this.pnlNext.Controls.Add(this.lblStep1Text);
            this.pnlNext.Controls.Add(this.tagStep1);
            this.pnlNext.Controls.Add(this.lblStep2);
            this.pnlNext.Controls.Add(this.lblStep2Text);
            this.pnlNext.Controls.Add(this.lblStep3);
            this.pnlNext.Controls.Add(this.lblStep3Text);
            this.pnlNext.CornerRadius = 4;
            this.pnlNext.Location = new System.Drawing.Point(946, 143);
            this.pnlNext.Name = "pnlNext";
            this.pnlNext.Size = new System.Drawing.Size(300, 247);
            this.pnlNext.TabIndex = 6;
            //
            // lblNextTitle
            //
            this.lblNextTitle.AutoSize = true;
            this.lblNextTitle.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblNextTitle.Location = new System.Drawing.Point(17, 15);
            this.lblNextTitle.Name = "lblNextTitle";
            this.lblNextTitle.Size = new System.Drawing.Size(140, 20);
            this.lblNextTitle.TabIndex = 0;
            this.lblNextTitle.Text = "What happens next";
            //
            // lblStep1
            //
            this.lblStep1.BackRole = iFOUND.UI.ColorRole.Surface2;
            this.lblStep1.BorderRole = iFOUND.UI.ColorRole.Line;
            this.lblStep1.CornerRadius = 4;
            this.lblStep1.Font = new System.Drawing.Font("Rubik SemiBold", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblStep1.Location = new System.Drawing.Point(17, 48);
            this.lblStep1.Name = "lblStep1";
            this.lblStep1.Size = new System.Drawing.Size(26, 26);
            this.lblStep1.TabIndex = 1;
            this.lblStep1.Text = "1";
            this.lblStep1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblStep1Text
            //
            this.lblStep1Text.AutoSize = true;
            this.lblStep1Text.Location = new System.Drawing.Point(55, 47);
            this.lblStep1Text.Name = "lblStep1Text";
            this.lblStep1Text.Size = new System.Drawing.Size(132, 19);
            this.lblStep1Text.TabIndex = 2;
            this.lblStep1Text.Text = "Your report shows as";
            //
            // tagStep1
            //
            this.tagStep1.Location = new System.Drawing.Point(55, 69);
            this.tagStep1.Name = "tagStep1";
            this.tagStep1.Status = iFOUND.Controls.TagStatus.NotTurnedIn;
            this.tagStep1.TabIndex = 3;
            //
            // lblStep2
            //
            this.lblStep2.BackRole = iFOUND.UI.ColorRole.Surface2;
            this.lblStep2.BorderRole = iFOUND.UI.ColorRole.Line;
            this.lblStep2.CornerRadius = 4;
            this.lblStep2.Font = new System.Drawing.Font("Rubik SemiBold", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblStep2.Location = new System.Drawing.Point(17, 99);
            this.lblStep2.Name = "lblStep2";
            this.lblStep2.Size = new System.Drawing.Size(26, 26);
            this.lblStep2.TabIndex = 4;
            this.lblStep2.Text = "2";
            this.lblStep2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblStep2Text
            //
            this.lblStep2Text.Location = new System.Drawing.Point(55, 99);
            this.lblStep2Text.Name = "lblStep2Text";
            this.lblStep2Text.Size = new System.Drawing.Size(228, 80);
            this.lblStep2Text.TabIndex = 5;
            this.lblStep2Text.Text = "Bring the item to the Lost & Found Office (Mon to Fri, 8:00 AM to 5:00 PM). Staff will log it and keep it safe.";
            //
            // lblStep3
            //
            this.lblStep3.BackRole = iFOUND.UI.ColorRole.Surface2;
            this.lblStep3.BorderRole = iFOUND.UI.ColorRole.Line;
            this.lblStep3.CornerRadius = 4;
            this.lblStep3.Font = new System.Drawing.Font("Rubik SemiBold", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblStep3.Location = new System.Drawing.Point(17, 190);
            this.lblStep3.Name = "lblStep3";
            this.lblStep3.Size = new System.Drawing.Size(26, 26);
            this.lblStep3.TabIndex = 6;
            this.lblStep3.Text = "3";
            this.lblStep3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblStep3Text
            //
            this.lblStep3Text.Location = new System.Drawing.Point(55, 190);
            this.lblStep3Text.Name = "lblStep3Text";
            this.lblStep3Text.Size = new System.Drawing.Size(228, 40);
            this.lblStep3Text.TabIndex = 7;
            this.lblStep3Text.Text = "It appears in **Found on campus** so the owner can say “This is mine”.";
            //
            // pnlFooterLine
            //
            this.pnlFooterLine.BackRole = iFOUND.UI.ColorRole.Line;
            this.pnlFooterLine.Location = new System.Drawing.Point(24, 697);
            this.pnlFooterLine.Name = "pnlFooterLine";
            this.pnlFooterLine.Size = new System.Drawing.Size(1222, 1);
            this.pnlFooterLine.TabIndex = 7;
            //
            // icoPhone
            //
            this.icoPhone.Icon = iFOUND.UI.FaIcon.Phone;
            this.icoPhone.IconSize = 13.5F;
            this.icoPhone.Location = new System.Drawing.Point(24, 722);
            this.icoPhone.Name = "icoPhone";
            this.icoPhone.Size = new System.Drawing.Size(14, 18);
            this.icoPhone.TabIndex = 8;
            //
            // lblPhone
            //
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPhone.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblPhone.Location = new System.Drawing.Point(45, 722);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(385, 18);
            this.lblPhone.TabIndex = 9;
            this.lblPhone.Text = "The office can reach you at 0945 123 4567 (from your account).";
            //
            // btnCancel
            //
            this.btnCancel.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnCancel.Kind = iFOUND.Controls.ButtonKind.Neutral;
            this.btnCancel.Location = new System.Drawing.Point(1012, 710);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(80, 42);
            this.btnCancel.TabIndex = 10;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            //
            // btnSend
            //
            this.btnSend.Icon = iFOUND.UI.FaIcon.PaperPlane;
            this.btnSend.Location = new System.Drawing.Point(1102, 710);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(144, 42);
            this.btnSend.TabIndex = 11;
            this.btnSend.Text = "Send report";
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            //
            // ReportItemForm
            //
            this.ClientSize = new System.Drawing.Size(1270, 768);
            this.Controls.Add(this.lblContext);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.chipLost);
            this.Controls.Add(this.chipFound);
            this.Controls.Add(this.pnlForm);
            this.Controls.Add(this.grpWhereNow);
            this.Controls.Add(this.pnlNext);
            this.Controls.Add(this.pnlFooterLine);
            this.Controls.Add(this.icoPhone);
            this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSend);
            this.Name = "ReportItemForm";
            this.Text = "Report an item";
            this.pnlForm.ResumeLayout(false);
            this.pnlForm.PerformLayout();
            this.grpWhereNow.ResumeLayout(false);
            this.grpWhereNow.PerformLayout();
            this.pnlNext.ResumeLayout(false);
            this.pnlNext.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private iFOUND.Controls.ThemedLabel lblContext;
        private iFOUND.Controls.ThemedLabel lblTitle;
        private iFOUND.Controls.Chip chipLost;
        private iFOUND.Controls.Chip chipFound;
        private iFOUND.Controls.ThemedPanel pnlForm;
        private iFOUND.Controls.ThemedLabel lblName;
        private iFOUND.Controls.ThemedLabel lblNameMark;
        private iFOUND.Controls.InputBox txtBoxName;
        private iFOUND.Controls.ThemedLabel lblDate;
        private iFOUND.Controls.ThemedLabel lblDateMark;
        private iFOUND.Controls.DateBox dateWhen;
        private iFOUND.Controls.ThemedLabel lblTime;
        private iFOUND.Controls.ThemedLabel lblTimeMark;
        private iFOUND.Controls.InputBox txtBoxTime;
        private iFOUND.Controls.ThemedLabel lblCategory;
        private iFOUND.Controls.ThemedLabel lblCategoryMark;
        private iFOUND.Controls.ThemedComboBox cboCategory;
        private iFOUND.Controls.InputBox txtBoxCategoryOther;
        private iFOUND.Controls.ThemedLabel lblWhere;
        private iFOUND.Controls.ThemedLabel lblWhereMark;
        private iFOUND.Controls.ThemedComboBox cboWhere;
        private iFOUND.Controls.InputBox txtBoxWhereOther;
        private iFOUND.Controls.ThemedLabel lblDescribe;
        private iFOUND.Controls.ThemedLabel lblDescribeHint;
        private iFOUND.Controls.InputBox txtBoxDescribe;
        private iFOUND.Controls.ThemedLabel lblPhoto;
        private iFOUND.Controls.ThemedLabel lblPhotoHint;
        private iFOUND.Controls.ActionButton btnChoosePhoto;
        private iFOUND.Controls.ThemedLabel lblPhotoHelp;
        private iFOUND.Controls.ThemedGroupBox grpWhereNow;
        private iFOUND.Controls.ThemedRadioButton rdoHave;
        private iFOUND.Controls.ThemedRadioButton rdoGave;
        private iFOUND.Controls.ThemedLabel lblHandedTo;
        private iFOUND.Controls.InputBox txtBoxHandedTo;
        private iFOUND.Controls.ThemedLabel lblHandedPlace;
        private iFOUND.Controls.ThemedComboBox cboHandedPlace;
        private iFOUND.Controls.ThemedPanel pnlNext;
        private iFOUND.Controls.ThemedLabel lblNextTitle;
        private iFOUND.Controls.ThemedLabel lblStep1;
        private iFOUND.Controls.ThemedLabel lblStep1Text;
        private iFOUND.Controls.StatusTag tagStep1;
        private iFOUND.Controls.ThemedLabel lblStep2;
        private iFOUND.Controls.MarkupLabel lblStep2Text;
        private iFOUND.Controls.ThemedLabel lblStep3;
        private iFOUND.Controls.MarkupLabel lblStep3Text;
        private iFOUND.Controls.ThemedPanel pnlFooterLine;
        private iFOUND.Controls.IconBox icoPhone;
        private iFOUND.Controls.ThemedLabel lblPhone;
        private iFOUND.Controls.ActionButton btnCancel;
        private iFOUND.Controls.ActionButton btnSend;
    }
}
