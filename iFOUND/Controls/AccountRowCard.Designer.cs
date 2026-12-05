namespace iFOUND.Controls
{
    partial class AccountRowCard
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
            this.lblAvatar = new iFOUND.Controls.ThemedLabel();
            this.lblName = new iFOUND.Controls.ThemedLabel();
            this.lblSub = new iFOUND.Controls.ThemedLabel();
            this.lblTag = new iFOUND.Controls.ThemedLabel();
            this.SuspendLayout();
            //
            // lblAvatar
            //
            this.lblAvatar.BackRole = iFOUND.UI.ColorRole.Photo;
            this.lblAvatar.CornerRadius = 4;
            this.lblAvatar.Font = new System.Drawing.Font("Rubik SemiBold", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblAvatar.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblAvatar.Location = new System.Drawing.Point(16, 10);
            this.lblAvatar.Name = "lblAvatar";
            this.lblAvatar.Size = new System.Drawing.Size(38, 38);
            this.lblAvatar.TabIndex = 0;
            this.lblAvatar.Text = "AL";
            this.lblAvatar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblAvatar.Click += new System.EventHandler(this.lblPart_Click);
            //
            // lblName
            //
            this.lblName.AutoEllipsis = true;
            this.lblName.Font = new System.Drawing.Font("Nunito Sans", 14.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblName.Location = new System.Drawing.Point(66, 9);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(231, 20);
            this.lblName.TabIndex = 1;
            this.lblName.Text = "Ana Lopez";
            this.lblName.Click += new System.EventHandler(this.lblPart_Click);
            //
            // lblSub
            //
            this.lblSub.AutoEllipsis = true;
            this.lblSub.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblSub.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblSub.Location = new System.Drawing.Point(66, 30);
            this.lblSub.Name = "lblSub";
            this.lblSub.Size = new System.Drawing.Size(231, 18);
            this.lblSub.TabIndex = 2;
            this.lblSub.Text = "02000187654 · BS Accountancy";
            this.lblSub.Click += new System.EventHandler(this.lblPart_Click);
            //
            // lblTag
            //
            this.lblTag.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTag.BorderRole = iFOUND.UI.ColorRole.Line;
            this.lblTag.CornerRadius = 4;
            this.lblTag.Font = new System.Drawing.Font("Rubik SemiBold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTag.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblTag.Location = new System.Drawing.Point(310, 19);
            this.lblTag.Name = "lblTag";
            this.lblTag.Size = new System.Drawing.Size(63, 20);
            this.lblTag.TabIndex = 3;
            this.lblTag.Text = "Student";
            this.lblTag.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTag.Click += new System.EventHandler(this.lblPart_Click);
            //
            // AccountRowCard
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.lblTag);
            this.Controls.Add(this.lblSub);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lblAvatar);
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Font = new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.Name = "AccountRowCard";
            this.Size = new System.Drawing.Size(389, 59);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private iFOUND.Controls.ThemedLabel lblAvatar;
        private iFOUND.Controls.ThemedLabel lblName;
        private iFOUND.Controls.ThemedLabel lblSub;
        private iFOUND.Controls.ThemedLabel lblTag;
    }
}
