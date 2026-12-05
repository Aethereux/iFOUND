using System;
using System.Data;
using System.Data.SqlClient;

namespace iFOUND.Data
{
    public static partial class ItemRepository
    {
        // InOffice, UnderReview, ReadyPickup, NotTurnedInReports, WaitingClaims, ...
        public static DataRow GetDeskCounts()
        {
            return DbHelper.GetFirstRow("SELECT * FROM vw_Dashboard");
        }

        // Item plus where it is kept, for "Give back without a claim" and walk-in claims
        public static DataRow GetItemForDesk(string itemNumber)
        {
            return DbHelper.GetFirstRow(
                "SELECT I.ItemID, I.ItemNumber, I.ItemName, I.Status, I.SerialNumber, I.HiddenDetails, " +
                "K.LockerCode, K.LockerType " +
                "FROM Items I LEFT JOIN Lockers K ON I.LockerID = K.LockerID " +
                "WHERE I.ItemNumber = @ItemNumber",
                new SqlParameter("@ItemNumber", itemNumber));
        }

        // Locker code of the item logged last into this type of locker, so the next one can be suggested
        public static string GetLastUsedLocker(string lockerType)
        {
            object value = DbHelper.ExecuteScalar(
                "SELECT TOP 1 K.LockerCode FROM Items I INNER JOIN Lockers K ON I.LockerID = K.LockerID " +
                "WHERE K.LockerType = @LockerType ORDER BY I.DateLogged DESC, I.ItemID DESC",
                new SqlParameter("@LockerType", lockerType));
            return value == null || value == DBNull.Value ? null : value.ToString();
        }
    }
}
