using System;
using System.ComponentModel;
using System.Windows.Forms;
using iFOUND.UI;

namespace iFOUND.Controls
{
    // One line of an item's history: when, then what happened
    public partial class ItemHistoryRow : UserControl
    {
        public ItemHistoryRow()
        {
            InitializeComponent();
            Theme.ThemeChanged += Theme_ThemeChanged;
            Disposed += ItemHistoryRow_Disposed;
            ApplyTheme();
        }

        public void ShowEvent(DateTime when, string details)
        {
            lblWhen.Text = when.ToString("MMM d, h:mm tt");
            lblWhat.Text = details;
        }

        private void Theme_ThemeChanged(object sender, EventArgs e)
        {
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            BackColor = Theme.Current.Surface;
        }

        private void ItemHistoryRow_Disposed(object sender, EventArgs e)
        {
            Theme.ThemeChanged -= Theme_ThemeChanged;
        }
    }
}
