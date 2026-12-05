using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using iFOUND.UI;

namespace iFOUND.Controls
{
    // One found item on the student home ("Found on campus"). Clicking anywhere on it opens the claim page.
    [DefaultEvent("ClaimClicked")]
    public partial class ItemCard : UserControl
    {
        private string itemNumber = "";

        public event EventHandler ClaimClicked;

        public ItemCard()
        {
            InitializeComponent();
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
        }

        [Browsable(false)]
        public string ItemNumber
        {
            get { return itemNumber; }
        }

        public void ShowItem(string number, string itemName, string categoryName, string foundAt, DateTime dateFound, string status)
        {
            itemNumber = number;
            lblName.Text = itemName;
            lblPlaceDate.Text = foundAt + " · " + dateFound.ToString("MMM d");
            tagStatus.Status = StatusTag.FromItemStatus(status);
            icoItem.Icon = IconFor(categoryName, itemName);
        }

        // Electronics covers many things, so a few common words pick a closer icon
        public static FaIcon IconFor(string categoryName, string itemName)
        {
            string name = itemName.ToLower();
            switch (categoryName)
            {
                case "Electronics":
                    if (name.Contains("earbud")) return FaIcon.HeadphonesSimple;
                    if (name.Contains("earphone") || name.Contains("headphone")) return FaIcon.Headphones;
                    if (name.Contains("calculator")) return FaIcon.Calculator;
                    if (name.Contains("laptop")) return FaIcon.Laptop;
                    return FaIcon.MobileScreen;
                case "IDs and cards": return FaIcon.IdCard;
                case "Bags": return FaIcon.BagShopping;
                case "Bottles": return FaIcon.BottleWater;
                case "Clothing": return FaIcon.Shirt;
                case "Keys": return FaIcon.Key;
                case "Umbrellas": return FaIcon.Umbrella;
                case "Books and notes": return FaIcon.Book;
                case "Accessories": return FaIcon.Glasses;
                default: return FaIcon.Box;
            }
        }

        private void card_Click(object sender, EventArgs e)
        {
            if (ClaimClicked != null)
                ClaimClicked(this, EventArgs.Empty);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Painter.ParentBackground(this, e);
            Painter.Box(e.Graphics, ClientRectangle, Theme.Current.Surface, Theme.Current.Line, 1f, 4, false);
        }
    }
}
