using System;
using System.Data;
using System.Data.SqlClient;

namespace iFOUND.Data
{
    public static partial class ClaimRepository
    {
        // Date the oldest claim in the review queue was sent, or null when the queue is empty
        public static DateTime? GetOldestWaitingDate()
        {
            object value = DbHelper.ExecuteScalar("SELECT MIN(DateSubmitted) FROM vw_ClaimQueue");
            if (value == null || value == DBNull.Value)
                return null;
            return Convert.ToDateTime(value);
        }

        // Approved claims whose ticket is still active, newest ticket first
        public static DataTable GetPickups()
        {
            return DbHelper.GetDataTable(
                "SELECT T.TicketNumber, T.ExpiresOn, C.ClaimNumber, U.FullName, I.ItemNumber, I.ItemName, " +
                "       CASE K.LockerType WHEN 'Drawer' THEN 'Drawer ' ELSE 'Locker ' END + K.LockerCode AS LockerText " +
                "FROM ClaimTickets T " +
                "INNER JOIN Claims C ON T.ClaimID = C.ClaimID " +
                "INNER JOIN Users U ON C.ClaimantID = U.UserID " +
                "INNER JOIN Items I ON C.ItemID = I.ItemID " +
                "LEFT JOIN Lockers K ON I.LockerID = K.LockerID " +
                "WHERE T.TicketStatus = 'Active' AND C.Status = 'Approved' " +
                "ORDER BY T.DateIssued DESC");
        }
    }
}
