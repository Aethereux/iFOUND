using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace iFOUND.Controls
{
    // "Logged in successfully" card shown in the top-right corner after signing in.
    // It closes by itself after a few seconds, or when clicked.
    public partial class LoginToast : UserControl
    {
        public LoginToast()
        {
            InitializeComponent();
            BackColor = Color.Transparent;
            CloseOnClick(this);
        }

        [Category("iFOUND"), DefaultValue("")]
        public string Message
        {
            get { return lblMessage.Text; }
            set { lblMessage.Text = value; }
        }

        // Shows the card in the top-right corner of the window, above everything else
        public void ShowIn(Control window)
        {
            window.Controls.Add(this);
            Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Location = new Point(window.ClientSize.Width - Width - 24, 20);
            BringToFront();
            tmrClose.Start();
        }

        private void CloseOnClick(Control control)
        {
            control.Click += new EventHandler(toast_Click);
            foreach (Control child in control.Controls)
                CloseOnClick(child);
        }

        private void toast_Click(object sender, EventArgs e)
        {
            CloseToast();
        }

        private void tmrClose_Tick(object sender, EventArgs e)
        {
            CloseToast();
        }

        private void CloseToast()
        {
            tmrClose.Stop();
            if (Parent != null)
                Parent.Controls.Remove(this);
            Dispose();
        }
    }
}
