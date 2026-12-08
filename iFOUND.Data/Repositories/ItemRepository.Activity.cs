using System;
using System.Data;
using System.Data.SqlClient;

namespace iFOUND.Data
{
    // Numbers for the Reports page. fromDate is the start of the chosen period.
    public static partial class ItemRepository
    {
        // Logged, Returned and AverageDays (from logging to give back; NULL when nothing was returned).
        // LoggedAndReturned counts the items logged in the period that were given back, so the return rate
        // compares the same items and can't go over 100%.
        public static DataRow GetReportSummary(DateTime fromDate)
        {
            return DbHelper.GetFirstRow(
                "SELECT " +
                "(SELECT COUNT(*) FROM Items WHERE DateLogged >= @FromDate) AS Logged, " +
                "(SELECT COUNT(*) FROM Releases WHERE DateReleased >= @FromDate) AS Returned, " +
                "(SELECT COUNT(*) FROM Items I WHERE I.DateLogged >= @FromDate " +
                " AND EXISTS (SELECT 1 FROM Releases R WHERE R.ItemID = I.ItemID)) AS LoggedAndReturned, " +
                "(SELECT AVG(DATEDIFF(HOUR, I.DateLogged, R.DateReleased) / 24.0) " +
                " FROM Releases R INNER JOIN Items I ON R.ItemID = I.ItemID " +
                " WHERE R.DateReleased >= @FromDate) AS AverageDays",
                new SqlParameter("@FromDate", fromDate));
        }

        public static DataTable GetItemsByCategory(DateTime fromDate)
        {
            return DbHelper.GetDataTable(
                "SELECT C.CategoryName AS Label, COUNT(*) AS Total " +
                "FROM Items I INNER JOIN Categories C ON I.CategoryID = C.CategoryID " +
                "WHERE I.DateLogged >= @FromDate " +
                "GROUP BY C.CategoryName " +
                "ORDER BY Total DESC, C.CategoryName",
                new SqlParameter("@FromDate", fromDate));
        }

        public static DataTable GetItemsByPlace(DateTime fromDate)
        {
            return DbHelper.GetDataTable(
                "SELECT L.LocationName AS Label, COUNT(*) AS Total " +
                "FROM Items I INNER JOIN Locations L ON I.FoundLocationID = L.LocationID " +
                "WHERE I.DateLogged >= @FromDate " +
                "GROUP BY L.LocationName " +
                "ORDER BY Total DESC, L.LocationName",
                new SqlParameter("@FromDate", fromDate));
        }

        public static DataTable GetItemsNearArchive()
        {
            return DbHelper.GetDataTable(
                "SELECT ItemNumber, ItemName, ArchiveDate FROM vw_ItemsNearArchive ORDER BY ArchiveDate, ItemNumber");
        }
    }
}
