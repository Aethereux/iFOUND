namespace iFOUND.Controls
{
    partial class ItemCard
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
            this.pnlPhoto = new iFOUND.Controls.ThemedPanel();
            this.icoItem = new iFOUND.Controls.IconBox();
            this.pnlBody = new iFOUND.Controls.ThemedPanel();
            this.tagStatus = new iFOUND.Controls.StatusTag();
            this.lblName = new iFOUND.Controls.ThemedLabel();
            this.lblPlaceDate = new iFOUND.Controls.ThemedLabel();
            this.btnMine = new iFOUND.Controls.ActionButton();
            this.pnlPhoto.SuspendLayout();
            this.pnlBody.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlPhoto
            //
            this.pnlPhoto.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlPhoto.BackRole = iFOUND.UI.ColorRole.Photo;
            this.pnlPhoto.Controls.Add(this.icoItem);
            this.pnlPhoto.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlPhoto.Location = new System.Drawing.Point(1, 1);
            this.pnlPhoto.Name = "pnlPhoto";
            this.pnlPhoto.Size = new System.Drawing.Size(295, 64);
            this.pnlPhoto.TabIndex = 0;
            this.pnlPhoto.Click += new System.EventHandler(this.card_Click);
            //
            // icoItem
            //
            this.icoItem.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.icoItem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.icoItem.Icon = iFOUND.UI.FaIcon.Umbrella;
            this.icoItem.IconSize = 24F;
            this.icoItem.Location = new System.Drawing.Point(127, 14);
            this.icoItem.Name = "icoItem";
            this.icoItem.Size = new System.Drawing.Size(40, 40);
            this.icoItem.TabIndex = 0;
            this.icoItem.Click += new System.EventHandler(this.card_Click);
            //
            // pnlBody
            //
            this.pnlBody.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlBody.Controls.Add(this.tagStatus);
            this.pnlBody.Controls.Add(this.lblName);
            this.pnlBody.Controls.Add(this.lblPlaceDate);
            this.pnlBody.Controls.Add(this.btnMine);
            this.pnlBody.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlBody.Location = new System.Drawing.Point(1, 65);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Size = new System.Drawing.Size(295, 137);
            this.pnlBody.TabIndex = 1;
            this.pnlBody.Click += new System.EventHandler(this.card_Click);
            //
            // tagStatus
            //
            this.tagStatus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.tagStatus.Location = new System.Drawing.Point(12, 12);
            this.tagStatus.Name = "tagStatus";
            this.tagStatus.TabIndex = 0;
            this.tagStatus.Click += new System.EventHandler(this.card_Click);
            //
            // lblName
            //
            this.lblName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblName.AutoEllipsis = true;
            this.lblName.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblName.Font = new System.Drawing.Font("Rubik SemiBold", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblName.Location = new System.Drawing.Point(12, 37);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(271, 20);
            this.lblName.TabIndex = 1;
            this.lblName.Text = "Black umbrella, wooden handle";
            this.lblName.Click += new System.EventHandler(this.card_Click);
            //
            // lblPlaceDate
            //
            this.lblPlaceDate.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPlaceDate.AutoEllipsis = true;
            this.lblPlaceDate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblPlaceDate.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblPlaceDate.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblPlaceDate.Location = new System.Drawing.Point(12, 62);
            this.lblPlaceDate.Name = "lblPlaceDate";
            this.lblPlaceDate.Size = new System.Drawing.Size(271, 18);
            this.lblPlaceDate.TabIndex = 2;
            this.lblPlaceDate.Text = "Canteen · Nov 28";
            this.lblPlaceDate.Click += new System.EventHandler(this.card_Click);
            //
            // btnMine
            //
            this.btnMine.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMine.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnMine.Kind = iFOUND.Controls.ButtonKind.Neutral;
            this.btnMine.Location = new System.Drawing.Point(12, 85);
            this.btnMine.Name = "btnMine";
            this.btnMine.Size = new System.Drawing.Size(271, 40);
            this.btnMine.TabIndex = 3;
            this.btnMine.Text = "This is mine";
            this.btnMine.Click += new System.EventHandler(this.card_Click);
            //
            // ItemCard
            //
            this.Controls.Add(this.pnlPhoto);
            this.Controls.Add(this.pnlBody);
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Font = new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.Margin = new System.Windows.Forms.Padding(0);
            this.Name = "ItemCard";
            this.Size = new System.Drawing.Size(297, 203);
            this.Click += new System.EventHandler(this.card_Click);
            this.pnlPhoto.ResumeLayout(false);
            this.pnlBody.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private iFOUND.Controls.ThemedPanel pnlPhoto;
        private iFOUND.Controls.IconBox icoItem;
        private iFOUND.Controls.ThemedPanel pnlBody;
        private iFOUND.Controls.StatusTag tagStatus;
        private iFOUND.Controls.ThemedLabel lblName;
        private iFOUND.Controls.ThemedLabel lblPlaceDate;
        private iFOUND.Controls.ActionButton btnMine;
    }
}
