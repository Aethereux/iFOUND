using System;
using System.Data;
using System.Data.SqlClient;

namespace iFOUND.Data
{
    public static partial class UserRepository
    {
        // Account of the person standing at the desk, found by the number on their school ID
        public static DataRow GetUserByIDNumber(string idNumber)
        {
            return DbHelper.GetFirstRow(
                "SELECT UserID, IDNumber, FullName, Role, CourseOrDept, ContactNumber, IsActive " +
                "FROM Users WHERE IDNumber = @IDNumber",
                new SqlParameter("@IDNumber", idNumber));
        }

        // Courses and departments already used by accounts, for the give-back form
        public static DataTable GetCoursesAndDepartments()
        {
            return DbHelper.GetDataTable(
                "SELECT DISTINCT CourseOrDept FROM Users WHERE CourseOrDept IS NOT NULL ORDER BY CourseOrDept");
        }
    }
}
