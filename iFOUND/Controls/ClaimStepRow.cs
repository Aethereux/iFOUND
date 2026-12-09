using System;
using System.ComponentModel;
using System.Windows.Forms;
using iFOUND.UI;

namespace iFOUND.Controls
{
    // One step in "Where your claim is". The current step is boxed and says "You are here".
    public partial class ClaimStepRow : UserControl
    {
        private bool current = false;

        public ClaimStepRow()
        {
            InitializeComponent();
        }

        [Category("iFOUND"), DefaultValue(FaIcon.CircleCheck)]
        public FaIcon StepIcon
        {
            get { return icoStep.Icon; }
            set { icoStep.Icon = value; }
        }

        [Category("iFOUND"), DefaultValue(false)]
        public bool IconRegular
        {
            get { return icoStep.IconRegular; }
            set { icoStep.IconRegular = value; }
        }

        [Category("iFOUND"), DefaultValue(ColorRole.OkText)]
        public ColorRole IconRole
        {
            get { return icoStep.ForeRole; }
            set { icoStep.ForeRole = value; }
        }

        [Category("iFOUND"), DefaultValue(ColorRole.Ink)]
        public ColorRole TitleRole
        {
            get { return lblTitle.ForeRole; }
            set { lblTitle.ForeRole = value; }
        }

        [Category("iFOUND")]
        public string Title
        {
            get { return lblTitle.Text; }
            set { lblTitle.Text = value; LayoutStep(); }
        }

        [Category("iFOUND")]
        public string Detail
        {
            get { return lblDetail.Text; }
            set { lblDetail.Text = value; LayoutStep(); }
        }

        [Category("iFOUND"), DefaultValue(false)]
        public bool Current
        {
            get { return current; }
            set
            {
                current = value;
                pnlStep.BackRole = current ? ColorRole.Sel : ColorRole.Surface;
                pnlStep.BorderRole = current ? ColorRole.SelLine : ColorRole.Transparent;
                tagHere.Visible = current;
                LayoutStep();
            }
        }

        // A wider row gives the detail more room before it wraps
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (lblDetail != null && Width > 52 && lblDetail.MaximumSize.Width != Width - 52)
            {
                lblDetail.MaximumSize = new System.Drawing.Size(Width - 52, 0);
                LayoutStep();
            }
        }

        // The current step has 10px of padding inside its box; the others line up with it
        private void LayoutStep()
        {
            int top = current ? 10 : 0;
            icoStep.Top = top;
            lblTitle.Top = top + (current ? 1 : 0);
            tagHere.Location = new System.Drawing.Point(lblTitle.Right + 6, top + 1);
            lblDetail.Top = lblTitle.Top + (current ? 21 : 19);
            Height = lblDetail.Bottom + (current ? 11 : 0);
        }
    }
}
