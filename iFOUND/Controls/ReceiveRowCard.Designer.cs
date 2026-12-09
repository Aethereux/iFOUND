namespace iFOUND.Controls
{
    partial class ReceiveRowCard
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
            this.lblItemName = new iFOUND.Controls.ThemedLabel();
            this.lblDetails = new iFOUND.Controls.ThemedLabel();
            this.btnReceive = new iFOUND.Controls.ActionButton();
            this.pnlDivider = new iFOUND.Controls.ThemedPanel();
            this.pnlRow.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlRow
            //
            this.pnlRow.Controls.Add(this.lblItemName);
            this.pnlRow.Controls.Add(this.lblDetails);
            this.pnlRow.Controls.Add(this.btnReceive);
            this.pnlRow.Controls.Add(this.pnlDivider);
            this.pnlRow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRow.Location = new System.Drawing.Point(0, 0);
            this.pnlRow.Name = "pnlRow";
            this.pnlRow.Size = new System.Drawing.Size(602, 62);
            this.pnlRow.TabIndex = 0;
            //
            // lblItemName
            //
            this.lblItemName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblItemName.AutoEllipsis = true;
            this.lblItemName.Font = new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblItemName.Location = new System.Drawing.Point(16, 11);
            this.lblItemName.Name = "lblItemName";
            this.lblItemName.Size = new System.Drawing.Size(450, 19);
            this.lblItemName.TabIndex = 0;
            this.lblItemName.Text = "Green tumbler";
            //
            // lblDetails
            //
            this.lblDetails.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDetails.AutoEllipsis = true;
            this.lblDetails.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblDetails.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblDetails.Location = new System.Drawing.Point(16, 32);
            this.lblDetails.Name = "lblDetails";
            this.lblDetails.Size = new System.Drawing.Size(450, 18);
            this.lblDetails.TabIndex = 1;
            this.lblDetails.Text = "Found by Andrea Reyes · Library, 2nd floor · Dec 1";
            //
            // btnReceive
            //
            this.btnReceive.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnReceive.Font =new System.Drawing.Font("Rubik SemiBold", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnReceive.Icon = iFOUND.UI.FaIcon.BoxOpen;
            this.btnReceive.IconGap = 6;
            this.btnReceive.IconSize = 13F;
            this.btnReceive.Kind = iFOUND.Controls.ButtonKind.Neutral;
            this.btnReceive.Location = new System.Drawing.Point(488, 13);
            this.btnReceive.Name = "btnReceive";
            this.btnReceive.Size = new System.Drawing.Size(98, 36);
            this.btnReceive.TabIndex = 2;
            this.btnReceive.Text = "Receive";
            this.btnReceive.Click += new System.EventHandler(this.btnReceive_Click);
            //
            // pnlDivider
            //
            this.pnlDivider.BackRole = iFOUND.UI.ColorRole.Line;
            this.pnlDivider.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlDivider.Location = new System.Drawing.Point(0, 61);
            this.pnlDivider.Name = "pnlDivider";
            this.pnlDivider.Size = new System.Drawing.Size(602, 1);
            this.pnlDivider.TabIndex = 3;
            //
            // ReceiveRowCard
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.pnlRow);
            this.Name = "ReceiveRowCard";
            this.Size = new System.Drawing.Size(602, 62);
            this.pnlRow.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private iFOUND.Controls.ThemedPanel pnlRow;
        private iFOUND.Controls.ThemedLabel lblItemName;
        private iFOUND.Controls.ThemedLabel lblDetails;
        private iFOUND.Controls.ActionButton btnReceive;
        private iFOUND.Controls.ThemedPanel pnlDivider;
    }
}
