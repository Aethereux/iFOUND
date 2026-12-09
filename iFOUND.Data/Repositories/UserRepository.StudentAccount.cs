using System;
using System.Data;
using System.Data.SqlClient;

namespace iFOUND.Data
{
    public static partial class UserRepository
    {
        // Details for the account settings page, with the last sign-in time for the header
        public static DataRow GetMyAccount(int userID)
        {
            return DbHelper.GetFirstRow(
                "SELECT UserID, IDNumber, FullName, Role, CourseOrDept, ContactNumber, Email, Theme, LastSignIn " +
                "FROM Users WHERE UserID = @UserID",
                new SqlParameter("@UserID", userID));
        }

        // Students may change their course, contact number and email; name and number stay with the office
        public static void UpdateMyDetails(int userID, string course, string contactNumber, string email)
        {
            contactNumber = ContactRules.CleanContactNumber(contactNumber, true);
            email = ContactRules.CleanEmail(email, true);
            try
            {
                DbHelper.ExecuteNonQuery(
                    "UPDATE Users SET CourseOrDept = @Course, ContactNumber = @Contact, Email = @Email WHERE UserID = @UserID",
                    new SqlParameter("@Course", course.Length == 0 ? (object)DBNull.Value : course),
                    new SqlParameter("@Contact", contactNumber.Length == 0 ? (object)DBNull.Value : contactNumber),
                    new SqlParameter("@Email", email.Length == 0 ? (object)DBNull.Value : email),
                    new SqlParameter("@UserID", userID));
            }
            catch (SqlException ex)
            {
                // 2601 = duplicate key in a unique index (ux_Users_Email)
                if (ex.Number == 2601 || ex.Number == 2627)
                    throw new InvalidInputException("Another account already uses that email. Check it, or ask the Lost & Found Office.");
                throw;
            }
        }
    }
}
