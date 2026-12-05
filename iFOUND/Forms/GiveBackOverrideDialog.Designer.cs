namespace iFOUND
{
    partial class GiveBackOverrideDialog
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
            this.pnlWarning = new iFOUND.Controls.ThemedPanel();
            this.icoWarning = new iFOUND.Controls.IconBox();
            this.lblWarning = new iFOUND.Controls.ThemedLabel();
            this.lblGivenTo = new iFOUND.Controls.ThemedLabel();
            this.lblGivenToHint = new iFOUND.Controls.ThemedLabel();
            this.txtBoxGivenTo = new iFOUND.Controls.InputBox();
            this.lblIDNumber = new iFOUND.Controls.ThemedLabel();
            this.lblIDNumberHint = new iFOUND.Controls.ThemedLabel();
            this.txtBoxIDNumber = new iFOUND.Controls.InputBox();
            this.lblReason = new iFOUND.Controls.ThemedLabel();
            this.lblReasonHint = new iFOUND.Controls.ThemedLabel();
            this.txtBoxReason = new iFOUND.Controls.InputBox();
            this.pnlFooterLine = new iFOUND.Controls.ThemedPanel();
            this.btnCancel = new iFOUND.Controls.ActionButton();
            this.btnGiveBack = new iFOUND.Controls.ActionButton();
            this.pnlWarning.SuspendLayout();
            this.SuspendLayout();
            //
            // icoHeader
            //
            this.icoHeader.ForeRole = iFOUND.UI.ColorRole.Bad;
            this.icoHeader.Icon = iFOUND.UI.FaIcon.HandHoldingHeart;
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
            this.lblTitle.Size = new System.Drawing.Size(226, 26);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Give back without a claim?";
            //
            // btnCloseX
            //
            this.btnCloseX.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCloseX.Icon = iFOUND.UI.FaIcon.Xmark;
            this.btnCloseX.IconSize = 16F;
            this.btnCloseX.Kind = iFOUND.Controls.ButtonKind.Ghost;
            this.btnCloseX.Location = new System.Drawing.Point(351, 15);
            this.btnCloseX.Name = "btnCloseX";
            this.btnCloseX.Size = new System.Drawing.Size(40, 40);
            this.btnCloseX.TabIndex = 6;
            this.btnCloseX.TabStop = false;
            //
            // pnlHeaderLine
            //
            this.pnlHeaderLine.BackRole = iFOUND.UI.ColorRole.Line;
            this.pnlHeaderLine.Location = new System.Drawing.Point(1, 63);
            this.pnlHeaderLine.Name = "pnlHeaderLine";
            this.pnlHeaderLine.Size = new System.Drawing.Size(400, 1);
            this.pnlHeaderLine.TabIndex = 2;
            //
            // pnlWarning
            //
            this.pnlWarning.BackRole = iFOUND.UI.ColorRole.ExpiredBg;
            this.pnlWarning.Controls.Add(this.icoWarning);
            this.pnlWarning.Controls.Add(this.lblWarning);
            this.pnlWarning.CornerRadius = 4;
            this.pnlWarning.Location = new System.Drawing.Point(19, 78);
            this.pnlWarning.Name = "pnlWarning";
            this.pnlWarning.Size = new System.Drawing.Size(364, 79);
            this.pnlWarning.TabIndex = 3;
            //
            // icoWarning
            //
            this.icoWarning.ForeRole = iFOUND.UI.ColorRole.ExpiredInk;
            this.icoWarning.Icon = iFOUND.UI.FaIcon.TriangleExclamation;
            this.icoWarning.IconSize = 13.5F;
            this.icoWarning.Location = new System.Drawing.Point(7, 7);
            this.icoWarning.Name = "icoWarning";
            this.icoWarning.Size = new System.Drawing.Size(22, 22);
            this.icoWarning.TabIndex = 0;
            //
            // lblWarning
            //
            this.lblWarning.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblWarning.ForeRole = iFOUND.UI.ColorRole.ExpiredInk;
            this.lblWarning.LineHeight = 19.6F;
            this.lblWarning.Location = new System.Drawing.Point(36, 10);
            this.lblWarning.Name = "lblWarning";
            this.lblWarning.Size = new System.Drawing.Size(317, 60);
            this.lblWarning.TabIndex = 1;
            this.lblWarning.Text = "Only for special cases, like a teacher returning an item to a student in class. This is saved in the activity log.";
            //
            // lblGivenTo
            //
            this.lblGivenTo.AutoSize = true;
            this.lblGivenTo.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblGivenTo.Location = new System.Drawing.Point(19, 167);
            this.lblGivenTo.Name = "lblGivenTo";
            this.lblGivenTo.Size = new System.Drawing.Size(57, 22);
            this.lblGivenTo.TabIndex = 7;
            this.lblGivenTo.Text = "Given to";
            //
            // lblGivenToHint
            //
            this.lblGivenToHint.AutoSize = true;
            this.lblGivenToHint.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblGivenToHint.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblGivenToHint.Location = new System.Drawing.Point(78, 168);
            this.lblGivenToHint.Name = "lblGivenToHint";
            this.lblGivenToHint.Size = new System.Drawing.Size(58, 18);
            this.lblGivenToHint.TabIndex = 8;
            this.lblGivenToHint.Text = "(required)";
            //
            // txtBoxGivenTo
            //
            this.txtBoxGivenTo.Location = new System.Drawing.Point(19, 192);
            this.txtBoxGivenTo.MaxLength = 100;
            this.txtBoxGivenTo.Name = "txtBoxGivenTo";
            this.txtBoxGivenTo.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.txtBoxGivenTo.Placeholder = "Full name";
            this.txtBoxGivenTo.Size = new System.Drawing.Size(364, 42);
            this.txtBoxGivenTo.TabIndex = 1;
            this.txtBoxGivenTo.TextChanged += new System.EventHandler(this.txtBox_TextChanged);
            //
            // lblIDNumber
            //
            this.lblIDNumber.AutoSize = true;
            this.lblIDNumber.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblIDNumber.Location = new System.Drawing.Point(19, 244);
            this.lblIDNumber.Name = "lblIDNumber";
            this.lblIDNumber.Size = new System.Drawing.Size(91, 22);
            this.lblIDNumber.TabIndex = 9;
            this.lblIDNumber.Text = "Their number";
            //
            // lblIDNumberHint
            //
            this.lblIDNumberHint.AutoSize = true;
            this.lblIDNumberHint.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblIDNumberHint.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblIDNumberHint.Location = new System.Drawing.Point(114, 245);
            this.lblIDNumberHint.Name = "lblIDNumberHint";
            this.lblIDNumberHint.Size = new System.Drawing.Size(58, 18);
            this.lblIDNumberHint.TabIndex = 10;
            this.lblIDNumberHint.Text = "(required)";
            //
            // txtBoxIDNumber
            //
            this.txtBoxIDNumber.Location = new System.Drawing.Point(19, 269);
            this.txtBoxIDNumber.MaxLength = 20;
            this.txtBoxIDNumber.Name = "txtBoxIDNumber";
            this.txtBoxIDNumber.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.txtBoxIDNumber.Placeholder = "Student or employee number";
            this.txtBoxIDNumber.Size = new System.Drawing.Size(364, 42);
            this.txtBoxIDNumber.TabIndex = 2;
            this.txtBoxIDNumber.TextChanged += new System.EventHandler(this.txtBox_TextChanged);
            //
            // lblReason
            //
            this.lblReason.AutoSize = true;
            this.lblReason.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblReason.Location = new System.Drawing.Point(19, 321);
            this.lblReason.Name = "lblReason";
            this.lblReason.Size = new System.Drawing.Size(52, 22);
            this.lblReason.TabIndex = 11;
            this.lblReason.Text = "Reason";
            //
            // lblReasonHint
            //
            this.lblReasonHint.AutoSize = true;
            this.lblReasonHint.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblReasonHint.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblReasonHint.Location = new System.Drawing.Point(72, 322);
            this.lblReasonHint.Name = "lblReasonHint";
            this.lblReasonHint.Size = new System.Drawing.Size(58, 18);
            this.lblReasonHint.TabIndex = 12;
            this.lblReasonHint.Text = "(required)";
            //
            // txtBoxReason
            //
            this.txtBoxReason.Font = new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtBoxReason.Location = new System.Drawing.Point(19, 346);
            this.txtBoxReason.MaxLength = 300;
            this.txtBoxReason.Multiline = true;
            this.txtBoxReason.Name = "txtBoxReason";
            this.txtBoxReason.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.txtBoxReason.Placeholder = "Why is there no claim for this item?";
            this.txtBoxReason.Size = new System.Drawing.Size(364, 60);
            this.txtBoxReason.TabIndex = 3;
            this.txtBoxReason.TextChanged += new System.EventHandler(this.txtBox_TextChanged);
            //
            // pnlFooterLine
            //
            this.pnlFooterLine.BackRole = iFOUND.UI.ColorRole.Line;
            this.pnlFooterLine.Location = new System.Drawing.Point(1, 420);
            this.pnlFooterLine.Name = "pnlFooterLine";
            this.pnlFooterLine.Size = new System.Drawing.Size(400, 1);
            this.pnlFooterLine.TabIndex = 13;
            //
            // btnCancel
            //
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnCancel.Kind = iFOUND.Controls.ButtonKind.Neutral;
            this.btnCancel.Location = new System.Drawing.Point(63, 433);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(81, 42);
            this.btnCancel.TabIndex = 0;
            this.btnCancel.Text = "Cancel";
            //
            // btnGiveBack
            //
            this.btnGiveBack.Icon = iFOUND.UI.FaIcon.HandHoldingHeart;
            this.btnGiveBack.IconGap = 6;
            this.btnGiveBack.Kind = iFOUND.Controls.ButtonKind.DeclineFilled;
            this.btnGiveBack.Location = new System.Drawing.Point(154, 433);
            this.btnGiveBack.Name = "btnGiveBack";
            this.btnGiveBack.Size = new System.Drawing.Size(229, 42);
            this.btnGiveBack.TabIndex = 4;
            this.btnGiveBack.Text = "Give back without a claim";
            this.btnGiveBack.Click += new System.EventHandler(this.btnGiveBack_Click);
            //
            // GiveBackOverrideDialog
            //
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(402, 492);
            this.Controls.Add(this.icoHeader);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnCloseX);
            this.Controls.Add(this.pnlHeaderLine);
            this.Controls.Add(this.pnlWarning);
            this.Controls.Add(this.lblGivenTo);
            this.Controls.Add(this.lblGivenToHint);
            this.Controls.Add(this.txtBoxGivenTo);
            this.Controls.Add(this.lblIDNumber);
            this.Controls.Add(this.lblIDNumberHint);
            this.Controls.Add(this.txtBoxIDNumber);
            this.Controls.Add(this.lblReason);
            this.Controls.Add(this.lblReasonHint);
            this.Controls.Add(this.txtBoxReason);
            this.Controls.Add(this.pnlFooterLine);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnGiveBack);
            this.Name = "GiveBackOverrideDialog";
            this.Text = "Give back without a claim?";
            this.pnlWarning.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private iFOUND.Controls.IconBox icoHeader;
        private iFOUND.Controls.ThemedLabel lblTitle;
        private iFOUND.Controls.ActionButton btnCloseX;
        private iFOUND.Controls.ThemedPanel pnlHeaderLine;
        private iFOUND.Controls.ThemedPanel pnlWarning;
        private iFOUND.Controls.IconBox icoWarning;
        private iFOUND.Controls.ThemedLabel lblWarning;
        private iFOUND.Controls.ThemedLabel lblGivenTo;
        private iFOUND.Controls.ThemedLabel lblGivenToHint;
        private iFOUND.Controls.InputBox txtBoxGivenTo;
        private iFOUND.Controls.ThemedLabel lblIDNumber;
        private iFOUND.Controls.ThemedLabel lblIDNumberHint;
        private iFOUND.Controls.InputBox txtBoxIDNumber;
        private iFOUND.Controls.ThemedLabel lblReason;
        private iFOUND.Controls.ThemedLabel lblReasonHint;
        private iFOUND.Controls.InputBox txtBoxReason;
        private iFOUND.Controls.ThemedPanel pnlFooterLine;
        private iFOUND.Controls.ActionButton btnCancel;
        private iFOUND.Controls.ActionButton btnGiveBack;
    }
}
