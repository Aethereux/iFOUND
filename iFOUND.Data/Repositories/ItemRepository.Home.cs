using System;
using System.Data;
using System.Data.SqlClient;

namespace iFOUND.Data
{
    public static partial class ItemRepository
    {
        // One row with the counts for the admin home cards
        public static DataRow GetDashboard()
        {
            return DbHelper.GetFirstRow("SELECT * FROM vw_Dashboard");
        }

        // Items still in the office, oldest first by their archive clock. today comes from the app clock.
        public static DataTable GetLongestUnclaimed(int count, DateTime today)
        {
            return DbHelper.GetDataTable(
                "SELECT TOP (@Count) I.ItemID, I.ItemNumber, I.ItemName, I.DateFound, L.LocationName, K.LockerCode, " +
                "       CASE K.LockerType WHEN 'Drawer' THEN 'Drawer ' ELSE 'Locker ' END + K.LockerCode AS LockerText, " +
                "       DATEDIFF(DAY, ISNULL(I.KeptSince, I.DateFound), @Today) AS DaysInOffice " +
                "FROM Items I " +
                "INNER JOIN Locations L ON I.FoundLocationID = L.LocationID " +
                "LEFT JOIN Lockers K ON I.LockerID = K.LockerID " +
                "WHERE I.Status = 'InOffice' " +
                "ORDER BY ISNULL(I.KeptSince, I.DateFound), I.ItemID",
                new SqlParameter("@Count", count),
                new SqlParameter("@Today", today));
        }
    }
}
