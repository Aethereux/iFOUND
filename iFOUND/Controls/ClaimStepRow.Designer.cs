namespace iFOUND.Controls
{
    partial class ClaimStepRow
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
            this.pnlStep = new iFOUND.Controls.ThemedPanel();
            this.icoStep = new iFOUND.Controls.IconBox();
            this.lblTitle = new iFOUND.Controls.ThemedLabel();
            this.tagHere = new iFOUND.Controls.StatusTag();
            this.lblDetail = new iFOUND.Controls.ThemedLabel();
            this.pnlStep.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlStep
            //
            this.pnlStep.Controls.Add(this.icoStep);
            this.pnlStep.Controls.Add(this.lblTitle);
            this.pnlStep.Controls.Add(this.tagHere);
            this.pnlStep.Controls.Add(this.lblDetail);
            this.pnlStep.CornerRadius = 4;
            this.pnlStep.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlStep.Location = new System.Drawing.Point(0, 0);
            this.pnlStep.Name = "pnlStep";
            this.pnlStep.Size = new System.Drawing.Size(372, 38);
            this.pnlStep.TabIndex = 0;
            //
            // icoStep
            //
            this.icoStep.ForeRole = iFOUND.UI.ColorRole.OkText;
            this.icoStep.Icon = iFOUND.UI.FaIcon.CircleCheck;
            this.icoStep.IconSize = 18F;
            this.icoStep.Location = new System.Drawing.Point(10, 0);
            this.icoStep.Name = "icoStep";
            this.icoStep.Size = new System.Drawing.Size(20, 20);
            this.icoStep.TabIndex = 0;
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblTitle.Location = new System.Drawing.Point(40, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(119, 19);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "You sent the claim";
            //
            // tagHere
            //
            this.tagHere.CustomColors = iFOUND.Controls.TagStatus.InOffice;
            this.tagHere.Location = new System.Drawing.Point(196, 10);
            this.tagHere.Name = "tagHere";
            this.tagHere.Size = new System.Drawing.Size(89, 20);
            this.tagHere.Status = iFOUND.Controls.TagStatus.Custom;
            this.tagHere.TabIndex = 2;
            this.tagHere.Text = "You are here";
            this.tagHere.Visible = false;
            //
            // lblDetail
            //
            this.lblDetail.AutoSize = true;
            this.lblDetail.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblDetail.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblDetail.Location = new System.Drawing.Point(40, 20);
            this.lblDetail.MaximumSize = new System.Drawing.Size(320, 0);
            this.lblDetail.Name = "lblDetail";
            this.lblDetail.Size = new System.Drawing.Size(98, 18);
            this.lblDetail.TabIndex = 3;
            this.lblDetail.Text = "Nov 28, 3:42 PM";
            //
            // ClaimStepRow
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.pnlStep);
            this.Name = "ClaimStepRow";
            this.Size = new System.Drawing.Size(372, 38);
            this.pnlStep.ResumeLayout(false);
            this.pnlStep.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private iFOUND.Controls.ThemedPanel pnlStep;
        private iFOUND.Controls.IconBox icoStep;
        private iFOUND.Controls.ThemedLabel lblTitle;
        private iFOUND.Controls.StatusTag tagHere;
        private iFOUND.Controls.ThemedLabel lblDetail;
    }
}
