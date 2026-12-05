using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace iFOUND.Controls
{
    // A count card on the admin home: a big number, a status tag and a short line under it
    public partial class StatCard : UserControl
    {
        public StatCard()
        {
            InitializeComponent();
            BackColor = Color.Transparent;
        }

        [Category("iFOUND"), DefaultValue("0")]
        public string Number
        {
            get { return lblNumber.Text; }
            set
            {
                lblNumber.Text = value;
                // A long number (1,000 and up) pushes the tag and caption right instead of running into them
                int left = Math.Max(67, lblNumber.Left + lblNumber.PreferredWidth + 12);
                tagStatus.Left = left;
                lblCaption.Left = left;
            }
        }

        [Category("iFOUND"), DefaultValue(TagStatus.InOffice)]
        public TagStatus Status
        {
            get { return tagStatus.Status; }
            set { tagStatus.Status = value; }
        }

        [Category("iFOUND"), DefaultValue("")]
        public string Caption
        {
            get { return lblCaption.Text; }
            set { lblCaption.Text = value; }
        }

        // Clicking anywhere on the card counts as clicking the card
        private void child_Click(object sender, EventArgs e)
        {
            OnClick(e);
        }
    }
}
