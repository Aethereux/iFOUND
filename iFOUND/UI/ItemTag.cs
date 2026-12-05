using System;
using System.Drawing;
using iFOUND.Controls;

namespace iFOUND.UI
{
    // The tag stuck on a found item. Used by Log item and All items.
    // It is printed in black only, so it works on any printer.
    public static class ItemTag
    {
        public static void Draw(Graphics g, int left, int top, string itemNumber, string itemName,
            string lockerText, DateTime dateFound, string loggedBy)
        {
            Rectangle tag = new Rectangle(left, top, 320, 170);
            using (Pen border = new Pen(Color.Black, 2))
                g.DrawRectangle(border, tag);
            LogoMark.Draw(g, new Rectangle(tag.Left + 14, tag.Top + 14, 34, 34), LogoStyle.PrintBlack);

            using (Font brand = new Font(AppFonts.RubikExtraBold, 11F, FontStyle.Regular, GraphicsUnit.Point))
            using (Font number = new Font(AppFonts.RubikExtraBold, 22F, FontStyle.Regular, GraphicsUnit.Point))
            using (Font text = new Font(AppFonts.Nunito, 10F, FontStyle.Regular, GraphicsUnit.Point))
            {
                g.DrawString("iFOUND · Found item", brand, Brushes.Black, tag.Left + 56, tag.Top + 20);
                g.DrawString(itemNumber, number, Brushes.Black, tag.Left + 12, tag.Top + 56);
                g.DrawString(itemName, text, Brushes.Black, new RectangleF(tag.Left + 14, tag.Top + 100, tag.Width - 28, 20));
                g.DrawString(lockerText + " · Found " + dateFound.ToString("MMM d, yyyy"), text, Brushes.Black, tag.Left + 14, tag.Top + 122);
                g.DrawString("Logged by " + loggedBy, text, Brushes.Black, tag.Left + 14, tag.Top + 142);
            }
        }
    }
}
