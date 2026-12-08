using System;
using System.Data;
using System.Data.SqlClient;

namespace iFOUND.Data
{
    public static partial class ReportRepository
    {
        // Every student's report for the staff Reports page. Same columns as GetMyReports plus who sent it.
        // Found reports not turned in come first, then lost reports with a possible match, newest first.
        public static DataTable GetAllReports()
        {
            return DbHelper.GetDataTable(
                "SELECT R.ReportID, R.ReportNumber, R.ReportType, R.ItemName, R.EventDate, R.Status, R.DateReported, " +
                "C.CategoryName, ISNULL(L.LocationName, R.LocationOther) AS LocationName, I.ItemNumber AS LoggedItemNumber, " +
                "U.FullName AS ReportedByName, U.IDNumber AS ReportedByIDNumber, " +
                "(SELECT COUNT(*) FROM ReportMatches M INNER JOIN Items MI ON M.ItemID = MI.ItemID " +
                " WHERE M.ReportID = R.ReportID AND M.MatchStatus = 'Suggested' AND MI.Status IN ('InOffice', 'UnderReview')) AS SuggestedCount, " +
                "(SELECT TOP 1 CL.ClaimNumber FROM Claims CL WHERE CL.ReportID = R.ReportID ORDER BY CL.DateSubmitted DESC) AS ClaimNumber, " +
                "(SELECT TOP 1 CL.Status FROM Claims CL WHERE CL.ReportID = R.ReportID ORDER BY CL.DateSubmitted DESC) AS ClaimStatus " +
                "FROM Reports R " +
                "INNER JOIN Users U ON R.ReportedBy = U.UserID " +
                "INNER JOIN Categories C ON R.CategoryID = C.CategoryID " +
                "LEFT JOIN Locations L ON R.LocationID = L.LocationID " +
                "LEFT JOIN Items I ON R.ItemID = I.ItemID " +
                "ORDER BY CASE WHEN R.Status = 'NotTurnedIn' THEN 1 WHEN R.Status IN ('Open', 'Matched') THEN 2 ELSE 3 END, " +
                "SuggestedCount DESC, R.DateReported DESC");
        }

        // A found report not turned in yet whose item name or number matches what was typed in All items
        public static DataRow FindReportNotTurnedIn(string search)
        {
            return DbHelper.GetFirstRow(
                "SELECT TOP 1 R.ReportNumber, R.ItemName, U.FullName AS ReportedByName " +
                "FROM Reports R INNER JOIN Users U ON R.ReportedBy = U.UserID " +
                "WHERE R.ReportType = 'Found' AND R.Status = 'NotTurnedIn' " +
                "AND (R.ItemName LIKE @Like OR R.ReportNumber = @Search) " +
                "ORDER BY R.DateReported DESC",
                new SqlParameter("@Search", search),
                new SqlParameter("@Like", DbHelper.LikePattern(search)));
        }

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
