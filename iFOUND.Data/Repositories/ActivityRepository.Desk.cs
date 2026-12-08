using System;
using System.Data;
using System.Data.SqlClient;

namespace iFOUND.Data
{
    public static partial class ActivityRepository
    {
        // Newest activity of one day, with the name of whoever did it
        public static DataTable GetTodayAtDesk(DateTime day, int top)
        {
            return DbHelper.GetDataTable(
                "SELECT TOP (@Top) A.LogID, A.UserID, A.Action, A.Details, A.LogDate, U.FullName " +
                "FROM ActivityLog A LEFT JOIN Users U ON A.UserID = U.UserID " +
                "WHERE A.LogDate >= @Day AND A.LogDate < DATEADD(DAY, 1, @Day) AND A.LogDate <= GETDATE() " +
                "ORDER BY A.LogDate DESC, A.LogID DESC",
                new SqlParameter("@Top", top),
                new SqlParameter("@Day", day.Date));
        }
    }
}
