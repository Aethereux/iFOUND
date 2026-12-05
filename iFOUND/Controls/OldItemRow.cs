using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using iFOUND.UI;

namespace iFOUND.Controls
{
    // One row of "Unclaimed the longest" on the admin home
    public partial class OldItemRow : UserControl
    {
        private int days;

        public event EventHandler ArchiveClicked;

        public OldItemRow()
        {
            InitializeComponent();
            BackColor = Color.Transparent;
            LayoutDays();
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int ItemID { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ItemNumber { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string LockerCode { get; set; }

        [Category("iFOUND"), DefaultValue("")]
        public string ItemName
        {
            get { return lblName.Text; }
            set { lblName.Text = value; }
        }

        [Category("iFOUND"), DefaultValue("")]
        public string Details
        {
            get { return lblDetails.Text; }
            set { lblDetails.Text = value; }
        }

        [Category("iFOUND"), DefaultValue(0)]
        public int Days
        {
            get { return days; }
            set { days = value; lblDays.Text = value.ToString() + (value == 1 ? " day" : " days"); LayoutDays(); }
        }

        // Close to the archive limit, so the days are shown in the warning color
        [Category("iFOUND"), DefaultValue(false)]
        public bool Warn
        {
            get { return lblDays.ForeRole == ColorRole.Warn; }
            set
            {
                lblDays.ForeRole = value ? ColorRole.Warn : ColorRole.Ink2;
                iconClock.ForeRole = lblDays.ForeRole;
            }
        }

        [Category("iFOUND"), DefaultValue(true)]
        public bool ShowDivider
        {
            get { return pnlDivider.Visible; }
            set { pnlDivider.Visible = value; }
        }

        private void LayoutDays()
        {
            lblDays.Left = btnArchive.Left - 12 - lblDays.Width;
            iconClock.Left = lblDays.Left - 5 - iconClock.Width;
        }

        private void btnArchive_Click(object sender, EventArgs e)
        {
            if (ArchiveClicked != null)
                ArchiveClicked(this, e);
        }
    }
}
