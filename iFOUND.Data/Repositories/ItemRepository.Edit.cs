using System;
using System.Data;
using System.Data.SqlClient;

namespace iFOUND.Data
{
    // Edit details on the All items page
    public static partial class ItemRepository
    {
        public static DataRow GetItemForEdit(int itemID)
        {
            return DbHelper.GetFirstRow(
                "SELECT ItemID, ItemNumber, ItemName, CategoryID, FoundLocationID, LockerID, Status, " +
                "PublicDescription, HiddenDetails, SerialNumber " +
                "FROM Items WHERE ItemID = @ItemID",
                new SqlParameter("@ItemID", itemID));
        }

        // Lockers for the "Kept in" box, like "Locker L-05 · 3 items"
        public static DataTable GetLockerChoices()
        {
            return DbHelper.GetDataTable(
                "SELECT K.LockerID, " +
                "CASE K.LockerType WHEN 'Drawer' THEN N'Drawer ' ELSE N'Locker ' END + K.LockerCode + N' · ' + " +
                "CAST((SELECT COUNT(*) FROM Items I WHERE I.LockerID = K.LockerID " +
                "      AND I.Status IN ('InOffice','UnderReview','ReadyPickup')) AS NVARCHAR(10)) + N' items' AS LockerText " +
                "FROM Lockers K WHERE K.IsActive = 1 ORDER BY K.LockerType DESC, K.LockerCode");
        }

        // lockerID is only saved while the item is still in the office.
        // The change and the activity log row are saved together in one transaction.
        public static void UpdateItemDetails(int itemID, string itemName, int categoryID, int foundLocationID,
            int? lockerID, string publicDescription, string hiddenDetails, string serialNumber, int editedBy)
        {
            itemName = itemName.Trim();
            if (itemName.Length == 0)
                throw new InvalidInputException("Type the name of the item.");
            if (itemName.Length > 100)
                throw new InvalidInputException("The item name can only have up to 100 letters.");
            if (publicDescription.Trim().Length > 500 || hiddenDetails.Trim().Length > 500)
                throw new InvalidInputException("The description and hidden marks can only have up to 500 letters each.");
            if (serialNumber.Trim().Length > 50)
                throw new InvalidInputException("The serial number can only have up to 50 letters.");

            using (SqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    // A locker that was turned off can't take a new item, but the item may stay where it already is
                    SqlCommand checkLocker = new SqlCommand(
                        "SELECT COUNT(*) FROM Items WHERE ItemID = @ItemID AND ISNULL(LockerID, 0) <> @LockerID " +
                        "AND NOT EXISTS (SELECT 1 FROM Lockers WHERE LockerID = @LockerID AND IsActive = 1)", conn, tran);
                    checkLocker.Parameters.AddWithValue("@ItemID", itemID);
                    checkLocker.Parameters.AddWithValue("@LockerID", lockerID.HasValue ? lockerID.Value : 0);
                    if (lockerID.HasValue && Convert.ToInt32(checkLocker.ExecuteScalar()) > 0)
                        throw new InvalidInputException("That locker is not available.");

                    SqlCommand update = new SqlCommand(
                        "UPDATE Items SET ItemName = @ItemName, CategoryID = @CategoryID, FoundLocationID = @FoundLocationID, " +
                        "LockerID = CASE WHEN Status IN ('InOffice','UnderReview','ReadyPickup') THEN @LockerID ELSE LockerID END, " +
                        "PublicDescription = @PublicDescription, HiddenDetails = @HiddenDetails, SerialNumber = @SerialNumber " +
                        "WHERE ItemID = @ItemID", conn, tran);
                    update.Parameters.AddWithValue("@ItemName", itemName);
                    update.Parameters.AddWithValue("@CategoryID", categoryID);
                    update.Parameters.AddWithValue("@FoundLocationID", foundLocationID);
                    update.Parameters.AddWithValue("@LockerID", lockerID.HasValue ? (object)lockerID.Value : DBNull.Value);
                    update.Parameters.AddWithValue("@PublicDescription", EmptyToNull(publicDescription));
                    update.Parameters.AddWithValue("@HiddenDetails", EmptyToNull(hiddenDetails));
                    update.Parameters.AddWithValue("@SerialNumber", EmptyToNull(serialNumber));
                    update.Parameters.AddWithValue("@ItemID", itemID);
                    if (update.ExecuteNonQuery() == 0)
                        throw new InvalidInputException("This item is no longer in the list.");

                    SqlCommand log = new SqlCommand(
                        "INSERT INTO ActivityLog (UserID, Action, RecordType, RecordID, Details) " +
                        "SELECT @UserID, 'EditItem', 'Item', ItemID, N'Edited the details of ' + ItemNumber + N' ' + ItemName " +
                        "FROM Items WHERE ItemID = @ItemID", conn, tran);
                    log.Parameters.AddWithValue("@UserID", editedBy);
                    log.Parameters.AddWithValue("@ItemID", itemID);
                    log.ExecuteNonQuery();

                    tran.Commit();
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        private static object EmptyToNull(string value)
        {
            if (value == null || value.Trim().Length == 0)
                return DBNull.Value;
            return value.Trim();
        }
    }
}
