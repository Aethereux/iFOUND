namespace iFOUND
{
    partial class DeclineClaimDialog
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
            this.lblMessage = new iFOUND.Controls.ThemedLabel();
            this.pnlClaim = new iFOUND.Controls.ThemedPanel();
            this.icoClaim = new iFOUND.Controls.IconBox();
            this.lblClaimNumber = new iFOUND.Controls.ThemedLabel();
            this.lblClaimRest1 = new iFOUND.Controls.ThemedLabel();
            this.lblClaimRest2 = new iFOUND.Controls.ThemedLabel();
            this.tagStatus = new iFOUND.Controls.StatusTag();
            this.lblReason = new iFOUND.Controls.ThemedLabel();
            this.lblReasonHint = new iFOUND.Controls.ThemedLabel();
            this.cboReason = new iFOUND.Controls.ThemedComboBox();
            this.lblNote = new iFOUND.Controls.ThemedLabel();
            this.lblNoteHint = new iFOUND.Controls.ThemedLabel();
            this.txtBoxNote = new iFOUND.Controls.InputBox();
            this.pnlFooterLine = new iFOUND.Controls.ThemedPanel();
            this.btnCancel = new iFOUND.Controls.ActionButton();
            this.btnDecline = new iFOUND.Controls.ActionButton();
            this.pnlClaim.SuspendLayout();
            this.SuspendLayout();
            //
            // icoHeader
            //
            this.icoHeader.ForeRole = iFOUND.UI.ColorRole.Bad;
            this.icoHeader.Icon = iFOUND.UI.FaIcon.CircleXmark;
            this.icoHeader.IconSize = 18F;
            this.icoHeader.Location = new System.Drawing.Point(15, 20);
            this.icoHeader.Name = "icoHeader";
            this.icoHeader.Size = new System.Drawing.Size(25, 25);
            this.icoHeader.TabIndex = 0;
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Rubik SemiBold", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTitle.Location = new System.Drawing.Point(47, 21);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(160, 26);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Decline this claim?";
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
            this.btnCloseX.TabIndex = 9;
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
            // lblMessage
            //
            this.lblMessage.AutoSize = true;
            this.lblMessage.Location = new System.Drawing.Point(19, 77);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(205, 20);
            this.lblMessage.TabIndex = 3;
            this.lblMessage.Text = "Joel Ramos will see your reason.";
            //
            // pnlClaim
            //
            this.pnlClaim.BackRole = iFOUND.UI.ColorRole.Surface2;
            this.pnlClaim.Controls.Add(this.icoClaim);
            this.pnlClaim.Controls.Add(this.lblClaimNumber);
            this.pnlClaim.Controls.Add(this.lblClaimRest1);
            this.pnlClaim.Controls.Add(this.lblClaimRest2);
            this.pnlClaim.Controls.Add(this.tagStatus);
            this.pnlClaim.CornerRadius = 4;
            this.pnlClaim.Location = new System.Drawing.Point(19, 110);
            this.pnlClaim.Name = "pnlClaim";
            this.pnlClaim.Size = new System.Drawing.Size(364, 77);
            this.pnlClaim.TabIndex = 4;
            //
            // icoClaim
            //
            this.icoClaim.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.icoClaim.Icon = iFOUND.UI.FaIcon.UserCheck;
            this.icoClaim.IconSize = 13.5F;
            this.icoClaim.Location = new System.Drawing.Point(10, 27);
            this.icoClaim.Name = "icoClaim";
            this.icoClaim.Size = new System.Drawing.Size(21, 21);
            this.icoClaim.TabIndex = 0;
            //
            // lblClaimNumber
            //
            this.lblClaimNumber.AutoSize = true;
            this.lblClaimNumber.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblClaimNumber.Location = new System.Drawing.Point(38, 9);
            this.lblClaimNumber.Name = "lblClaimNumber";
            this.lblClaimNumber.Size = new System.Drawing.Size(93, 19);
            this.lblClaimNumber.TabIndex = 1;
            this.lblClaimNumber.Text = "CL-2026-0030";
            //
            // lblClaimRest1
            //
            this.lblClaimRest1.AutoSize = true;
            this.lblClaimRest1.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblClaimRest1.Location = new System.Drawing.Point(131, 9);
            this.lblClaimRest1.Name = "lblClaimRest1";
            this.lblClaimRest1.Size = new System.Drawing.Size(49, 19);
            this.lblClaimRest1.TabIndex = 2;
            this.lblClaimRest1.Text = " · Black";
            //
            // lblClaimRest2
            //
            this.lblClaimRest2.AutoSize = true;
            this.lblClaimRest2.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblClaimRest2.LineHeight = 18.4F;
            this.lblClaimRest2.Location = new System.Drawing.Point(38, 27);
            this.lblClaimRest2.MaximumSize = new System.Drawing.Size(176, 0);
            this.lblClaimRest2.Name = "lblClaimRest2";
            this.lblClaimRest2.Size = new System.Drawing.Size(158, 37);
            this.lblClaimRest2.TabIndex = 3;
            this.lblClaimRest2.Text = "JanSport backpack (LF-0139)";
            //
            // tagStatus
            //
            this.tagStatus.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.tagStatus.AutoSizeTag = false;
            this.tagStatus.Location = new System.Drawing.Point(224, 29);
            this.tagStatus.Name = "tagStatus";
            this.tagStatus.Size = new System.Drawing.Size(128, 20);
            this.tagStatus.Status = iFOUND.Controls.TagStatus.UnderReview;
            this.tagStatus.TabIndex = 4;
            this.tagStatus.Text = "Claim under review";
            //
            // lblReason
            //
            this.lblReason.AutoSize = true;
            this.lblReason.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblReason.Location = new System.Drawing.Point(19, 197);
            this.lblReason.Name = "lblReason";
            this.lblReason.Size = new System.Drawing.Size(52, 22);
            this.lblReason.TabIndex = 5;
            this.lblReason.Text = "Reason";
            //
            // lblReasonHint
            //
            this.lblReasonHint.AutoSize = true;
            this.lblReasonHint.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblReasonHint.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblReasonHint.Location = new System.Drawing.Point(73, 198);
            this.lblReasonHint.Name = "lblReasonHint";
            this.lblReasonHint.Size = new System.Drawing.Size(58, 18);
            this.lblReasonHint.TabIndex = 6;
            this.lblReasonHint.Text = "(required)";
            //
            // cboReason
            //
            this.cboReason.FormattingEnabled = true;
            this.cboReason.Items.AddRange(new object[] {
            "Hidden marks didn’t match",
            "Place or date doesn’t make sense",
            "Not enough proof",
            "Someone else proved it’s theirs"});
            this.cboReason.Location = new System.Drawing.Point(19, 223);
            this.cboReason.Name = "cboReason";
            this.cboReason.Placeholder = "Pick a reason";
            this.cboReason.Size = new System.Drawing.Size(364, 42);
            this.cboReason.TabIndex = 1;
            this.cboReason.SelectedIndexChanged += new System.EventHandler(this.cboReason_SelectedIndexChanged);
            //
            // lblNote
            //
            this.lblNote.AutoSize = true;
            this.lblNote.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblNote.Location = new System.Drawing.Point(19, 275);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(82, 22);
            this.lblNote.TabIndex = 7;
            this.lblNote.Text = "Note to Joel";
            //
            // lblNoteHint
            //
            this.lblNoteHint.AutoSize = true;
            this.lblNoteHint.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblNoteHint.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblNoteHint.Location = new System.Drawing.Point(97, 276);
            this.lblNoteHint.Name = "lblNoteHint";
            this.lblNoteHint.Size = new System.Drawing.Size(57, 18);
            this.lblNoteHint.TabIndex = 8;
            this.lblNoteHint.Text = "(optional)";
            //
            // txtBoxNote
            //
            this.txtBoxNote.Font = new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtBoxNote.Location = new System.Drawing.Point(19, 301);
            this.txtBoxNote.MaxLength = 300;
            this.txtBoxNote.Multiline = true;
            this.txtBoxNote.Name = "txtBoxNote";
            this.txtBoxNote.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.txtBoxNote.Placeholder = "For example: the notebooks inside have a different name.";
            this.txtBoxNote.Size = new System.Drawing.Size(364, 79);
            this.txtBoxNote.TabIndex = 2;
            //
            // pnlFooterLine
            //
            this.pnlFooterLine.BackRole = iFOUND.UI.ColorRole.Line;
            this.pnlFooterLine.Location = new System.Drawing.Point(1, 394);
            this.pnlFooterLine.Name = "pnlFooterLine";
            this.pnlFooterLine.Size = new System.Drawing.Size(400, 1);
            this.pnlFooterLine.TabIndex = 10;
            //
            // btnCancel
            //
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnCancel.Kind = iFOUND.Controls.ButtonKind.Neutral;
            this.btnCancel.Location = new System.Drawing.Point(152, 407);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(79, 42);
            this.btnCancel.TabIndex = 0;
            this.btnCancel.Text = "Cancel";
            //
            // btnDecline
            //
            this.btnDecline.Icon = iFOUND.UI.FaIcon.Xmark;
            this.btnDecline.IconGap = 3;
            this.btnDecline.Kind = iFOUND.Controls.ButtonKind.DeclineFilled;
            this.btnDecline.Location = new System.Drawing.Point(242, 407);
            this.btnDecline.Name = "btnDecline";
            this.btnDecline.Size = new System.Drawing.Size(141, 42);
            this.btnDecline.TabIndex = 3;
            this.btnDecline.Text = "Decline claim";
            this.btnDecline.Click += new System.EventHandler(this.btnDecline_Click);
            //
            // DeclineClaimDialog
            //
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(402, 466);
            this.Controls.Add(this.icoHeader);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnCloseX);
            this.Controls.Add(this.pnlHeaderLine);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.pnlClaim);
            this.Controls.Add(this.lblReason);
            this.Controls.Add(this.lblReasonHint);
            this.Controls.Add(this.cboReason);
            this.Controls.Add(this.lblNote);
            this.Controls.Add(this.lblNoteHint);
            this.Controls.Add(this.txtBoxNote);
            this.Controls.Add(this.pnlFooterLine);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnDecline);
            this.Name = "DeclineClaimDialog";
            this.Text = "Decline this claim?";
            this.pnlClaim.ResumeLayout(false);
            this.pnlClaim.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private iFOUND.Controls.IconBox icoHeader;
        private iFOUND.Controls.ThemedLabel lblTitle;
        private iFOUND.Controls.ActionButton btnCloseX;
        private iFOUND.Controls.ThemedPanel pnlHeaderLine;
        private iFOUND.Controls.ThemedLabel lblMessage;
        private iFOUND.Controls.ThemedPanel pnlClaim;
        private iFOUND.Controls.IconBox icoClaim;
        private iFOUND.Controls.ThemedLabel lblClaimNumber;
        private iFOUND.Controls.ThemedLabel lblClaimRest1;
        private iFOUND.Controls.ThemedLabel lblClaimRest2;
        private iFOUND.Controls.StatusTag tagStatus;
        private iFOUND.Controls.ThemedLabel lblReason;
        private iFOUND.Controls.ThemedLabel lblReasonHint;
        private iFOUND.Controls.ThemedComboBox cboReason;
        private iFOUND.Controls.ThemedLabel lblNote;
        private iFOUND.Controls.ThemedLabel lblNoteHint;
        private iFOUND.Controls.InputBox txtBoxNote;
        private iFOUND.Controls.ThemedPanel pnlFooterLine;
        private iFOUND.Controls.ActionButton btnCancel;
        private iFOUND.Controls.ActionButton btnDecline;
    }
}
