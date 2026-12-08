using System;
using System.Data;
using System.Data.SqlClient;

namespace iFOUND.Data
{
    public static partial class ItemRepository
    {
        // Returns the new item number (LF-0145). reportID links a student's "I found something" report.
        public static string LogItem(string itemName, int categoryID, int foundLocationID, DateTime dateFound,
            string publicDescription, string hiddenDetails, string serialNumber, int? lockerID,
            string turnedInBy, string turnedInByIDNumber, int? turnedInByUserID, int loggedBy, int? reportID,
            out int itemID)
        {
            SqlParameter outItemID = DbHelper.Output("@ItemID", SqlDbType.Int, 0);
            SqlParameter outNumber = DbHelper.Output("@ItemNumber", SqlDbType.VarChar, 10);

            DbHelper.ExecuteProcedure("usp_LogItem",
                new SqlParameter("@ItemName", itemName),
                new SqlParameter("@CategoryID", categoryID),
                new SqlParameter("@FoundLocationID", foundLocationID),
                new SqlParameter("@DateFound", dateFound),
                new SqlParameter("@PublicDescription", (object)publicDescription),
                new SqlParameter("@HiddenDetails", (object)hiddenDetails),
                new SqlParameter("@SerialNumber", (object)serialNumber),
                new SqlParameter("@LockerID", (object)lockerID),
                new SqlParameter("@TurnedInBy", turnedInBy),
                new SqlParameter("@TurnedInByIDNumber", (object)turnedInByIDNumber),
                new SqlParameter("@TurnedInByUserID", (object)turnedInByUserID),
                new SqlParameter("@LoggedBy", loggedBy),
                new SqlParameter("@ReportID", (object)reportID),
                outItemID,
                outNumber);

            itemID = Convert.ToInt32(outItemID.Value);
            return outNumber.Value.ToString();
        }

        public static void AddPhoto(int itemID, byte[] jpeg)
        {
            DbHelper.ExecuteNonQuery(
                "INSERT INTO ItemPhotos (ItemID, Photo) VALUES (@ItemID, @Photo)",
                new SqlParameter("@ItemID", itemID),
                new SqlParameter("@Photo", SqlDbType.VarBinary, -1) { Value = jpeg });
        }

        // First photo of an item, or null
        public static byte[] GetPhoto(int itemID)
        {
            object value = DbHelper.ExecuteScalar(
                "SELECT TOP 1 Photo FROM ItemPhotos WHERE ItemID = @ItemID ORDER BY PhotoID",
                new SqlParameter("@ItemID", itemID));
            return value == null || value == DBNull.Value ? null : (byte[])value;
        }

        // Admin only; the procedure refuses items with an open claim or an active ticket
        public static void Archive(int itemID, int archivedBy, string reason)
        {
            DbHelper.ExecuteProcedure("usp_ArchiveItem",
                new SqlParameter("@ItemID", itemID),
                new SqlParameter("@ArchivedBy", archivedBy),
                new SqlParameter("@ArchiveReason", reason));
        }

        // Brings an archived item back to the office. Returns where it was put ("Locker L-05"),
        // or "" when every locker of that type is in use.
        public static string Restore(int itemID, int restoredBy, string lockerType)
        {
            SqlParameter lockerText = DbHelper.Output("@LockerText", SqlDbType.NVarChar, 30);
            DbHelper.ExecuteProcedure("usp_RestoreItem",
                new SqlParameter("@ItemID", itemID),
                new SqlParameter("@RestoredBy", restoredBy),
                new SqlParameter("@LockerType", lockerType),
                lockerText);
            return lockerText.Value == DBNull.Value ? "" : lockerText.Value.ToString();
        }

        public static string NextItemNumber()
        {
            object value = DbHelper.ExecuteScalar(
                "SELECT 'LF-' + RIGHT('0000' + CAST(ISNULL(MAX(CAST(SUBSTRING(ItemNumber, 4, 10) AS INT)), 0) + 1 AS VARCHAR(10)), 4) FROM Items");
            return value.ToString();
        }
    }
}
