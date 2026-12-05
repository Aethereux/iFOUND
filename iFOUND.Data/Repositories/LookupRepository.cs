using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace iFOUND.Data
{
    // Categories, places, lockers and settings - the short lists used by drop-downs and rules
    public static partial class LookupRepository
    {
        public static DataTable GetCategories()
        {
            return DbHelper.GetDataTable(
                "SELECT CategoryID, CategoryName FROM Categories WHERE IsActive = 1 ORDER BY CategoryName");
        }

        public static DataTable GetLocations()
        {
            return DbHelper.GetDataTable(
                "SELECT LocationID, LocationName FROM Locations WHERE IsActive = 1 ORDER BY LocationName");
        }

        // ItemCount = items stored there right now (Returned and Archived items no longer use a locker)
        public static DataTable GetLockers()
        {
            return DbHelper.GetDataTable(
                "SELECT K.LockerID, K.LockerCode, K.LockerType, " +
                "(SELECT COUNT(*) FROM Items I WHERE I.LockerID = K.LockerID AND I.Status IN ('InOffice','UnderReview','ReadyPickup')) AS ItemCount " +
                "FROM Lockers K WHERE K.IsActive = 1 ORDER BY K.LockerType DESC, K.LockerCode");
        }

        public static Dictionary<string, string> GetSettings()
        {
            Dictionary<string, string> settings = new Dictionary<string, string>();
            DataTable table = DbHelper.GetDataTable("SELECT SettingKey, SettingValue FROM Settings");
            foreach (DataRow row in table.Rows)
                settings[row["SettingKey"].ToString()] = row["SettingValue"].ToString();
            return settings;
        }

        public static int GetSettingInt(string key, int fallback)
        {
            object value = DbHelper.ExecuteScalar(
                "SELECT SettingValue FROM Settings WHERE SettingKey = @Key",
                new SqlParameter("@Key", key));
            int result;
            if (value == null || !Int32.TryParse(value.ToString(), out result))
                return fallback;
            return result;
        }

        public static void SaveSetting(string key, string value, int updatedBy)
        {
            DbHelper.ExecuteNonQuery(
                "UPDATE Settings SET SettingValue = @Value, UpdatedBy = @UpdatedBy, DateUpdated = GETDATE() WHERE SettingKey = @Key",
                new SqlParameter("@Value", value),
                new SqlParameter("@UpdatedBy", updatedBy),
                new SqlParameter("@Key", key));
        }

        // Expires overdue claim tickets. LocalDB has no SQL Agent, so the app runs this at every sign-in.
        public static int RunMaintenance()
        {
            SqlParameter expired = DbHelper.Output("@ExpiredCount", SqlDbType.Int, 0);
            DbHelper.ExecuteProcedure("usp_RunMaintenance", expired);
            return expired.Value == DBNull.Value ? 0 : Convert.ToInt32(expired.Value);
        }
    }
}
