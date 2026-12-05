namespace iFOUND
{
    partial class EditItemDialog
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
            this.icoHeader = new iFOUND.Controls.IconBox();
            this.lblTitle = new iFOUND.Controls.ThemedLabel();
            this.btnCloseX = new iFOUND.Controls.ActionButton();
            this.pnlHeaderLine = new iFOUND.Controls.ThemedPanel();
            this.lblItemName = new iFOUND.Controls.ThemedLabel();
            this.lblItemNameHint = new iFOUND.Controls.ThemedLabel();
            this.txtBoxItemName = new iFOUND.Controls.InputBox();
            this.lblCategory = new iFOUND.Controls.ThemedLabel();
            this.cboCategory = new iFOUND.Controls.ThemedComboBox();
            this.lblFoundAt = new iFOUND.Controls.ThemedLabel();
            this.cboFoundAt = new iFOUND.Controls.ThemedComboBox();
            this.lblKeptIn = new iFOUND.Controls.ThemedLabel();
            this.lblKeptInHint = new iFOUND.Controls.ThemedLabel();
            this.cboKeptIn = new iFOUND.Controls.ThemedComboBox();
            this.lblDescription = new iFOUND.Controls.ThemedLabel();
            this.lblDescriptionHint = new iFOUND.Controls.ThemedLabel();
            this.txtBoxDescription = new iFOUND.Controls.InputBox();
            this.lblHidden = new iFOUND.Controls.ThemedLabel();
            this.lblHiddenHint = new iFOUND.Controls.ThemedLabel();
            this.txtBoxHidden = new iFOUND.Controls.InputBox();
            this.lblSerial = new iFOUND.Controls.ThemedLabel();
            this.lblSerialHint = new iFOUND.Controls.ThemedLabel();
            this.txtBoxSerial = new iFOUND.Controls.InputBox();
            this.pnlFooterLine = new iFOUND.Controls.ThemedPanel();
            this.btnCancel = new iFOUND.Controls.ActionButton();
            this.btnSave = new iFOUND.Controls.ActionButton();
            this.SuspendLayout();
            //
            // icoHeader
            //
            this.icoHeader.ForeRole = iFOUND.UI.ColorRole.Pri;
            this.icoHeader.Icon = iFOUND.UI.FaIcon.PenToSquare;
            this.icoHeader.IconSize = 18F;
            this.icoHeader.Location = new System.Drawing.Point(16, 20);
            this.icoHeader.Name = "icoHeader";
            this.icoHeader.Size = new System.Drawing.Size(26, 25);
            this.icoHeader.TabIndex = 0;
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Rubik SemiBold", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTitle.Location = new System.Drawing.Point(49, 21);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(112, 26);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Edit LF-0142";
            //
            // btnCloseX
            //
            this.btnCloseX.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCloseX.Icon = iFOUND.UI.FaIcon.Xmark;
            this.btnCloseX.IconSize = 16F;
            this.btnCloseX.Kind = iFOUND.Controls.ButtonKind.Ghost;
            this.btnCloseX.Location = new System.Drawing.Point(691, 15);
            this.btnCloseX.Name = "btnCloseX";
            this.btnCloseX.Size = new System.Drawing.Size(40, 40);
            this.btnCloseX.TabIndex = 20;
            this.btnCloseX.TabStop = false;
            //
            // pnlHeaderLine
            //
            this.pnlHeaderLine.BackRole = iFOUND.UI.ColorRole.Line;
            this.pnlHeaderLine.Location = new System.Drawing.Point(1, 63);
            this.pnlHeaderLine.Name = "pnlHeaderLine";
            this.pnlHeaderLine.Size = new System.Drawing.Size(740, 1);
            this.pnlHeaderLine.TabIndex = 2;
            //
            // lblItemName
            //
            this.lblItemName.AutoSize = true;
            this.lblItemName.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblItemName.Location = new System.Drawing.Point(19, 78);
            this.lblItemName.Name = "lblItemName";
            this.lblItemName.Size = new System.Drawing.Size(73, 22);
            this.lblItemName.TabIndex = 10;
            this.lblItemName.Text = "Item name";
            //
            // lblItemNameHint
            //
            this.lblItemNameHint.AutoSize = true;
            this.lblItemNameHint.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblItemNameHint.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblItemNameHint.Location = new System.Drawing.Point(94, 79);
            this.lblItemNameHint.Name = "lblItemNameHint";
            this.lblItemNameHint.Size = new System.Drawing.Size(58, 18);
            this.lblItemNameHint.TabIndex = 11;
            this.lblItemNameHint.Text = "(required)";
            //
            // txtBoxItemName
            //
            this.txtBoxItemName.Location = new System.Drawing.Point(19, 103);
            this.txtBoxItemName.MaxLength = 100;
            this.txtBoxItemName.Name = "txtBoxItemName";
            this.txtBoxItemName.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.txtBoxItemName.Placeholder = "Like Blue Aquaflask 32oz";
            this.txtBoxItemName.Size = new System.Drawing.Size(340, 42);
            this.txtBoxItemName.TabIndex = 1;
            this.txtBoxItemName.TextChanged += new System.EventHandler(this.txtBox_TextChanged);
            //
            // lblCategory
            //
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCategory.Location = new System.Drawing.Point(19, 155);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(64, 22);
            this.lblCategory.TabIndex = 12;
            this.lblCategory.Text = "Category";
            //
            // cboCategory
            //
            this.cboCategory.ItemHeight = 34;
            this.cboCategory.Location = new System.Drawing.Point(19, 180);
            this.cboCategory.Name = "cboCategory";
            this.cboCategory.Placeholder = "Choose a category";
            this.cboCategory.Size = new System.Drawing.Size(340, 40);
            this.cboCategory.TabIndex = 2;
            //
            // lblFoundAt
            //
            this.lblFoundAt.AutoSize = true;
            this.lblFoundAt.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblFoundAt.Location = new System.Drawing.Point(19, 230);
            this.lblFoundAt.Name = "lblFoundAt";
            this.lblFoundAt.Size = new System.Drawing.Size(61, 22);
            this.lblFoundAt.TabIndex = 13;
            this.lblFoundAt.Text = "Found at";
            //
            // cboFoundAt
            //
            this.cboFoundAt.ItemHeight = 34;
            this.cboFoundAt.Location = new System.Drawing.Point(19, 255);
            this.cboFoundAt.Name = "cboFoundAt";
            this.cboFoundAt.Placeholder = "Choose a place";
            this.cboFoundAt.Size = new System.Drawing.Size(340, 40);
            this.cboFoundAt.TabIndex = 3;
            //
            // lblKeptIn
            //
            this.lblKeptIn.AutoSize = true;
            this.lblKeptIn.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblKeptIn.Location = new System.Drawing.Point(19, 305);
            this.lblKeptIn.Name = "lblKeptIn";
            this.lblKeptIn.Size = new System.Drawing.Size(53, 22);
            this.lblKeptIn.TabIndex = 14;
            this.lblKeptIn.Text = "Kept in";
            //
            // lblKeptInHint
            //
            this.lblKeptInHint.AutoSize = true;
            this.lblKeptInHint.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblKeptInHint.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblKeptInHint.Location = new System.Drawing.Point(74, 306);
            this.lblKeptInHint.Name = "lblKeptInHint";
            this.lblKeptInHint.Size = new System.Drawing.Size(150, 18);
            this.lblKeptInHint.TabIndex = 15;
            this.lblKeptInHint.Text = "(if it was moved)";
            //
            // cboKeptIn
            //
            this.cboKeptIn.ItemHeight = 34;
            this.cboKeptIn.Location = new System.Drawing.Point(19, 330);
            this.cboKeptIn.Name = "cboKeptIn";
            this.cboKeptIn.Placeholder = "Choose a locker or drawer";
            this.cboKeptIn.Size = new System.Drawing.Size(340, 40);
            this.cboKeptIn.TabIndex = 4;
            //
            // lblDescription
            //
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblDescription.Location = new System.Drawing.Point(383, 78);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(79, 22);
            this.lblDescription.TabIndex = 16;
            this.lblDescription.Text = "Description";
            //
            // lblDescriptionHint
            //
            this.lblDescriptionHint.AutoSize = true;
            this.lblDescriptionHint.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblDescriptionHint.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblDescriptionHint.Location = new System.Drawing.Point(464, 79);
            this.lblDescriptionHint.Name = "lblDescriptionHint";
            this.lblDescriptionHint.Size = new System.Drawing.Size(115, 18);
            this.lblDescriptionHint.TabIndex = 17;
            this.lblDescriptionHint.Text = "(students see this)";
            //
            // txtBoxDescription
            //
            this.txtBoxDescription.Font = new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtBoxDescription.Location = new System.Drawing.Point(383, 103);
            this.txtBoxDescription.MaxLength = 500;
            this.txtBoxDescription.Multiline = true;
            this.txtBoxDescription.Name = "txtBoxDescription";
            this.txtBoxDescription.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.txtBoxDescription.Placeholder = "Color, brand, size. Things anyone can see.";
            this.txtBoxDescription.Size = new System.Drawing.Size(340, 78);
            this.txtBoxDescription.TabIndex = 5;
            //
            // lblHidden
            //
            this.lblHidden.AutoSize = true;
            this.lblHidden.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblHidden.Location = new System.Drawing.Point(383, 191);
            this.lblHidden.Name = "lblHidden";
            this.lblHidden.Size = new System.Drawing.Size(93, 22);
            this.lblHidden.TabIndex = 18;
            this.lblHidden.Text = "Hidden marks";
            //
            // lblHiddenHint
            //
            this.lblHiddenHint.AutoSize = true;
            this.lblHiddenHint.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblHiddenHint.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblHiddenHint.Location = new System.Drawing.Point(478, 192);
            this.lblHiddenHint.Name = "lblHiddenHint";
            this.lblHiddenHint.Size = new System.Drawing.Size(178, 18);
            this.lblHiddenHint.TabIndex = 19;
            this.lblHiddenHint.Text = "(staff only, to check claims)";
            //
            // txtBoxHidden
            //
            this.txtBoxHidden.Font = new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtBoxHidden.Location = new System.Drawing.Point(383, 216);
            this.txtBoxHidden.MaxLength = 500;
            this.txtBoxHidden.Multiline = true;
            this.txtBoxHidden.Name = "txtBoxHidden";
            this.txtBoxHidden.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.txtBoxHidden.Placeholder = "Only the owner would know, like a name inside";
            this.txtBoxHidden.Size = new System.Drawing.Size(340, 78);
            this.txtBoxHidden.TabIndex = 6;
            //
            // lblSerial
            //
            this.lblSerial.AutoSize = true;
            this.lblSerial.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSerial.Location = new System.Drawing.Point(383, 305);
            this.lblSerial.Name = "lblSerial";
            this.lblSerial.Size = new System.Drawing.Size(96, 22);
            this.lblSerial.TabIndex = 21;
            this.lblSerial.Text = "Serial number";
            //
            // lblSerialHint
            //
            this.lblSerialHint.AutoSize = true;
            this.lblSerialHint.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSerialHint.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblSerialHint.Location = new System.Drawing.Point(481, 306);
            this.lblSerialHint.Name = "lblSerialHint";
            this.lblSerialHint.Size = new System.Drawing.Size(60, 18);
            this.lblSerialHint.TabIndex = 22;
            this.lblSerialHint.Text = "(optional)";
            //
            // txtBoxSerial
            //
            this.txtBoxSerial.Location = new System.Drawing.Point(383, 329);
            this.txtBoxSerial.MaxLength = 50;
            this.txtBoxSerial.Name = "txtBoxSerial";
            this.txtBoxSerial.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.txtBoxSerial.Placeholder = "For phones, laptops and calculators";
            this.txtBoxSerial.Size = new System.Drawing.Size(340, 42);
            this.txtBoxSerial.TabIndex = 7;
            //
            // pnlFooterLine
            //
            this.pnlFooterLine.BackRole = iFOUND.UI.ColorRole.Line;
            this.pnlFooterLine.Location = new System.Drawing.Point(1, 387);
            this.pnlFooterLine.Name = "pnlFooterLine";
            this.pnlFooterLine.Size = new System.Drawing.Size(740, 1);
            this.pnlFooterLine.TabIndex = 23;
            //
            // btnCancel
            //
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnCancel.Kind = iFOUND.Controls.ButtonKind.Neutral;
            this.btnCancel.Location = new System.Drawing.Point(482, 400);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(81, 42);
            this.btnCancel.TabIndex = 9;
            this.btnCancel.Text = "Cancel";
            //
            // btnSave
            //
            this.btnSave.Icon = iFOUND.UI.FaIcon.FloppyDisk;
            this.btnSave.IconGap = 6;
            this.btnSave.Location = new System.Drawing.Point(573, 400);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(150, 42);
            this.btnSave.TabIndex = 8;
            this.btnSave.Text = "Save changes";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // EditItemDialog
            //
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(742, 459);
            this.Controls.Add(this.icoHeader);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnCloseX);
            this.Controls.Add(this.pnlHeaderLine);
            this.Controls.Add(this.lblItemName);
            this.Controls.Add(this.lblItemNameHint);
            this.Controls.Add(this.txtBoxItemName);
            this.Controls.Add(this.lblCategory);
            this.Controls.Add(this.cboCategory);
            this.Controls.Add(this.lblFoundAt);
            this.Controls.Add(this.cboFoundAt);
            this.Controls.Add(this.lblKeptIn);
            this.Controls.Add(this.lblKeptInHint);
            this.Controls.Add(this.cboKeptIn);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.lblDescriptionHint);
            this.Controls.Add(this.txtBoxDescription);
            this.Controls.Add(this.lblHidden);
            this.Controls.Add(this.lblHiddenHint);
            this.Controls.Add(this.txtBoxHidden);
            this.Controls.Add(this.lblSerial);
            this.Controls.Add(this.lblSerialHint);
            this.Controls.Add(this.txtBoxSerial);
            this.Controls.Add(this.pnlFooterLine);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Name = "EditItemDialog";
            this.Text = "Edit item details";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private iFOUND.Controls.IconBox icoHeader;
        private iFOUND.Controls.ThemedLabel lblTitle;
        private iFOUND.Controls.ActionButton btnCloseX;
        private iFOUND.Controls.ThemedPanel pnlHeaderLine;
        private iFOUND.Controls.ThemedLabel lblItemName;
        private iFOUND.Controls.ThemedLabel lblItemNameHint;
        private iFOUND.Controls.InputBox txtBoxItemName;
        private iFOUND.Controls.ThemedLabel lblCategory;
        private iFOUND.Controls.ThemedComboBox cboCategory;
        private iFOUND.Controls.ThemedLabel lblFoundAt;
        private iFOUND.Controls.ThemedComboBox cboFoundAt;
        private iFOUND.Controls.ThemedLabel lblKeptIn;
        private iFOUND.Controls.ThemedLabel lblKeptInHint;
        private iFOUND.Controls.ThemedComboBox cboKeptIn;
        private iFOUND.Controls.ThemedLabel lblDescription;
        private iFOUND.Controls.ThemedLabel lblDescriptionHint;
        private iFOUND.Controls.InputBox txtBoxDescription;
        private iFOUND.Controls.ThemedLabel lblHidden;
        private iFOUND.Controls.ThemedLabel lblHiddenHint;
        private iFOUND.Controls.InputBox txtBoxHidden;
        private iFOUND.Controls.ThemedLabel lblSerial;
        private iFOUND.Controls.ThemedLabel lblSerialHint;
        private iFOUND.Controls.InputBox txtBoxSerial;
        private iFOUND.Controls.ThemedPanel pnlFooterLine;
        private iFOUND.Controls.ActionButton btnCancel;
        private iFOUND.Controls.ActionButton btnSave;
    }
}
