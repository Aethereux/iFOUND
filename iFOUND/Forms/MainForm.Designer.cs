namespace iFOUND
{
    partial class MainForm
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
            this.components = new System.ComponentModel.Container();
            this.navRail = new iFOUND.Controls.NavRail();
            this.pnlContent = new iFOUND.Controls.ThemedPanel();
            this.tmrReload = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            //
            // navRail
            //
            this.navRail.Dock = System.Windows.Forms.DockStyle.Left;
            this.navRail.Location = new System.Drawing.Point(0, 0);
            this.navRail.Name = "navRail";
            this.navRail.Size = new System.Drawing.Size(96, 768);
            this.navRail.TabIndex = 0;
            this.navRail.NavigateRequested += new iFOUND.UI.PageNavigateEventHandler(this.navRail_NavigateRequested);
            this.navRail.ThemeToggleClicked += new System.EventHandler(this.navRail_ThemeToggleClicked);
            this.navRail.SignOutClicked += new System.EventHandler(this.navRail_SignOutClicked);
            //
            // pnlContent
            //
            this.pnlContent.BackRole = iFOUND.UI.ColorRole.Bg;
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(96, 0);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(1270, 768);
            this.pnlContent.TabIndex = 1;
            //
            // tmrReload
            //
            this.tmrReload.Interval = 60000;
            this.tmrReload.Tick += new System.EventHandler(this.tmrReload_Tick);
            //
            // MainForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1366, 768);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.navRail);
            this.Font = new System.Drawing.Font("Nunito Sans", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.KeyPreview = true;
            this.MinimumSize = new System.Drawing.Size(1024, 600);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "iFOUND";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.Shown += new System.EventHandler(this.MainForm_Shown);
            this.ResumeLayout(false);

        }

        #endregion

        private iFOUND.Controls.NavRail navRail;
        private iFOUND.Controls.ThemedPanel pnlContent;
        private System.Windows.Forms.Timer tmrReload;
    }
}
