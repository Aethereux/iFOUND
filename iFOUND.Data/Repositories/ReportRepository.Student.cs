using System;
using System.Data;
using System.Data.SqlClient;

namespace iFOUND.Data
{
    // Students' "I lost something" / "I found something" reports
    public static partial class ReportRepository
    {
        // Saves a new report and returns its number (RP-2026-0023).
        // A lost report is compared with the items in the office right away: same category and place,
        // found on or after the day it was lost. Any hits become suggested matches.
        // locationID is null when the student typed a place that is not on the list (locationOther).
        public static string SubmitReport(string reportType, int reportedBy, string itemName, int categoryID, string categoryOther,
            int? locationID, string locationOther, DateTime eventDate, string publicDescription, string hiddenDetails, byte[] photo, string handedTo, string handedToPlace)
        {
            SqlParameter outNumber = DbHelper.Output("@ReportNumber", SqlDbType.VarChar, 15);

            DbHelper.ExecuteNonQuery(
                "SET XACT_ABORT ON; " +
                "DECLARE @v_Prefix VARCHAR(8), @v_Next INT, @v_ReportID INT, @v_Matches INT; " +
                "BEGIN TRY " +
                "    BEGIN TRANSACTION; " +
                "    SET @v_Prefix = 'RP-' + CAST(YEAR(GETDATE()) AS VARCHAR(4)) + '-'; " +
                "    SELECT @v_Next = ISNULL(MAX(CAST(SUBSTRING(ReportNumber, 9, 7) AS INT)), 0) + 1 " +
                "    FROM Reports WITH (UPDLOCK, HOLDLOCK) WHERE ReportNumber LIKE @v_Prefix + '%'; " +
                "    SET @ReportNumber = @v_Prefix + FORMAT(@v_Next, '0000'); " +
                "    INSERT INTO Reports (ReportNumber, ReportType, ReportedBy, ItemName, CategoryID, CategoryOther, LocationID, " +
                "                         LocationOther, EventDate, PublicDescription, HiddenDetails, Photo, HandedTo, HandedToPlace, Status) " +
                "    VALUES (@ReportNumber, @ReportType, @ReportedBy, @ItemName, @CategoryID, @CategoryOther, @LocationID, " +
                "            @LocationOther, @EventDate, " +
                "            @PublicDescription, @HiddenDetails, @Photo, @HandedTo, @HandedToPlace, " +
                "            CASE @ReportType WHEN 'Lost' THEN 'Open' ELSE 'NotTurnedIn' END); " +
                "    SET @v_ReportID = SCOPE_IDENTITY(); " +
                "    IF @ReportType = 'Lost' " +
                "    BEGIN " +
                "        INSERT INTO ReportMatches (ReportID, ItemID) " +
                "        SELECT @v_ReportID, ItemID FROM Items " +
                "        WHERE CategoryID = @CategoryID AND FoundLocationID = @LocationID " +
                "          AND DateFound >= CAST(@EventDate AS DATE) AND Status IN ('InOffice', 'UnderReview'); " +
                "        SET @v_Matches = @@ROWCOUNT; " +
                "        IF @v_Matches > 0 " +
                "            UPDATE Reports SET Status = 'Matched' WHERE ReportID = @v_ReportID; " +
                "    END " +
                "    INSERT INTO ActivityLog (UserID, Action, RecordType, RecordID, Details) " +
                "    VALUES (@ReportedBy, CASE @ReportType WHEN 'Lost' THEN 'ReportLost' ELSE 'ReportFound' END, 'Report', @v_ReportID, " +
                "            LEFT(N'Reported ' + CASE @ReportType WHEN 'Lost' THEN N'losing ' ELSE N'finding ' END " +
                "                 + @ItemName + N' (' + @ReportNumber + N')', 500)); " +
                "    COMMIT TRANSACTION; " +
                "END TRY " +
                "BEGIN CATCH " +
                "    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION; " +
                "    THROW; " +
                "END CATCH",
                new SqlParameter("@ReportType", reportType),
                new SqlParameter("@ReportedBy", reportedBy),
                new SqlParameter("@ItemName", itemName),
                new SqlParameter("@CategoryID", categoryID),
                new SqlParameter("@CategoryOther", (object)categoryOther ?? DBNull.Value),
                new SqlParameter("@LocationID", (object)locationID ?? DBNull.Value),
                new SqlParameter("@LocationOther", (object)locationOther ?? DBNull.Value),
                new SqlParameter("@EventDate", eventDate),
                new SqlParameter("@PublicDescription", (object)publicDescription ?? DBNull.Value),
                new SqlParameter("@HiddenDetails", (object)hiddenDetails ?? DBNull.Value),
                new SqlParameter("@Photo", SqlDbType.VarBinary, -1) { Value = (object)photo ?? DBNull.Value },
                new SqlParameter("@HandedTo", (object)handedTo ?? DBNull.Value),
                new SqlParameter("@HandedToPlace", (object)handedToPlace ?? DBNull.Value),
                outNumber);

            return outNumber.Value.ToString();
        }

