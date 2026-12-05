using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using iFOUND.UI;

namespace iFOUND.Controls
{
    // Shown inside a search group that found nothing ("No people match L-03.")
    public partial class SearchEmptyRow : UserControl
    {
        public SearchEmptyRow()
        {
            InitializeComponent();
            BackColor = Color.Transparent;
        }

        [Category("iFOUND"), DefaultValue(FaIcon.User)]
        public FaIcon Icon
        {
            get { return iconTile.Icon; }
            set { iconTile.Icon = value; }
        }

        [Category("iFOUND"), DefaultValue(true)]
        public bool IconRegular
        {
            get { return iconTile.IconRegular; }
            set { iconTile.IconRegular = value; }
        }

        [Category("iFOUND"), DefaultValue("")]
        public string Title
        {
            get { return lblTitle.Text; }
            set { lblTitle.Text = value; }
        }

        [Category("iFOUND"), DefaultValue("")]
        public string Message
        {
            get { return lblMessage.Text; }
            set { lblMessage.Text = value; }
        }
    }
}
