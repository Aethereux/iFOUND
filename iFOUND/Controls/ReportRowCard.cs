using System;
using System.ComponentModel;
using System.Windows.Forms;
using iFOUND.UI;

namespace iFOUND.Controls
{
    // One report in the "My reports" list: icon, item name, where and when, status tag and a short note
    public partial class ReportRowCard : UserControl
    {
        private string reportNumber = "";
        private bool selected = false;

        public ReportRowCard()
        {
            InitializeComponent();
        }

        [Category("iFOUND"), DefaultValue("")]
        public string ReportNumber
        {
            get { return reportNumber; }
            set { reportNumber = value; }
        }

        [Category("iFOUND"), DefaultValue(FaIcon.Umbrella)]
        public FaIcon ItemIcon
        {
            get { return icoItem.Icon; }
            set { icoItem.Icon = value; }
        }

        [Category("iFOUND")]
        public string ItemName
        {
            get { return lblItem.Text; }
            set { lblItem.Text = value; }
        }

        [Category("iFOUND")]
        public string Meta
        {
            get { return lblMeta.Text; }
            set { lblMeta.Text = value; }
        }

        [Category("iFOUND")]
        public string Note
        {
            get { return lblNote.Text; }
            set { lblNote.Text = value; }
        }

        // Tag text and colors are set together because report states have their own words
        public void SetTag(string text, TagStatus colors)
        {
            tagStatus.Status = TagStatus.Custom;
            tagStatus.CustomColors = colors;
            tagStatus.Text = text;
        }

        [Category("iFOUND"), DefaultValue(false)]
        public bool Selected
        {
            get { return selected; }
            set
            {
                selected = value;
                pnlCard.BackRole = selected ? ColorRole.Sel : ColorRole.Surface;
                pnlCard.BorderRole = selected ? ColorRole.SelLine : ColorRole.Line;
                pnlCard.BorderWidth = selected ? 1.5f : 1f;
            }
        }

        private void Part_Click(object sender, EventArgs e)
        {
            OnClick(e);
        }
    }
}
