using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace iFOUND.Data
{
    // The activity log: who did what and when
    public static partial class ActivityRepository
    {
        // Every filter is optional. userID = one person only, studentsOnly = any student,
        // what = the "What" drop-down text, search = part of the details or the person's name.
        public static DataTable GetActivity(int? userID, bool studentsOnly, string what, string search,
                                            DateTime? fromDate, DateTime? toDate)
        {
            List<SqlParameter> parameters = new List<SqlParameter>();
            string sql =
                "SELECT A.LogID, A.LogDate, A.Action, A.Details, A.IsOverride, " +
                "ISNULL(U.FullName, 'iFOUND') AS FullName, ISNULL(U.Role, 'System') AS Role " +
                "FROM ActivityLog A " +
                "LEFT JOIN Users U ON A.UserID = U.UserID " +
                "WHERE 1 = 1";

            if (userID.HasValue)
            {
                sql += " AND A.UserID = @UserID";
                parameters.Add(new SqlParameter("@UserID", userID.Value));
            }
            if (studentsOnly)
                sql += " AND U.Role = 'Student'";

            switch (what)
            {
                case "Logged items": sql += " AND A.Action IN ('LogItem', 'EditItem')"; break;
                case "Claims": sql += " AND A.Action IN ('SubmitClaim', 'ApproveClaim', 'DeclineClaim', 'AskMoreProof', 'ExpireTicket')"; break;
                case "Gave back": sql += " AND A.Action IN ('GiveBack', 'GiveBackOverride')"; break;
                case "Overrides": sql += " AND A.IsOverride = 1"; break;
                case "Moved to archive": sql += " AND A.Action = 'ArchiveItem'"; break;
                case "Accounts": sql += " AND A.Action IN ('CreateAccount', 'CreateAccounts', 'UpdateAccount', 'ResetPassword', 'DeactivateUser', 'ReactivateUser')"; break;
                case "Settings": sql += " AND A.Action = 'ChangeSetting'"; break;
            }

            if (!string.IsNullOrEmpty(search))
            {
                sql += " AND (A.Details LIKE @Search OR U.FullName LIKE @Search)";
                parameters.Add(new SqlParameter("@Search", DbHelper.LikePattern(search)));
            }
            if (fromDate.HasValue)
            {
                sql += " AND A.LogDate >= @FromDate";
                parameters.Add(new SqlParameter("@FromDate", fromDate.Value.Date));
            }
            if (toDate.HasValue)
            {
                sql += " AND A.LogDate < @ToDate";
                parameters.Add(new SqlParameter("@ToDate", toDate.Value.Date.AddDays(1)));
            }

            sql += " ORDER BY A.LogDate DESC, A.LogID DESC";
            return DbHelper.GetDataTable(sql, parameters.ToArray());
        }

        // Admins and faculty who have done something, for the "Who" drop-down
        public static DataTable GetStaffInLog()
        {
            return DbHelper.GetDataTable(
                "SELECT U.UserID, U.FullName, U.Role FROM Users U " +
                "WHERE U.Role IN ('Admin', 'Faculty') " +
                "AND EXISTS (SELECT 1 FROM ActivityLog A WHERE A.UserID = U.UserID) " +
                "ORDER BY U.Role, U.FullName");
        }
    }
}
