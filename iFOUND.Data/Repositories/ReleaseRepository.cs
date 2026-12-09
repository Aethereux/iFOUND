using System;
using System.Data;
using System.Data.SqlClient;

namespace iFOUND.Data
{
    public static partial class ReleaseRepository
    {
        // Normal give back with a claim ticket. Returns the release slip number (RS-2026-0021).
        public static string GiveBack(string ticketNumber, int itemID, string receivedByName, string receivedByIDNumber,
            int? receivedByUserID, string contactNumber, string courseOrDept, bool idChecked, bool? serialChecked,
            bool itemComplete, string verificationNotes, int givenBy)
        {
            contactNumber = CleanReceiverContact(contactNumber);
            SqlParameter outSlip = DbHelper.Output("@SlipNumber", SqlDbType.VarChar, 15);
            DbHelper.ExecuteProcedure("usp_GiveBack",
                new SqlParameter("@TicketNumber", ticketNumber),
                new SqlParameter("@ItemID", itemID),
                new SqlParameter("@ReceivedByName", receivedByName),
                new SqlParameter("@ReceivedByIDNumber", receivedByIDNumber),
                new SqlParameter("@ReceivedByUserID", (object)receivedByUserID),
                new SqlParameter("@ContactNumber", (object)contactNumber),
                new SqlParameter("@CourseOrDept", (object)courseOrDept),
                new SqlParameter("@IDChecked", idChecked),
                new SqlParameter("@SerialChecked", (object)serialChecked),
                new SqlParameter("@ItemComplete", itemComplete),
                new SqlParameter("@VerificationNotes", (object)verificationNotes),
                new SqlParameter("@GivenBy", givenBy),
                outSlip);
            return outSlip.Value.ToString();
        }

        // "Give back without a claim" - admin only, checked by the caller
        public static string GiveBackOverride(int itemID, string receivedByName, string receivedByIDNumber,
            int? receivedByUserID, string contactNumber, string courseOrDept, bool idChecked, bool? serialChecked,
            bool itemComplete, string verificationNotes, int givenBy, string overrideReason)
        {
            contactNumber = CleanReceiverContact(contactNumber);
            SqlParameter outSlip = DbHelper.Output("@SlipNumber", SqlDbType.VarChar, 15);
            DbHelper.ExecuteProcedure("usp_GiveBackOverride",
                new SqlParameter("@ItemID", itemID),
                new SqlParameter("@ReceivedByName", receivedByName),
                new SqlParameter("@ReceivedByIDNumber", receivedByIDNumber),
                new SqlParameter("@ReceivedByUserID", (object)receivedByUserID),
                new SqlParameter("@ContactNumber", (object)contactNumber),
                new SqlParameter("@CourseOrDept", (object)courseOrDept),
                new SqlParameter("@IDChecked", idChecked),
                new SqlParameter("@SerialChecked", (object)serialChecked),
                new SqlParameter("@ItemComplete", itemComplete),
                new SqlParameter("@VerificationNotes", (object)verificationNotes),
                new SqlParameter("@GivenBy", givenBy),
                new SqlParameter("@OverrideReason", overrideReason),
                outSlip);
            return outSlip.Value.ToString();
        }

        // The receiver's contact number is optional; a blank one is saved as NULL
        private static string CleanReceiverContact(string contactNumber)
        {
            string clean = ContactRules.CleanContactNumber(contactNumber);
            return clean.Length == 0 ? null : clean;
        }
    }
}
