using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using iFOUND.UI;

namespace iFOUND
{
    // Base class for every screen shown to the right of the rail. Open a page in the designer
    // like any form; at run time MainForm puts it inside its content area.
    public class PageForm : Form
    {
        public event PageNavigateEventHandler NavigateRequested;

        private ResponsiveLayout responsiveLayout;

        public PageForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            AutoScaleMode = AutoScaleMode.None;
            ShowInTaskbar = false;
            ClientSize = new Size(1270, 768);
            base.Font = new Font(AppFonts.Nunito, 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            base.BackColor = Theme.Current.Bg;
            Theme.ThemeChanged += Theme_ThemeChanged;
        }

        // Rail button to light up while this page is open (ClaimItem lights up Home, for example)
        [Browsable(false)]
        public virtual string RailKey
        {
            get { return null; }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override Color BackColor
        {
            get { return base.BackColor; }
            set { base.BackColor = value; }
        }

        // Called each time the page is opened. data is whatever the caller passed to GoTo.
        public virtual void OnPageShown(object data)
        {
        }

        // Called after the theme changes or another page changed the data
        public virtual void RefreshPage()
        {
        }

        // Pages that size their own content to the window (Student home, Search) say true,
        // so the shared ResponsiveLayout leaves them alone
        [Browsable(false)]
        public virtual bool LaysOutOwnWidth
        {
            get { return false; }
        }

        // MainForm calls this while the page still has its designer size, before it fills the window
        public void StartResponsiveLayout()
        {
            if (!LaysOutOwnWidth && !IsDesignMode)
                responsiveLayout = new ResponsiveLayout(this);
        }

        protected override void OnResize(EventArgs e)
        {
            if (responsiveLayout != null)
                responsiveLayout.Apply();
            base.OnResize(e);
        }

        // Pages that only show data say true, so MainForm reloads them when someone else
        // may have changed the data (back from another window, or every minute).
        // Pages with a form to fill in stay false so typed text is never wiped.
        [Browsable(false)]
        public virtual bool ReloadsByItself
        {
            get { return false; }
        }

        // After a save that changes counts, so the rail badges show the new numbers
        protected void UpdateRailBadges()
        {
            MainForm main = TopLevelControl as MainForm;
            if (main != null)
                main.LoadBadgesLater();
        }

        protected void GoTo(string pageKey)
        {
            GoTo(pageKey, null);
        }

        protected void GoTo(string pageKey, object data)
        {
            if (NavigateRequested != null)
                NavigateRequested(this, new PageNavigateEventArgs(pageKey, data));
        }

        protected bool IsDesignMode
        {
            get { return LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode; }
        }

        protected void ShowError(string message)
        {
            MessageBox.Show(this, message, "iFOUND", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void Theme_ThemeChanged(object sender, EventArgs e)
        {
            base.BackColor = Theme.Current.Bg;
            Invalidate(true);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                Theme.ThemeChanged -= Theme_ThemeChanged;
            base.Dispose(disposing);
        }
    }
}
