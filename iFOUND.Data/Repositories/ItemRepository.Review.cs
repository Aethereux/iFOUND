using System;
using System.Data;
using System.Data.SqlClient;

namespace iFOUND.Data
{
    public static partial class ItemRepository
    {
        // One row with the numbers on the status chips
        public static DataRow GetStatusCounts()
        {
            return DbHelper.GetFirstRow(
                "SELECT COUNT(*) AS AllItems, " +
                "SUM(CASE WHEN Status = 'InOffice' THEN 1 ELSE 0 END) AS InOffice, " +
                "SUM(CASE WHEN Status = 'UnderReview' THEN 1 ELSE 0 END) AS UnderReview, " +
                "SUM(CASE WHEN Status = 'ReadyPickup' THEN 1 ELSE 0 END) AS ReadyPickup, " +
                "SUM(CASE WHEN Status = 'Returned' THEN 1 ELSE 0 END) AS Returned, " +
                "SUM(CASE WHEN Status = 'Archived' THEN 1 ELSE 0 END) AS Archived " +
                "FROM Items");
        }

        // Newest first (by item number). status "" = all; TotalCount is the number of matches before TOP.
        public static DataTable SearchItems(string status, string search, int top)
        {
            return DbHelper.GetDataTable(
                "SELECT TOP (@Top) I.ItemID, I.ItemNumber, I.ItemName, C.CategoryName, I.Status, I.DateFound, " +
                "I.DateArchived, K.LockerCode, K.LockerType, R.DateReleased, COUNT(*) OVER () AS TotalCount " +
                "FROM Items I " +
                "INNER JOIN Categories C ON I.CategoryID = C.CategoryID " +
                "LEFT JOIN Lockers K ON I.LockerID = K.LockerID " +
                "LEFT JOIN Releases R ON R.ItemID = I.ItemID " +
                "WHERE (@Status = '' OR I.Status = @Status) " +
                "  AND (@Search = '' OR I.ItemName LIKE @Like " +
                "       OR I.ItemNumber LIKE @Like OR K.LockerCode LIKE @Like) " +
                "ORDER BY I.ItemNumber DESC",
                new SqlParameter("@Top", top),
                new SqlParameter("@Status", status),
                new SqlParameter("@Search", search),
                new SqlParameter("@Like", DbHelper.LikePattern(search)));
        }

        public static DataRow GetItemDetail(string itemNumber)
        {
            return DbHelper.GetFirstRow(
                "SELECT I.ItemID, I.ItemNumber, I.ItemName, C.CategoryName, I.Status, I.DateFound, " +
                "L.LocationName AS FoundAt, K.LockerCode, K.LockerType, I.DateArchived, R.DateReleased, " +
                "ISNULL(I.KeptSince, I.DateFound) AS ClockFrom, U.FullName AS LoggedByName " +
                "FROM Items I " +
                "INNER JOIN Categories C ON I.CategoryID = C.CategoryID " +
                "INNER JOIN Locations L ON I.FoundLocationID = L.LocationID " +
                "INNER JOIN Users U ON I.LoggedBy = U.UserID " +
                "LEFT JOIN Lockers K ON I.LockerID = K.LockerID " +
                "LEFT JOIN Releases R ON R.ItemID = I.ItemID " +
                "WHERE I.ItemNumber = @ItemNumber",
                new SqlParameter("@ItemNumber", itemNumber));
        }

        // Everything that happened to one item, oldest first (found, logged, claims, give back, archive)
        public static DataTable GetItemHistory(int itemID)
        {
            return DbHelper.GetDataTable(
                "SELECT I.DateFound AS EventDate, 1 AS Seq, " +
                "  CASE WHEN I.TurnedInBy = N'Not recorded' THEN N'Found ' ELSE N'Found by ' + I.TurnedInBy + N' ' END + " +
                "  CASE WHEN L.LocationName LIKE N'Room %' THEN N'in ' ELSE N'at the ' END + L.LocationName AS Details " +
                "FROM Items I INNER JOIN Locations L ON I.FoundLocationID = L.LocationID " +
                "WHERE I.ItemID = @ItemID " +
                "UNION ALL " +
                "SELECT I.DateLogged, 2, U.FullName + ISNULL(N' put it in ' + " +
                "  CASE K.LockerType WHEN 'Drawer' THEN N'Drawer ' ELSE N'Locker ' END + K.LockerCode, N' logged it') " +
                "FROM Items I INNER JOIN Users U ON I.LoggedBy = U.UserID " +
                "LEFT JOIN Lockers K ON I.LockerID = K.LockerID " +
                "WHERE I.ItemID = @ItemID " +
                "UNION ALL " +
                "SELECT CL.DateSubmitted, 3, U.FullName + N' sent a claim' " +
                "FROM Claims CL INNER JOIN Users U ON CL.ClaimantID = U.UserID " +
                "WHERE CL.ItemID = @ItemID " +
                "UNION ALL " +
                "SELECT CL.DateReviewed, 4, W.FullName + " +
                "  CASE CL.Status WHEN 'Declined' THEN N' declined ' ELSE N' approved ' END + U.FullName + N'’s claim' " +
                "FROM Claims CL INNER JOIN Users U ON CL.ClaimantID = U.UserID " +
                "INNER JOIN Users W ON CL.ReviewedBy = W.UserID " +
                "WHERE CL.ItemID = @ItemID AND CL.DateReviewed IS NOT NULL " +
                "  AND CL.Status IN ('Approved', 'Declined', 'Returned', 'Expired') " +
                "UNION ALL " +
                "SELECT R.DateReleased, 5, N'Given back to ' + R.ReceivedByName " +
                "FROM Releases R WHERE R.ItemID = @ItemID " +
                "UNION ALL " +
                "SELECT I.DateArchived, 6, N'Moved to the archive' " +
                "FROM Items I WHERE I.ItemID = @ItemID AND I.DateArchived IS NOT NULL " +
                "ORDER BY EventDate, Seq",
                new SqlParameter("@ItemID", itemID));
        }
    }
}
