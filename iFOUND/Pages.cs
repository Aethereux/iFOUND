using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace iFOUND
{
    // Page key -> form class. The keys are the names used by the rail and by GoTo("...").
    public static class Pages
    {
        private static readonly Dictionary<string, string> formNames = new Dictionary<string, string>
        {
            { "AdminHome", "AdminHomeForm" },
            { "Search", "SearchForm" },
            { "ReviewClaims", "ReviewClaimsForm" },
            { "AllItems", "AllItemsForm" },
            { "Accounts", "AccountsForm" },
            { "ActivityLog", "ActivityLogForm" },
            { "Statistics", "ReportsForm" },
            { "Settings", "SettingsForm" },
            { "DeskHome", "DeskHomeForm" },
            { "LogItem", "LogItemForm" },
            { "GiveBack", "GiveBackForm" },
            { "StudentHome", "StudentHomeForm" },
            { "ClaimItem", "ClaimItemForm" },
            { "ReportForm", "ReportItemForm" },
            { "MyTickets", "MyTicketsForm" },
            { "MyReports", "MyReportsForm" },
            { "StudentReports", "MyReportsForm" },
            { "AccountSettings", "AccountSettingsForm" }
        };

        // Pages only an admin may open
        private static readonly List<string> adminOnly = new List<string>
        {
            "AdminHome", "Accounts", "Statistics", "Settings"
        };

        private static readonly List<string> staffOnly = new List<string>
        {
            "Search", "ReviewClaims", "AllItems", "StudentReports", "ActivityLog", "DeskHome", "LogItem", "GiveBack"
        };

        public static bool Exists(string pageKey)
        {
            return formNames.ContainsKey(pageKey);
        }

        public static bool CanOpen(string pageKey)
        {
            if (Session.CurrentUser == null)
                return false;
            if (adminOnly.Contains(pageKey))
                return Session.IsAdmin;
            if (staffOnly.Contains(pageKey))
                return !Session.IsStudent;
            return Session.IsStudent;
        }

        public static string HomeFor(Data.User user)
        {
            if (user.IsAdmin) return "AdminHome";
            if (user.IsFaculty) return "DeskHome";
            return "StudentHome";
        }

        public static PageForm CreatePage(string pageKey)
        {
            return (PageForm)CreateForm(formNames[pageKey]);
        }

        // Forms are found by class name so the main window doesn't need every page to compile
        public static Form CreateForm(string className)
        {
            Type type = typeof(Pages).Assembly.GetType("iFOUND." + className);
            if (type == null)
                throw new InvalidOperationException("There is no form called " + className + ".");
            return (Form)Activator.CreateInstance(type);
        }
    }
}
