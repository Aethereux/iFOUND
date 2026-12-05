namespace iFOUND.Controls
{
    partial class ReportRowCard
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
            this.icoItem = new iFOUND.Controls.IconBox();
            this.lblItem = new iFOUND.Controls.ThemedLabel();
            this.lblMeta = new iFOUND.Controls.ThemedLabel();
            this.tagStatus = new iFOUND.Controls.StatusTag();
            this.lblNote = new iFOUND.Controls.ThemedLabel();
            this.pnlCard.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlCard
            //
            this.pnlCard.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlCard.Controls.Add(this.icoItem);
            this.pnlCard.Controls.Add(this.lblItem);
            this.pnlCard.Controls.Add(this.lblMeta);
            this.pnlCard.Controls.Add(this.tagStatus);
            this.pnlCard.Controls.Add(this.lblNote);
            this.pnlCard.CornerRadius = 4;
            this.pnlCard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCard.Location = new System.Drawing.Point(0, 0);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(327, 112);
            this.pnlCard.TabIndex = 0;
            this.pnlCard.Click += new System.EventHandler(this.Part_Click);
            //
            // icoItem
            //
            this.icoItem.BackRole = iFOUND.UI.ColorRole.Photo;
            this.icoItem.Icon = iFOUND.UI.FaIcon.Umbrella;
            this.icoItem.Location = new System.Drawing.Point(13, 13);
            this.icoItem.Name = "icoItem";
            this.icoItem.Size = new System.Drawing.Size(40, 40);
            this.icoItem.TabIndex = 0;
            this.icoItem.Click += new System.EventHandler(this.Part_Click);
            //
            // lblItem
            //
            this.lblItem.AutoSize = true;
            this.lblItem.Font = new System.Drawing.Font("Rubik SemiBold", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblItem.Location = new System.Drawing.Point(65, 12);
            this.lblItem.Name = "lblItem";
            this.lblItem.Size = new System.Drawing.Size(210, 18);
            this.lblItem.TabIndex = 1;
            this.lblItem.Text = "Black umbrella, wooden handle";
            this.lblItem.Click += new System.EventHandler(this.Part_Click);
            //
            // lblMeta
            //
            this.lblMeta.AutoSize = true;
            this.lblMeta.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblMeta.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblMeta.Location = new System.Drawing.Point(65, 35);
            this.lblMeta.Name = "lblMeta";
            this.lblMeta.Size = new System.Drawing.Size(138, 18);
            this.lblMeta.TabIndex = 2;
            this.lblMeta.Text = "I lost · Canteen · Nov 28";
            this.lblMeta.Click += new System.EventHandler(this.Part_Click);
            //
            // tagStatus
            //
            this.tagStatus.CustomColors = iFOUND.Controls.TagStatus.PossibleMatch;
            this.tagStatus.Location = new System.Drawing.Point(65, 57);
            this.tagStatus.Name = "tagStatus";
            this.tagStatus.Size = new System.Drawing.Size(106, 20);
            this.tagStatus.Status = iFOUND.Controls.TagStatus.Custom;
            this.tagStatus.TabIndex = 3;
            this.tagStatus.Text = "Possible match";
            this.tagStatus.Click += new System.EventHandler(this.Part_Click);
            //
            // lblNote
            //
            this.lblNote.AutoSize = true;
            this.lblNote.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblNote.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblNote.Location = new System.Drawing.Point(65, 81);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(220, 18);
            this.lblNote.TabIndex = 4;
            this.lblNote.Text = "An umbrella like yours was turned in.";
            this.lblNote.Click += new System.EventHandler(this.Part_Click);
            //
            // ReportRowCard
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.pnlCard);
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Name = "ReportRowCard";
            this.Size = new System.Drawing.Size(327, 112);
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private iFOUND.Controls.ThemedPanel pnlCard;
        private iFOUND.Controls.IconBox icoItem;
        private iFOUND.Controls.ThemedLabel lblItem;
        private iFOUND.Controls.ThemedLabel lblMeta;
        private iFOUND.Controls.StatusTag tagStatus;
        private iFOUND.Controls.ThemedLabel lblNote;
    }
}
