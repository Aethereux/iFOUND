using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using iFOUND.UI;

namespace iFOUND.Controls
{
    // Date field drawn like the other inputs. Type the date, or click the calendar icon to pick one.
    // (The DateTimePicker can't be colored for dark mode.)
    public class DateBox : InputBox
    {
        private static readonly CultureInfo us = CultureInfo.GetCultureInfo("en-US");
        private bool showTime = false;
        private Rectangle calendarRect;
        private ToolStripDropDown dropDown;
        private MonthCalendar calendar;

        public DateBox()
        {
            Padding = new Padding(14, 0, 40, 0);
            Placeholder = "mm/dd/yyyy";
        }

        [Category("iFOUND"), DefaultValue(false), Description("Also show and read the time, like 11/30/2026 03:00 PM.")]
        public bool ShowTime
        {
            get { return showTime; }
            set { showTime = value; Placeholder = value ? "mm/dd/yyyy hh:mm AM" : "mm/dd/yyyy"; }
        }

        // null when the box is empty or the text is not a date
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime? Value
        {
            get
            {
                DateTime value;
                if (DateTime.TryParse(Text.Trim(), us, DateTimeStyles.None, out value))
                    return value;
                return null;
            }
            set
            {
                if (value.HasValue)
                    Text = value.Value.ToString(showTime ? "MM/dd/yyyy hh:mm tt" : "MM/dd/yyyy", us);
                else
                    Text = "";
            }
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            calendarRect = new Rectangle(Width - 36, 0, 26, Height);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Painter.Icon(e.Graphics, FaIcon.Calendar, true, 14f, Enabled ? Theme.Current.Ink : Theme.Current.Ph, calendarRect);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (calendarRect.Contains(e.Location))
                Cursor = Cursors.Hand;
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button == MouseButtons.Left && calendarRect.Contains(e.Location))
                ShowCalendar();
        }

        private void ShowCalendar()
        {
            if (dropDown == null)
            {
                calendar = new MonthCalendar();
                calendar.MaxSelectionCount = 1;
                calendar.DateSelected += calendar_DateSelected;
                ToolStripControlHost host = new ToolStripControlHost(calendar);
                host.Margin = Padding.Empty;
                host.Padding = Padding.Empty;
                dropDown = new ToolStripDropDown();
                dropDown.Padding = Padding.Empty;
                dropDown.Items.Add(host);
            }
            DateTime? current = Value;
            calendar.SetDate(current.HasValue ? current.Value : AppClock.Today);
            dropDown.Show(this, new Point(0, Height));
        }

        private void calendar_DateSelected(object sender, DateRangeEventArgs e)
        {
            DateTime? current = Value;
            DateTime picked = e.Start.Date;
            // Picking a day keeps the time that was already typed
            if (showTime && current.HasValue)
                picked = picked.Add(current.Value.TimeOfDay);
            Value = picked;
            dropDown.Close();
            Focus();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && dropDown != null)
                dropDown.Dispose();
            base.Dispose(disposing);
        }
    }
}
