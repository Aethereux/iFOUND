using iFOUND.Data;

namespace iFOUND
{
    // The signed-in user, shared by every form
    public static class Session
    {
        public static User CurrentUser { get; set; }

        public static bool IsAdmin
        {
            get { return CurrentUser != null && CurrentUser.IsAdmin; }
        }

        public static bool IsFaculty
        {
            get { return CurrentUser != null && CurrentUser.IsFaculty; }
        }

        public static bool IsStudent
        {
            get { return CurrentUser != null && CurrentUser.IsStudent; }
        }
    }
}
