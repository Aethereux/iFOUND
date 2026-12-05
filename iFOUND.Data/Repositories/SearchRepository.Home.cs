using System;
using System.Data;
using System.Data.SqlClient;

namespace iFOUND.Data
{
    // The Search page looks in items, claims, tickets and people with one text
    public static partial class SearchRepository
    {
        private const string LockerText =
            "CASE K.LockerType WHEN 'Drawer' THEN 'Drawer ' ELSE 'Locker ' END + K.LockerCode AS LockerText";

        public static DataTable SearchItems(string text)
        {
            return DbHelper.GetDataTable(
                "SELECT I.ItemID, I.ItemNumber, I.ItemName, I.Status, I.DateFound, C.CategoryName, L.LocationName, " +
                "       K.LockerCode, " + LockerText + " " +
                "FROM Items I " +
                "INNER JOIN Categories C ON I.CategoryID = C.CategoryID " +
                "INNER JOIN Locations L ON I.FoundLocationID = L.LocationID " +
                "LEFT JOIN Lockers K ON I.LockerID = K.LockerID " +
                "WHERE I.ItemNumber LIKE @Pattern OR I.ItemName LIKE @Pattern " +
                "   OR K.LockerCode LIKE @Pattern OR I.SerialNumber LIKE @Pattern " +
                "ORDER BY I.ItemNumber DESC",
                new SqlParameter("@Pattern", LikePattern(text)));
        }

        // Open claims first, then the closed ones
        public static DataTable SearchClaims(string text)
        {
            return DbHelper.GetDataTable(
                "SELECT CL.ClaimID, CL.ClaimNumber, CL.Status, U.FullName, U.IDNumber, I.ItemNumber, I.ItemName, " +
                "       K.LockerCode, " + LockerText + " " +
                "FROM Claims CL " +
                "INNER JOIN Users U ON CL.ClaimantID = U.UserID " +
                "INNER JOIN Items I ON CL.ItemID = I.ItemID " +
                "LEFT JOIN Lockers K ON I.LockerID = K.LockerID " +
                "WHERE CL.ClaimNumber LIKE @Pattern OR U.FullName LIKE @Pattern OR U.IDNumber LIKE @Pattern " +
                "   OR I.ItemNumber LIKE @Pattern OR I.ItemName LIKE @Pattern OR K.LockerCode LIKE @Pattern " +
                "ORDER BY CASE WHEN CL.Status IN ('Approved', 'OnHold', 'Pending', 'MoreProof') THEN 0 ELSE 1 END, " +
                "         CL.ClaimNumber",
                new SqlParameter("@Pattern", LikePattern(text)));
        }

        // Active tickets first
        public static DataTable SearchTickets(string text)
        {
            return DbHelper.GetDataTable(
                "SELECT T.TicketNumber, T.TicketStatus, T.ExpiresOn, CL.ClaimNumber, U.FullName, " +
                "       I.ItemNumber, I.ItemName, K.LockerCode, " + LockerText + " " +
                "FROM ClaimTickets T " +
                "INNER JOIN Claims CL ON T.ClaimID = CL.ClaimID " +
                "INNER JOIN Users U ON CL.ClaimantID = U.UserID " +
                "INNER JOIN Items I ON CL.ItemID = I.ItemID " +
                "LEFT JOIN Lockers K ON I.LockerID = K.LockerID " +
                "WHERE T.TicketNumber LIKE @Pattern OR U.FullName LIKE @Pattern OR U.IDNumber LIKE @Pattern " +
                "   OR I.ItemNumber LIKE @Pattern OR I.ItemName LIKE @Pattern OR K.LockerCode LIKE @Pattern " +
                "ORDER BY CASE T.TicketStatus WHEN 'Active' THEN 0 ELSE 1 END, T.TicketNumber DESC",
                new SqlParameter("@Pattern", LikePattern(text)));
        }

        public static DataTable SearchPeople(string text)
        {
            return DbHelper.GetDataTable(
                "SELECT UserID, IDNumber, FullName, Role, CourseOrDept, IsActive " +
                "FROM Users " +
                "WHERE FullName LIKE @Pattern OR IDNumber LIKE @Pattern " +
                "ORDER BY IsActive DESC, FullName",
                new SqlParameter("@Pattern", LikePattern(text)));
        }

        // % _ and [ typed by the user are searched as plain characters
        private static string LikePattern(string text)
        {
            string escaped = text.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
            return "%" + escaped + "%";
        }
    }
}
