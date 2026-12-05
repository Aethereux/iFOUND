using System;

namespace iFOUND.UI
{
    // Custom delegate + EventArgs (IT1811 01): pages and the rail ask the main window to open another page
    public delegate void PageNavigateEventHandler(object sender, PageNavigateEventArgs e);

    public class PageNavigateEventArgs : EventArgs
    {
        public string PageKey { get; private set; }

        // Optional value for the page, e.g. the ItemID to claim or the search text
        public object Data { get; private set; }

        public PageNavigateEventArgs(string pageKey, object data)
        {
            PageKey = pageKey;
            Data = data;
        }
    }
}
