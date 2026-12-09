using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;

namespace iFOUND.Data
{
    // Queries for the admin's Accounts screen
    public static partial class UserRepository
    {
        // Same numbers as the filter chips: All, Students, Faculty, Admins, Active, Deactivated
        public static DataRow GetAccountCounts()
        {
            return DbHelper.GetFirstRow(
                "SELECT COUNT(*) AS AllCount, " +
                "SUM(CASE WHEN Role = 'Student' THEN 1 ELSE 0 END) AS StudentCount, " +
                "SUM(CASE WHEN Role = 'Faculty' THEN 1 ELSE 0 END) AS FacultyCount, " +
                "SUM(CASE WHEN Role = 'Admin' THEN 1 ELSE 0 END) AS AdminCount, " +
                "SUM(CASE WHEN IsActive = 1 THEN 1 ELSE 0 END) AS ActiveCount, " +
                "SUM(CASE WHEN IsActive = 0 THEN 1 ELSE 0 END) AS DeactivatedCount " +
                "FROM Users");
        }

        // filter is All, Student, Faculty, Admin, Active or Deactivated.
        // People who signed in lately come first, then the newest accounts.
        public static DataTable GetAccounts(string filter, string search)
        {
            return DbHelper.GetDataTable(
                "SELECT UserID, IDNumber, FullName, Role, CourseOrDept, IsActive FROM Users " +
                "WHERE (@Filter = 'All' OR (@Filter = 'Active' AND IsActive = 1) " +
                "OR (@Filter = 'Deactivated' AND IsActive = 0) OR Role = @Filter) " +
                "AND (@Search = '' OR FullName LIKE @Like OR IDNumber LIKE @Like) " +
                "ORDER BY LastSignIn DESC, DateCreated DESC, FullName",
                new SqlParameter("@Filter", filter),
                new SqlParameter("@Search", search),
                new SqlParameter("@Like", DbHelper.LikePattern(search)));
        }

        public static DataRow GetAccount(int userID)
        {
            return DbHelper.GetFirstRow(
                "SELECT U.UserID, U.IDNumber, U.FullName, U.Role, U.CourseOrDept, U.ContactNumber, U.Email, " +
                "U.MustChangePassword, U.PasswordChangedOn, U.IsActive, U.LastSignIn, " +
                "(SELECT COUNT(*) FROM Claims C WHERE C.ClaimantID = U.UserID) AS ClaimCount, " +
                "(SELECT COUNT(*) FROM Reports R WHERE R.ReportedBy = U.UserID) AS ReportCount " +
                "FROM Users U WHERE U.UserID = @UserID",
                new SqlParameter("@UserID", userID));
        }

        // 0 when no account has that number
        public static int FindUserID(string idNumber)
        {
            object value = DbHelper.ExecuteScalar(
                "SELECT UserID FROM Users WHERE IDNumber = @IDNumber",
                new SqlParameter("@IDNumber", idNumber));
            return value == null ? 0 : Convert.ToInt32(value);
        }

        // Letters and numbers that can't be mixed up when read aloud (no 0/O, 1/l/I)
        public static string NewTemporaryPassword()
        {
            const string letters = "abcdefghjkmnpqrstuvwxyzABCDEFGHJKLMNPQRSTUVWXYZ";
            const string digits = "23456789";
            byte[] random = new byte[8];
            using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(random);
            }

            string password = "";
            for (int i = 0; i < random.Length; i++)
            {
                // 5 letters then 3 numbers, so it always passes CheckStrength
                if (i < 5)
                    password += letters[random[i] % letters.Length];
                else
                    password += digits[random[i] % digits.Length];
            }
            return password;
        }

        public static void ValidateAccount(string idNumber, string fullName, string role, string contactNumber, string email)
        {
            if (fullName.Length == 0)
                throw new InvalidInputException("Enter the full name.");
            if (fullName.Length > 100)
                throw new InvalidInputException("The full name can have up to 100 characters.");
            if (idNumber.Length == 0)
                throw new InvalidInputException("Enter the student or employee number.");
            if (idNumber.Length > 20 || idNumber.Contains(" "))
                throw new InvalidInputException("The student or employee number can have up to 20 characters and no spaces.");
            if (role != "Student" && role != "Faculty" && role != "Admin")
                throw new InvalidInputException("Pick a role: Student, Faculty or Admin.");
            ContactRules.CleanContactNumber(contactNumber, true);
            ContactRules.CleanEmail(email, true);
        }

