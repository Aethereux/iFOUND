using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using iFOUND.UI;

namespace iFOUND.Controls
{
    public enum TagStatus
    {
        InOffice,
        UnderReview,
        ReadyPickup,
        Returned,
        NotTurnedIn,
        Declined,
        Expired,
        Archived,
        OnHold,
        MoreProof,
        PossibleMatch,
        Override,
        Custom
    }

    // The colored status word used everywhere ("In the office", "Ready for pickup", ...)
    public class StatusTag : Control
    {
        private TagStatus status = TagStatus.InOffice;
        private bool autoSizeTag = true;

        public StatusTag()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            base.Font = new Font(AppFonts.RubikSemiBold, 12F, FontStyle.Regular, GraphicsUnit.Pixel);
            base.Text = LabelFor(status);
            Padding = new Padding(8, 3, 8, 3);
            Theme.ThemeChanged += Theme_ThemeChanged;
            FitToText();
        }

        [Category("iFOUND"), DefaultValue(TagStatus.InOffice)]
        public TagStatus Status
        {
            get { return status; }
            set
            {
                status = value;
                if (status != TagStatus.Custom)
                    base.Text = LabelFor(status);
                FitToText();
                Invalidate();
            }
        }

        [Category("iFOUND"), DefaultValue(true), Description("Resize to fit the text.")]
        public bool AutoSizeTag
        {
            get { return autoSizeTag; }
            set { autoSizeTag = value; FitToText(); }
        }

        [Category("iFOUND"), DefaultValue(TagStatus.InOffice), Description("Used for the colors when Status is Custom.")]
        public TagStatus CustomColors { get; set; }

        [Browsable(true), EditorBrowsable(EditorBrowsableState.Always), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public override string Text
        {
            get { return base.Text; }
            set { base.Text = value; FitToText(); Invalidate(); }
        }

        public static string LabelFor(TagStatus s)
        {
            switch (s)
            {
                case TagStatus.InOffice: return "In the office";
                case TagStatus.UnderReview: return "Claim under review";
                case TagStatus.ReadyPickup: return "Ready for pickup";
                case TagStatus.Returned: return "Returned";
                case TagStatus.NotTurnedIn: return "Not yet turned in";
                case TagStatus.Declined: return "Declined";
                case TagStatus.Expired: return "Ticket expired";
                case TagStatus.Archived: return "Archived";
                case TagStatus.OnHold: return "On hold";
                case TagStatus.MoreProof: return "More proof needed";
                case TagStatus.PossibleMatch: return "Possible match";
                case TagStatus.Override: return "Override";
                default: return "";
            }
        }

        public static void GetColors(TagStatus s, out Color ink, out Color back)
        {
            Palette p = Theme.Current;
            switch (s)
            {
                case TagStatus.InOffice: ink = p.OfficeInk; back = p.OfficeBg; break;
                case TagStatus.UnderReview:
                case TagStatus.MoreProof:
                case TagStatus.PossibleMatch: ink = p.ReviewInk; back = p.ReviewBg; break;
                case TagStatus.ReadyPickup: ink = p.ReadyInk; back = p.ReadyBg; break;
                case TagStatus.NotTurnedIn: ink = p.NotInInk; back = p.NotInBg; break;
                case TagStatus.Declined:
                case TagStatus.Override: ink = p.BadTagInk; back = p.BadTagBg; break;
                case TagStatus.Expired: ink = p.ExpiredInk; back = p.ExpiredBg; break;
                default: ink = p.DoneInk; back = p.DoneBg; break;
            }
        }

        // Maps the short codes stored in the database (see Database/01_Schema.sql) to a tag
        public static TagStatus FromItemStatus(string code)
        {
            switch (code)
            {
                case "InOffice": return TagStatus.InOffice;
                case "UnderReview": return TagStatus.UnderReview;
                case "ReadyPickup": return TagStatus.ReadyPickup;
                case "Returned": return TagStatus.Returned;
                case "Archived": return TagStatus.Archived;
                default: return TagStatus.Custom;
            }
        }

        public static TagStatus FromClaimStatus(string code)
        {
            switch (code)
            {
                case "Pending": return TagStatus.UnderReview;
                case "MoreProof": return TagStatus.MoreProof;
                case "OnHold": return TagStatus.OnHold;
                case "Approved": return TagStatus.ReadyPickup;
                case "Declined": return TagStatus.Declined;
                case "Expired": return TagStatus.Expired;
                case "Returned": return TagStatus.Returned;
                default: return TagStatus.Archived;
            }
        }

        private void FitToText()
        {
            if (!autoSizeTag)
                return;
            // GDI measures Rubik wider and taller than the browser does, so measure without hinting
            // and use the font's own line height (CSS line-height: normal)
            float width;
            using (Bitmap bmp = new Bitmap(1, 1))
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
                width = g.MeasureString(Text, Font, 1000, StringFormat.GenericTypographic).Width;
            }
            FontFamily family = Font.FontFamily;
            float height = Font.Size * family.GetLineSpacing(Font.Style) / family.GetEmHeight(Font.Style);
            Size = new Size((int)Math.Round(width) + Padding.Horizontal, (int)Math.Round(height) + Padding.Vertical);
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            FitToText();
        }

        protected override void OnPaddingChanged(EventArgs e)
        {
            base.OnPaddingChanged(e);
            FitToText();
        }

        private void Theme_ThemeChanged(object sender, EventArgs e)
        {
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Painter.ParentBackground(this, e);
            Color ink, back;
            GetColors(status == TagStatus.Custom ? CustomColors : status, out ink, out back);
            Painter.Box(e.Graphics, ClientRectangle, back, Color.Transparent, 0, 4, false);
            TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, ink,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                Theme.ThemeChanged -= Theme_ThemeChanged;
            base.Dispose(disposing);
        }
    }
}
