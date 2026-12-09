namespace iFOUND.Controls
{
    partial class DeskActivityCell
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
            this.pnlCell = new iFOUND.Controls.ThemedPanel();
            this.pnlDivider = new iFOUND.Controls.ThemedPanel();
            this.lblTime = new iFOUND.Controls.ThemedLabel();
            this.lblText = new iFOUND.Controls.MarkupLabel();
            this.pnlCell.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlCell
            //
            this.pnlCell.Controls.Add(this.pnlDivider);
            this.pnlCell.Controls.Add(this.lblTime);
            this.pnlCell.Controls.Add(this.lblText);
            this.pnlCell.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCell.Location = new System.Drawing.Point(0, 0);
            this.pnlCell.Name = "pnlCell";
            this.pnlCell.Size = new System.Drawing.Size(288, 56);
            this.pnlCell.TabIndex = 0;
            //
            // pnlDivider
            //
            this.pnlDivider.BackRole = iFOUND.UI.ColorRole.Line;
            this.pnlDivider.Location = new System.Drawing.Point(0, 0);
            this.pnlDivider.Name = "pnlDivider";
            this.pnlDivider.Size = new System.Drawing.Size(1, 56);
            this.pnlDivider.TabIndex = 0;
            //
            // lblTime
            //
            this.lblTime.AutoSize = true;
            this.lblTime.Font = new System.Drawing.Font("Rubik SemiBold", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTime.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblTime.Location = new System.Drawing.Point(13, 1);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(50, 16);
            this.lblTime.TabIndex = 1;
            this.lblTime.Text = "1:30 PM";
            //
            // lblText
            //
            this.lblText.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblText.Font =new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblText.LineSpacing = -2;
            this.lblText.Location = new System.Drawing.Point(13, 17);
            this.lblText.Name = "lblText";
            this.lblText.Size = new System.Drawing.Size(275, 37);
            this.lblText.TabIndex = 2;
            this.lblText.Text = "You logged Silver house keys (LF-0143) into Drawer D-03";
            //
            // DeskActivityCell
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.pnlCell);
            this.Name = "DeskActivityCell";
            this.Size = new System.Drawing.Size(288, 56);
            this.pnlCell.ResumeLayout(false);
            this.pnlCell.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private iFOUND.Controls.ThemedPanel pnlCell;
        private iFOUND.Controls.ThemedPanel pnlDivider;
        private iFOUND.Controls.ThemedLabel lblTime;
        private iFOUND.Controls.MarkupLabel lblText;
    }
}
