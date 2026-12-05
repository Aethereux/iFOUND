using System;
using System.Drawing;
using System.Windows.Forms;
using iFOUND.UI;

namespace iFOUND.Controls
{
    // One "Owners coming to pick up" row on the front desk home
    public partial class PickupRowCard : UserControl
    {
        public event EventHandler GiveBackClicked;

        public PickupRowCard()
        {
            InitializeComponent();
        }

        public string TicketNumber { get; set; }

        public bool ShowDivider
        {
            get { return pnlDivider.Visible; }
            set { pnlDivider.Visible = value; }
        }

        public void SetPickup(string ownerName, string details)
        {
            lblName.Text = ownerName;
            lblDetails.Text = details;

            // The tag sits right after the name, however long it is
            int nameWidth = Painter.MeasureText(ownerName, lblName.Font, Size.Empty, TextFormatFlags.NoPadding).Width;
            tagStatus.Left = lblName.Left + nameWidth + 7;
        }

        private void btnGiveBack_Click(object sender, EventArgs e)
        {
            if (GiveBackClicked != null)
                GiveBackClicked(this, e);
        }
    }
}
