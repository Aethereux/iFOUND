using System;
using System.Data;
using System.Data.SqlClient;

namespace iFOUND.Data
{
    public static partial class ReportRepository
    {
        // Found reports still waiting at the desk, oldest first so nothing is forgotten
        public static DataTable GetReportsToReceive()
        {
            return DbHelper.GetDataTable(
                "SELECT R.ReportID, R.ReportNumber, R.ItemName, R.EventDate, U.FullName AS ReportedByName, " +
                "ISNULL(L.LocationName, R.LocationOther) AS LocationName " +
                "FROM Reports R " +
                "INNER JOIN Users U ON R.ReportedBy = U.UserID " +
                "LEFT JOIN Locations L ON R.LocationID = L.LocationID " +
                "WHERE R.ReportType = 'Found' AND R.Status = 'NotTurnedIn' " +
                "ORDER BY R.DateReported");
        }

        // A found report the desk is about to log as an item
        public static DataRow GetFoundReport(string reportNumber)
        {
            return DbHelper.GetFirstRow(
                "SELECT R.ReportID, R.ReportNumber, R.ItemName, R.CategoryID, R.CategoryOther, R.LocationID, R.LocationOther, R.EventDate, " +
                "R.PublicDescription, R.HiddenDetails, R.Photo, R.Status, R.ReportType, " +
                "U.UserID AS ReportedByID, U.FullName AS ReportedByName, U.IDNumber AS ReportedByIDNumber " +
                "FROM Reports R INNER JOIN Users U ON R.ReportedBy = U.UserID " +
                "WHERE R.ReportNumber = @ReportNumber",
                new SqlParameter("@ReportNumber", reportNumber));
        }
    }
}
