namespace iFOUND
{
    partial class DatabaseErrorForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlTitleBar = new iFOUND.Controls.ThemedPanel();
            this.logoMark = new iFOUND.Controls.LogoMark();
            this.lblWindowTitle = new iFOUND.Controls.ThemedLabel();
            this.btnCloseX = new iFOUND.Controls.ActionButton();
            this.icoError = new iFOUND.Controls.IconBox();
            this.lblHeading = new iFOUND.Controls.ThemedLabel();
            this.lblLine1 = new iFOUND.Controls.ThemedLabel();
            this.lblLine2a = new iFOUND.Controls.ThemedLabel();
            this.lblCodeSetup = new iFOUND.Controls.ThemedLabel();
            this.lblLine2b = new iFOUND.Controls.ThemedLabel();
            this.lblCodeDatabase = new iFOUND.Controls.ThemedLabel();
            this.lblLine3a = new iFOUND.Controls.ThemedLabel();
            this.lblCodeExe = new iFOUND.Controls.ThemedLabel();
            this.lblLine3b = new iFOUND.Controls.ThemedLabel();
            this.pnlFooter = new iFOUND.Controls.ThemedPanel();
            this.btnClose = new iFOUND.Controls.ActionButton();
            this.btnTryAgain = new iFOUND.Controls.ActionButton();
            this.pnlTitleBar.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlTitleBar
            //
            this.pnlTitleBar.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlTitleBar.BorderSides = iFOUND.Controls.BorderSides.Bottom;
            this.pnlTitleBar.Controls.Add(this.logoMark);
            this.pnlTitleBar.Controls.Add(this.lblWindowTitle);
            this.pnlTitleBar.Controls.Add(this.btnCloseX);
            this.pnlTitleBar.Location = new System.Drawing.Point(1, 1);
            this.pnlTitleBar.Name = "pnlTitleBar";
            this.pnlTitleBar.Size = new System.Drawing.Size(480, 35);
            this.pnlTitleBar.TabIndex = 0;
            this.pnlTitleBar.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pnlTitleBar_MouseDown);
            this.pnlTitleBar.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pnlTitleBar_MouseMove);
            //
            // logoMark
            //
            this.logoMark.Location = new System.Drawing.Point(12, 9);
            this.logoMark.LogoStyle = iFOUND.Controls.LogoStyle.Tile;
            this.logoMark.Name = "logoMark";
            this.logoMark.Size = new System.Drawing.Size(16, 16);
            this.logoMark.TabIndex = 0;
            //
            // lblWindowTitle
            //
            this.lblWindowTitle.AutoSize = true;
            this.lblWindowTitle.Font = new System.Drawing.Font("Rubik Medium", 12.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblWindowTitle.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblWindowTitle.Location = new System.Drawing.Point(36, 8);
            this.lblWindowTitle.Name = "lblWindowTitle";
            this.lblWindowTitle.Size = new System.Drawing.Size(45, 19);
            this.lblWindowTitle.TabIndex = 1;
            this.lblWindowTitle.Text = "iFOUND";
            this.lblWindowTitle.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pnlTitleBar_MouseDown);
            this.lblWindowTitle.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pnlTitleBar_MouseMove);
            //
            // btnCloseX
            //
            this.btnCloseX.CornerRadius = 0;
            this.btnCloseX.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCloseX.Icon = iFOUND.UI.FaIcon.Xmark;
            this.btnCloseX.Kind = iFOUND.Controls.ButtonKind.Ghost;
            this.btnCloseX.Location = new System.Drawing.Point(436, 3);
            this.btnCloseX.Name = "btnCloseX";
            this.btnCloseX.Size = new System.Drawing.Size(44, 31);
            this.btnCloseX.TabIndex = 2;
            this.btnCloseX.TabStop = false;
            //
            // icoError
            //
            this.icoError.ForeRole = iFOUND.UI.ColorRole.Bad;
            this.icoError.Icon = iFOUND.UI.FaIcon.CircleXmark;
            this.icoError.IconSize = 28F;
            this.icoError.Location = new System.Drawing.Point(19, 52);
            this.icoError.Name = "icoError";
            this.icoError.Size = new System.Drawing.Size(28, 28);
            this.icoError.TabIndex = 1;
            //
            // lblHeading
            //
            this.lblHeading.AutoSize = true;
            this.lblHeading.Font = new System.Drawing.Font("Rubik SemiBold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblHeading.Location = new System.Drawing.Point(61, 50);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(230, 25);
            this.lblHeading.TabIndex = 2;
            this.lblHeading.Text = "iFOUND can’t open its database";
            //
            // lblLine1
            //
            this.lblLine1.AutoSize = true;
            this.lblLine1.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblLine1.Location = new System.Drawing.Point(61, 76);
            this.lblLine1.Name = "lblLine1";
            this.lblLine1.Size = new System.Drawing.Size(397, 19);
            this.lblLine1.TabIndex = 3;
            this.lblLine1.Text = "The database file is missing or was made by a newer version. Ask";
            //
            // lblLine2a
            //
            this.lblLine2a.AutoSize = true;
            this.lblLine2a.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblLine2a.Location = new System.Drawing.Point(61, 96);
            this.lblLine2a.Name = "lblLine2a";
            this.lblLine2a.Size = new System.Drawing.Size(109, 19);
            this.lblLine2a.TabIndex = 4;
            this.lblLine2a.Text = "your admin to run";
            //
            // lblCodeSetup
            //
            this.lblCodeSetup.AutoSize = false;
            this.lblCodeSetup.BackRole = iFOUND.UI.ColorRole.Surface2;
            this.lblCodeSetup.CornerRadius = 4;
            this.lblCodeSetup.Font = new System.Drawing.Font("Consolas", 12.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblCodeSetup.Location = new System.Drawing.Point(172, 99);
            this.lblCodeSetup.Name = "lblCodeSetup";
            this.lblCodeSetup.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCodeSetup.Size = new System.Drawing.Size(129, 16);
            this.lblCodeSetup.TabIndex = 5;
            this.lblCodeSetup.Text = "Setup-Database.ps1";
            //
            // lblLine2b
            //
            this.lblLine2b.AutoSize = true;
            this.lblLine2b.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblLine2b.Location = new System.Drawing.Point(301, 96);
            this.lblLine2b.Name = "lblLine2b";
            this.lblLine2b.Size = new System.Drawing.Size(63, 19);
            this.lblLine2b.TabIndex = 6;
            this.lblLine2b.Text = ", or copy";
            //
            // lblCodeDatabase
            //
            this.lblCodeDatabase.AutoSize = false;
            this.lblCodeDatabase.BackRole = iFOUND.UI.ColorRole.Surface2;
            this.lblCodeDatabase.CornerRadius = 4;
            this.lblCodeDatabase.Font = new System.Drawing.Font("Consolas", 12.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblCodeDatabase.Location = new System.Drawing.Point(62, 118);
            this.lblCodeDatabase.Name = "lblCodeDatabase";
            this.lblCodeDatabase.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCodeDatabase.Size = new System.Drawing.Size(129, 16);
            this.lblCodeDatabase.TabIndex = 7;
            this.lblCodeDatabase.Text = "LostAndFoundDB.mdf";
            //
            // lblLine3a
            //
            this.lblLine3a.AutoSize = true;
            this.lblLine3a.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblLine3a.Location = new System.Drawing.Point(194, 115);
            this.lblLine3a.Name = "lblLine3a";
            this.lblLine3a.Size = new System.Drawing.Size(55, 19);
            this.lblLine3a.TabIndex = 8;
            this.lblLine3a.Text = "next to";
            //
            // lblCodeExe
            //
            this.lblCodeExe.AutoSize = false;
            this.lblCodeExe.BackRole = iFOUND.UI.ColorRole.Surface2;
            this.lblCodeExe.CornerRadius = 4;
            this.lblCodeExe.Font = new System.Drawing.Font("Consolas", 12.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblCodeExe.Location = new System.Drawing.Point(242, 118);
            this.lblCodeExe.Name = "lblCodeExe";
            this.lblCodeExe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCodeExe.Size = new System.Drawing.Size(75, 16);
            this.lblCodeExe.TabIndex = 9;
            this.lblCodeExe.Text = "iFOUND.exe";
            //
            // lblLine3b
            //
            this.lblLine3b.AutoSize = true;
            this.lblLine3b.Font = new System.Drawing.Font("Nunito Sans", 13.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblLine3b.Location = new System.Drawing.Point(318, 115);
            this.lblLine3b.Name = "lblLine3b";
            this.lblLine3b.Size = new System.Drawing.Size(8, 19);
            this.lblLine3b.TabIndex = 10;
            this.lblLine3b.Text = ".";
            //
            // pnlFooter
            //
            this.pnlFooter.BackRole = iFOUND.UI.ColorRole.Surface2;
            this.pnlFooter.BorderRole = iFOUND.UI.ColorRole.Line;
            this.pnlFooter.BorderSides = iFOUND.Controls.BorderSides.Top;
            this.pnlFooter.Controls.Add(this.btnClose);
            this.pnlFooter.Controls.Add(this.btnTryAgain);
            this.pnlFooter.Location = new System.Drawing.Point(1, 152);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(480, 61);
            this.pnlFooter.TabIndex = 11;
            //
            // btnClose
            //
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Font = new System.Drawing.Font("Rubik Medium", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnClose.Kind = iFOUND.Controls.ButtonKind.Neutral;
            this.btnClose.Location = new System.Drawing.Point(268, 11);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(71, 40);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "Close";
            //
            // btnTryAgain
            //
            this.btnTryAgain.DialogResult = System.Windows.Forms.DialogResult.Retry;
            this.btnTryAgain.Icon = iFOUND.UI.FaIcon.RotateRight;
            this.btnTryAgain.IconGap = 4;
            this.btnTryAgain.Location = new System.Drawing.Point(349, 11);
            this.btnTryAgain.Name = "btnTryAgain";
            this.btnTryAgain.Size = new System.Drawing.Size(117, 40);
            this.btnTryAgain.TabIndex = 0;
            this.btnTryAgain.Text = "Try again";
            //
            // DatabaseErrorForm
            //
            this.AcceptButton = this.btnTryAgain;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(482, 214);
            this.Controls.Add(this.pnlTitleBar);
            this.Controls.Add(this.icoError);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.lblLine1);
            this.Controls.Add(this.lblLine2a);
            this.Controls.Add(this.lblCodeSetup);
            this.Controls.Add(this.lblLine2b);
            this.Controls.Add(this.lblCodeDatabase);
            this.Controls.Add(this.lblLine3a);
            this.Controls.Add(this.lblCodeExe);
            this.Controls.Add(this.lblLine3b);
            this.Controls.Add(this.pnlFooter);
            this.Name = "DatabaseErrorForm";
            this.ShowInTaskbar = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "iFOUND";
            this.pnlTitleBar.ResumeLayout(false);
            this.pnlTitleBar.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private iFOUND.Controls.ThemedPanel pnlTitleBar;
        private iFOUND.Controls.LogoMark logoMark;
        private iFOUND.Controls.ThemedLabel lblWindowTitle;
        private iFOUND.Controls.ActionButton btnCloseX;
        private iFOUND.Controls.IconBox icoError;
        private iFOUND.Controls.ThemedLabel lblHeading;
        private iFOUND.Controls.ThemedLabel lblLine1;
        private iFOUND.Controls.ThemedLabel lblLine2a;
        private iFOUND.Controls.ThemedLabel lblCodeSetup;
        private iFOUND.Controls.ThemedLabel lblLine2b;
        private iFOUND.Controls.ThemedLabel lblCodeDatabase;
        private iFOUND.Controls.ThemedLabel lblLine3a;
        private iFOUND.Controls.ThemedLabel lblCodeExe;
        private iFOUND.Controls.ThemedLabel lblLine3b;
        private iFOUND.Controls.ThemedPanel pnlFooter;
        private iFOUND.Controls.ActionButton btnClose;
        private iFOUND.Controls.ActionButton btnTryAgain;
    }
}
