using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using iFOUND.UI;

namespace iFOUND.Controls
{
    // DataGridView styled like the design tables. A column whose Tag is "ItemStatus", "ClaimStatus"
    // or "Tag" shows its value as a status tag (the cell holds the database code, e.g. InOffice).
    public class ThemedGrid : DataGridView
    {
        public ThemedGrid()
        {
            DoubleBuffered = true;
            BorderStyle = BorderStyle.None;
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            RowHeadersVisible = false;
            AllowUserToAddRows = false;
            AllowUserToDeleteRows = false;
            AllowUserToResizeRows = false;
            AllowUserToOrderColumns = false;
            ReadOnly = true;
            MultiSelect = false;
            SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            EnableHeadersVisualStyles = false;
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            ColumnHeadersHeight = 40;
            RowTemplate.Height = 44;
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            StandardTab = true;
            Theme.ThemeChanged += Theme_ThemeChanged;
            ApplyTheme();
        }

        private void Theme_ThemeChanged(object sender, EventArgs e)
        {
            ApplyTheme();
        }

        public void ApplyTheme()
        {
            Palette p = Theme.Current;
            BackgroundColor = p.Surface;
            GridColor = p.Line;

            ColumnHeadersDefaultCellStyle.BackColor = p.Surface2;
            ColumnHeadersDefaultCellStyle.ForeColor = p.Ink2;
            ColumnHeadersDefaultCellStyle.SelectionBackColor = p.Surface2;
            ColumnHeadersDefaultCellStyle.SelectionForeColor = p.Ink2;
            ColumnHeadersDefaultCellStyle.Font = AppFonts.Get(AppFonts.RubikMedium, 13f);
            ColumnHeadersDefaultCellStyle.Padding = new Padding(12, 0, 8, 0);

            DefaultCellStyle.BackColor = p.Surface;
            DefaultCellStyle.ForeColor = p.Ink;
            DefaultCellStyle.SelectionBackColor = p.Sel;
            DefaultCellStyle.SelectionForeColor = p.Ink;
            DefaultCellStyle.Font = AppFonts.Get(AppFonts.Nunito, 14f);
            DefaultCellStyle.Padding = new Padding(12, 0, 8, 0);
            AlternatingRowsDefaultCellStyle.BackColor = p.Surface;

            if (IsHandleCreated)
                Theme.ApplyScrollBars(this);
            Invalidate();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Theme.ApplyScrollBars(this);
        }

        protected override void OnCellPainting(DataGridViewCellPaintingEventArgs e)
        {
            base.OnCellPainting(e);
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value == null || e.Value == DBNull.Value)
                return;

            string kind = Columns[e.ColumnIndex].Tag as string;
            if (kind != "ItemStatus" && kind != "ClaimStatus" && kind != "Tag")
                return;

            e.PaintBackground(e.CellBounds, true);

            TagStatus status;
            string text;
            if (kind == "ItemStatus")
            {
                status = StatusTag.FromItemStatus(e.Value.ToString());
                text = StatusTag.LabelFor(status);
            }
            else if (kind == "ClaimStatus")
            {
                status = StatusTag.FromClaimStatus(e.Value.ToString());
                text = StatusTag.LabelFor(status);
            }
            else
            {
                text = e.Value.ToString();
                status = TagStatus.Archived;
                foreach (TagStatus s in Enum.GetValues(typeof(TagStatus)))
                {
                    if (StatusTag.LabelFor(s) == text)
                        status = s;
                }
            }

            Color ink, back;
            StatusTag.GetColors(status, out ink, out back);
            Font font = AppFonts.Get(AppFonts.RubikSemiBold, 12f);
            Size size = TextRenderer.MeasureText(e.Graphics, text, font, Size.Empty, TextFormatFlags.NoPadding);
            Rectangle tag = new Rectangle(e.CellBounds.X + 12, e.CellBounds.Y + (e.CellBounds.Height - size.Height - 6) / 2, size.Width + 16, size.Height + 6);
            Painter.Box(e.Graphics, tag, back, Color.Transparent, 0, 4, false);
            TextRenderer.DrawText(e.Graphics, text, font, tag, ink, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            e.Handled = true;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                Theme.ThemeChanged -= Theme_ThemeChanged;
            base.Dispose(disposing);
        }
    }
}
