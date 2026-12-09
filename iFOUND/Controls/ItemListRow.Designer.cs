namespace iFOUND.Controls
{
    partial class ItemListRow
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
            this.icoCategory = new iFOUND.Controls.IconBox();
            this.lblName = new iFOUND.Controls.ThemedLabel();
            this.lblDetails = new iFOUND.Controls.ThemedLabel();
            this.tagStatus = new iFOUND.Controls.StatusTag();
            this.SuspendLayout();
            //
            // icoCategory
            //
            this.icoCategory.BackRole = iFOUND.UI.ColorRole.Photo;
            this.icoCategory.Icon = iFOUND.UI.FaIcon.Umbrella;
            this.icoCategory.IconSize = 15F;
            this.icoCategory.Location = new System.Drawing.Point(16, 22);
            this.icoCategory.Name = "icoCategory";
            this.icoCategory.Size = new System.Drawing.Size(40, 40);
            this.icoCategory.TabIndex = 0;
            this.icoCategory.Click += new System.EventHandler(this.Part_Click);
            //
            // lblName
            //
            this.lblName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblName.AutoEllipsis = true;
            this.lblName.Font = new System.Drawing.Font("Rubik SemiBold", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblName.Location = new System.Drawing.Point(68, 8);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(315, 17);
            this.lblName.TabIndex = 1;
            this.lblName.Text = "Black umbrella, wooden handle";
            this.lblName.Click += new System.EventHandler(this.Part_Click);
            //
            // lblDetails
            //
            this.lblDetails.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDetails.AutoEllipsis = true;
            this.lblDetails.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblDetails.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblDetails.Location = new System.Drawing.Point(68, 30);
            this.lblDetails.Name = "lblDetails";
            this.lblDetails.Size = new System.Drawing.Size(315, 18);
            this.lblDetails.TabIndex = 2;
            this.lblDetails.Text = "LF-0144 · Locker L-05 · found Nov 28";
            this.lblDetails.Click += new System.EventHandler(this.Part_Click);
            //
            // tagStatus
            //
            this.tagStatus.Location = new System.Drawing.Point(68, 54);
            this.tagStatus.Name = "tagStatus";
            this.tagStatus.Size = new System.Drawing.Size(86, 20);
            this.tagStatus.TabIndex = 3;
            this.tagStatus.Text = "In the office";
            this.tagStatus.Click += new System.EventHandler(this.Part_Click);
            //
            // ItemListRow
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.tagStatus);
            this.Controls.Add(this.lblDetails);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.icoCategory);
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Font = new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.Name = "ItemListRow";
            this.Size = new System.Drawing.Size(399, 84);
            this.ResumeLayout(false);

        }

        #endregion

        private iFOUND.Controls.IconBox icoCategory;
        private iFOUND.Controls.ThemedLabel lblName;
        private iFOUND.Controls.ThemedLabel lblDetails;
        private iFOUND.Controls.StatusTag tagStatus;
    }
}
