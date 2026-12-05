using System;
using System.Windows.Forms;

namespace iFOUND.Controls
{
    // One "Found items not yet turned in" row on the front desk home
    public partial class ReceiveRowCard : UserControl
    {
        public event EventHandler ReceiveClicked;

        public ReceiveRowCard()
        {
            InitializeComponent();
        }

        public string ReportNumber { get; set; }

        public bool ShowDivider
        {
            get { return pnlDivider.Visible; }
            set { pnlDivider.Visible = value; }
        }

        public void SetReport(string itemName, string details)
        {
            lblItemName.Text = itemName;
            lblDetails.Text = details;
        }

        private void btnReceive_Click(object sender, EventArgs e)
        {
            if (ReceiveClicked != null)
                ReceiveClicked(this, e);
        }
    }
}
