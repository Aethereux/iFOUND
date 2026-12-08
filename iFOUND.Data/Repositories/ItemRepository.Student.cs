using System;
using System.Data;
using System.Data.SqlClient;

namespace iFOUND.Data
{
    public static partial class ItemRepository
    {
        // Student feed: only vw_PublicItems, so hidden details, serial number and locker never reach a student.
        // category = "" for every category. Newest item number first.
        public static DataTable GetPublicItems(string search, string category)
        {
            return DbHelper.GetDataTable(
                "SELECT ItemID, ItemNumber, ItemName, CategoryName, FoundAt, DateFound, Status " +
                "FROM vw_PublicItems " +
                "WHERE (@Category = '' OR CategoryName = @Category) " +
                "AND (@Search = '' OR ItemName LIKE @Like " +
                "OR PublicDescription LIKE @Like OR FoundAt LIKE @Like) " +
                "ORDER BY ItemNumber DESC",
                new SqlParameter("@Category", category),
                new SqlParameter("@Search", search.Trim()),
                new SqlParameter("@Like", DbHelper.LikePattern(search)));
        }

        // null when the item is not in the office anymore (given back, archived) or doesn't exist
        public static DataRow GetPublicItem(string itemNumber)
        {
            return DbHelper.GetFirstRow(
                "SELECT ItemID, ItemNumber, ItemName, CategoryName, FoundAt, DateFound, PublicDescription, Status, HasPhoto " +
                "FROM vw_PublicItems WHERE ItemNumber = @ItemNumber",
                new SqlParameter("@ItemNumber", itemNumber));
        }
    }
}