        // Only the student's own report, so one student can't open another's
        public static DataRow GetReport(string reportNumber, int reportedBy)
        {
            return DbHelper.GetFirstRow(
                "SELECT ReportID, ReportNumber, ReportType, ItemName, CategoryID, CategoryOther, LocationID, LocationOther, " +
                "EventDate, PublicDescription, HiddenDetails, HandedTo, HandedToPlace, Status, " +
                "CASE WHEN Photo IS NULL THEN 0 ELSE 1 END AS HasPhoto " +
                "FROM Reports WHERE ReportNumber = @ReportNumber AND ReportedBy = @ReportedBy",
                new SqlParameter("@ReportNumber", reportNumber),
                new SqlParameter("@ReportedBy", reportedBy));
        }

        // A report can be changed until the item is turned in or the student got it back.
        // photo = null keeps the photo that is already saved.
        // A changed lost report is compared with the items in the office again, the same way as a new one:
        // suggestions that no longer fit are dropped and new ones are added. Answers the student gave
        // (Not mine, Claimed) stay.
        public static void UpdateReport(int reportID, int reportedBy, string itemName, int categoryID, string categoryOther,
            int? locationID, string locationOther, DateTime eventDate, string publicDescription, string hiddenDetails, byte[] photo, string handedTo, string handedToPlace)
        {
            int rows = DbHelper.ExecuteNonQuery(
                "SET XACT_ABORT ON; " +
                "BEGIN TRY " +
                "    BEGIN TRANSACTION; " +
                "    UPDATE Reports SET ItemName = @ItemName, CategoryID = @CategoryID, CategoryOther = @CategoryOther, " +
                "    LocationID = @LocationID, LocationOther = @LocationOther, " +
                "    EventDate = @EventDate, PublicDescription = @PublicDescription, HiddenDetails = @HiddenDetails, " +
                "    Photo = ISNULL(@Photo, Photo), HandedTo = @HandedTo, HandedToPlace = @HandedToPlace " +
                "    WHERE ReportID = @ReportID AND ReportedBy = @ReportedBy AND Status IN ('Open', 'Matched', 'NotTurnedIn'); " +
                "    IF @@ROWCOUNT = 1 " +
                "    BEGIN " +
                "        IF EXISTS (SELECT 1 FROM Reports WHERE ReportID = @ReportID AND ReportType = 'Lost') " +
                "        BEGIN " +
                "            DELETE FROM ReportMatches " +
                "            WHERE ReportID = @ReportID AND MatchStatus = 'Suggested' " +
                "              AND ItemID NOT IN (SELECT ItemID FROM Items " +
                "                                 WHERE CategoryID = @CategoryID AND FoundLocationID = @LocationID " +
                "                                   AND DateFound >= CAST(@EventDate AS DATE) AND Status IN ('InOffice', 'UnderReview')); " +
                "            INSERT INTO ReportMatches (ReportID, ItemID) " +
                "            SELECT @ReportID, ItemID FROM Items " +
                "            WHERE CategoryID = @CategoryID AND FoundLocationID = @LocationID " +
                "              AND DateFound >= CAST(@EventDate AS DATE) AND Status IN ('InOffice', 'UnderReview') " +
                "              AND ItemID NOT IN (SELECT ItemID FROM ReportMatches WHERE ReportID = @ReportID); " +
                "            UPDATE Reports " +
                "            SET Status = CASE WHEN EXISTS (SELECT 1 FROM ReportMatches " +
                "                                           WHERE ReportID = @ReportID AND MatchStatus IN ('Suggested', 'Claimed')) " +
                "                              THEN 'Matched' ELSE 'Open' END " +
                "            WHERE ReportID = @ReportID; " +
                "        END " +
                "        INSERT INTO ActivityLog (UserID, Action, RecordType, RecordID, Details) " +
                "        SELECT @ReportedBy, 'EditReport', 'Report', ReportID, " +
                "               LEFT(N'Changed report ' + ReportNumber + N' (' + ItemName + N')', 500) " +
                "        FROM Reports WHERE ReportID = @ReportID; " +
                "    END " +
                "    COMMIT TRANSACTION; " +
                "END TRY " +
                "BEGIN CATCH " +
                "    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION; " +
                "    THROW; " +
                "END CATCH",
                new SqlParameter("@ItemName", itemName),
                new SqlParameter("@CategoryID", categoryID),
                new SqlParameter("@CategoryOther", (object)categoryOther ?? DBNull.Value),
                new SqlParameter("@LocationID", (object)locationID ?? DBNull.Value),
                new SqlParameter("@LocationOther", (object)locationOther ?? DBNull.Value),
                new SqlParameter("@EventDate", eventDate),
                new SqlParameter("@PublicDescription", (object)publicDescription ?? DBNull.Value),
                new SqlParameter("@HiddenDetails", (object)hiddenDetails ?? DBNull.Value),
                new SqlParameter("@Photo", SqlDbType.VarBinary, -1) { Value = (object)photo ?? DBNull.Value },
                new SqlParameter("@HandedTo", (object)handedTo ?? DBNull.Value),
                new SqlParameter("@HandedToPlace", (object)handedToPlace ?? DBNull.Value),
                new SqlParameter("@ReportID", reportID),
                new SqlParameter("@ReportedBy", reportedBy));

            if (rows == 0)
                throw new InvalidInputException("This report can’t be changed anymore. The office already has the item.");
        }

