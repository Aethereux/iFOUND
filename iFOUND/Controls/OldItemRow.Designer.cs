namespace iFOUND.Controls
{
    partial class OldItemRow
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
            this.lblDetails = new iFOUND.Controls.ThemedLabel();
            this.iconClock = new iFOUND.Controls.IconBox();
            this.lblDays = new iFOUND.Controls.ThemedLabel();
            this.btnArchive = new iFOUND.Controls.ActionButton();
            this.pnlDivider = new iFOUND.Controls.ThemedPanel();
            this.pnlRow.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlRow
            //
            this.pnlRow.Controls.Add(this.lblName);
            this.pnlRow.Controls.Add(this.lblDetails);
            this.pnlRow.Controls.Add(this.iconClock);
            this.pnlRow.Controls.Add(this.lblDays);
            this.pnlRow.Controls.Add(this.btnArchive);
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
            this.lblName.Size = new System.Drawing.Size(0, 19);
            this.lblName.TabIndex = 0;
            //
            // lblDetails
            //
            this.lblDetails.AutoSize = true;
            this.lblDetails.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblDetails.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblDetails.Location = new System.Drawing.Point(16, 31);
            this.lblDetails.Name = "lblDetails";
            this.lblDetails.Size = new System.Drawing.Size(0, 18);
            this.lblDetails.TabIndex = 1;
            //
            // iconClock
            //
            this.iconClock.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.iconClock.Icon = iFOUND.UI.FaIcon.Clock;
            this.iconClock.IconRegular = true;
            this.iconClock.IconSize = 13F;
            this.iconClock.Location = new System.Drawing.Point(361, 22);
            this.iconClock.Name = "iconClock";
            this.iconClock.Size = new System.Drawing.Size(13, 18);
            this.iconClock.TabIndex = 2;
            //
            // lblDays
            //
            this.lblDays.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDays.AutoSize = true;
            this.lblDays.Font = new System.Drawing.Font("Rubik SemiBold", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblDays.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblDays.Location = new System.Drawing.Point(379, 23);
            this.lblDays.Name = "lblDays";
            this.lblDays.Size = new System.Drawing.Size(51, 16);
            this.lblDays.TabIndex = 3;
            this.lblDays.Text = "0 days";
            //
            // btnArchive
            //
            this.btnArchive.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnArchive.Font = new System.Drawing.Font("Rubik Medium", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnArchive.Icon = iFOUND.UI.FaIcon.BoxArchive;
            this.btnArchive.IconGap = 7;
            this.btnArchive.IconSize = 13F;
            this.btnArchive.Kind = iFOUND.Controls.ButtonKind.Neutral;
            this.btnArchive.Location = new System.Drawing.Point(442, 13);
            this.btnArchive.Name = "btnArchive";
            this.btnArchive.Size = new System.Drawing.Size(144, 36);
            this.btnArchive.TabIndex = 4;
            this.btnArchive.Text = "Move to archive";
            this.btnArchive.Click += new System.EventHandler(this.btnArchive_Click);
            //
            // pnlDivider
            //
            this.pnlDivider.BackRole = iFOUND.UI.ColorRole.Line;
            this.pnlDivider.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlDivider.Location = new System.Drawing.Point(0, 63);
            this.pnlDivider.Name = "pnlDivider";
            this.pnlDivider.Size = new System.Drawing.Size(602, 1);
            this.pnlDivider.TabIndex = 1;
            //
            // OldItemRow
            //
            this.Controls.Add(this.pnlRow);
            this.Controls.Add(this.pnlDivider);
            this.Name = "OldItemRow";
            this.Size = new System.Drawing.Size(602, 64);
            this.pnlRow.ResumeLayout(false);
            this.pnlRow.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private iFOUND.Controls.ThemedPanel pnlRow;
        private iFOUND.Controls.ThemedLabel lblName;
        private iFOUND.Controls.ThemedLabel lblDetails;
        private iFOUND.Controls.IconBox iconClock;
        private iFOUND.Controls.ThemedLabel lblDays;
        private iFOUND.Controls.ActionButton btnArchive;
        private iFOUND.Controls.ThemedPanel pnlDivider;
    }
}
