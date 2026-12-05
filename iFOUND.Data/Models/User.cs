using System;

namespace iFOUND.Data
{
    public class User
    {
        public int UserID { get; set; }
        public string IDNumber { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; }
        public string CourseOrDept { get; set; }
        public string ContactNumber { get; set; }
        public string Email { get; set; }
        public bool MustChangePassword { get; set; }
        public string Theme { get; set; }
        public bool IsActive { get; set; }

        public bool IsAdmin
        {
            get { return Role == "Admin"; }
        }

        public bool IsFaculty
        {
            get { return Role == "Faculty"; }
        }

        public bool IsStudent
        {
            get { return Role == "Student"; }
        }

        // "R. Villanueva" -> "RV", "Ana Lopez" -> "AL"
        public string Initials
        {
            get
            {
                string[] parts = FullName.Replace(".", " ").Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 0)
                    return "?";
                string first = parts[0].Substring(0, 1);
                string last = parts.Length > 1 ? parts[parts.Length - 1].Substring(0, 1) : "";
                return (first + last).ToUpper();
            }
        }

        public string FirstName
        {
            get
            {
                string[] parts = FullName.Split(' ');
                return parts[0];
            }
        }
    }
}
