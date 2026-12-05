namespace iFOUND.Controls
{
    partial class SearchResultRow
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
            this.pnlTopLine = new iFOUND.Controls.ThemedPanel();
            this.pnlRow = new iFOUND.Controls.ThemedPanel();
            this.iconTile = new iFOUND.Controls.IconBox();
            this.lblInitials = new iFOUND.Controls.ThemedLabel();
            this.lblNumber = new iFOUND.Controls.ThemedLabel();
            this.lblTitle = new iFOUND.Controls.ThemedLabel();
            this.lblBefore = new iFOUND.Controls.ThemedLabel();
            this.lblMatch = new iFOUND.Controls.ThemedLabel();
            this.lblAfter = new iFOUND.Controls.ThemedLabel();
            this.tagStatus = new iFOUND.Controls.StatusTag();
            this.iconArrow = new iFOUND.Controls.IconBox();
            this.pnlRow.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlTopLine
            //
            this.pnlTopLine.BackRole = iFOUND.UI.ColorRole.Line;
            this.pnlTopLine.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopLine.Location = new System.Drawing.Point(0, 0);
            this.pnlTopLine.Name = "pnlTopLine";
            this.pnlTopLine.Size = new System.Drawing.Size(602, 1);
            this.pnlTopLine.TabIndex = 1;
            //
            // pnlRow
            //
            this.pnlRow.Controls.Add(this.iconTile);
            this.pnlRow.Controls.Add(this.lblInitials);
            this.pnlRow.Controls.Add(this.lblNumber);
            this.pnlRow.Controls.Add(this.lblTitle);
            this.pnlRow.Controls.Add(this.lblBefore);
            this.pnlRow.Controls.Add(this.lblMatch);
            this.pnlRow.Controls.Add(this.lblAfter);
            this.pnlRow.Controls.Add(this.tagStatus);
            this.pnlRow.Controls.Add(this.iconArrow);
            this.pnlRow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRow.Location = new System.Drawing.Point(0, 1);
            this.pnlRow.Name = "pnlRow";
            this.pnlRow.Size = new System.Drawing.Size(602, 61);
            this.pnlRow.TabIndex = 0;
            this.pnlRow.Click += new System.EventHandler(this.child_Click);
            //
            // iconTile
            //
            this.iconTile.BackRole = iFOUND.UI.ColorRole.Surface2;
            this.iconTile.Icon = iFOUND.UI.FaIcon.Box;
            this.iconTile.IconSize = 15F;
            this.iconTile.Location = new System.Drawing.Point(16, 12);
            this.iconTile.Name = "iconTile";
            this.iconTile.Size = new System.Drawing.Size(36, 36);
            this.iconTile.TabIndex = 0;
            this.iconTile.Click += new System.EventHandler(this.child_Click);
            //
            // lblInitials
            //
            this.lblInitials.BackRole = iFOUND.UI.ColorRole.Surface2;
            this.lblInitials.BorderRole = iFOUND.UI.ColorRole.Line;
            this.lblInitials.CornerRadius = 4;
            this.lblInitials.Font = new System.Drawing.Font("Rubik SemiBold", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblInitials.Location = new System.Drawing.Point(16, 12);
            this.lblInitials.Name = "lblInitials";
            this.lblInitials.Size = new System.Drawing.Size(36, 36);
            this.lblInitials.TabIndex = 1;
            this.lblInitials.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblInitials.Visible = false;
            this.lblInitials.Click += new System.EventHandler(this.child_Click);
            //
            // lblNumber
            //
            this.lblNumber.AutoSize = true;
            this.lblNumber.Font = new System.Drawing.Font("Rubik SemiBold", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblNumber.Location = new System.Drawing.Point(64, 11);
            this.lblNumber.Name = "lblNumber";
            this.lblNumber.Size = new System.Drawing.Size(0, 17);
            this.lblNumber.TabIndex = 2;
            this.lblNumber.Click += new System.EventHandler(this.child_Click);
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(64, 11);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(0, 19);
            this.lblTitle.TabIndex = 3;
            this.lblTitle.Click += new System.EventHandler(this.child_Click);
            //
            // lblBefore
            //
            this.lblBefore.AutoSize = true;
            this.lblBefore.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblBefore.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblBefore.Location = new System.Drawing.Point(64, 32);
            this.lblBefore.Name = "lblBefore";
            this.lblBefore.Size = new System.Drawing.Size(0, 18);
            this.lblBefore.TabIndex = 4;
            this.lblBefore.Click += new System.EventHandler(this.child_Click);
            //
            // lblMatch
            //
            this.lblMatch.AutoSize = true;
            this.lblMatch.BackRole = iFOUND.UI.ColorRole.OfficeBg;
            this.lblMatch.CornerRadius = 2;
            this.lblMatch.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblMatch.ForeRole = iFOUND.UI.ColorRole.OfficeInk;
            this.lblMatch.Location = new System.Drawing.Point(64, 32);
            this.lblMatch.Name = "lblMatch";
            this.lblMatch.Padding = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.lblMatch.Size = new System.Drawing.Size(6, 18);
            this.lblMatch.TabIndex = 5;
            this.lblMatch.Visible = false;
            this.lblMatch.Click += new System.EventHandler(this.child_Click);
            //
            // lblAfter
            //
            this.lblAfter.AutoSize = true;
            this.lblAfter.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblAfter.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblAfter.Location = new System.Drawing.Point(64, 32);
            this.lblAfter.Name = "lblAfter";
            this.lblAfter.Size = new System.Drawing.Size(0, 18);
            this.lblAfter.TabIndex = 6;
            this.lblAfter.Click += new System.EventHandler(this.child_Click);
            //
            // tagStatus
            //
            this.tagStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.tagStatus.Location = new System.Drawing.Point(475, 20);
            this.tagStatus.Name = "tagStatus";
            this.tagStatus.Size = new System.Drawing.Size(86, 21);
            this.tagStatus.TabIndex = 7;
            this.tagStatus.Text = "In the office";
            this.tagStatus.Click += new System.EventHandler(this.child_Click);
            //
            // iconArrow
            //
            this.iconArrow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.iconArrow.Icon = iFOUND.UI.FaIcon.ArrowRight;
            this.iconArrow.IconSize = 14F;
            this.iconArrow.Location = new System.Drawing.Point(573, 23);
            this.iconArrow.Name = "iconArrow";
            this.iconArrow.Size = new System.Drawing.Size(14, 15);
            this.iconArrow.TabIndex = 8;
            this.iconArrow.Click += new System.EventHandler(this.child_Click);
            //
            // SearchResultRow
            //
            this.Controls.Add(this.pnlRow);
            this.Controls.Add(this.pnlTopLine);
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Name = "SearchResultRow";
            this.Size = new System.Drawing.Size(602, 62);
            this.pnlRow.ResumeLayout(false);
            this.pnlRow.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private iFOUND.Controls.ThemedPanel pnlTopLine;
        private iFOUND.Controls.ThemedPanel pnlRow;
        private iFOUND.Controls.IconBox iconTile;
        private iFOUND.Controls.ThemedLabel lblInitials;
        private iFOUND.Controls.ThemedLabel lblNumber;
        private iFOUND.Controls.ThemedLabel lblTitle;
        private iFOUND.Controls.ThemedLabel lblBefore;
        private iFOUND.Controls.ThemedLabel lblMatch;
        private iFOUND.Controls.ThemedLabel lblAfter;
        private iFOUND.Controls.StatusTag tagStatus;
        private iFOUND.Controls.IconBox iconArrow;
    }
}
