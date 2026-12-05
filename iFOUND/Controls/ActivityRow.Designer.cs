namespace iFOUND.Controls
{
    partial class ActivityRow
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
            this.pnlRow = new iFOUND.Controls.ThemedPanel();
            this.lblDetail = new iFOUND.Controls.ThemedLabel();
            this.lblWhat = new iFOUND.Controls.ThemedLabel();
            this.pnlOverride = new iFOUND.Controls.ThemedPanel();
            this.lblOverride = new iFOUND.Controls.ThemedLabel();
            this.iconOverride = new iFOUND.Controls.IconBox();
            this.lblRole = new iFOUND.Controls.ThemedLabel();
            this.lblWho = new iFOUND.Controls.ThemedLabel();
            this.lblInitials = new iFOUND.Controls.ThemedLabel();
            this.lblTime = new iFOUND.Controls.ThemedLabel();
            this.lblDay = new iFOUND.Controls.ThemedLabel();
            this.pnlLine = new iFOUND.Controls.ThemedPanel();
            this.pnlRow.SuspendLayout();
            this.pnlOverride.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlRow
            //
            this.pnlRow.Controls.Add(this.lblDetail);
            this.pnlRow.Controls.Add(this.lblWhat);
            this.pnlRow.Controls.Add(this.pnlOverride);
            this.pnlRow.Controls.Add(this.lblRole);
            this.pnlRow.Controls.Add(this.lblWho);
            this.pnlRow.Controls.Add(this.lblInitials);
            this.pnlRow.Controls.Add(this.lblTime);
            this.pnlRow.Controls.Add(this.lblDay);
            this.pnlRow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRow.Location = new System.Drawing.Point(0, 0);
            this.pnlRow.Name = "pnlRow";
            this.pnlRow.Size = new System.Drawing.Size(1220, 52);
            this.pnlRow.TabIndex = 0;
            //
            // lblDetail
            //
            this.lblDetail.AutoSize = true;
            this.lblDetail.Font = new System.Drawing.Font("Nunito Sans", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblDetail.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblDetail.Location = new System.Drawing.Point(390, 28);
            this.lblDetail.Name = "lblDetail";
            this.lblDetail.Size = new System.Drawing.Size(0, 18);
            this.lblDetail.TabIndex = 7;
            this.lblDetail.Visible = false;
            //
            // lblWhat
            //
            this.lblWhat.AutoSize = true;
            this.lblWhat.Font = new System.Drawing.Font("Nunito Sans SemiBold", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblWhat.Location = new System.Drawing.Point(390, 6);
            this.lblWhat.Name = "lblWhat";
            this.lblWhat.Size = new System.Drawing.Size(340, 19);
            this.lblWhat.TabIndex = 6;
            this.lblWhat.Text = "Logged Silver house keys (LF-0143) into Drawer D-03";
            //
            // pnlOverride
            //
            this.pnlOverride.BackRole = iFOUND.UI.ColorRole.BadTagBg;
            this.pnlOverride.Controls.Add(this.lblOverride);
            this.pnlOverride.Controls.Add(this.iconOverride);
            this.pnlOverride.CornerRadius = 4;
            this.pnlOverride.Location = new System.Drawing.Point(390, 7);
            this.pnlOverride.Name = "pnlOverride";
            this.pnlOverride.Size = new System.Drawing.Size(83, 20);
            this.pnlOverride.TabIndex = 5;
            this.pnlOverride.Visible = false;
            //
            // lblOverride
            //
            this.lblOverride.AutoSize = true;
            this.lblOverride.Font = new System.Drawing.Font("Rubik SemiBold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblOverride.ForeRole = iFOUND.UI.ColorRole.BadTagInk;
            this.lblOverride.Location = new System.Drawing.Point(25, 3);
            this.lblOverride.Name = "lblOverride";
            this.lblOverride.Size = new System.Drawing.Size(50, 15);
            this.lblOverride.TabIndex = 1;
            this.lblOverride.Text = "Override";
            //
            // iconOverride
            //
            this.iconOverride.ForeRole = iFOUND.UI.ColorRole.BadTagInk;
            this.iconOverride.Icon = iFOUND.UI.FaIcon.TriangleExclamation;
            this.iconOverride.IconSize = 12F;
            this.iconOverride.Location = new System.Drawing.Point(7, 3);
            this.iconOverride.Name = "iconOverride";
            this.iconOverride.Size = new System.Drawing.Size(14, 14);
            this.iconOverride.TabIndex = 0;
            //
            // lblRole
            //
            this.lblRole.AutoSize = true;
            this.lblRole.Font = new System.Drawing.Font("Nunito Sans", 12.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblRole.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblRole.Location = new System.Drawing.Point(201, 25);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(42, 17);
            this.lblRole.TabIndex = 4;
            this.lblRole.Text = "Faculty";
            //
            // lblWho
            //
            this.lblWho.AutoSize = true;
            this.lblWho.Font = new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblWho.Location = new System.Drawing.Point(201, 6);
            this.lblWho.Name = "lblWho";
            this.lblWho.Size = new System.Drawing.Size(66, 19);
            this.lblWho.TabIndex = 3;
            this.lblWho.Text = "M. Santos";
            //
            // lblInitials
            //
            this.lblInitials.BackRole = iFOUND.UI.ColorRole.Photo;
            this.lblInitials.CornerRadius = 4;
            this.lblInitials.Font = new System.Drawing.Font("Rubik SemiBold", 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblInitials.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblInitials.Location = new System.Drawing.Point(162, 10);
            this.lblInitials.Name = "lblInitials";
            this.lblInitials.Size = new System.Drawing.Size(30, 30);
            this.lblInitials.TabIndex = 2;
            this.lblInitials.Text = "MS";
            this.lblInitials.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblTime
            //
            this.lblTime.AutoSize = true;
            this.lblTime.ForeRole = iFOUND.UI.ColorRole.Ink2;
            this.lblTime.Location = new System.Drawing.Point(14, 25);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(52, 19);
            this.lblTime.TabIndex = 1;
            this.lblTime.Text = "1:30 PM";
            //
            // lblDay
            //
            this.lblDay.AutoSize = true;
            this.lblDay.Font = new System.Drawing.Font("Nunito Sans SemiBold", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblDay.Location = new System.Drawing.Point(14, 6);
            this.lblDay.Name = "lblDay";
            this.lblDay.Size = new System.Drawing.Size(40, 19);
            this.lblDay.TabIndex = 0;
            this.lblDay.Text = "Dec 2";
            //
            // pnlLine
            //
            this.pnlLine.BackRole = iFOUND.UI.ColorRole.Line;
            this.pnlLine.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlLine.Location = new System.Drawing.Point(0, 52);
            this.pnlLine.Name = "pnlLine";
            this.pnlLine.Size = new System.Drawing.Size(1220, 1);
            this.pnlLine.TabIndex = 1;
            //
            // ActivityRow
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.pnlRow);
            this.Controls.Add(this.pnlLine);
            this.Font = new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.Name = "ActivityRow";
            this.Size = new System.Drawing.Size(1220, 53);
            this.pnlRow.ResumeLayout(false);
            this.pnlRow.PerformLayout();
            this.pnlOverride.ResumeLayout(false);
            this.pnlOverride.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private iFOUND.Controls.ThemedPanel pnlRow;
        private iFOUND.Controls.ThemedLabel lblDay;
        private iFOUND.Controls.ThemedLabel lblTime;
        private iFOUND.Controls.ThemedLabel lblInitials;
        private iFOUND.Controls.ThemedLabel lblWho;
        private iFOUND.Controls.ThemedLabel lblRole;
        private iFOUND.Controls.ThemedPanel pnlOverride;
        private iFOUND.Controls.IconBox iconOverride;
        private iFOUND.Controls.ThemedLabel lblOverride;
        private iFOUND.Controls.ThemedLabel lblWhat;
        private iFOUND.Controls.ThemedLabel lblDetail;
        private iFOUND.Controls.ThemedPanel pnlLine;
    }
}
