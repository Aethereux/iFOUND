using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using iFOUND.UI;

namespace iFOUND.Controls
{
    // One item in the "All items" list: category icon, name, number and place, and its status tag
    public partial class ItemListRow : UserControl
    {
        private bool selected = false;
        private string itemNumber = "";

        public ItemListRow()
        {
            InitializeComponent();
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            Theme.ThemeChanged += Theme_ThemeChanged;
            Disposed += ItemListRow_Disposed;
            ApplyTheme();
        }

        [Browsable(false)]
        public string ItemNumber
        {
            get { return itemNumber; }
        }

        [Category("iFOUND"), DefaultValue(false)]
        public bool Selected
        {
            get { return selected; }
            set { selected = value; ApplyTheme(); }
        }

        public void ShowItem(string number, string itemName, string details, string status, FaIcon icon)
        {
            itemNumber = number;
            lblName.Text = itemName;
            lblDetails.Text = details;
            tagStatus.Status = StatusTag.FromItemStatus(status);
            icoCategory.Icon = icon;
        }

        // Picks a picture for the item from its category, or from its name for electronics
        public static FaIcon IconFor(string categoryName, string itemName)
        {
            string name = itemName.ToLower();
            switch (categoryName)
            {
                case "Umbrellas": return FaIcon.Umbrella;
                case "Keys": return FaIcon.Key;
                case "Bottles": return FaIcon.BottleWater;
                case "IDs and cards": return FaIcon.IdCard;
                case "Bags": return FaIcon.BagShopping;
                case "Clothing": return FaIcon.Shirt;
                case "Books and notes": return FaIcon.Book;
                case "Accessories": return name.Contains("glasses") ? FaIcon.Glasses : FaIcon.Wallet;
                case "Electronics":
                    if (name.Contains("calculator") || name.Contains("casio"))
                        return FaIcon.Calculator;
                    if (name.Contains("phone") || name.Contains("samsung") || name.Contains("galaxy"))
                        return FaIcon.MobileScreen;
                    if (name.Contains("earphone") || name.Contains("earbud") || name.Contains("headphone"))
                        return FaIcon.Headphones;
                    return FaIcon.Laptop;
                default: return FaIcon.Box;
            }
        }

        private void Theme_ThemeChanged(object sender, EventArgs e)
        {
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            BackColor = selected ? Theme.Current.Sel : Theme.Current.Surface;
            Invalidate(true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Palette p = Theme.Current;
            if (selected)
            {
                using (Pen pen = new Pen(p.SelLine, 2f))
                    e.Graphics.DrawRectangle(pen, 1, 1, Width - 2, Height - 2);
            }
            else
            {
                using (SolidBrush brush = new SolidBrush(p.Line))
                    e.Graphics.FillRectangle(brush, 0, Height - 1, Width, 1);
            }
        }

        private void Part_Click(object sender, EventArgs e)
        {
            OnClick(e);
        }

        private void ItemListRow_Disposed(object sender, EventArgs e)
        {
            Theme.ThemeChanged -= Theme_ThemeChanged;
        }
    }
}
