namespace iFOUND.Controls
{
    partial class ClaimRowCard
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
            this.lblItem = new iFOUND.Controls.ThemedLabel();
            this.tagStatus = new iFOUND.Controls.StatusTag();
            this.lblNote = new iFOUND.Controls.ThemedLabel();
            this.pnlCard.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlCard
            //
            this.pnlCard.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlCard.BorderSides = iFOUND.Controls.BorderSides.Bottom;
            this.pnlCard.Controls.Add(this.lblItem);
            this.pnlCard.Controls.Add(this.tagStatus);
            this.pnlCard.Controls.Add(this.lblNote);
            this.pnlCard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCard.Location = new System.Drawing.Point(0, 0);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(339, 67);
            this.pnlCard.TabIndex = 0;
            this.pnlCard.Click += new System.EventHandler(this.Part_Click);
            //
            // lblItem
            //
            this.lblItem.AutoSize = true;
            this.lblItem.Font = new System.Drawing.Font("Rubik SemiBold", 14.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblItem.Location = new System.Drawing.Point(16, 11);
            this.lblItem.Name = "lblItem";
            this.lblItem.Size = new System.Drawing.Size(137, 18);
            this.lblItem.TabIndex = 0;
            this.lblItem.Text = "Casio fx-991ES Plus";
            this.lblItem.Click += new System.EventHandler(this.Part_Click);
            //
            // tagStatus
            //
            this.tagStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.tagStatus.Location = new System.Drawing.Point(209, 12);
            this.tagStatus.Name = "tagStatus";
            this.tagStatus.Size = new System.Drawing.Size(114, 20);
            this.tagStatus.Status = iFOUND.Controls.TagStatus.ReadyPickup;
            this.tagStatus.TabIndex = 1;
            this.tagStatus.Text = "Ready for pickup";
            this.tagStatus.Click += new System.EventHandler(this.Part_Click);
            //
            // lblNote
            //
            this.lblNote.AutoSize = true;
            this.lblNote.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblNote.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblNote.Location = new System.Drawing.Point(16, 36);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(255, 18);
            this.lblNote.TabIndex = 2;
            this.lblNote.Text = "Approved Dec 2 · pick up by Dec 9, 5:00 PM";
            this.lblNote.Click += new System.EventHandler(this.Part_Click);
            //
            // ClaimRowCard
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.pnlCard);
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Name = "ClaimRowCard";
            this.Size = new System.Drawing.Size(339, 67);
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private iFOUND.Controls.ThemedPanel pnlCard;
        private iFOUND.Controls.ThemedLabel lblItem;
        private iFOUND.Controls.StatusTag tagStatus;
        private iFOUND.Controls.ThemedLabel lblNote;
    }
}
