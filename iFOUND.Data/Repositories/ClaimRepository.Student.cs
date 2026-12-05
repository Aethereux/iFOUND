using System;
using System.Data;
using System.Data.SqlClient;

namespace iFOUND.Data
{
    public static partial class ClaimRepository
    {
        // The student's approved claim that is waiting for pickup (soonest deadline first), or null.
        // ItemName is what the student called it in their lost report, if they made one.
        public static DataRow GetPickupNotice(int claimantID)
        {
            return DbHelper.GetFirstRow(
                "SELECT TOP 1 C.ClaimNumber, T.TicketNumber, T.ExpiresOn, ISNULL(R.ItemName, I.ItemName) AS ItemName " +
                "FROM Claims C " +
                "INNER JOIN ClaimTickets T ON T.ClaimID = C.ClaimID " +
                "INNER JOIN Items I ON I.ItemID = C.ItemID " +
                "LEFT JOIN Reports R ON R.ReportID = C.ReportID " +
                "WHERE C.ClaimantID = @ClaimantID AND C.Status = 'Approved' AND T.TicketStatus = 'Active' " +
                "ORDER BY T.ExpiresOn",
                new SqlParameter("@ClaimantID", claimantID));
        }

        // Open = still counts toward the MaxOpenClaims setting (same list as usp_SubmitClaim)
        public static int GetOpenClaimCount(int claimantID)
        {
            object count = DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Claims WHERE ClaimantID = @ClaimantID " +
                "AND Status IN ('Pending', 'MoreProof', 'OnHold', 'Approved')",
                new SqlParameter("@ClaimantID", claimantID));
            return Convert.ToInt32(count);
        }
    }
}
