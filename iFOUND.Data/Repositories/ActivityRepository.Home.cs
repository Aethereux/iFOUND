using System;
using System.Data;
using System.Data.SqlClient;

namespace iFOUND.Data
{
    public static partial class ActivityRepository
    {
        // Item, claim and give-back events of one day, latest first.
        // The joins bring the names the home screen needs to write each event as a sentence.
        public static DataTable GetDayEvents(DateTime day, int count)
        {
            return DbHelper.GetDataTable(
                "SELECT TOP (@Count) A.LogID, A.UserID, A.Action, A.Details, A.LogDate, U.FullName AS DoneBy, " +
                "       COALESCE(LI.ItemNumber, RI.ItemNumber, CI.ItemNumber) AS ItemNumber, " +
                "       COALESCE(LI.ItemName, RI.ItemName, CI.ItemName) AS ItemName, " +
                "       CASE LK.LockerType WHEN 'Drawer' THEN 'Drawer ' ELSE 'Locker ' END + LK.LockerCode AS LockerText, " +
                "       R.SlipNumber, R.ReceivedByName, " +
                "       C.ClaimNumber, C.Status AS ClaimStatus, CU.FullName AS ClaimantName, T.TicketNumber, " +
                "       H.OnHoldName " +
                "FROM ActivityLog A " +
                "LEFT JOIN Users U ON A.UserID = U.UserID " +
                "LEFT JOIN Items LI ON A.RecordType = 'Item' AND A.RecordID = LI.ItemID " +
                "LEFT JOIN Lockers LK ON LI.LockerID = LK.LockerID " +
                "LEFT JOIN Releases R ON A.RecordType = 'Release' AND A.RecordID = R.ReleaseID " +
                "LEFT JOIN Items RI ON R.ItemID = RI.ItemID " +
                "LEFT JOIN Claims C ON A.RecordType = 'Claim' AND A.RecordID = C.ClaimID " +
                "LEFT JOIN Users CU ON C.ClaimantID = CU.UserID " +
                "LEFT JOIN Items CI ON C.ItemID = CI.ItemID " +
                "LEFT JOIN ClaimTickets T ON C.ClaimID = T.ClaimID " +
                "OUTER APPLY (SELECT TOP 1 HU.FullName AS OnHoldName " +
                "             FROM Claims HC INNER JOIN Users HU ON HC.ClaimantID = HU.UserID " +
                "             WHERE HC.ItemID = C.ItemID AND HC.Status = 'OnHold' " +
                "             ORDER BY HC.DateSubmitted) H " +
                "WHERE A.LogDate >= @Day AND A.LogDate < DATEADD(DAY, 1, @Day) " +
                "  AND A.RecordType IN ('Item', 'Claim', 'Release') " +
                "ORDER BY A.LogDate DESC, A.LogID DESC",
                new SqlParameter("@Count", count),
                new SqlParameter("@Day", day.Date));
        }
    }
}
