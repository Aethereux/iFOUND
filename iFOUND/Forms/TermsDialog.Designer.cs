namespace iFOUND
{
    partial class TermsDialog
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
            this.icoHeader = new iFOUND.Controls.IconBox();
            this.lblTitle = new iFOUND.Controls.ThemedLabel();
            this.btnCloseX = new iFOUND.Controls.ActionButton();
            this.pnlHeaderLine = new iFOUND.Controls.ThemedPanel();
            this.pnlBody = new iFOUND.Controls.ThemedPanel();
            this.lblTerms = new iFOUND.Controls.ThemedLabel();
            this.pnlFooterLine = new iFOUND.Controls.ThemedPanel();
            this.btnClose = new iFOUND.Controls.ActionButton();
            this.pnlBody.SuspendLayout();
            this.SuspendLayout();
            //
            // icoHeader
            //
            this.icoHeader.ForeRole = iFOUND.UI.ColorRole.Pri;
            this.icoHeader.Icon = iFOUND.UI.FaIcon.FileLines;
            this.icoHeader.IconSize = 18F;
            this.icoHeader.Location = new System.Drawing.Point(15, 20);
            this.icoHeader.Name = "icoHeader";
            this.icoHeader.Size = new System.Drawing.Size(25, 25);
            this.icoHeader.TabIndex = 0;
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Rubik SemiBold", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblTitle.Location = new System.Drawing.Point(47, 21);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(154, 26);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Terms of Service";
            //
            // btnCloseX
            //
            this.btnCloseX.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCloseX.Icon = iFOUND.UI.FaIcon.Xmark;
            this.btnCloseX.IconSize = 16F;
            this.btnCloseX.Kind = iFOUND.Controls.ButtonKind.Ghost;
            this.btnCloseX.Location = new System.Drawing.Point(511, 15);
            this.btnCloseX.Name = "btnCloseX";
            this.btnCloseX.Size = new System.Drawing.Size(40, 40);
            this.btnCloseX.TabIndex = 3;
            this.btnCloseX.TabStop = false;
            //
            // pnlHeaderLine
            //
            this.pnlHeaderLine.BackRole = iFOUND.UI.ColorRole.Line;
            this.pnlHeaderLine.Location = new System.Drawing.Point(1, 63);
            this.pnlHeaderLine.Name = "pnlHeaderLine";
            this.pnlHeaderLine.Size = new System.Drawing.Size(560, 1);
            this.pnlHeaderLine.TabIndex = 2;
            //
            // pnlBody
            //
            this.pnlBody.AutoScroll = true;
            this.pnlBody.Controls.Add(this.lblTerms);
            this.pnlBody.Location = new System.Drawing.Point(1, 64);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Size = new System.Drawing.Size(560, 420);
            this.pnlBody.TabIndex = 4;
            //
            // lblTerms
            //
            this.lblTerms.AutoSize = true;
            this.lblTerms.LineHeight = 21F;
            this.lblTerms.Location = new System.Drawing.Point(19, 16);
            this.lblTerms.MaximumSize = new System.Drawing.Size(500, 0);
            this.lblTerms.Name = "lblTerms";
            this.lblTerms.Padding = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.lblTerms.Size = new System.Drawing.Size(500, 400);
            this.lblTerms.TabIndex = 0;
            //
            // pnlFooterLine
            //
            this.pnlFooterLine.BackRole = iFOUND.UI.ColorRole.Line;
            this.pnlFooterLine.Location = new System.Drawing.Point(1, 484);
            this.pnlFooterLine.Name = "pnlFooterLine";
            this.pnlFooterLine.Size = new System.Drawing.Size(560, 1);
            this.pnlFooterLine.TabIndex = 5;
            //
            // btnClose
            //
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnClose.Location = new System.Drawing.Point(411, 497);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(132, 42);
            this.btnClose.TabIndex = 0;
            this.btnClose.Text = "I understand";
            //
            // TermsDialog
            //
            this.AcceptButton = this.btnClose;
            this.CancelButton = this.btnCloseX;
            this.ClientSize = new System.Drawing.Size(562, 556);
            this.Controls.Add(this.icoHeader);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnCloseX);
            this.Controls.Add(this.pnlHeaderLine);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlFooterLine);
            this.Controls.Add(this.btnClose);
            this.Name = "TermsDialog";
            this.Text = "Terms of Service";
            this.pnlBody.ResumeLayout(false);
            this.pnlBody.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private iFOUND.Controls.IconBox icoHeader;
        private iFOUND.Controls.ThemedLabel lblTitle;
        private iFOUND.Controls.ActionButton btnCloseX;
        private iFOUND.Controls.ThemedPanel pnlHeaderLine;
        private iFOUND.Controls.ThemedPanel pnlBody;
        private iFOUND.Controls.ThemedLabel lblTerms;
        private iFOUND.Controls.ThemedPanel pnlFooterLine;
        private iFOUND.Controls.ActionButton btnClose;
    }
}
