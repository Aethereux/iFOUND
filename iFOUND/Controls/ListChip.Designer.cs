namespace iFOUND.Controls
{
    partial class ListChip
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
            this.lblText = new iFOUND.Controls.ThemedLabel();
            this.btnRemove = new iFOUND.Controls.ActionButton();
            this.SuspendLayout();
            //
            // lblText
            //
            this.lblText.AutoSize = true;
            this.lblText.Font = new System.Drawing.Font("Rubik Medium", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblText.Location = new System.Drawing.Point(11, 8);
            this.lblText.Name = "lblText";
            this.lblText.Size = new System.Drawing.Size(70, 16);
            this.lblText.TabIndex = 0;
            this.lblText.Text = "Electronics";
            //
            // btnRemove
            //
            this.btnRemove.Icon = iFOUND.UI.FaIcon.Xmark;
            this.btnRemove.IconSize = 13F;
            this.btnRemove.Kind = iFOUND.Controls.ButtonKind.Ghost;
            this.btnRemove.Location = new System.Drawing.Point(81, 2);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(17, 28);
            this.btnRemove.TabIndex = 1;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            //
            // ListChip
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.lblText);
            this.Font = new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.Name = "ListChip";
            this.Size = new System.Drawing.Size(106, 32);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private iFOUND.Controls.ThemedLabel lblText;
        private iFOUND.Controls.ActionButton btnRemove;
    }
}