        // Newest suggested match on one of the student's open lost reports, for the home page notice
        public static DataRow GetMatchNotice(int reportedBy)
        {
            return DbHelper.GetFirstRow(
                "SELECT TOP 1 R.ReportNumber, R.ItemName AS ReportItemName, I.ItemNumber, I.ItemName, " +
                "I.PublicDescription, L.LocationName AS FoundAt " +
                "FROM ReportMatches M " +
                "INNER JOIN Reports R ON R.ReportID = M.ReportID " +
                "INNER JOIN Items I ON I.ItemID = M.ItemID " +
                "INNER JOIN Locations L ON L.LocationID = I.FoundLocationID " +
                "WHERE R.ReportedBy = @ReportedBy AND R.ReportType = 'Lost' AND R.Status IN ('Open', 'Matched') " +
                "AND M.MatchStatus = 'Suggested' AND I.Status IN ('InOffice', 'UnderReview') " +
                "ORDER BY M.DateSuggested DESC",
                new SqlParameter("@ReportedBy", reportedBy));
        }

        // The student's report that still waits on something, for the home page notice:
        // a found item they still have to bring in comes first, then the newest lost report with no match yet.
        // OpenCount is how many of their reports are still open.
        public static DataRow GetReportNotice(int reportedBy)
        {
            return DbHelper.GetFirstRow(
                "SELECT TOP 1 R.ReportNumber, R.ReportType, R.ItemName, R.Status, " +
                "(SELECT COUNT(*) FROM Reports O WHERE O.ReportedBy = @ReportedBy AND O.Status IN ('Open', 'Matched', 'NotTurnedIn')) AS OpenCount " +
                "FROM Reports R " +
                "WHERE R.ReportedBy = @ReportedBy AND (R.Status = 'NotTurnedIn' OR (R.ReportType = 'Lost' AND R.Status = 'Open')) " +
                "ORDER BY CASE R.Status WHEN 'NotTurnedIn' THEN 1 ELSE 2 END, R.DateReported DESC",
                new SqlParameter("@ReportedBy", reportedBy));
        }

        // The student's open lost report that was matched to this item, so the claim form can start from it
        public static DataRow GetLostReportForItem(int reportedBy, int itemID)
        {
            return DbHelper.GetFirstRow(
                "SELECT TOP 1 R.ReportID, R.ReportNumber, R.LocationID, R.LocationOther, R.EventDate, R.HiddenDetails " +
                "FROM ReportMatches M INNER JOIN Reports R ON R.ReportID = M.ReportID " +
                "INNER JOIN Items I ON I.ItemID = M.ItemID AND I.Status IN ('InOffice', 'UnderReview') " +
                "WHERE M.ItemID = @ItemID AND R.ReportedBy = @ReportedBy AND R.ReportType = 'Lost' " +
                "AND R.Status IN ('Open', 'Matched') AND M.MatchStatus = 'Suggested' " +
                "ORDER BY M.DateSuggested DESC",
                new SqlParameter("@ItemID", itemID),
                new SqlParameter("@ReportedBy", reportedBy));
        }
    }
}
