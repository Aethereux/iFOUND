namespace iFOUND.Controls
{
    partial class LoginToast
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
            this.components = new System.ComponentModel.Container();
            this.pnlCard = new iFOUND.Controls.ThemedPanel();
            this.iconCheck = new iFOUND.Controls.IconBox();
            this.lblTitle = new iFOUND.Controls.ThemedLabel();
            this.lblMessage = new iFOUND.Controls.ThemedLabel();
            this.tmrClose = new System.Windows.Forms.Timer(this.components);
            this.pnlCard.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlCard
            //
            this.pnlCard.BorderRole = iFOUND.UI.ColorRole.Ok;
            this.pnlCard.BorderWidth = 1.5F;
            this.pnlCard.Controls.Add(this.iconCheck);
            this.pnlCard.Controls.Add(this.lblTitle);
            this.pnlCard.Controls.Add(this.lblMessage);
            this.pnlCard.CornerRadius = 8;
            this.pnlCard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCard.Location = new System.Drawing.Point(0, 0);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(360, 72);
            this.pnlCard.TabIndex = 0;
            //
            // iconCheck
            //
            this.iconCheck.BackRole = iFOUND.UI.ColorRole.OkBg;
            this.iconCheck.CornerRadius = 6;
            this.iconCheck.ForeRole = iFOUND.UI.ColorRole.OkText;
            this.iconCheck.Icon = iFOUND.UI.FaIcon.CircleCheck;
            this.iconCheck.IconSize = 18F;
            this.iconCheck.Location = new System.Drawing.Point(16, 16);
            this.iconCheck.Name = "iconCheck";
            this.iconCheck.Size = new System.Drawing.Size(40, 40);
            this.iconCheck.TabIndex = 0;
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Rubik Medium", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTitle.Location = new System.Drawing.Point(68, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(165, 20);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Logged in successfully";
            //
            // lblMessage
            //
            this.lblMessage.AutoEllipsis = true;
            this.lblMessage.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblMessage.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblMessage.Location = new System.Drawing.Point(68, 37);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(276, 20);
            this.lblMessage.TabIndex = 2;
            //
            // tmrClose
            //
            this.tmrClose.Interval = 3500;
            this.tmrClose.Tick += new System.EventHandler(this.tmrClose_Tick);
            //
            // LoginToast
            //
            this.Controls.Add(this.pnlCard);
            this.Name = "LoginToast";
            this.Size = new System.Drawing.Size(360, 72);
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private iFOUND.Controls.ThemedPanel pnlCard;
        private iFOUND.Controls.IconBox iconCheck;
        private iFOUND.Controls.ThemedLabel lblTitle;
        private iFOUND.Controls.ThemedLabel lblMessage;
        private System.Windows.Forms.Timer tmrClose;
    }
}
