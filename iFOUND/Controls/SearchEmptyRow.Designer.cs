namespace iFOUND.Controls
{
    partial class SearchEmptyRow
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
            this.lblTitle = new iFOUND.Controls.ThemedLabel();
            this.lblMessage = new iFOUND.Controls.ThemedLabel();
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
            this.pnlRow.Controls.Add(this.lblTitle);
            this.pnlRow.Controls.Add(this.lblMessage);
            this.pnlRow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRow.Location = new System.Drawing.Point(0, 1);
            this.pnlRow.Name = "pnlRow";
            this.pnlRow.Size = new System.Drawing.Size(602, 67);
            this.pnlRow.TabIndex = 0;
            //
            // iconTile
            //
            this.iconTile.BackRole = iFOUND.UI.ColorRole.Surface2;
            this.iconTile.Icon = iFOUND.UI.FaIcon.User;
            this.iconTile.IconRegular = true;
            this.iconTile.IconSize = 15F;
            this.iconTile.Location = new System.Drawing.Point(16, 14);
            this.iconTile.Name = "iconTile";
            this.iconTile.Size = new System.Drawing.Size(36, 36);
            this.iconTile.TabIndex = 0;
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblTitle.Location = new System.Drawing.Point(64, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(0, 19);
            this.lblTitle.TabIndex = 1;
            //
            // lblMessage
            //
            this.lblMessage.AutoSize = true;
            this.lblMessage.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblMessage.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblMessage.Location = new System.Drawing.Point(64, 35);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(0, 18);
            this.lblMessage.TabIndex = 2;
            //
            // SearchEmptyRow
            //
            this.Controls.Add(this.pnlRow);
            this.Controls.Add(this.pnlTopLine);
            this.Name = "SearchEmptyRow";
            this.Size = new System.Drawing.Size(602, 68);
            this.pnlRow.ResumeLayout(false);
            this.pnlRow.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private iFOUND.Controls.ThemedPanel pnlTopLine;
        private iFOUND.Controls.ThemedPanel pnlRow;
        private iFOUND.Controls.IconBox iconTile;
        private iFOUND.Controls.ThemedLabel lblTitle;
        private iFOUND.Controls.ThemedLabel lblMessage;
    }
}
