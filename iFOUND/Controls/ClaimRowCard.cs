using System;
using System.ComponentModel;
using System.Windows.Forms;
using iFOUND.UI;

namespace iFOUND.Controls
{
    // One claim in the "My claims" list: item name, status tag and a short note
    public partial class ClaimRowCard : UserControl
    {
        private string claimNumber = "";
        private bool selected = false;

        public ClaimRowCard()
        {
            InitializeComponent();
        }

        [Category("iFOUND"), DefaultValue("")]
        public string ClaimNumber
        {
            get { return claimNumber; }
            set { claimNumber = value; }
        }

        [Category("iFOUND")]
        public string ItemName
        {
            get { return lblItem.Text; }
            set { lblItem.Text = value; }
        }

        [Category("iFOUND")]
        public string Note
        {
            get { return lblNote.Text; }
            set { lblNote.Text = value; }
        }

        [Category("iFOUND"), DefaultValue(TagStatus.ReadyPickup)]
        public TagStatus Status
        {
            get { return tagStatus.Status; }
            set
            {
                tagStatus.Status = value;
                tagStatus.Left = pnlCard.Width - 16 - tagStatus.Width;
            }
        }

        [Category("iFOUND"), DefaultValue(false)]
        public bool Selected
        {
            get { return selected; }
            set
            {
                selected = value;
                if (selected)
                {
                    pnlCard.BackRole = ColorRole.Sel;
                    pnlCard.BorderRole = ColorRole.SelLine;
                    pnlCard.BorderSides = BorderSides.All;
                    pnlCard.BorderWidth = 1.5f;
                }
                else
                {
                    pnlCard.BackRole = ColorRole.Surface;
                    pnlCard.BorderRole = ColorRole.Line;
                    pnlCard.BorderSides = BorderSides.Bottom;
                    pnlCard.BorderWidth = 1f;
                }
            }
        }

        // Clicking the text inside counts as clicking the card
        private void Part_Click(object sender, EventArgs e)
        {
            OnClick(e);
        }
    }
}
