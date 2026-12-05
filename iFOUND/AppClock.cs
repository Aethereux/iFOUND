using System;

namespace iFOUND
{
    // Pages read the time from here instead of DateTime.Now, so the screenshot mode can
    // show the same afternoon the design shows ("Good afternoon", "5 hours ago").
    public static class AppClock
    {
        private static DateTime? fixedTime;

        public static DateTime Now
        {
            get { return fixedTime.HasValue ? fixedTime.Value : DateTime.Now; }
        }

        public static DateTime Today
        {
            get { return Now.Date; }
        }

        public static void Fix(DateTime time)
        {
            fixedTime = time;
        }
    }
}
