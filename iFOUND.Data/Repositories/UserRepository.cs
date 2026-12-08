using System;
using System.Data;
using System.Data.SqlClient;

namespace iFOUND.Data
{
    public static partial class UserRepository
    {
        private const int MaxFailedSignIns = 5;
        private const int LockMinutes = 5;

        // Returns the user, or throws InvalidInputException with a message for the sign-in screen
        public static User SignIn(string idNumber, string password)
        {
            DataRow row = DbHelper.GetFirstRow(
                "SELECT UserID, IDNumber, FullName, Role, CourseOrDept, ContactNumber, Email, PasswordHash, PasswordSalt, " +
                "MustChangePassword, FailedSignIns, LockedUntil, Theme, IsActive FROM Users WHERE IDNumber = @IDNumber",
                new SqlParameter("@IDNumber", idNumber));

            if (row == null)
                throw new InvalidInputException("We couldn’t find that student or employee number. Check it, or ask the Lost & Found Office.");

            if (!Convert.ToBoolean(row["IsActive"]))
                throw new InvalidInputException("This account is turned off. Ask the Lost & Found Office to turn it back on.");

            if (row["LockedUntil"] != DBNull.Value && Convert.ToDateTime(row["LockedUntil"]) > DateTime.Now)
                throw new InvalidInputException("Too many wrong tries. Wait 5 minutes, then try again.");

            int userID = Convert.ToInt32(row["UserID"]);
            if (!PasswordHelper.Verify(password, (byte[])row["PasswordHash"], (byte[])row["PasswordSalt"]))
            {
                // Lock after the 5th wrong password in a row. Once a lock has ended, counting starts over.
                DbHelper.ExecuteNonQuery(
                    "DECLARE @v_Failed INT; " +
                    "SELECT @v_Failed = CASE WHEN LockedUntil <= GETDATE() THEN 0 ELSE FailedSignIns END + 1 " +
                    "FROM Users WHERE UserID = @UserID; " +
                    "UPDATE Users SET FailedSignIns = @v_Failed, " +
                    "LockedUntil = CASE WHEN @v_Failed >= @Max THEN DATEADD(MINUTE, @Minutes, GETDATE()) ELSE NULL END " +
                    "WHERE UserID = @UserID",
                    new SqlParameter("@Max", MaxFailedSignIns),
                    new SqlParameter("@Minutes", LockMinutes),
                    new SqlParameter("@UserID", userID));
                throw new InvalidInputException("That password doesn’t match. Check Caps Lock, or ask the Lost & Found Office to reset it.");
            }

            DbHelper.ExecuteNonQuery(
                "UPDATE Users SET FailedSignIns = 0, LockedUntil = NULL, LastSignIn = GETDATE() WHERE UserID = @UserID",
                new SqlParameter("@UserID", userID));

            return ToUser(row);
        }

        public static User GetUser(int userID)
        {
            DataRow row = DbHelper.GetFirstRow(
                "SELECT UserID, IDNumber, FullName, Role, CourseOrDept, ContactNumber, Email, MustChangePassword, Theme, IsActive " +
                "FROM Users WHERE UserID = @UserID",
                new SqlParameter("@UserID", userID));
            return row == null ? null : ToUser(row);
        }

        public static void ChangePassword(int userID, string newPassword)
        {
            string problem = PasswordHelper.CheckStrength(newPassword);
            if (problem != null)
                throw new InvalidInputException(problem);

            byte[] salt = PasswordHelper.NewSalt();
            byte[] hash = PasswordHelper.Hash(newPassword, salt);
            DbHelper.ExecuteNonQuery(
                "UPDATE Users SET PasswordHash = @Hash, PasswordSalt = @Salt, MustChangePassword = 0, " +
                "PasswordChangedOn = GETDATE() WHERE UserID = @UserID",
                new SqlParameter("@Hash", hash),
                new SqlParameter("@Salt", salt),
                new SqlParameter("@UserID", userID));
        }

        public static bool CheckPassword(int userID, string password)
        {
            DataRow row = DbHelper.GetFirstRow(
                "SELECT PasswordHash, PasswordSalt FROM Users WHERE UserID = @UserID",
                new SqlParameter("@UserID", userID));
            return row != null && PasswordHelper.Verify(password, (byte[])row["PasswordHash"], (byte[])row["PasswordSalt"]);
        }

        // Light, Dark or System
        public static void SaveTheme(int userID, string theme)
        {
            DbHelper.ExecuteNonQuery(
                "UPDATE Users SET Theme = @Theme WHERE UserID = @UserID",
                new SqlParameter("@Theme", theme),
                new SqlParameter("@UserID", userID));
        }

        public static void Deactivate(int userID, int deactivatedBy)
        {
            DbHelper.ExecuteProcedure("usp_DeactivateUser",
                new SqlParameter("@UserID", userID),
                new SqlParameter("@DeactivatedBy", deactivatedBy));
        }

        private static User ToUser(DataRow row)
        {
            User user = new User();
            user.UserID = Convert.ToInt32(row["UserID"]);
            user.IDNumber = row["IDNumber"].ToString();
            user.FullName = row["FullName"].ToString();
            user.Role = row["Role"].ToString();
            user.CourseOrDept = row["CourseOrDept"] == DBNull.Value ? "" : row["CourseOrDept"].ToString();
            user.ContactNumber = row["ContactNumber"] == DBNull.Value ? "" : row["ContactNumber"].ToString();
            user.Email = row["Email"] == DBNull.Value ? "" : row["Email"].ToString();
            user.MustChangePassword = Convert.ToBoolean(row["MustChangePassword"]);
            user.Theme = row["Theme"].ToString();
            user.IsActive = Convert.ToBoolean(row["IsActive"]);
            return user;
        }
    }
}
