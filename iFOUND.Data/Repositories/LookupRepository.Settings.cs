using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace iFOUND.Data
{
    // Saving the admin's Settings screen
    public static partial class LookupRepository
    {
        // Settings shows the lists in the order they were added, so "Other" stays last
        public static List<string> GetCategoryNames()
        {
            return GetNames("SELECT CategoryName AS Name FROM Categories WHERE IsActive = 1 ORDER BY CategoryID");
        }

        public static List<string> GetLocationNames()
        {
            return GetNames("SELECT LocationName AS Name FROM Locations WHERE IsActive = 1 ORDER BY LocationID");
        }

        private static List<string> GetNames(string sql)
        {
            List<string> names = new List<string>();
            foreach (DataRow row in DbHelper.GetDataTable(sql).Rows)
                names.Add(row["Name"].ToString());
            return names;
        }

        public static int GetLockerCount(string lockerType)
        {
            return Convert.ToInt32(DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Lockers WHERE LockerType = @Type AND IsActive = 1",
                new SqlParameter("@Type", lockerType)));
        }

        // Everything on the Settings screen is saved in one transaction, so a problem
        // (like removing a locker that still has items) leaves the old settings as they were.
        public static void SaveOfficeSettings(Dictionary<string, string> settings, List<string> categories,
            List<string> places, int lockerCount, int drawerCount, int updatedBy)
        {
            using (SqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    foreach (KeyValuePair<string, string> setting in settings)
                        SaveSettingIfChanged(conn, tran, setting.Key, setting.Value, updatedBy);

                    SaveList(conn, tran, "Categories", "CategoryName", "category", categories, updatedBy);
                    SaveList(conn, tran, "Locations", "LocationName", "place", places, updatedBy);
                    SaveLockerCount(conn, tran, "Locker", "L-", "lockers", lockerCount, updatedBy);
                    SaveLockerCount(conn, tran, "Drawer", "D-", "drawers", drawerCount, updatedBy);

                    tran.Commit();
                }
                catch (Exception)
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        private static void SaveSettingIfChanged(SqlConnection conn, SqlTransaction tran, string key, string value, int updatedBy)
        {
            SqlCommand cmd = new SqlCommand(
                "UPDATE Settings SET SettingValue = @Value, UpdatedBy = @UpdatedBy, DateUpdated = GETDATE() " +
                "WHERE SettingKey = @Key AND SettingValue <> @Value", conn, tran);
            cmd.Parameters.AddWithValue("@Value", value);
            cmd.Parameters.AddWithValue("@UpdatedBy", updatedBy);
            cmd.Parameters.AddWithValue("@Key", key);
            if (cmd.ExecuteNonQuery() > 0)
                LogSettingChange(conn, tran, updatedBy, "Changed setting: " + DescribeSetting(key, value));
        }

        private static string DescribeSetting(string key, string value)
        {
            switch (key)
            {
                case "ArchiveAfterDays": return "Move unclaimed items to the archive after " + value + " days";
                case "TicketExpiryDays": return "Claim tickets expire after " + value + " days";
                case "MaxOpenClaims": return "Each student can have up to " + value + " open claims";
                case "OfficeHours": return "Office hours are " + value;
                default: return key + " = " + value;
            }
        }

        // Removed names are only turned off, because old items and reports still point to them
        private static void SaveList(SqlConnection conn, SqlTransaction tran, string table, string nameColumn,
            string word, List<string> names, int updatedBy)
        {
            DataTable current = new DataTable();
            SqlCommand select = new SqlCommand("SELECT " + nameColumn + " AS Name, IsActive FROM " + table, conn, tran);
            using (SqlDataAdapter adapter = new SqlDataAdapter(select))
            {
                adapter.Fill(current);
            }

            foreach (DataRow row in current.Rows)
            {
                string name = row["Name"].ToString();
                bool isActive = Convert.ToBoolean(row["IsActive"]);
                bool keep = ContainsName(names, name);
                if (isActive != keep)
                {
                    SqlCommand update = new SqlCommand(
                        "UPDATE " + table + " SET IsActive = @IsActive WHERE " + nameColumn + " = @Name", conn, tran);
                    update.Parameters.AddWithValue("@IsActive", keep);
                    update.Parameters.AddWithValue("@Name", name);
                    update.ExecuteNonQuery();
                    LogSettingChange(conn, tran, updatedBy, (keep ? "Added " : "Removed ") + word + ": " + name);
                }
            }

            List<string> existing = new List<string>();
            foreach (DataRow row in current.Rows)
                existing.Add(row["Name"].ToString());

            foreach (string name in names)
            {
                if (ContainsName(existing, name))
                    continue;
                SqlCommand insert = new SqlCommand(
                    "INSERT INTO " + table + " (" + nameColumn + ") VALUES (@Name)", conn, tran);
                insert.Parameters.AddWithValue("@Name", name);
                insert.ExecuteNonQuery();
                LogSettingChange(conn, tran, updatedBy, "Added " + word + ": " + name);
            }
        }

        private static bool ContainsName(List<string> names, string name)
        {
            foreach (string n in names)
            {
                if (string.Equals(n, name, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        // Lockers are numbered L-01, L-02, ... Lowering the count turns off the highest numbers.
        private static void SaveLockerCount(SqlConnection conn, SqlTransaction tran, string lockerType, string prefix,
            string word, int count, int updatedBy)
        {
            SqlCommand countCmd = new SqlCommand(
                "SELECT COUNT(*) FROM Lockers WHERE LockerType = @Type AND IsActive = 1", conn, tran);
            countCmd.Parameters.AddWithValue("@Type", lockerType);
            int current = Convert.ToInt32(countCmd.ExecuteScalar());
            if (current == count)
                return;

            for (int i = 1; i <= 99; i++)
            {
                string code = prefix + i.ToString("00");
                bool wanted = i <= count;

                if (!wanted)
                {
                    SqlCommand used = new SqlCommand(
                        "SELECT COUNT(*) FROM Items I INNER JOIN Lockers K ON K.LockerID = I.LockerID " +
                        "WHERE K.LockerCode = @Code AND K.IsActive = 1 AND I.Status IN ('InOffice','UnderReview','ReadyPickup')", conn, tran);
                    used.Parameters.AddWithValue("@Code", code);
                    if (Convert.ToInt32(used.ExecuteScalar()) > 0)
                        throw new InvalidInputException(code + " still has items in it. Move them to another place before lowering the number of " + word + ".");
                }

                SqlCommand cmd = new SqlCommand(
                    "IF EXISTS (SELECT 1 FROM Lockers WHERE LockerCode = @Code) " +
                    "    UPDATE Lockers SET IsActive = @IsActive WHERE LockerCode = @Code " +
                    "ELSE IF @IsActive = 1 " +
                    "    INSERT INTO Lockers (LockerCode, LockerType) VALUES (@Code, @Type)", conn, tran);
                cmd.Parameters.AddWithValue("@Code", code);
                cmd.Parameters.AddWithValue("@IsActive", wanted);
                cmd.Parameters.AddWithValue("@Type", lockerType);
                cmd.ExecuteNonQuery();
            }

            LogSettingChange(conn, tran, updatedBy, "Changed setting: Number of " + word + " is now " + count.ToString());
        }

        private static void LogSettingChange(SqlConnection conn, SqlTransaction tran, int userID, string details)
        {
            SqlCommand cmd = new SqlCommand(
                "INSERT INTO ActivityLog (UserID, Action, RecordType, RecordID, Details) " +
                "VALUES (@UserID, 'ChangeSetting', 'Setting', NULL, @Details)", conn, tran);
            cmd.Parameters.AddWithValue("@UserID", userID);
            cmd.Parameters.AddWithValue("@Details", details);
            cmd.ExecuteNonQuery();
        }
    }
}
