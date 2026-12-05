namespace iFOUND
{
    partial class ClaimItemForm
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
            this.icoBack = new iFOUND.Controls.IconBox();
            this.lnkBack = new iFOUND.Controls.ThemedLabel();
            this.lblTitle = new iFOUND.Controls.ThemedLabel();
            this.pnlItem = new iFOUND.Controls.ThemedPanel();
            this.pnlPhoto = new iFOUND.Controls.ThemedPanel();
            this.picItem = new iFOUND.Controls.PhotoBox();
            this.icoPhoto = new iFOUND.Controls.IconBox();
            this.lblPhoto = new iFOUND.Controls.ThemedLabel();
            this.tagStatus = new iFOUND.Controls.StatusTag();
            this.lblItemNumber = new iFOUND.Controls.ThemedLabel();
            this.lblItemName = new iFOUND.Controls.ThemedLabel();
            this.lblCategoryKey = new iFOUND.Controls.ThemedLabel();
            this.lblCategory = new iFOUND.Controls.ThemedLabel();
            this.lblFoundAtKey = new iFOUND.Controls.ThemedLabel();
            this.lblFoundAt = new iFOUND.Controls.ThemedLabel();
            this.lblFoundOnKey = new iFOUND.Controls.ThemedLabel();
            this.lblFoundOn = new iFOUND.Controls.ThemedLabel();
            this.lblDescription = new iFOUND.Controls.MarkupLabel();
            this.pnlKeepLine = new iFOUND.Controls.ThemedPanel();
            this.icoKeep = new iFOUND.Controls.IconBox();
            this.lblKeep = new iFOUND.Controls.ThemedLabel();
            this.pnlForm = new iFOUND.Controls.ThemedPanel();
            this.lblFormTitle = new iFOUND.Controls.ThemedLabel();
            this.lblFormSub = new iFOUND.Controls.ThemedLabel();
            this.pnlFromReport = new iFOUND.Controls.ThemedPanel();
            this.icoFromReport = new iFOUND.Controls.IconBox();
            this.lblFromReport = new iFOUND.Controls.ThemedLabel();
            this.lblWhere = new iFOUND.Controls.ThemedLabel();
            this.cboWhere = new iFOUND.Controls.ThemedComboBox();
            this.txtBoxWhereOther = new iFOUND.Controls.InputBox();
            this.lblWhen = new iFOUND.Controls.ThemedLabel();
            this.dateLost = new iFOUND.Controls.DateBox();
            this.lblSecret = new iFOUND.Controls.ThemedLabel();
            this.lblSecretHint = new iFOUND.Controls.ThemedLabel();
            this.txtBoxSecret = new iFOUND.Controls.InputBox();
            this.lblSecretHelp = new iFOUND.Controls.ThemedLabel();
            this.lblProof = new iFOUND.Controls.ThemedLabel();
            this.chkReceipt = new iFOUND.Controls.ThemedCheckBox();
            this.chkSerial = new iFOUND.Controls.ThemedCheckBox();
            this.chkNameInside = new iFOUND.Controls.ThemedCheckBox();
            this.chkOther = new iFOUND.Controls.ThemedCheckBox();
            this.txtBoxOther = new iFOUND.Controls.InputBox();
            this.lblProofFile = new iFOUND.Controls.ThemedLabel();
            this.lblProofFileHint = new iFOUND.Controls.ThemedLabel();
            this.btnChooseFile = new iFOUND.Controls.ActionButton();
            this.lblFileHelp = new iFOUND.Controls.ThemedLabel();
            this.pnlFormLine = new iFOUND.Controls.ThemedPanel();
            this.icoPhone = new iFOUND.Controls.IconBox();
            this.lblPhone = new iFOUND.Controls.ThemedLabel();
            this.icoInfo = new iFOUND.Controls.IconBox();
            this.lblOpenClaims = new iFOUND.Controls.ThemedLabel();
            this.pnlFooterLine = new iFOUND.Controls.ThemedPanel();
            this.btnCancel = new iFOUND.Controls.ActionButton();
            this.btnSend = new iFOUND.Controls.ActionButton();
            this.pnlItem.SuspendLayout();
            this.pnlPhoto.SuspendLayout();
            this.pnlForm.SuspendLayout();
            this.pnlFromReport.SuspendLayout();
            this.SuspendLayout();
            //
            // icoBack
            //
            this.icoBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.icoBack.ForeRole = iFOUND.UI.ColorRole.Link;
            this.icoBack.Icon = iFOUND.UI.FaIcon.ArrowLeft;
            this.icoBack.IconSize = 13.5F;
            this.icoBack.Location = new System.Drawing.Point(24, 23);
            this.icoBack.Name = "icoBack";
            this.icoBack.Size = new System.Drawing.Size(12, 18);
            this.icoBack.TabIndex = 0;
            this.icoBack.Click += new System.EventHandler(this.btnCancel_Click);
            //
            // lnkBack
            //
            this.lnkBack.AutoSize = true;
            this.lnkBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lnkBack.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lnkBack.ForeRole = iFOUND.UI.ColorRole.Link;
            this.lnkBack.Location = new System.Drawing.Point(42, 23);
            this.lnkBack.Name = "lnkBack";
            this.lnkBack.Size = new System.Drawing.Size(119, 18);
            this.lnkBack.TabIndex = 1;
            this.lnkBack.Text = "Back to found items";
            this.lnkBack.Click += new System.EventHandler(this.btnCancel_Click);
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Rubik SemiBold", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTitle.Location = new System.Drawing.Point(24, 40);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(174, 30);
            this.lblTitle.TabIndex = 2;
            this.lblTitle.Text = "Claim this item";
            //
            // pnlItem
            //
            this.pnlItem.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlItem.Controls.Add(this.pnlPhoto);
            this.pnlItem.Controls.Add(this.tagStatus);
            this.pnlItem.Controls.Add(this.lblItemNumber);
            this.pnlItem.Controls.Add(this.lblItemName);
            this.pnlItem.Controls.Add(this.lblCategoryKey);
            this.pnlItem.Controls.Add(this.lblCategory);
            this.pnlItem.Controls.Add(this.lblFoundAtKey);
            this.pnlItem.Controls.Add(this.lblFoundAt);
            this.pnlItem.Controls.Add(this.lblFoundOnKey);
            this.pnlItem.Controls.Add(this.lblFoundOn);
            this.pnlItem.Controls.Add(this.lblDescription);
            this.pnlItem.Controls.Add(this.pnlKeepLine);
            this.pnlItem.Controls.Add(this.icoKeep);
            this.pnlItem.Controls.Add(this.lblKeep);
            this.pnlItem.CornerRadius = 4;
            this.pnlItem.Location = new System.Drawing.Point(24, 86);
            this.pnlItem.Name = "pnlItem";
            this.pnlItem.Size = new System.Drawing.Size(360, 437);
            this.pnlItem.TabIndex = 3;
            //
            // pnlPhoto
            //
            this.pnlPhoto.BackRole = iFOUND.UI.ColorRole.Photo;
            this.pnlPhoto.Controls.Add(this.picItem);
            this.pnlPhoto.Controls.Add(this.icoPhoto);
            this.pnlPhoto.Controls.Add(this.lblPhoto);
            this.pnlPhoto.CornerRadius = 4;
            this.pnlPhoto.Location = new System.Drawing.Point(17, 17);
            this.pnlPhoto.Name = "pnlPhoto";
            this.pnlPhoto.Size = new System.Drawing.Size(326, 170);
            this.pnlPhoto.TabIndex = 0;
            //
            // picItem
            //
            this.picItem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picItem.Location = new System.Drawing.Point(0, 0);
            this.picItem.Name = "picItem";
            this.picItem.Size = new System.Drawing.Size(326, 170);
            this.picItem.TabIndex = 0;
            this.picItem.Visible = false;
            //
            // icoPhoto
            //
            this.icoPhoto.Icon = iFOUND.UI.FaIcon.Umbrella;
            this.icoPhoto.IconSize = 30F;
            this.icoPhoto.Location = new System.Drawing.Point(138, 58);
            this.icoPhoto.Name = "icoPhoto";
            this.icoPhoto.Size = new System.Drawing.Size(50, 37);
            this.icoPhoto.TabIndex = 1;
            //
            // lblPhoto
            //
            this.lblPhoto.Font = new System.Drawing.Font("Rubik Medium", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPhoto.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblPhoto.Location = new System.Drawing.Point(0, 96);
            this.lblPhoto.Name = "lblPhoto";
            this.lblPhoto.Size = new System.Drawing.Size(326, 18);
            this.lblPhoto.TabIndex = 2;
            this.lblPhoto.Text = "Item photo";
            this.lblPhoto.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            //
            // tagStatus
            //
            this.tagStatus.Location = new System.Drawing.Point(17, 197);
            this.tagStatus.Name = "tagStatus";
            this.tagStatus.TabIndex = 1;
            //
            // lblItemNumber
            //
            this.lblItemNumber.AutoSize = true;
            this.lblItemNumber.Font = new System.Drawing.Font("Rubik Medium", 12.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblItemNumber.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblItemNumber.Location = new System.Drawing.Point(111, 199);
            this.lblItemNumber.Name = "lblItemNumber";
            this.lblItemNumber.Size = new System.Drawing.Size(52, 18);
            this.lblItemNumber.TabIndex = 2;
            this.lblItemNumber.Text = "LF-0144";
            //
            // lblItemName
            //
            this.lblItemName.AutoEllipsis = true;
            this.lblItemName.Font = new System.Drawing.Font("Rubik SemiBold", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblItemName.Location = new System.Drawing.Point(17, 225);
            this.lblItemName.Name = "lblItemName";
            this.lblItemName.Size = new System.Drawing.Size(326, 26);
            this.lblItemName.TabIndex = 3;
            this.lblItemName.Text = "Black umbrella, wooden handle";
            //
            // lblCategoryKey
            //
            this.lblCategoryKey.AutoSize = true;
            this.lblCategoryKey.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblCategoryKey.Location = new System.Drawing.Point(17, 260);
            this.lblCategoryKey.Name = "lblCategoryKey";
            this.lblCategoryKey.Size = new System.Drawing.Size(61, 19);
            this.lblCategoryKey.TabIndex = 4;
            this.lblCategoryKey.Text = "Category";
            //
            // lblCategory
            //
            this.lblCategory.AutoSize = true;
            this.lblCategory.Location = new System.Drawing.Point(107, 260);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(66, 19);
            this.lblCategory.TabIndex = 5;
            this.lblCategory.Text = "Umbrellas";
            //
            // lblFoundAtKey
            //
            this.lblFoundAtKey.AutoSize = true;
            this.lblFoundAtKey.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblFoundAtKey.Location = new System.Drawing.Point(17, 285);
            this.lblFoundAtKey.Name = "lblFoundAtKey";
            this.lblFoundAtKey.Size = new System.Drawing.Size(60, 19);
            this.lblFoundAtKey.TabIndex = 6;
            this.lblFoundAtKey.Text = "Found at";
            //
            // lblFoundAt
            //
            this.lblFoundAt.AutoSize = true;
            this.lblFoundAt.Location = new System.Drawing.Point(107, 285);
            this.lblFoundAt.Name = "lblFoundAt";
            this.lblFoundAt.Size = new System.Drawing.Size(54, 19);
            this.lblFoundAt.TabIndex = 7;
            this.lblFoundAt.Text = "Canteen";
            //
            // lblFoundOnKey
            //
            this.lblFoundOnKey.AutoSize = true;
            this.lblFoundOnKey.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblFoundOnKey.Location = new System.Drawing.Point(17, 310);
            this.lblFoundOnKey.Name = "lblFoundOnKey";
            this.lblFoundOnKey.Size = new System.Drawing.Size(65, 19);
            this.lblFoundOnKey.TabIndex = 8;
            this.lblFoundOnKey.Text = "Found on";
            //
            // lblFoundOn
            //
            this.lblFoundOn.AutoSize = true;
            this.lblFoundOn.Location = new System.Drawing.Point(107, 310);
            this.lblFoundOn.Name = "lblFoundOn";
            this.lblFoundOn.Size = new System.Drawing.Size(48, 19);
            this.lblFoundOn.TabIndex = 9;
            this.lblFoundOn.Text = "Nov 28";
            //
            // lblDescription
            //
            this.lblDescription.LineSpacing = 1;
            this.lblDescription.Location = new System.Drawing.Point(17, 339);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(326, 40);
            this.lblDescription.TabIndex = 10;
            this.lblDescription.Text = "Black umbrella with a wooden handle, found under a table.";
            //
            // pnlKeepLine
            //
            this.pnlKeepLine.BackRole = iFOUND.UI.ColorRole.Line;
            this.pnlKeepLine.Location = new System.Drawing.Point(17, 391);
            this.pnlKeepLine.Name = "pnlKeepLine";
            this.pnlKeepLine.Size = new System.Drawing.Size(326, 1);
            this.pnlKeepLine.TabIndex = 11;
            //
            // icoKeep
            //
            this.icoKeep.Icon = iFOUND.UI.FaIcon.Clock;
            this.icoKeep.IconRegular = true;
            this.icoKeep.IconSize = 13F;
            this.icoKeep.Location = new System.Drawing.Point(17, 402);
            this.icoKeep.Name = "icoKeep";
            this.icoKeep.Size = new System.Drawing.Size(13, 18);
            this.icoKeep.TabIndex = 12;
            //
            // lblKeep
            //
            this.lblKeep.AutoSize = true;
            this.lblKeep.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblKeep.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblKeep.Location = new System.Drawing.Point(36, 402);
            this.lblKeep.Name = "lblKeep";
            this.lblKeep.Size = new System.Drawing.Size(220, 18);
            this.lblKeep.TabIndex = 13;
            this.lblKeep.Text = "Unclaimed items are kept for 60 days.";
            //
            // pnlForm
            //
            this.pnlForm.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlForm.Controls.Add(this.lblFormTitle);
            this.pnlForm.Controls.Add(this.lblFormSub);
            this.pnlForm.Controls.Add(this.pnlFromReport);
            this.pnlForm.Controls.Add(this.lblWhere);
            this.pnlForm.Controls.Add(this.cboWhere);
            this.pnlForm.Controls.Add(this.txtBoxWhereOther);
            this.pnlForm.Controls.Add(this.lblWhen);
            this.pnlForm.Controls.Add(this.dateLost);
            this.pnlForm.Controls.Add(this.lblSecret);
            this.pnlForm.Controls.Add(this.lblSecretHint);
            this.pnlForm.Controls.Add(this.txtBoxSecret);
            this.pnlForm.Controls.Add(this.lblSecretHelp);
            this.pnlForm.Controls.Add(this.lblProof);
            this.pnlForm.Controls.Add(this.chkReceipt);
            this.pnlForm.Controls.Add(this.chkSerial);
            this.pnlForm.Controls.Add(this.chkNameInside);
            this.pnlForm.Controls.Add(this.chkOther);
            this.pnlForm.Controls.Add(this.txtBoxOther);
            this.pnlForm.Controls.Add(this.lblProofFile);
            this.pnlForm.Controls.Add(this.lblProofFileHint);
            this.pnlForm.Controls.Add(this.btnChooseFile);
            this.pnlForm.Controls.Add(this.lblFileHelp);
            this.pnlForm.Controls.Add(this.pnlFormLine);
            this.pnlForm.Controls.Add(this.icoPhone);
            this.pnlForm.Controls.Add(this.lblPhone);
            this.pnlForm.Controls.Add(this.icoInfo);
            this.pnlForm.Controls.Add(this.lblOpenClaims);
            this.pnlForm.CornerRadius = 4;
            this.pnlForm.Location = new System.Drawing.Point(400, 86);
            this.pnlForm.Name = "pnlForm";
            this.pnlForm.Size = new System.Drawing.Size(846, 470);
            this.pnlForm.TabIndex = 4;
            //
            // lblFormTitle
            //
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblFormTitle.Location = new System.Drawing.Point(17, 15);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(120, 20);
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "Prove it’s yours";
            //
            // lblFormSub
            //
            this.lblFormSub.AutoSize = true;
            this.lblFormSub.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblFormSub.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblFormSub.Location = new System.Drawing.Point(17, 38);
            this.lblFormSub.Name = "lblFormSub";
            this.lblFormSub.Size = new System.Drawing.Size(345, 18);
            this.lblFormSub.TabIndex = 1;
            this.lblFormSub.Text = "The office checks your answers before giving the item back.";
            //
            // pnlFromReport
            //
            this.pnlFromReport.BackRole = iFOUND.UI.ColorRole.Surface2;
            this.pnlFromReport.Controls.Add(this.icoFromReport);
            this.pnlFromReport.Controls.Add(this.lblFromReport);
            this.pnlFromReport.CornerRadius = 4;
            this.pnlFromReport.Location = new System.Drawing.Point(553, 17);
            this.pnlFromReport.Name = "pnlFromReport";
            this.pnlFromReport.Size = new System.Drawing.Size(277, 28);
            this.pnlFromReport.TabIndex = 2;
            //
            // icoFromReport
            //
            this.icoFromReport.Icon = iFOUND.UI.FaIcon.FileLines;
            this.icoFromReport.IconSize = 13F;
            this.icoFromReport.Location = new System.Drawing.Point(10, 0);
            this.icoFromReport.Name = "icoFromReport";
            this.icoFromReport.Size = new System.Drawing.Size(10, 28);
            this.icoFromReport.TabIndex = 0;
            //
            // lblFromReport
            //
            this.lblFromReport.AutoSize = true;
            this.lblFromReport.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblFromReport.Location = new System.Drawing.Point(28, 6);
            this.lblFromReport.Name = "lblFromReport";
            this.lblFromReport.Size = new System.Drawing.Size(239, 18);
            this.lblFromReport.TabIndex = 1;
            this.lblFromReport.Text = "Filled in from your report RP-2026-0018";
            //
            // lblWhere
            //
            this.lblWhere.AutoSize = true;
            this.lblWhere.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblWhere.Location = new System.Drawing.Point(17, 66);
            this.lblWhere.Name = "lblWhere";
            this.lblWhere.Size = new System.Drawing.Size(150, 18);
            this.lblWhere.TabIndex = 3;
            this.lblWhere.Text = "Where did you lose it?";
            //
            // cboWhere
            //
            this.cboWhere.Location = new System.Drawing.Point(17, 89);
            this.cboWhere.Name = "cboWhere";
            this.cboWhere.Placeholder = "Choose a place";
            this.cboWhere.Size = new System.Drawing.Size(400, 42);
            this.cboWhere.TabIndex = 4;
            this.cboWhere.SelectedIndexChanged += new System.EventHandler(this.cboWhere_SelectedIndexChanged);
            //
            // txtBoxWhereOther
            //
            this.txtBoxWhereOther.Font = new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtBoxWhereOther.Location = new System.Drawing.Point(17, 139);
            this.txtBoxWhereOther.MaxLength = 100;
            this.txtBoxWhereOther.Name = "txtBoxWhereOther";
            this.txtBoxWhereOther.Placeholder = "Type where you lost it";
            this.txtBoxWhereOther.Size = new System.Drawing.Size(400, 42);
            this.txtBoxWhereOther.TabIndex = 5;
            this.txtBoxWhereOther.Visible = false;
            //
            // lblWhen
            //
            this.lblWhen.AutoSize = true;
            this.lblWhen.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblWhen.Location = new System.Drawing.Point(429, 66);
            this.lblWhen.Name = "lblWhen";
            this.lblWhen.Size = new System.Drawing.Size(150, 18);
            this.lblWhen.TabIndex = 6;
            this.lblWhen.Text = "When did you lose it?";
            //
            // dateLost
            //
            this.dateLost.Location = new System.Drawing.Point(429, 89);
            this.dateLost.Name = "dateLost";
            this.dateLost.Size = new System.Drawing.Size(400, 42);
            this.dateLost.TabIndex = 7;
            //
            // lblSecret
            //
            this.lblSecret.AutoSize = true;
            this.lblSecret.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSecret.Location = new System.Drawing.Point(17, 142);
            this.lblSecret.Name = "lblSecret";
            this.lblSecret.Size = new System.Drawing.Size(320, 18);
            this.lblSecret.TabIndex = 8;
            this.lblSecret.Text = "Describe something only the owner would know";
            //
            // lblSecretHint
            //
            this.lblSecretHint.AutoSize = true;
            this.lblSecretHint.Font = new System.Drawing.Font("Rubik", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSecretHint.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblSecretHint.Location = new System.Drawing.Point(341, 142);
            this.lblSecretHint.Name = "lblSecretHint";
            this.lblSecretHint.Size = new System.Drawing.Size(10, 18);
            this.lblSecretHint.TabIndex = 9;
            this.lblSecretHint.Text = "*";
            //
            // txtBoxSecret
            //
            this.txtBoxSecret.Font = new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtBoxSecret.Location = new System.Drawing.Point(17, 165);
            this.txtBoxSecret.MaxLength = 500;
            this.txtBoxSecret.Multiline = true;
            this.txtBoxSecret.Name = "txtBoxSecret";
            this.txtBoxSecret.Size = new System.Drawing.Size(812, 62);
            this.txtBoxSecret.TabIndex = 10;
            //
            // lblSecretHelp
            //
            this.lblSecretHelp.AutoSize = true;
            this.lblSecretHelp.Font = new System.Drawing.Font("Nunito Sans", 12.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSecretHelp.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblSecretHelp.Location = new System.Drawing.Point(17, 233);
            this.lblSecretHelp.Name = "lblSecretHelp";
            this.lblSecretHelp.Size = new System.Drawing.Size(360, 17);
            this.lblSecretHelp.TabIndex = 11;
            this.lblSecretHelp.Text = "For example: marks, stickers, names written on it, or what’s inside.";
            //
            // lblProof
            //
            this.lblProof.AutoSize = true;
            this.lblProof.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblProof.Location = new System.Drawing.Point(17, 260);
            this.lblProof.Name = "lblProof";
            this.lblProof.Size = new System.Drawing.Size(260, 18);
            this.lblProof.TabIndex = 12;
            this.lblProof.Text = "What proof can you show at the office?";
            //
            // chkReceipt
            //
            this.chkReceipt.Location = new System.Drawing.Point(17, 285);
            this.chkReceipt.Name = "chkReceipt";
            this.chkReceipt.Size = new System.Drawing.Size(400, 36);
            this.chkReceipt.TabIndex = 13;
            this.chkReceipt.Text = "Receipt or photo of you with it";
            this.chkReceipt.TextGap = 4;
            //
            // chkSerial
            //
            this.chkSerial.Location = new System.Drawing.Point(429, 285);
            this.chkSerial.Name = "chkSerial";
            this.chkSerial.Size = new System.Drawing.Size(400, 36);
            this.chkSerial.TabIndex = 14;
            this.chkSerial.Text = "Serial number";
            this.chkSerial.TextGap = 4;
            //
            // chkNameInside
            //
            this.chkNameInside.Location = new System.Drawing.Point(17, 323);
            this.chkNameInside.Name = "chkNameInside";
            this.chkNameInside.Size = new System.Drawing.Size(400, 36);
            this.chkNameInside.TabIndex = 15;
            this.chkNameInside.Text = "Your name or ID inside";
            this.chkNameInside.TextGap = 4;
            //
            // chkOther
            //
            this.chkOther.Location = new System.Drawing.Point(429, 323);
            this.chkOther.Name = "chkOther";
            this.chkOther.Size = new System.Drawing.Size(176, 36);
            this.chkOther.TabIndex = 16;
            this.chkOther.Text = "Other (please specify)";
            this.chkOther.TextGap = 4;
            this.chkOther.CheckedChanged += new System.EventHandler(this.chkOther_CheckedChanged);
            //
            // txtBoxOther
            //
            this.txtBoxOther.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtBoxOther.Location = new System.Drawing.Point(451, 363);
            this.txtBoxOther.MaxLength = 200;
            this.txtBoxOther.Name = "txtBoxOther";
            this.txtBoxOther.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.txtBoxOther.Placeholder = "e.g. a photo of it on my phone";
            this.txtBoxOther.Size = new System.Drawing.Size(378, 36);
            this.txtBoxOther.TabIndex = 17;
            this.txtBoxOther.Visible = false;
            //
            // lblProofFile
            //
            this.lblProofFile.AutoSize = true;
            this.lblProofFile.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblProofFile.Location = new System.Drawing.Point(17, 381);
            this.lblProofFile.Name = "lblProofFile";
            this.lblProofFile.Size = new System.Drawing.Size(62, 18);
            this.lblProofFile.TabIndex = 18;
            this.lblProofFile.Text = "Proof file";
            //
            // lblProofFileHint
            //
            this.lblProofFileHint.AutoSize = true;
            this.lblProofFileHint.Font = new System.Drawing.Font("Rubik", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblProofFileHint.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblProofFileHint.Location = new System.Drawing.Point(81, 381);
            this.lblProofFileHint.Name = "lblProofFileHint";
            this.lblProofFileHint.Size = new System.Drawing.Size(62, 18);
            this.lblProofFileHint.TabIndex = 19;
            this.lblProofFileHint.Text = "(optional)";
            //
            // btnChooseFile
            //
            this.btnChooseFile.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnChooseFile.Icon = iFOUND.UI.FaIcon.FolderOpen;
            this.btnChooseFile.IconRegular = true;
            this.btnChooseFile.Kind = iFOUND.Controls.ButtonKind.Neutral;
            this.btnChooseFile.Location = new System.Drawing.Point(154, 371);
            this.btnChooseFile.Name = "btnChooseFile";
            this.btnChooseFile.Size = new System.Drawing.Size(139, 40);
            this.btnChooseFile.TabIndex = 20;
            this.btnChooseFile.Text = "Choose a file";
            this.btnChooseFile.Click += new System.EventHandler(this.btnChooseFile_Click);
            //
            // lblFileHelp
            //
            this.lblFileHelp.AutoSize = true;
            this.lblFileHelp.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblFileHelp.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblFileHelp.Location = new System.Drawing.Point(305, 382);
            this.lblFileHelp.Name = "lblFileHelp";
            this.lblFileHelp.Size = new System.Drawing.Size(262, 18);
            this.lblFileHelp.TabIndex = 21;
            this.lblFileHelp.Text = "No file chosen · JPG, PNG or PDF, up to 5 MB";
            //
            // pnlFormLine
            //
            this.pnlFormLine.BackRole = iFOUND.UI.ColorRole.Line;
            this.pnlFormLine.Location = new System.Drawing.Point(17, 423);
            this.pnlFormLine.Name = "pnlFormLine";
            this.pnlFormLine.Size = new System.Drawing.Size(812, 1);
            this.pnlFormLine.TabIndex = 22;
            //
            // icoPhone
            //
            this.icoPhone.Icon = iFOUND.UI.FaIcon.Phone;
            this.icoPhone.IconSize = 14F;
            this.icoPhone.Location = new System.Drawing.Point(17, 435);
            this.icoPhone.Name = "icoPhone";
            this.icoPhone.Size = new System.Drawing.Size(14, 19);
            this.icoPhone.TabIndex = 23;
            //
            // lblPhone
            //
            this.lblPhone.AutoSize = true;
            this.lblPhone.Location = new System.Drawing.Point(39, 435);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(272, 19);
            this.lblPhone.TabIndex = 24;
            this.lblPhone.Text = "The office will reach you at 0945 123 4567";
            //
            // icoInfo
            //
            this.icoInfo.IconSize = 14F;
            this.icoInfo.Location = new System.Drawing.Point(335, 435);
            this.icoInfo.Name = "icoInfo";
            this.icoInfo.Size = new System.Drawing.Size(14, 19);
            this.icoInfo.TabIndex = 25;
            //
            // lblOpenClaims
            //
            this.lblOpenClaims.AutoSize = true;
            this.lblOpenClaims.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblOpenClaims.Location = new System.Drawing.Point(357, 435);
            this.lblOpenClaims.Name = "lblOpenClaims";
            this.lblOpenClaims.Size = new System.Drawing.Size(180, 19);
            this.lblOpenClaims.TabIndex = 26;
            this.lblOpenClaims.Text = "You have 1 of 3 open claims.";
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
            this.btnCancel.Location = new System.Drawing.Point(1019, 710);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(80, 42);
            this.btnCancel.TabIndex = 6;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            //
            // btnSend
            //
            this.btnSend.Icon = iFOUND.UI.FaIcon.PaperPlane;
            this.btnSend.Location = new System.Drawing.Point(1109, 710);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(137, 42);
            this.btnSend.TabIndex = 7;
            this.btnSend.Text = "Send claim";
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            //
            // ClaimItemForm
            //
            this.ClientSize = new System.Drawing.Size(1270, 768);
            this.Controls.Add(this.icoBack);
            this.Controls.Add(this.lnkBack);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pnlItem);
            this.Controls.Add(this.pnlForm);
            this.Controls.Add(this.pnlFooterLine);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSend);
            this.Name = "ClaimItemForm";
            this.Text = "Claim this item";
            this.pnlItem.ResumeLayout(false);
            this.pnlItem.PerformLayout();
            this.pnlPhoto.ResumeLayout(false);
            this.pnlForm.ResumeLayout(false);
            this.pnlForm.PerformLayout();
            this.pnlFromReport.ResumeLayout(false);
            this.pnlFromReport.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private iFOUND.Controls.IconBox icoBack;
        private iFOUND.Controls.ThemedLabel lnkBack;
        private iFOUND.Controls.ThemedLabel lblTitle;
        private iFOUND.Controls.ThemedPanel pnlItem;
        private iFOUND.Controls.ThemedPanel pnlPhoto;
        private iFOUND.Controls.PhotoBox picItem;
        private iFOUND.Controls.IconBox icoPhoto;
        private iFOUND.Controls.ThemedLabel lblPhoto;
        private iFOUND.Controls.StatusTag tagStatus;
        private iFOUND.Controls.ThemedLabel lblItemNumber;
        private iFOUND.Controls.ThemedLabel lblItemName;
        private iFOUND.Controls.ThemedLabel lblCategoryKey;
        private iFOUND.Controls.ThemedLabel lblCategory;
        private iFOUND.Controls.ThemedLabel lblFoundAtKey;
        private iFOUND.Controls.ThemedLabel lblFoundAt;
        private iFOUND.Controls.ThemedLabel lblFoundOnKey;
        private iFOUND.Controls.ThemedLabel lblFoundOn;
        private iFOUND.Controls.MarkupLabel lblDescription;
        private iFOUND.Controls.ThemedPanel pnlKeepLine;
        private iFOUND.Controls.IconBox icoKeep;
        private iFOUND.Controls.ThemedLabel lblKeep;
        private iFOUND.Controls.ThemedPanel pnlForm;
        private iFOUND.Controls.ThemedLabel lblFormTitle;
        private iFOUND.Controls.ThemedLabel lblFormSub;
        private iFOUND.Controls.ThemedPanel pnlFromReport;
        private iFOUND.Controls.IconBox icoFromReport;
        private iFOUND.Controls.ThemedLabel lblFromReport;
        private iFOUND.Controls.ThemedLabel lblWhere;
        private iFOUND.Controls.ThemedComboBox cboWhere;
        private iFOUND.Controls.InputBox txtBoxWhereOther;
        private iFOUND.Controls.ThemedLabel lblWhen;
        private iFOUND.Controls.DateBox dateLost;
        private iFOUND.Controls.ThemedLabel lblSecret;
        private iFOUND.Controls.ThemedLabel lblSecretHint;
        private iFOUND.Controls.InputBox txtBoxSecret;
        private iFOUND.Controls.ThemedLabel lblSecretHelp;
        private iFOUND.Controls.ThemedLabel lblProof;
        private iFOUND.Controls.ThemedCheckBox chkReceipt;
        private iFOUND.Controls.ThemedCheckBox chkSerial;
        private iFOUND.Controls.ThemedCheckBox chkNameInside;
        private iFOUND.Controls.ThemedCheckBox chkOther;
        private iFOUND.Controls.InputBox txtBoxOther;
        private iFOUND.Controls.ThemedLabel lblProofFile;
        private iFOUND.Controls.ThemedLabel lblProofFileHint;
        private iFOUND.Controls.ActionButton btnChooseFile;
        private iFOUND.Controls.ThemedLabel lblFileHelp;
        private iFOUND.Controls.ThemedPanel pnlFormLine;
        private iFOUND.Controls.IconBox icoPhone;
        private iFOUND.Controls.ThemedLabel lblPhone;
        private iFOUND.Controls.IconBox icoInfo;
        private iFOUND.Controls.ThemedLabel lblOpenClaims;
        private iFOUND.Controls.ThemedPanel pnlFooterLine;
        private iFOUND.Controls.ActionButton btnCancel;
        private iFOUND.Controls.ActionButton btnSend;
    }
}
