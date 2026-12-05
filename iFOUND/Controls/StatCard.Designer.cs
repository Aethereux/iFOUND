namespace iFOUND.Controls
{
    partial class StatCard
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
            this.pnlCard = new iFOUND.Controls.ThemedPanel();
            this.lblNumber = new iFOUND.Controls.ThemedLabel();
            this.tagStatus = new iFOUND.Controls.StatusTag();
            this.lblCaption = new iFOUND.Controls.ThemedLabel();
            this.pnlCard.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlCard
            //
            this.pnlCard.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlCard.Controls.Add(this.lblNumber);
            this.pnlCard.Controls.Add(this.tagStatus);
            this.pnlCard.Controls.Add(this.lblCaption);
            this.pnlCard.CornerRadius = 4;
            this.pnlCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCard.Location = new System.Drawing.Point(0, 0);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(296, 69);
            this.pnlCard.TabIndex = 0;
            this.pnlCard.Click += new System.EventHandler(this.child_Click);
            //
            // lblNumber
            //
            this.lblNumber.AutoSize = true;
            this.lblNumber.Font = new System.Drawing.Font("Rubik SemiBold", 28F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblNumber.Location = new System.Drawing.Point(15, 14);
            this.lblNumber.Name = "lblNumber";
            this.lblNumber.Size = new System.Drawing.Size(18, 34);
            this.lblNumber.TabIndex = 0;
            this.lblNumber.Text = "0";
            this.lblNumber.Click += new System.EventHandler(this.child_Click);
            //
            // tagStatus
            //
            this.tagStatus.Location = new System.Drawing.Point(67, 12);
            this.tagStatus.Name = "tagStatus";
            this.tagStatus.Size = new System.Drawing.Size(86, 21);
            this.tagStatus.TabIndex = 1;
            this.tagStatus.Text = "In the office";
            this.tagStatus.Click += new System.EventHandler(this.child_Click);
            //
            // lblCaption
            //
            this.lblCaption.AutoSize = true;
            this.lblCaption.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblCaption.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblCaption.Location = new System.Drawing.Point(67, 36);
            this.lblCaption.Name = "lblCaption";
            this.lblCaption.Size = new System.Drawing.Size(0, 18);
            this.lblCaption.TabIndex = 2;
            this.lblCaption.Click += new System.EventHandler(this.child_Click);
            //
            // StatCard
            //
            this.Controls.Add(this.pnlCard);
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Name = "StatCard";
            this.Size = new System.Drawing.Size(296, 69);
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private iFOUND.Controls.ThemedPanel pnlCard;
        private iFOUND.Controls.ThemedLabel lblNumber;
        private iFOUND.Controls.StatusTag tagStatus;
        private iFOUND.Controls.ThemedLabel lblCaption;
    }
}
