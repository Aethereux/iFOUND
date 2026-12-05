using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace iFOUND.Controls
{
    // One row of "Owners coming to pick up" on the admin home
    public partial class PickupRow : UserControl
    {
        public PickupRow()
        {
            InitializeComponent();
            BackColor = Color.Transparent;
            // The tag sizes itself to its text, so line its right edge up with the ticket text
            tagReady.Left = lblTicket.Right - tagReady.Width;
        }

        [Category("iFOUND"), DefaultValue("")]
        public string Initials
        {
            get { return lblAvatar.Text; }
            set { lblAvatar.Text = value; }
        }

        [Category("iFOUND"), DefaultValue("")]
        public string OwnerName
        {
            get { return lblName.Text; }
            set { lblName.Text = value; }
        }

        [Category("iFOUND"), DefaultValue("")]
        public string ItemText
        {
            get { return lblItem.Text; }
            set { lblItem.Text = value; }
        }

        [Category("iFOUND"), DefaultValue("")]
        public string TicketText
        {
            get { return lblTicket.Text; }
            set { lblTicket.Text = value; }
        }

        [Category("iFOUND"), DefaultValue(true)]
        public bool ShowDivider
        {
            get { return pnlDivider.Visible; }
            set { pnlDivider.Visible = value; }
        }
    }
}
