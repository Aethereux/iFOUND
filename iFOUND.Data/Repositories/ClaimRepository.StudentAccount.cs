using System;
using System.Data;
using System.Data.SqlClient;

namespace iFOUND.Data
{
    public static partial class ClaimRepository
    {
        // Open claims first, then the finished ones (expired, declined, returned)
        public static DataTable GetMyClaims(int claimantID)
        {
            return DbHelper.GetDataTable(
                "SELECT C.ClaimID, C.ClaimNumber, C.Status, C.DateSubmitted, C.DateReviewed, C.DeclineReason, " +
                "I.ItemNumber, I.ItemName, T.TicketNumber, T.DateIssued, T.ExpiresOn, T.TicketStatus, " +
                "R.DateReleased, K.LockerCode, K.LockerType " +
                "FROM Claims C " +
                "INNER JOIN Items I ON C.ItemID = I.ItemID " +
                "LEFT JOIN ClaimTickets T ON T.ClaimID = C.ClaimID " +
                "LEFT JOIN Releases R ON R.ClaimID = C.ClaimID " +
                "LEFT JOIN Lockers K ON I.LockerID = K.LockerID " +
                "WHERE C.ClaimantID = @ClaimantID " +
                "ORDER BY CASE C.Status WHEN 'Approved' THEN 1 WHEN 'MoreProof' THEN 2 WHEN 'Pending' THEN 3 " +
                "WHEN 'OnHold' THEN 4 WHEN 'Expired' THEN 5 WHEN 'Declined' THEN 6 WHEN 'Returned' THEN 7 ELSE 8 END, " +
                "C.DateSubmitted DESC",
                new SqlParameter("@ClaimantID", claimantID));
        }
    }
}
