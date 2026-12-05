using System;
using System.Data;
using System.Data.SqlClient;

namespace iFOUND.Data
{
    public static partial class ClaimRepository
    {
        // Claims waiting for review, oldest first
        public static DataTable GetWaitingClaims()
        {
            return DbHelper.GetDataTable(
                "SELECT ClaimID, ClaimNumber, Status, DateSubmitted, ClaimantName, ItemID, ItemNumber, ItemName, OtherClaimsOnItem " +
                "FROM vw_ClaimQueue ORDER BY DateSubmitted");
        }

        // "Approved" also shows claims that were picked up or whose ticket expired; newest decision first
        public static DataTable GetReviewedClaims(string show)
        {
            return DbHelper.GetDataTable(
                "SELECT CL.ClaimID, CL.ClaimNumber, CL.Status, CL.DateSubmitted, U.FullName AS ClaimantName, " +
                "I.ItemID, I.ItemNumber, I.ItemName, 0 AS OtherClaimsOnItem " +
                "FROM Claims CL " +
                "INNER JOIN Users U ON CL.ClaimantID = U.UserID " +
                "INNER JOIN Items I ON CL.ItemID = I.ItemID " +
                "WHERE (@Show = 'Approved' AND CL.Status IN ('Approved', 'Returned', 'Expired')) " +
                "   OR (@Show = 'Declined' AND CL.Status = 'Declined') " +
                "ORDER BY CL.DateReviewed DESC, CL.DateSubmitted DESC",
                new SqlParameter("@Show", show));
        }

        public static DataRow GetClaimDetail(string claimNumber)
        {
            return DbHelper.GetFirstRow(
                "SELECT CL.ClaimID, CL.ClaimNumber, CL.Status, CL.DateSubmitted, CL.OwnerDetails, CL.MarksMatch, " +
                "CL.PlaceDateOk, CL.DescriptionOk, CL.IDChecked, CL.DeclineReason, CL.LostLocationID, CL.LostLocationOther, CL.DateLost, " +
                "U.UserID AS ClaimantID, U.FullName AS ClaimantName, U.IDNumber AS ClaimantIDNumber, U.CourseOrDept, " +
                "U.ContactNumber, I.ItemID, I.ItemNumber, I.ItemName, I.HiddenDetails, I.DateFound, " +
                "I.FoundLocationID, L.LocationName AS FoundAt, K.LockerCode, K.LockerType " +
                "FROM Claims CL " +
                "INNER JOIN Users U ON CL.ClaimantID = U.UserID " +
                "INNER JOIN Items I ON CL.ItemID = I.ItemID " +
                "INNER JOIN Locations L ON I.FoundLocationID = L.LocationID " +
                "LEFT JOIN Lockers K ON I.LockerID = K.LockerID " +
                "WHERE CL.ClaimNumber = @ClaimNumber",
                new SqlParameter("@ClaimNumber", claimNumber));
        }

        // Everyone who says the item is theirs and is still waiting, oldest first
        public static DataTable GetOpenClaimsOnItem(int itemID)
        {
            return DbHelper.GetDataTable(
                "SELECT CL.ClaimNumber, U.FullName AS ClaimantName " +
                "FROM Claims CL INNER JOIN Users U ON CL.ClaimantID = U.UserID " +
                "WHERE CL.ItemID = @ItemID AND CL.Status IN ('Pending', 'MoreProof') " +
                "ORDER BY CL.DateSubmitted",
                new SqlParameter("@ItemID", itemID));
        }

        // Newest claim on an item that is not finished yet (for the strip on All items)
        public static DataTable GetActiveClaimsForItem(int itemID)
        {
            return DbHelper.GetDataTable(
                "SELECT CL.ClaimNumber, CL.Status, U.FullName AS ClaimantName, T.TicketNumber, T.ExpiresOn " +
                "FROM Claims CL " +
                "INNER JOIN Users U ON CL.ClaimantID = U.UserID " +
                "LEFT JOIN ClaimTickets T ON T.ClaimID = CL.ClaimID AND T.TicketStatus = 'Active' " +
                "WHERE CL.ItemID = @ItemID AND CL.Status IN ('Pending', 'MoreProof', 'Approved') " +
                "ORDER BY CASE CL.Status WHEN 'Approved' THEN 0 ELSE 1 END, CL.DateSubmitted",
                new SqlParameter("@ItemID", itemID));
        }

        public static string GetClaimStatus(string claimNumber)
        {
            object value = DbHelper.ExecuteScalar(
                "SELECT Status FROM Claims WHERE ClaimNumber = @ClaimNumber",
                new SqlParameter("@ClaimNumber", claimNumber));
            return value == null ? null : value.ToString();
        }
    }
}
