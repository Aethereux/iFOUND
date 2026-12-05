namespace iFOUND
{
    partial class ArchiveItemDialog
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
            this.pnlItem = new iFOUND.Controls.ThemedPanel();
            this.icoItem = new iFOUND.Controls.IconBox();
            this.lblItemNumber = new iFOUND.Controls.ThemedLabel();
            this.lblItemRest = new iFOUND.Controls.ThemedLabel();
            this.tagStatus = new iFOUND.Controls.StatusTag();
            this.pnlFooterLine = new iFOUND.Controls.ThemedPanel();
            this.btnCancel = new iFOUND.Controls.ActionButton();
            this.btnArchive = new iFOUND.Controls.ActionButton();
            this.pnlItem.SuspendLayout();
            this.SuspendLayout();
            //
            // icoHeader
            //
            this.icoHeader.ForeRole = iFOUND.UI.ColorRole.Pri;
            this.icoHeader.Icon = iFOUND.UI.FaIcon.BoxArchive;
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
            this.lblTitle.Size = new System.Drawing.Size(254, 26);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Move this item to the archive?";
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
            // lblMessage
            //
            this.lblMessage.AutoSize = true;
            this.lblMessage.LineHeight = 21F;
            this.lblMessage.Location = new System.Drawing.Point(19, 78);
            this.lblMessage.MaximumSize = new System.Drawing.Size(364, 0);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(352, 62);
            this.lblMessage.TabIndex = 3;
            this.lblMessage.Text = "Blue lunch box (LF-0102) has been in the office for 54 days. Archived items are hidden from students. You can bring it back later.";
            //
            // pnlItem
            //
            this.pnlItem.BackRole = iFOUND.UI.ColorRole.Surface2;
            this.pnlItem.Controls.Add(this.icoItem);
            this.pnlItem.Controls.Add(this.lblItemNumber);
            this.pnlItem.Controls.Add(this.lblItemRest);
            this.pnlItem.Controls.Add(this.tagStatus);
            this.pnlItem.CornerRadius = 4;
            this.pnlItem.Location = new System.Drawing.Point(19, 153);
            this.pnlItem.Name = "pnlItem";
            this.pnlItem.Size = new System.Drawing.Size(364, 40);
            this.pnlItem.TabIndex = 4;
            //
            // icoItem
            //
            this.icoItem.Icon = iFOUND.UI.FaIcon.Box;
            this.icoItem.IconSize = 13.5F;
            this.icoItem.Location = new System.Drawing.Point(7, 8);
            this.icoItem.Name = "icoItem";
            this.icoItem.Size = new System.Drawing.Size(21, 21);
            this.icoItem.TabIndex = 0;
            //
            // lblItemNumber
            //
            this.lblItemNumber.AutoSize = true;
            this.lblItemNumber.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblItemNumber.Location = new System.Drawing.Point(34, 9);
            this.lblItemNumber.Name = "lblItemNumber";
            this.lblItemNumber.Size = new System.Drawing.Size(55, 19);
            this.lblItemNumber.TabIndex = 1;
            this.lblItemNumber.Text = "LF-0102";
            //
            // lblItemRest
            //
            this.lblItemRest.AutoSize = true;
            this.lblItemRest.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblItemRest.Location = new System.Drawing.Point(87, 9);
            this.lblItemRest.Name = "lblItemRest";
            this.lblItemRest.Size = new System.Drawing.Size(140, 19);
            this.lblItemRest.TabIndex = 2;
            this.lblItemRest.Text = " · Blue lunch box · L-09";
            //
            // tagStatus
            //
            this.tagStatus.AutoSizeTag = false;
            this.tagStatus.Location = new System.Drawing.Point(267, 10);
            this.tagStatus.Name = "tagStatus";
            this.tagStatus.Size = new System.Drawing.Size(85, 20);
            this.tagStatus.TabIndex = 3;
            this.tagStatus.Text = "In the office";
            //
            // pnlFooterLine
            //
            this.pnlFooterLine.BackRole = iFOUND.UI.ColorRole.Line;
            this.pnlFooterLine.Location = new System.Drawing.Point(1, 207);
            this.pnlFooterLine.Name = "pnlFooterLine";
            this.pnlFooterLine.Size = new System.Drawing.Size(400, 1);
            this.pnlFooterLine.TabIndex = 5;
            //
            // btnCancel
            //
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnCancel.Kind = iFOUND.Controls.ButtonKind.Neutral;
            this.btnCancel.Location = new System.Drawing.Point(131, 220);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(81, 42);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Cancel";
            //
            // btnArchive
            //
            this.btnArchive.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnArchive.Icon = iFOUND.UI.FaIcon.BoxArchive;
            this.btnArchive.IconGap = 4;
            this.btnArchive.Location = new System.Drawing.Point(222, 220);
            this.btnArchive.Name = "btnArchive";
            this.btnArchive.Size = new System.Drawing.Size(161, 42);
            this.btnArchive.TabIndex = 0;
            this.btnArchive.Text = "Move to archive";
            //
            // ArchiveItemDialog
            //
            this.AcceptButton = this.btnArchive;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(402, 279);
            this.Controls.Add(this.icoHeader);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnCloseX);
            this.Controls.Add(this.pnlHeaderLine);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.pnlItem);
            this.Controls.Add(this.pnlFooterLine);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnArchive);
            this.Name = "ArchiveItemDialog";
            this.Text = "Move this item to the archive?";
            this.pnlItem.ResumeLayout(false);
            this.pnlItem.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private iFOUND.Controls.IconBox icoHeader;
        private iFOUND.Controls.ThemedLabel lblTitle;
        private iFOUND.Controls.ActionButton btnCloseX;
        private iFOUND.Controls.ThemedPanel pnlHeaderLine;
        private iFOUND.Controls.ThemedLabel lblMessage;
        private iFOUND.Controls.ThemedPanel pnlItem;
        private iFOUND.Controls.IconBox icoItem;
        private iFOUND.Controls.ThemedLabel lblItemNumber;
        private iFOUND.Controls.ThemedLabel lblItemRest;
        private iFOUND.Controls.StatusTag tagStatus;
        private iFOUND.Controls.ThemedPanel pnlFooterLine;
        private iFOUND.Controls.ActionButton btnCancel;
        private iFOUND.Controls.ActionButton btnArchive;
    }
}
