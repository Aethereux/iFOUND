namespace iFOUND.Controls
{
    partial class ClaimQueueRow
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
            this.lblInitials = new iFOUND.Controls.ThemedLabel();
            this.lblName = new iFOUND.Controls.ThemedLabel();
            this.lblAge = new iFOUND.Controls.ThemedLabel();
            this.lblItem = new iFOUND.Controls.ThemedLabel();
            this.icoShared = new iFOUND.Controls.IconBox();
            this.lblShared = new iFOUND.Controls.ThemedLabel();
            this.SuspendLayout();
            //
            // lblInitials
            //
            this.lblInitials.BackRole = iFOUND.UI.ColorRole.Surface2;
            this.lblInitials.BorderRole = iFOUND.UI.ColorRole.Line;
            this.lblInitials.CornerRadius = 4;
            this.lblInitials.Font = new System.Drawing.Font("Rubik SemiBold", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblInitials.Location = new System.Drawing.Point(16, 23);
            this.lblInitials.Name = "lblInitials";
            this.lblInitials.Size = new System.Drawing.Size(36, 36);
            this.lblInitials.TabIndex = 0;
            this.lblInitials.Text = "JR";
            this.lblInitials.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblInitials.Click += new System.EventHandler(this.Part_Click);
            //
            // lblName
            //
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Rubik SemiBold", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblName.Location = new System.Drawing.Point(64, 10);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(74, 17);
            this.lblName.TabIndex = 1;
            this.lblName.Text = "Joel Ramos";
            this.lblName.Click += new System.EventHandler(this.Part_Click);
            //
            // lblAge
            //
            this.lblAge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAge.BackRole = iFOUND.UI.ColorRole.Yellow;
            this.lblAge.CornerRadius = 4;
            this.lblAge.Font = new System.Drawing.Font("Rubik SemiBold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblAge.ForeRole = iFOUND.UI.ColorRole.YellowInk;
            this.lblAge.Location = new System.Drawing.Point(271, 11);
            this.lblAge.Name = "lblAge";
            this.lblAge.Size = new System.Drawing.Size(52, 18);
            this.lblAge.TabIndex = 2;
            this.lblAge.Text = "3 days";
            this.lblAge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblAge.Click += new System.EventHandler(this.Part_Click);
            //
            // lblItem
            //
            this.lblItem.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblItem.AutoEllipsis = true;
            this.lblItem.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblItem.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblItem.Location = new System.Drawing.Point(64, 30);
            this.lblItem.Name = "lblItem";
            this.lblItem.Size = new System.Drawing.Size(259, 19);
            this.lblItem.TabIndex = 3;
            this.lblItem.Text = "LF-0139 · Black JanSport backpack";
            this.lblItem.Click += new System.EventHandler(this.Part_Click);
            //
            // icoShared
            //
            this.icoShared.Icon = iFOUND.UI.FaIcon.UserGroup;
            this.icoShared.IconSize = 12.5F;
            this.icoShared.Location = new System.Drawing.Point(63, 53);
            this.icoShared.Name = "icoShared";
            this.icoShared.Size = new System.Drawing.Size(18, 17);
            this.icoShared.TabIndex = 4;
            this.icoShared.Click += new System.EventHandler(this.Part_Click);
            //
            // lblShared
            //
            this.lblShared.AutoSize = true;
            this.lblShared.Font = new System.Drawing.Font("Nunito Sans", 12.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblShared.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblShared.Location = new System.Drawing.Point(86, 52);
            this.lblShared.Name = "lblShared";
            this.lblShared.Size = new System.Drawing.Size(115, 17);
            this.lblShared.TabIndex = 5;
            this.lblShared.Text = "2 claims on this item";
            this.lblShared.Click += new System.EventHandler(this.Part_Click);
            //
            // ClaimQueueRow
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.lblShared);
            this.Controls.Add(this.icoShared);
            this.Controls.Add(this.lblItem);
            this.Controls.Add(this.lblAge);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lblInitials);
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Font = new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.Name = "ClaimQueueRow";
            this.Size = new System.Drawing.Size(339, 82);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private iFOUND.Controls.ThemedLabel lblInitials;
        private iFOUND.Controls.ThemedLabel lblName;
        private iFOUND.Controls.ThemedLabel lblAge;
        private iFOUND.Controls.ThemedLabel lblItem;
        private iFOUND.Controls.IconBox icoShared;
        private iFOUND.Controls.ThemedLabel lblShared;
    }
}