        // Returns the new UserID. The account gets a temporary password that must be changed at first sign-in.
        public static int CreateAccount(string idNumber, string fullName, string role, string courseOrDept,
            string contactNumber, string email, string temporaryPassword, int createdBy)
        {
            ValidateAccount(idNumber, fullName, role, contactNumber, email);
            contactNumber = ContactRules.CleanContactNumber(contactNumber, true);
            email = ContactRules.CleanEmail(email, true);

            using (SqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    int userID = InsertAccount(conn, tran, idNumber, fullName, role, courseOrDept, contactNumber, email, temporaryPassword);
                    LogAccountAction(conn, tran, createdBy, "CreateAccount", userID,
                        "Created the account of " + fullName + " (" + idNumber + ")");
                    tran.Commit();
                    return userID;
                }
                catch (SqlException ex)
                {
                    tran.Rollback();
                    if (ex.Number == 2627 || ex.Number == 2601)
                        throw new InvalidInputException(DuplicateMessage(ex, idNumber));
                    throw;
                }
            }
        }

        // Class list import (IT2003 03): every row is saved in one transaction,
        // so a bad row cancels the whole import. rows has LineNumber, IDNumber, FullName,
        // CourseOrDept, ContactNumber, Email and TempPassword columns.
        public static int ImportStudents(DataTable rows, int importedBy)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                int lineNumber = 0;
                string idNumber = "";
                try
                {
                    foreach (DataRow row in rows.Rows)
                    {
                        lineNumber = Convert.ToInt32(row["LineNumber"]);
                        idNumber = row["IDNumber"].ToString();
                        ValidateAccount(idNumber, row["FullName"].ToString(), "Student",
                            row["ContactNumber"].ToString(), row["Email"].ToString());
                        row["ContactNumber"] = ContactRules.CleanContactNumber(row["ContactNumber"].ToString(), true);
                        row["Email"] = ContactRules.CleanEmail(row["Email"].ToString(), true);
                        InsertAccount(conn, tran, idNumber, row["FullName"].ToString(), "Student",
                            row["CourseOrDept"].ToString(), row["ContactNumber"].ToString(),
                            row["Email"].ToString(), row["TempPassword"].ToString());
                    }

                    LogAccountAction(conn, tran, importedBy, "CreateAccounts", 0,
                        "Created " + rows.Rows.Count.ToString() + " student accounts from a class list");
                    tran.Commit();
                    return rows.Rows.Count;
                }
                catch (InvalidInputException ex)
                {
                    tran.Rollback();
                    throw new InvalidInputException("Line " + lineNumber.ToString() + ": " + ex.Message + "\n\nNothing was imported. Fix the file and try again.");
                }
                catch (SqlException ex)
                {
                    tran.Rollback();
                    string reason = ex.Message;
                    if (ex.Number == 2627 || ex.Number == 2601)
                    {
                        reason = DuplicateMessage(ex, idNumber);
                        reason = reason.Substring(0, 1).ToLower() + reason.Substring(1);
                    }
                    throw new InvalidInputException("Line " + lineNumber.ToString() + ": " + reason + "\n\nNothing was imported. Fix the file and try again.");
                }
            }
        }

        public static void UpdateAccount(int userID, string idNumber, string fullName, string role, string courseOrDept,
            string contactNumber, string email, int updatedBy)
        {
            ValidateAccount(idNumber, fullName, role, contactNumber, email);
            contactNumber = ContactRules.CleanContactNumber(contactNumber, true);
            email = ContactRules.CleanEmail(email, true);
            if (userID == updatedBy && role != "Admin")
                throw new InvalidInputException("You can't take away your own admin role. Ask another admin.");

            using (SqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    SqlCommand cmd = new SqlCommand(
                        "UPDATE Users SET IDNumber = @IDNumber, FullName = @FullName, Role = @Role, CourseOrDept = @CourseOrDept, " +
                        "ContactNumber = @ContactNumber, Email = @Email WHERE UserID = @UserID", conn, tran);
                    cmd.Parameters.AddWithValue("@IDNumber", idNumber);
                    cmd.Parameters.AddWithValue("@FullName", fullName);
                    cmd.Parameters.AddWithValue("@Role", role);
                    cmd.Parameters.AddWithValue("@CourseOrDept", EmptyToNull(courseOrDept));
                    cmd.Parameters.AddWithValue("@ContactNumber", EmptyToNull(contactNumber));
                    cmd.Parameters.AddWithValue("@Email", EmptyToNull(email));
                    cmd.Parameters.AddWithValue("@UserID", userID);
                    cmd.ExecuteNonQuery();

                    LogAccountAction(conn, tran, updatedBy, "UpdateAccount", userID,
                        "Updated the account of " + fullName + " (" + idNumber + ")");
                    tran.Commit();
                }
                catch (SqlException ex)
                {
                    tran.Rollback();
                    if (ex.Number == 2627 || ex.Number == 2601)
                        throw new InvalidInputException(DuplicateMessage(ex, idNumber));
                    throw;
                }
            }
        }

        // PasswordChangedOn goes back to NULL so the screen shows it is a temporary password
        public static void ResetPassword(int userID, string temporaryPassword, int resetBy)
        {
            byte[] salt = PasswordHelper.NewSalt();
            byte[] hash = PasswordHelper.Hash(temporaryPassword, salt);

            using (SqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    SqlCommand cmd = new SqlCommand(
                        "UPDATE Users SET PasswordHash = @Hash, PasswordSalt = @Salt, MustChangePassword = 1, " +
                        "PasswordChangedOn = NULL, FailedSignIns = 0, LockedUntil = NULL WHERE UserID = @UserID; " +
                        "IF @@ROWCOUNT = 1 SELECT FullName + ' (' + IDNumber + ')' FROM Users WHERE UserID = @UserID", conn, tran);
                    cmd.Parameters.Add("@Hash", SqlDbType.VarBinary, 32).Value = hash;
                    cmd.Parameters.Add("@Salt", SqlDbType.VarBinary, 16).Value = salt;
                    cmd.Parameters.AddWithValue("@UserID", userID);
                    string who = Convert.ToString(cmd.ExecuteScalar());
                    if (who.Length == 0)
                        throw new InvalidInputException("This account no longer exists.");

                    LogAccountAction(conn, tran, resetBy, "ResetPassword", userID, "Reset the password of " + who);
                    tran.Commit();
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        public static void Reactivate(int userID, int reactivatedBy)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    SqlCommand cmd = new SqlCommand(
                        "UPDATE Users SET IsActive = 1, FailedSignIns = 0, LockedUntil = NULL WHERE UserID = @UserID AND IsActive = 0; " +
                        "IF @@ROWCOUNT = 1 SELECT FullName + ' (' + IDNumber + ')' FROM Users WHERE UserID = @UserID " +
                        "ELSE SELECT CASE WHEN EXISTS (SELECT 1 FROM Users WHERE UserID = @UserID) THEN '' END", conn, tran);
                    cmd.Parameters.AddWithValue("@UserID", userID);
                    object result = cmd.ExecuteScalar();
                    // NULL = no such user, empty = the account was already on
                    if (result == DBNull.Value)
                        throw new InvalidInputException("This account no longer exists.");
                    string who = Convert.ToString(result);
                    if (who.Length == 0)
                        throw new InvalidInputException("This account is already turned on.");

                    LogAccountAction(conn, tran, reactivatedBy, "ReactivateUser", userID, "Turned the account of " + who + " back on");
                    tran.Commit();
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        private static int InsertAccount(SqlConnection conn, SqlTransaction tran, string idNumber, string fullName, string role,
            string courseOrDept, string contactNumber, string email, string temporaryPassword)
        {
            byte[] salt = PasswordHelper.NewSalt();
            byte[] hash = PasswordHelper.Hash(temporaryPassword, salt);

            SqlCommand cmd = new SqlCommand(
                "INSERT INTO Users (IDNumber, FullName, Role, CourseOrDept, ContactNumber, Email, PasswordHash, PasswordSalt, MustChangePassword) " +
                "VALUES (@IDNumber, @FullName, @Role, @CourseOrDept, @ContactNumber, @Email, @Hash, @Salt, 1); " +
                "SELECT CAST(SCOPE_IDENTITY() AS INT)", conn, tran);
            cmd.Parameters.AddWithValue("@IDNumber", idNumber);
            cmd.Parameters.AddWithValue("@FullName", fullName);
            cmd.Parameters.AddWithValue("@Role", role);
            cmd.Parameters.AddWithValue("@CourseOrDept", EmptyToNull(courseOrDept));
            cmd.Parameters.AddWithValue("@ContactNumber", EmptyToNull(contactNumber));
            cmd.Parameters.AddWithValue("@Email", EmptyToNull(email));
            cmd.Parameters.Add("@Hash", SqlDbType.VarBinary, 32).Value = hash;
            cmd.Parameters.Add("@Salt", SqlDbType.VarBinary, 16).Value = salt;
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        // recordID 0 = the log row is about more than one account
        private static void LogAccountAction(SqlConnection conn, SqlTransaction tran, int userID, string action, int recordID, string details)
        {
            SqlCommand cmd = new SqlCommand(
                "INSERT INTO ActivityLog (UserID, Action, RecordType, RecordID, Details) " +
                "VALUES (@UserID, @Action, 'User', @RecordID, @Details)", conn, tran);
            cmd.Parameters.AddWithValue("@UserID", userID);
            cmd.Parameters.AddWithValue("@Action", action);
            cmd.Parameters.AddWithValue("@RecordID", recordID == 0 ? (object)DBNull.Value : recordID);
            cmd.Parameters.AddWithValue("@Details", details);
            cmd.ExecuteNonQuery();
        }

        // Users has two unique keys, so the error names the one that was repeated
        private static string DuplicateMessage(SqlException ex, string idNumber)
        {
            if (ex.Message.Contains("ux_Users_Email"))
                return "Another account already uses that email.";
            return "The number " + idNumber + " already has an account.";
        }

        private static object EmptyToNull(string value)
        {
            if (value == null || value.Trim().Length == 0)
                return DBNull.Value;
            return value.Trim();
        }
    }
}
