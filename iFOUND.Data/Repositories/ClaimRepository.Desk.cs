using System;
using System.Data;
using System.Data.SqlClient;

namespace iFOUND.Data
{
    public static partial class ClaimRepository
    {
        // Approved claims with an active ticket, the last approved first
        public static DataTable GetOwnersComingToPickUp()
        {
            return DbHelper.GetDataTable(
                "SELECT T.TicketNumber, T.ExpiresOn, C.ClaimNumber, U.FullName AS OwnerName, " +
                "I.ItemNumber, I.ItemName, K.LockerCode " +
                "FROM ClaimTickets T " +
                "INNER JOIN Claims C ON T.ClaimID = C.ClaimID " +
                "INNER JOIN Users U ON C.ClaimantID = U.UserID " +
                "INNER JOIN Items I ON C.ItemID = I.ItemID " +
                "LEFT JOIN Lockers K ON I.LockerID = K.LockerID " +
                "WHERE T.TicketStatus = 'Active' AND C.Status = 'Approved' " +
                "ORDER BY T.DateIssued DESC");
        }

        // Everything the give-back screen needs about one claim ticket
        public static DataRow GetTicketForGiveBack(string ticketNumber)
        {
            return DbHelper.GetFirstRow(
                "SELECT T.TicketID, T.TicketNumber, T.TicketStatus, T.ExpiresOn, " +
                "C.ClaimID, C.ClaimNumber, C.Status AS ClaimStatus, C.DateReviewed, " +
                "R.FullName AS ReviewedByName, " +
                "U.UserID AS OwnerID, U.IDNumber AS OwnerIDNumber, U.FullName AS OwnerName, " +
                "U.ContactNumber AS OwnerContact, U.CourseOrDept AS OwnerCourse, " +
                "I.ItemID, I.ItemNumber, I.ItemName, I.Status AS ItemStatus, I.SerialNumber, " +
                "K.LockerCode, K.LockerType " +
                "FROM ClaimTickets T " +
                "INNER JOIN Claims C ON T.ClaimID = C.ClaimID " +
                "INNER JOIN Users U ON C.ClaimantID = U.UserID " +
                "INNER JOIN Items I ON C.ItemID = I.ItemID " +
                "LEFT JOIN Users R ON C.ReviewedBy = R.UserID " +
                "LEFT JOIN Lockers K ON I.LockerID = K.LockerID " +
                "WHERE T.TicketNumber = @TicketNumber",
                new SqlParameter("@TicketNumber", ticketNumber));
        }
    }
}
