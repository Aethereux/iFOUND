using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace iFOUND.UI
{
    // Lets a page drawn at its designer size fill a bigger window.
    // Every control placed in the designer keeps its share of the width: columns widen together,
    // lines and text boxes stretch, and buttons, icons and short labels keep their size but move
    // with their column (or stay against the right edge they were drawn against).
    // Panels that reach the bottom of their parent grow down. The page never shrinks below its design size.
    public class ResponsiveLayout
    {
        private const int Margin = 24;
        private const int Touch = 3;

        private readonly Control root;
        private readonly Size designSize;
        private readonly Dictionary<Control, Rectangle> designBounds = new Dictionary<Control, Rectangle>();
        private readonly Dictionary<Control, Size> designParentSize = new Dictionary<Control, Size>();

        public ResponsiveLayout(Control root)
        {
            this.root = root;
            designSize = root.ClientSize;
            Record(root);
        }

        private void Record(Control parent)
        {
            foreach (Control child in parent.Controls)
            {
                if (child.Dock != DockStyle.None)
                    continue;
                designBounds[child] = child.Bounds;
                designParentSize[child] = parent.ClientSize;
                if (child is Panel)
                {
                    Record(child);
                    child.ControlAdded += Container_ControlAdded;
                }
            }
        }

        // Rows a page adds in code across the whole width of a list stretch with it
        private void Container_ControlAdded(object sender, ControlEventArgs e)
        {
            Control parent = (Control)sender;
            Control child = e.Control;
            if (designBounds.ContainsKey(child) || child.Dock != DockStyle.None)
                return;
            if (child.Left <= 1 && parent.ClientSize.Width - child.Right <= 1)
                child.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        }

        // Smaller than the design puts everything back where it was drawn, so a restored window looks as designed
        public void Apply()
        {
            root.SuspendLayout();
            ApplyTo(root, designSize, new Size(Math.Max(root.ClientSize.Width, designSize.Width),
                Math.Max(root.ClientSize.Height, designSize.Height)), Margin, true);
            root.ResumeLayout();
        }

        // On the page every column moves. Inside a panel, things in its left half stay beside
        // what they were drawn next to (an icon, a title); only the right-hand column moves over.
        private void ApplyTo(Control parent, Size oldSize, Size newSize, int margin, bool isPage)
        {
            foreach (Control child in parent.Controls)
            {
                Rectangle design;
                if (!designBounds.TryGetValue(child, out design))
                    continue;

                int left = design.Left;
                if (isPage || design.Left >= oldSize.Width / 2)
                    left = MapX(design.Left, oldSize.Width, newSize.Width, margin);
                // Fixed-size pieces keep the width page code gave them (a chip or tag sized to its text)
                int width = child.Width;
                if (Stretches(child, design, oldSize))
                    width = MapX(design.Right, oldSize.Width, newSize.Width, margin) - left;
                else if (oldSize.Width - design.Right <= margin && design.Left > oldSize.Width / 2)
                    left = newSize.Width - (oldSize.Width - design.Right) - width;

                int height = child.Height;
                if (GrowsDown(child, design, oldSize))
                    height = design.Height + (newSize.Height - oldSize.Height);

                child.SetBounds(left, child.Top, width, height);

                if (child is Panel)
                {
                    child.SuspendLayout();
                    ApplyTo(child, new Size(design.Width, design.Height), child.ClientSize, Inset(child, design), false);
                    child.ResumeLayout();
                }
            }
        }

        // Inside a panel, the inset is the gap the designer left before its first control
        private int Inset(Control panel, Rectangle panelDesign)
        {
            int inset = int.MaxValue;
            foreach (Control child in panel.Controls)
            {
                Rectangle design;
                if (designBounds.TryGetValue(child, out design) && design.Left < inset)
                    inset = design.Left;
            }
            return inset == int.MaxValue ? 0 : Math.Min(inset, panelDesign.Width / 4);
        }

        // Edges inside the margins stay put; everything between spreads across the new width
        private static int MapX(int x, int oldWidth, int newWidth, int margin)
        {
            if (x <= margin)
                return x;
            if (x >= oldWidth - margin)
                return newWidth - (oldWidth - x);
            double share = (x - margin) / (double)(oldWidth - 2 * margin);
            return margin + (int)Math.Round(share * (newWidth - 2 * margin));
        }

        private static bool Stretches(Control child, Rectangle design, Size parentSize)
        {
            if (child is ButtonBase || child is CheckBox || child is RadioButton || child is PictureBox)
                return false;
            if (child.GetType().Name == "IconBox" || child.GetType().Name == "ActionButton"
                || child.GetType().Name == "LogoMark" || child.GetType().Name == "Chip" || child.GetType().Name == "StatusTag")
                return false;
            Label label = child as Label;
            if (label != null && label.AutoSize)
                return false;
            // Short pieces (a badge, a small number) keep their width
            return design.Width >= 60 || design.Width >= parentSize.Width / 3;
        }

        // A panel or list that reaches the bottom of its parent takes the extra height
        private static bool GrowsDown(Control child, Rectangle design, Size parentSize)
        {
            if (!(child is Panel) && !(child is ScrollableControl) && !(child is DataGridView))
                return false;
            return parentSize.Height - design.Bottom <= Margin && design.Height >= parentSize.Height / 4;
        }
    }
}
