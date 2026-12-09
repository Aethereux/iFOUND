using System;
using System.Data;
using System.Data.SqlClient;

namespace iFOUND.Data
{
    public static partial class ReleaseRepository
    {
        // Slip number the next give back will get, for the slip preview
        public static string NextSlipNumber(int year)
        {
            string prefix = "RS-" + year.ToString() + "-";
            object value = DbHelper.ExecuteScalar(
                "SELECT ISNULL(MAX(CAST(SUBSTRING(SlipNumber, 9, 7) AS INT)), 0) + 1 FROM Releases WHERE SlipNumber LIKE @Prefix + '%'",
                new SqlParameter("@Prefix", prefix));
            return prefix + Convert.ToInt32(value).ToString("0000");
        }

        // The owner walks in without a claim: file the claim for them, approve it and give the item back.
        // All three steps share one transaction, so a failed give back leaves no half-done claim.
        public static string GiveBackWalkIn(int itemID, int claimantID, string ownerDetails, string receivedByName,
            string receivedByIDNumber, string contactNumber, string courseOrDept, bool idChecked, bool? serialChecked,
            bool itemComplete, string verificationNotes, int givenBy, out string ticketNumber)
        {
            contactNumber = CleanReceiverContact(contactNumber);
            using (SqlConnection connection = DbHelper.GetConnection())
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();
                try
                {
                    SqlCommand submit = NewProcedure("usp_SubmitClaim", connection, transaction);
                    submit.Parameters.AddWithValue("@ItemID", itemID);
                    submit.Parameters.AddWithValue("@ClaimantID", claimantID);
                    submit.Parameters.AddWithValue("@OwnerDetails", ownerDetails);
                    submit.Parameters.AddWithValue("@SubmittedBy", givenBy);
                    SqlParameter claimID = submit.Parameters.Add(DbHelper.Output("@ClaimID", SqlDbType.Int, 0));
                    submit.ExecuteNonQuery();

                    SqlCommand approve = NewProcedure("usp_ApproveClaim", connection, transaction);
                    approve.Parameters.AddWithValue("@ClaimID", claimID.Value);
                    approve.Parameters.AddWithValue("@ReviewedBy", givenBy);
                    // The desk reviews a walk-in with the owner and the item in front of them, so its checks fill the review:
                    // the serial (or the owner looking the item over when it has none) for the marks,
                    // and the owner confirming the item for the place, date and description.
                    approve.Parameters.AddWithValue("@MarksMatch", serialChecked.HasValue ? serialChecked.Value : itemComplete);
                    approve.Parameters.AddWithValue("@PlaceDateOk", itemComplete);
                    approve.Parameters.AddWithValue("@DescriptionOk", itemComplete);
                    approve.Parameters.AddWithValue("@IDChecked", idChecked);
                    SqlParameter ticket = approve.Parameters.Add(DbHelper.Output("@TicketNumber", SqlDbType.VarChar, 15));
                    approve.ExecuteNonQuery();
                    ticketNumber = ticket.Value.ToString();

                    SqlCommand giveBack = NewProcedure("usp_GiveBack", connection, transaction);
                    giveBack.Parameters.AddWithValue("@TicketNumber", ticketNumber);
                    giveBack.Parameters.AddWithValue("@ItemID", itemID);
                    giveBack.Parameters.AddWithValue("@ReceivedByName", receivedByName);
                    giveBack.Parameters.AddWithValue("@ReceivedByIDNumber", receivedByIDNumber);
                    giveBack.Parameters.AddWithValue("@ReceivedByUserID", claimantID);
                    giveBack.Parameters.AddWithValue("@ContactNumber", (object)contactNumber ?? DBNull.Value);
                    giveBack.Parameters.AddWithValue("@CourseOrDept", (object)courseOrDept ?? DBNull.Value);
                    giveBack.Parameters.AddWithValue("@IDChecked", idChecked);
                    giveBack.Parameters.AddWithValue("@SerialChecked", serialChecked.HasValue ? (object)serialChecked.Value : DBNull.Value);
                    giveBack.Parameters.AddWithValue("@ItemComplete", itemComplete);
                    giveBack.Parameters.AddWithValue("@VerificationNotes", (object)verificationNotes ?? DBNull.Value);
                    giveBack.Parameters.AddWithValue("@GivenBy", givenBy);
                    SqlParameter slip = giveBack.Parameters.Add(DbHelper.Output("@SlipNumber", SqlDbType.VarChar, 15));
                    giveBack.ExecuteNonQuery();

                    transaction.Commit();
                    return slip.Value.ToString();
                }
                catch (SqlException)
                {
                    // A procedure that fails rolls back on its own and ends the transaction
                    if (transaction.Connection != null)
                        transaction.Rollback();
                    throw;
                }
            }
        }

        private static SqlCommand NewProcedure(string name, SqlConnection connection, SqlTransaction transaction)
        {
            SqlCommand command = new SqlCommand(name, connection, transaction);
            command.CommandType = CommandType.StoredProcedure;
            return command;
        }
    }
}
