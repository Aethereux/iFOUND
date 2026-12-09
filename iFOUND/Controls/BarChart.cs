using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using iFOUND.UI;

namespace iFOUND.Controls
{
    public enum BarChartStyle
    {
        Axis,      // label, bar and value with a 0..max scale underneath
        Ranked     // numbered list with a short bar next to each value
    }

    // Horizontal bar chart drawn with GDI+. Set DataSource to a DataTable with a text column
    // (LabelColumn) and a number column (ValueColumn); the chart sets its own height.
    public partial class BarChart : UserControl
    {
        private DataTable dataSource;
        private string labelColumn = "Label";
        private string valueColumn = "Total";
        private BarChartStyle chartStyle = BarChartStyle.Axis;
        private int rowHeight = 36;
        private int labelWidth = 112;
        private int tickStep = 3;
        private ColorRole barRole = ColorRole.Pri;

        public BarChart()
        {
            InitializeComponent();
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DataTable DataSource
        {
            get { return dataSource; }
            set
            {
                dataSource = value;
                Height = GetChartHeight();
                Invalidate();
            }
        }

        [Category("iFOUND"), DefaultValue("Label"), Description("Column with the text for each bar.")]
        public string LabelColumn
        {
            get { return labelColumn; }
            set { labelColumn = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue("Total"), Description("Column with the number for each bar.")]
        public string ValueColumn
        {
            get { return valueColumn; }
            set { valueColumn = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(BarChartStyle.Axis)]
        public BarChartStyle ChartStyle
        {
            get { return chartStyle; }
            set { chartStyle = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(36)]
        public int RowHeight
        {
            get { return rowHeight; }
            set { rowHeight = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(112), Description("Space for the labels before the bars (Axis style).")]
        public int LabelWidth
        {
            get { return labelWidth; }
            set { labelWidth = value; Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(3), Description("Distance between the numbers on the scale (Axis style).")]
        public int TickStep
        {
            get { return tickStep; }
            set { tickStep = Math.Max(1, value); Invalidate(); }
        }

        [Category("iFOUND"), DefaultValue(ColorRole.Pri)]
        public ColorRole BarRole
        {
            get { return barRole; }
            set { barRole = value; Invalidate(); }
        }

        public int GetChartHeight()
        {
            int rows = dataSource == null ? 0 : dataSource.Rows.Count;
            if (chartStyle == BarChartStyle.Axis)
                return rows * rowHeight + 22;
            return rows * rowHeight;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Theme.ThemeChanged += Theme_ThemeChanged;
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            Theme.ThemeChanged -= Theme_ThemeChanged;
            base.OnHandleDestroyed(e);
        }

        private void Theme_ThemeChanged(object sender, EventArgs e)
        {
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            using (SolidBrush back = new SolidBrush(BackColor))
                e.Graphics.FillRectangle(back, ClientRectangle);
            DrawChart(e.Graphics, ClientRectangle, Theme.Current);
        }

        // Also used for printing, where the light palette is passed in
        public void DrawChart(Graphics g, Rectangle bounds, Palette p)
        {
            if (dataSource == null || dataSource.Rows.Count == 0)
                return;

            if (chartStyle == BarChartStyle.Axis)
                DrawAxisChart(g, bounds, p);
            else
                DrawRankedChart(g, bounds, p);
        }

        private int GetValue(DataRow row)
        {
            return row[valueColumn] == DBNull.Value ? 0 : Convert.ToInt32(row[valueColumn]);
        }

        private int GetMaxValue()
        {
            int max = 0;
            foreach (DataRow row in dataSource.Rows)
                max = Math.Max(max, GetValue(row));
            return max;
        }

        private void DrawAxisChart(Graphics g, Rectangle bounds, Palette p)
        {
            int rows = dataSource.Rows.Count;
            int plotLeft = bounds.X + labelWidth;
            int plotWidth = bounds.Width - labelWidth - 28;
            int plotHeight = rows * rowHeight;

            // Round the scale up to the next tick, e.g. 11 -> 12
            int scaleMax = (GetMaxValue() + tickStep - 1) / tickStep * tickStep;
            if (scaleMax == 0)
                scaleMax = tickStep;

            Font tickFont = AppFonts.Get(AppFonts.Nunito, 12f);
            for (int value = 0; value <= scaleMax; value += tickStep)
            {
                int x = plotLeft + (int)Math.Round((double)value / scaleMax * plotWidth);
                using (SolidBrush brush = new SolidBrush(value == 0 ? p.Ink2 : p.Line))
                    g.FillRectangle(brush, x, bounds.Y, 1, plotHeight);

                string text = value.ToString();
                Size size = TextRenderer.MeasureText(g, text, tickFont, Size.Empty, TextFormatFlags.NoPadding);
                TextRenderer.DrawText(g, text, tickFont, new Point(x - size.Width / 2, bounds.Y + plotHeight + 4), p.Ink2, TextFormatFlags.NoPadding);
            }

            Font labelFont = AppFonts.Get(AppFonts.Nunito, 14f);
            Font valueFont = AppFonts.Get(AppFonts.RubikSemiBold, 13.5f);
            for (int i = 0; i < rows; i++)
            {
                DataRow row = dataSource.Rows[i];
                int value = GetValue(row);
                int top = bounds.Y + i * rowHeight;
                Rectangle rowRect = new Rectangle(bounds.X, top, labelWidth, rowHeight);
                TextRenderer.DrawText(g, row[labelColumn].ToString(), labelFont, rowRect, p.Ink,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);

                float barWidth = (float)value / scaleMax * plotWidth;
                RectangleF bar = new RectangleF(plotLeft, top + (rowHeight - 18) / 2, barWidth, 18);
                FillBar(g, bar, p.Get(barRole), false);

                Rectangle valueRect = new Rectangle(plotLeft + (int)Math.Round(barWidth) + 8, top, 40, rowHeight);
                TextRenderer.DrawText(g, value.ToString(), valueFont, valueRect, p.Ink,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding);
            }
        }

        private void DrawRankedChart(Graphics g, Rectangle bounds, Palette p)
        {
            int rows = dataSource.Rows.Count;
            int max = Math.Max(1, GetMaxValue());
            Font rankFont = AppFonts.Get(AppFonts.RubikSemiBold, 13f);
            Font labelFont = AppFonts.Get(AppFonts.Nunito, 14f);
            Font valueFont = AppFonts.Get(AppFonts.RubikSemiBold, 14f);
            // The track is a quarter of the width, at least 100px as in the design
            int trackWidth = Math.Max(100, bounds.Width / 4);
            int valueLeft = bounds.Right - 24;
            int trackLeft = valueLeft - 12 - trackWidth;

            for (int i = 0; i < rows; i++)
            {
                DataRow row = dataSource.Rows[i];
                int value = GetValue(row);
                int top = bounds.Y + i * rowHeight;

                if (i > 0)
                {
                    using (SolidBrush line = new SolidBrush(p.Line))
                        g.FillRectangle(line, bounds.X, top, bounds.Width, 1);
                }

                TextRenderer.DrawText(g, (i + 1).ToString(), rankFont, new Rectangle(bounds.X, top, 22, rowHeight), p.Ink2,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding);
                TextRenderer.DrawText(g, row[labelColumn].ToString(), labelFont, new Rectangle(bounds.X + 34, top, trackLeft - bounds.X - 46, rowHeight), p.Ink,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);

                RectangleF track = new RectangleF(trackLeft, top + (rowHeight - 8) / 2f, trackWidth, 8);
                FillBar(g, track, p.Surface2, true);
                FillBar(g, new RectangleF(track.X, track.Y, (float)trackWidth * value / max, 8), p.Get(barRole), true);

                TextRenderer.DrawText(g, value.ToString(), valueFont, new Rectangle(valueLeft, top, 24, rowHeight), p.Ink,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Right | TextFormatFlags.NoPadding);
            }
        }

        // Bars have rounded ends on the right; roundLeft also rounds the start
        private void FillBar(Graphics g, RectangleF r, Color color, bool roundLeft)
        {
            if (r.Width <= 0)
                return;
            float radius = Math.Min(4f, Math.Min(r.Width / 2, r.Height / 2));
            float d = radius * 2;
            using (GraphicsPath path = new GraphicsPath())
            using (SolidBrush brush = new SolidBrush(color))
            {
                if (roundLeft)
                {
                    path.AddArc(r.X, r.Y, d, d, 180, 90);
                }
                else
                {
                    path.AddLine(r.X, r.Y, r.X, r.Y);
                }
                path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
                path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
                if (roundLeft)
                    path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
                else
                    path.AddLine(r.X, r.Bottom, r.X, r.Bottom);
                path.CloseFigure();

                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.FillPath(brush, path);
                g.SmoothingMode = SmoothingMode.None;
            }
        }
    }
}
