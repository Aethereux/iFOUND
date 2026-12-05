namespace iFOUND.Controls
{
    partial class TodayActivityRow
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
            this.lblTime = new iFOUND.Controls.ThemedLabel();
            this.iconAction = new iFOUND.Controls.IconBox();
            this.lblSentence = new iFOUND.Controls.ThemedLabel();
            this.lblDetails = new iFOUND.Controls.ThemedLabel();
            this.pnlDivider = new iFOUND.Controls.ThemedPanel();
            this.pnlRow.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlRow
            //
            this.pnlRow.Controls.Add(this.lblTime);
            this.pnlRow.Controls.Add(this.iconAction);
            this.pnlRow.Controls.Add(this.lblSentence);
            this.pnlRow.Controls.Add(this.lblDetails);
            this.pnlRow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRow.Location = new System.Drawing.Point(0, 0);
            this.pnlRow.Name = "pnlRow";
            this.pnlRow.Size = new System.Drawing.Size(602, 101);
            this.pnlRow.TabIndex = 0;
            //
            // lblTime
            //
            this.lblTime.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTime.Font = new System.Drawing.Font("Rubik Medium", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTime.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblTime.Location = new System.Drawing.Point(16, 41);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(68, 18);
            this.lblTime.TabIndex = 0;
            //
            // iconAction
            //
            this.iconAction.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.iconAction.BackRole = iFOUND.UI.ColorRole.Surface2;
            this.iconAction.Icon = iFOUND.UI.FaIcon.ClockRotateLeft;
            this.iconAction.IconSize = 13F;
            this.iconAction.Location = new System.Drawing.Point(96, 34);
            this.iconAction.Name = "iconAction";
            this.iconAction.Size = new System.Drawing.Size(32, 32);
            this.iconAction.TabIndex = 1;
            //
            // lblSentence
            //
            this.lblSentence.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSentence.AutoEllipsis = true;
            this.lblSentence.Location = new System.Drawing.Point(140, 31);
            this.lblSentence.Name = "lblSentence";
            this.lblSentence.Size = new System.Drawing.Size(446, 19);
            this.lblSentence.TabIndex = 2;
            //
            // lblDetails
            //
            this.lblDetails.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDetails.AutoEllipsis = true;
            this.lblDetails.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblDetails.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblDetails.Location = new System.Drawing.Point(140, 53);
            this.lblDetails.Name = "lblDetails";
            this.lblDetails.Size = new System.Drawing.Size(446, 18);
            this.lblDetails.TabIndex = 3;
            //
            // pnlDivider
            //
            this.pnlDivider.BackRole = iFOUND.UI.ColorRole.Line;
            this.pnlDivider.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlDivider.Location = new System.Drawing.Point(0, 101);
            this.pnlDivider.Name = "pnlDivider";
            this.pnlDivider.Size = new System.Drawing.Size(602, 1);
            this.pnlDivider.TabIndex = 1;
            //
            // TodayActivityRow
            //
            this.Controls.Add(this.pnlRow);
            this.Controls.Add(this.pnlDivider);
            this.Name = "TodayActivityRow";
            this.Size = new System.Drawing.Size(602, 102);
            this.pnlRow.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private iFOUND.Controls.ThemedPanel pnlRow;
        private iFOUND.Controls.ThemedLabel lblTime;
        private iFOUND.Controls.IconBox iconAction;
        private iFOUND.Controls.ThemedLabel lblSentence;
        private iFOUND.Controls.ThemedLabel lblDetails;
        private iFOUND.Controls.ThemedPanel pnlDivider;
    }
}
