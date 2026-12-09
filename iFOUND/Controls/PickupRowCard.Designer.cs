namespace iFOUND.Controls
{
    partial class PickupRowCard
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlRow = new iFOUND.Controls.ThemedPanel();
            this.lblName = new iFOUND.Controls.ThemedLabel();
            this.tagStatus = new iFOUND.Controls.StatusTag();
            this.lblDetails = new iFOUND.Controls.ThemedLabel();
            this.btnGiveBack = new iFOUND.Controls.ActionButton();
            this.pnlDivider = new iFOUND.Controls.ThemedPanel();
            this.pnlRow.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlRow
            //
            this.pnlRow.Controls.Add(this.lblName);
            this.pnlRow.Controls.Add(this.tagStatus);
            this.pnlRow.Controls.Add(this.lblDetails);
            this.pnlRow.Controls.Add(this.btnGiveBack);
            this.pnlRow.Controls.Add(this.pnlDivider);
            this.pnlRow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRow.Location = new System.Drawing.Point(0, 0);
            this.pnlRow.Name = "pnlRow";
            this.pnlRow.Size = new System.Drawing.Size(602, 63);
            this.pnlRow.TabIndex = 0;
            //
            // lblName
            //
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblName.Location = new System.Drawing.Point(16, 12);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(69, 19);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Ana Lopez";
            //
            // tagStatus
            //
            this.tagStatus.AutoSizeTag = false;
            this.tagStatus.Location = new System.Drawing.Point(93, 11);
            this.tagStatus.Name = "tagStatus";
            this.tagStatus.Size = new System.Drawing.Size(115, 20);
            this.tagStatus.Status = iFOUND.Controls.TagStatus.ReadyPickup;
            this.tagStatus.TabIndex = 1;
            this.tagStatus.Text = "Ready for pickup";
            //
            // lblDetails
            //
            this.lblDetails.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDetails.AutoEllipsis = true;
            this.lblDetails.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblDetails.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblDetails.Location = new System.Drawing.Point(16, 33);
            this.lblDetails.Name = "lblDetails";
            this.lblDetails.Size = new System.Drawing.Size(450, 18);
            this.lblDetails.TabIndex = 2;
            this.lblDetails.Text = "Casio fx-991ES Plus · L-03 · CT-2026-0031 · by Dec 9";
            //
            // btnGiveBack
            //
            this.btnGiveBack.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGiveBack.Font =new System.Drawing.Font("Rubik SemiBold", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnGiveBack.Icon = iFOUND.UI.FaIcon.HandHoldingHeart;
            this.btnGiveBack.IconGap = 6;
            this.btnGiveBack.IconSize = 13F;
            this.btnGiveBack.Kind = iFOUND.Controls.ButtonKind.ApproveOutline;
            this.btnGiveBack.Location = new System.Drawing.Point(478, 13);
            this.btnGiveBack.Name = "btnGiveBack";
            this.btnGiveBack.Size = new System.Drawing.Size(108, 36);
            this.btnGiveBack.TabIndex = 3;
            this.btnGiveBack.Text = "Give back";
            this.btnGiveBack.Click += new System.EventHandler(this.btnGiveBack_Click);
            //
            // pnlDivider
            //
            this.pnlDivider.BackRole = iFOUND.UI.ColorRole.Line;
            this.pnlDivider.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlDivider.Location = new System.Drawing.Point(0, 62);
            this.pnlDivider.Name = "pnlDivider";
            this.pnlDivider.Size = new System.Drawing.Size(602, 1);
            this.pnlDivider.TabIndex = 4;
            //
            // PickupRowCard
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.pnlRow);
            this.Name = "PickupRowCard";
            this.Size = new System.Drawing.Size(602, 63);
            this.pnlRow.ResumeLayout(false);
            this.pnlRow.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private iFOUND.Controls.ThemedPanel pnlRow;
        private iFOUND.Controls.ThemedLabel lblName;
        private iFOUND.Controls.StatusTag tagStatus;
        private iFOUND.Controls.ThemedLabel lblDetails;
        private iFOUND.Controls.ActionButton btnGiveBack;
        private iFOUND.Controls.ThemedPanel pnlDivider;
    }
}
