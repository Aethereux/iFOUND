using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using iFOUND.UI;

namespace iFOUND.Controls
{
    // One search result: icon or initials, "LF-0141 Casio fx-991ES Plus", a details line
    // with the searched text marked, a status tag and an arrow
    public partial class SearchResultRow : UserControl
    {
        // Visible reads false until the row is on screen, so the settings are kept here
        private bool showInitials = false;
        private bool showTag = true;
        private bool showArrow = true;

        public SearchResultRow()
        {
            InitializeComponent();
            BackColor = Color.Transparent;
            LayoutLines();
        }

        // Page and data to open when the row is clicked, like "AllItems" + "LF-0141"
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string PageKey { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string PageData { get; set; }

        [Category("iFOUND"), DefaultValue(FaIcon.Box)]
        public FaIcon Icon
        {
            get { return iconTile.Icon; }
            set { iconTile.Icon = value; }
        }

        [Category("iFOUND"), DefaultValue(false), Description("Show initials in a square instead of the icon.")]
        public bool ShowInitials
        {
            get { return showInitials; }
            set { showInitials = value; lblInitials.Visible = value; iconTile.Visible = !value; }
        }

        [Category("iFOUND"), DefaultValue("")]
        public string Initials
        {
            get { return lblInitials.Text; }
            set { lblInitials.Text = value; }
        }

        [Category("iFOUND"), DefaultValue(true)]
        public bool ShowTag
        {
            get { return showTag; }
            set { showTag = value; tagStatus.Visible = value; LayoutLines(); }
        }

        [Category("iFOUND"), DefaultValue(true)]
        public bool ShowArrow
        {
            get { return showArrow; }
            set { showArrow = value; iconArrow.Visible = value; Cursor = value ? Cursors.Hand : Cursors.Default; LayoutLines(); }
        }

        public void SetTitle(string number, string title)
        {
            lblNumber.Text = number;
            lblTitle.Text = title;
            LayoutLines();
        }

        // Marks the first place the searched text appears in the details line
        public void SetDetails(string details, string searchText)
        {
            int at = -1;
            if (!string.IsNullOrEmpty(searchText))
                at = details.IndexOf(searchText.Trim(), StringComparison.OrdinalIgnoreCase);

            if (at < 0 || searchText.Trim().Length == 0)
            {
                lblBefore.Text = details;
                lblMatch.Text = "";
                lblAfter.Text = "";
            }
            else
            {
                int length = searchText.Trim().Length;
                lblBefore.Text = details.Substring(0, at);
                lblMatch.Text = details.Substring(at, length);
                lblAfter.Text = details.Substring(at + length);
            }
            lblMatch.Visible = lblMatch.Text.Length > 0;
            LayoutLines();
        }

        public void SetStatus(TagStatus status, string text)
        {
            tagStatus.Status = status;
            if (status == TagStatus.Custom)
                tagStatus.Text = text;
            LayoutLines();
        }

        public void SetStatus(TagStatus status, TagStatus colors, string text)
        {
            tagStatus.CustomColors = colors;
            SetStatus(status, text);
        }

        private void LayoutLines()
        {
            lblTitle.Left = lblNumber.Right + (lblNumber.Text.Length > 0 ? 4 : 0);
            lblMatch.Left = lblBefore.Right;
            lblAfter.Left = lblMatch.Text.Length > 0 ? lblMatch.Right : lblBefore.Right;

            int right = showArrow ? iconArrow.Left - 12 : pnlRow.Width - 16;
            tagStatus.Left = right - tagStatus.Width;
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            if (tagStatus != null)
                LayoutLines();
        }

        private void child_Click(object sender, EventArgs e)
        {
            OnClick(e);
        }
    }
}
