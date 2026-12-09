namespace iFOUND.Controls
{
    partial class ItemHistoryRow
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
            this.lblWhen = new iFOUND.Controls.ThemedLabel();
            this.lblWhat = new iFOUND.Controls.ThemedLabel();
            this.SuspendLayout();
            //
            // lblWhen
            //
            this.lblWhen.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblWhen.Location = new System.Drawing.Point(0, 0);
            this.lblWhen.Name = "lblWhen";
            this.lblWhen.Size = new System.Drawing.Size(128, 19);
            this.lblWhen.TabIndex = 0;
            this.lblWhen.Text = "Nov 23, 9:30 AM";
            //
            // lblWhat
            //
            this.lblWhat.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblWhat.AutoEllipsis = true;
            this.lblWhat.Location = new System.Drawing.Point(140, 0);
            this.lblWhat.Name = "lblWhat";
            this.lblWhat.Size = new System.Drawing.Size(648, 19);
            this.lblWhat.TabIndex = 1;
            this.lblWhat.Text = "Found by Juan Dela Cruz at the Library, 2nd floor";
            //
            // ItemHistoryRow
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.lblWhat);
            this.Controls.Add(this.lblWhen);
            this.Font = new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.Name = "ItemHistoryRow";
            this.Size = new System.Drawing.Size(788, 19);
            this.ResumeLayout(false);

        }

        #endregion

        private iFOUND.Controls.ThemedLabel lblWhen;
        private iFOUND.Controls.ThemedLabel lblWhat;
    }
}
