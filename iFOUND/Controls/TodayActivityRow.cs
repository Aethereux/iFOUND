using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using iFOUND.UI;

namespace iFOUND.Controls
{
    // One event in "What happened today" on the admin home: time, icon, sentence, details
    public partial class TodayActivityRow : UserControl
    {
        public TodayActivityRow()
        {
            InitializeComponent();
            BackColor = Color.Transparent;
        }

        [Category("iFOUND"), DefaultValue("")]
        public string TimeText
        {
            get { return lblTime.Text; }
            set { lblTime.Text = value; }
        }

        [Category("iFOUND"), DefaultValue(FaIcon.ClockRotateLeft)]
        public FaIcon Icon
        {
            get { return iconAction.Icon; }
            set { iconAction.Icon = value; }
        }

        [Category("iFOUND"), DefaultValue("")]
        public string Sentence
        {
            get { return lblSentence.Text; }
            set { lblSentence.Text = value; }
        }

        [Category("iFOUND"), DefaultValue("")]
        public string Details
        {
            get { return lblDetails.Text; }
            set { lblDetails.Text = value; }
        }

        [Category("iFOUND"), DefaultValue(true)]
        public bool ShowDivider
        {
            get { return pnlDivider.Visible; }
            set { pnlDivider.Visible = value; }
        }
    }
}
