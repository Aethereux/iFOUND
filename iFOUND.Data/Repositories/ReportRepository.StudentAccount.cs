using System;
using System.Data;
using System.Data.SqlClient;

namespace iFOUND.Data
{
    public static partial class ReportRepository
    {
        // Lost reports with a possible match come first, since those need the student's answer
        public static DataTable GetMyReports(int userID)
        {
            return DbHelper.GetDataTable(
                "SELECT R.ReportID, R.ReportNumber, R.ReportType, R.ItemName, R.EventDate, R.Status, R.DateReported, " +
                "C.CategoryName, ISNULL(L.LocationName, R.LocationOther) AS LocationName, I.ItemNumber AS LoggedItemNumber, " +
                "(SELECT COUNT(*) FROM ReportMatches M INNER JOIN Items MI ON M.ItemID = MI.ItemID " +
                " WHERE M.ReportID = R.ReportID AND M.MatchStatus = 'Suggested' AND MI.Status IN ('InOffice', 'UnderReview')) AS SuggestedCount, " +
                "(SELECT TOP 1 CL.ClaimNumber FROM Claims CL WHERE CL.ReportID = R.ReportID ORDER BY CL.DateSubmitted DESC) AS ClaimNumber, " +
                "(SELECT TOP 1 CL.Status FROM Claims CL WHERE CL.ReportID = R.ReportID ORDER BY CL.DateSubmitted DESC) AS ClaimStatus " +
                "FROM Reports R " +
                "INNER JOIN Categories C ON R.CategoryID = C.CategoryID " +
                "LEFT JOIN Locations L ON R.LocationID = L.LocationID " +
                "LEFT JOIN Items I ON R.ItemID = I.ItemID " +
                "WHERE R.ReportedBy = @UserID " +
                "ORDER BY CASE R.ReportType WHEN 'Lost' THEN 1 ELSE 2 END, " +
                "CASE R.Status WHEN 'Cancelled' THEN 2 WHEN 'Resolved' THEN 2 ELSE 1 END, " +
                "SuggestedCount DESC, R.DateReported DESC",
                new SqlParameter("@UserID", userID));
        }

        // The item suggested for a lost report (or the one already claimed), or null.
        // A suggestion stops counting once its item went to someone else or to the archive.
        public static DataRow GetMyReportMatch(int reportID)
        {
            return DbHelper.GetFirstRow(
                "SELECT TOP 1 M.MatchStatus, I.ItemID, I.ItemNumber, I.ItemName, I.DateFound, I.Status, " +
                "C.CategoryName, L.LocationName " +
                "FROM ReportMatches M " +
                "INNER JOIN Items I ON M.ItemID = I.ItemID " +
                "INNER JOIN Categories C ON I.CategoryID = C.CategoryID " +
                "INNER JOIN Locations L ON I.FoundLocationID = L.LocationID " +
                "WHERE M.ReportID = @ReportID " +
                "AND ((M.MatchStatus = 'Suggested' AND I.Status IN ('InOffice', 'UnderReview')) OR M.MatchStatus = 'Claimed') " +
                "ORDER BY CASE M.MatchStatus WHEN 'Suggested' THEN 1 ELSE 2 END, M.DateSuggested",
                new SqlParameter("@ReportID", reportID));
        }

        public static byte[] GetMyReportPhoto(int reportID)
        {
            object value = DbHelper.ExecuteScalar(
                "SELECT Photo FROM Reports WHERE ReportID = @ReportID",
                new SqlParameter("@ReportID", reportID));
            return value == null || value == DBNull.Value ? null : (byte[])value;
        }

        // Only the student who sent the report can turn down a suggestion, and only while it is still a suggestion.
        // The report goes back to Open when no other match is left.
        public static void MarkNotMine(int reportID, int itemID, int userID)
        {
            int count = DbHelper.ExecuteNonQuery(
                "SET XACT_ABORT ON; " +
                "BEGIN TRANSACTION; " +
                "UPDATE ReportMatches SET MatchStatus = 'NotMine' " +
                "WHERE ReportID = @ReportID AND ItemID = @ItemID AND MatchStatus = 'Suggested' " +
                "AND EXISTS (SELECT 1 FROM Reports WHERE ReportID = @ReportID AND ReportedBy = @UserID); " +
                "IF @@ROWCOUNT = 1 " +
                "BEGIN " +
                "    EXEC usp_RefreshItemReports @ItemID; " +
                "    INSERT INTO ActivityLog (UserID, Action, RecordType, RecordID, Details) " +
                "    SELECT @UserID, 'NotMine', 'Report', R.ReportID, " +
                "    LEFT(N'Said ' + I.ItemNumber + N' is not the item in ' + R.ReportNumber, 500) " +
                "    FROM Reports R, Items I WHERE R.ReportID = @ReportID AND I.ItemID = @ItemID; " +
                "END " +
                "COMMIT TRANSACTION;",
                new SqlParameter("@ReportID", reportID),
                new SqlParameter("@ItemID", itemID),
                new SqlParameter("@UserID", userID));

            if (count == 0)
                throw new InvalidInputException("This match can no longer be changed.");
        }

        // Only the student who sent the report can cancel it, and only while it is still open
        public static void CancelMyReport(int reportID, int userID)
        {
            int count = DbHelper.ExecuteNonQuery(
                "SET XACT_ABORT ON; " +
                "BEGIN TRANSACTION; " +
                "UPDATE Reports SET Status = 'Cancelled' WHERE ReportID = @ReportID AND ReportedBy = @UserID " +
                "AND Status IN ('Open', 'Matched', 'NotTurnedIn'); " +
                "IF @@ROWCOUNT = 1 " +
                "INSERT INTO ActivityLog (UserID, Action, RecordType, RecordID, Details) " +
                "SELECT @UserID, 'CancelReport', 'Report', ReportID, LEFT(N'Cancelled report ' + ReportNumber + N' (' + ItemName + N')', 500) " +
                "FROM Reports WHERE ReportID = @ReportID; " +
                "COMMIT TRANSACTION;",
                new SqlParameter("@ReportID", reportID),
                new SqlParameter("@UserID", userID));

            if (count == 0)
                throw new InvalidInputException("This report can no longer be cancelled.");
        }
    }
}
