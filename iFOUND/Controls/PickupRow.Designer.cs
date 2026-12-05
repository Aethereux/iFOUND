namespace iFOUND.Controls
{
    partial class PickupRow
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
            this.lblAvatar = new iFOUND.Controls.ThemedLabel();
            this.lblName = new iFOUND.Controls.ThemedLabel();
            this.lblItem = new iFOUND.Controls.ThemedLabel();
            this.tagReady = new iFOUND.Controls.StatusTag();
            this.lblTicket = new iFOUND.Controls.ThemedLabel();
            this.pnlDivider = new iFOUND.Controls.ThemedPanel();
            this.pnlRow.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlRow
            //
            this.pnlRow.Controls.Add(this.lblAvatar);
            this.pnlRow.Controls.Add(this.lblName);
            this.pnlRow.Controls.Add(this.lblItem);
            this.pnlRow.Controls.Add(this.tagReady);
            this.pnlRow.Controls.Add(this.lblTicket);
            this.pnlRow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRow.Location = new System.Drawing.Point(0, 0);
            this.pnlRow.Name = "pnlRow";
            this.pnlRow.Size = new System.Drawing.Size(602, 68);
            this.pnlRow.TabIndex = 0;
            //
            // lblAvatar
            //
            this.lblAvatar.BackRole = iFOUND.UI.ColorRole.Surface2;
            this.lblAvatar.BorderRole = iFOUND.UI.ColorRole.Line;
            this.lblAvatar.CornerRadius = 4;
            this.lblAvatar.Font = new System.Drawing.Font("Rubik SemiBold", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblAvatar.Location = new System.Drawing.Point(16, 16);
            this.lblAvatar.Name = "lblAvatar";
            this.lblAvatar.Size = new System.Drawing.Size(36, 36);
            this.lblAvatar.TabIndex = 0;
            this.lblAvatar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblName
            //
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblName.Location = new System.Drawing.Point(64, 15);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(0, 19);
            this.lblName.TabIndex = 1;
            //
            // lblItem
            //
            this.lblItem.AutoEllipsis = true;
            this.lblItem.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblItem.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblItem.Location = new System.Drawing.Point(64, 34);
            this.lblItem.Name = "lblItem";
            this.lblItem.Size = new System.Drawing.Size(300, 18);
            this.lblItem.TabIndex = 2;
            //
            // tagReady
            //
            this.tagReady.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.tagReady.Location = new System.Drawing.Point(474, 13);
            this.tagReady.Name = "tagReady";
            this.tagReady.Size = new System.Drawing.Size(112, 21);
            this.tagReady.Status = iFOUND.Controls.TagStatus.ReadyPickup;
            this.tagReady.TabIndex = 3;
            this.tagReady.Text = "Ready for pickup";
            //
            // lblTicket
            //
            this.lblTicket.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTicket.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTicket.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblTicket.Location = new System.Drawing.Point(376, 37);
            this.lblTicket.Name = "lblTicket";
            this.lblTicket.Size = new System.Drawing.Size(210, 18);
            this.lblTicket.TabIndex = 4;
            this.lblTicket.TextAlign = System.Drawing.ContentAlignment.TopRight;
            //
            // pnlDivider
            //
            this.pnlDivider.BackRole = iFOUND.UI.ColorRole.Line;
            this.pnlDivider.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlDivider.Location = new System.Drawing.Point(0, 68);
            this.pnlDivider.Name = "pnlDivider";
            this.pnlDivider.Size = new System.Drawing.Size(602, 1);
            this.pnlDivider.TabIndex = 1;
            //
            // PickupRow
            //
            this.Controls.Add(this.pnlRow);
            this.Controls.Add(this.pnlDivider);
            this.Name = "PickupRow";
            this.Size = new System.Drawing.Size(602, 69);
            this.pnlRow.ResumeLayout(false);
            this.pnlRow.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private iFOUND.Controls.ThemedPanel pnlRow;
        private iFOUND.Controls.ThemedLabel lblAvatar;
        private iFOUND.Controls.ThemedLabel lblName;
        private iFOUND.Controls.ThemedLabel lblItem;
        private iFOUND.Controls.StatusTag tagReady;
        private iFOUND.Controls.ThemedLabel lblTicket;
        private iFOUND.Controls.ThemedPanel pnlDivider;
    }
}
