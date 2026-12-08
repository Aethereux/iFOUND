using System;
using System.Data;
using System.Data.SqlClient;

namespace iFOUND.Data
{
    public static partial class ClaimRepository
    {
        // submittedBy = faculty at the desk for a walk-in claim; null when the student sends it.
        // lostLocationOther is the place the student typed when it is not on the list.
        public static string SubmitClaim(int itemID, int claimantID, string ownerDetails, int? reportID,
            int? lostLocationID, string lostLocationOther, DateTime? dateLost, int? submittedBy, out int claimID)
        {
            SqlParameter outClaimID = DbHelper.Output("@ClaimID", SqlDbType.Int, 0);
            SqlParameter outNumber = DbHelper.Output("@ClaimNumber", SqlDbType.VarChar, 15);

            DbHelper.ExecuteProcedure("usp_SubmitClaim",
                new SqlParameter("@ItemID", itemID),
                new SqlParameter("@ClaimantID", claimantID),
                new SqlParameter("@OwnerDetails", ownerDetails),
                new SqlParameter("@ReportID", (object)reportID),
                new SqlParameter("@LostLocationID", (object)lostLocationID),
                new SqlParameter("@LostLocationOther", (object)lostLocationOther),
                new SqlParameter("@DateLost", (object)dateLost),
                new SqlParameter("@SubmittedBy", (object)submittedBy),
                outClaimID,
                outNumber);

            claimID = Convert.ToInt32(outClaimID.Value);
            return outNumber.Value.ToString();
        }

        public static void AddProof(int claimID, string proofType, byte[] photo, string notes)
        {
            DbHelper.ExecuteNonQuery(
                "INSERT INTO ClaimProofs (ClaimID, ProofType, Photo, Notes) VALUES (@ClaimID, @ProofType, @Photo, @Notes)",
                new SqlParameter("@ClaimID", claimID),
                new SqlParameter("@ProofType", proofType),
                new SqlParameter("@Photo", SqlDbType.VarBinary, -1) { Value = (object)photo ?? DBNull.Value },
                new SqlParameter("@Notes", (object)notes ?? DBNull.Value));
        }

        // Returns the claim ticket number; the other open claims on the item go on hold
        public static string ApproveClaim(int claimID, int reviewedBy, bool? marksMatch, bool? placeDateOk,
            bool? descriptionOk, bool? idChecked)
        {
            SqlParameter outTicket = DbHelper.Output("@TicketNumber", SqlDbType.VarChar, 15);
            DbHelper.ExecuteProcedure("usp_ApproveClaim",
                new SqlParameter("@ClaimID", claimID),
                new SqlParameter("@ReviewedBy", reviewedBy),
                new SqlParameter("@MarksMatch", (object)marksMatch),
                new SqlParameter("@PlaceDateOk", (object)placeDateOk),
                new SqlParameter("@DescriptionOk", (object)descriptionOk),
                new SqlParameter("@IDChecked", (object)idChecked),
                outTicket);
            return outTicket.Value.ToString();
        }

        public static void DeclineClaim(int claimID, int reviewedBy, string reason, bool? marksMatch, bool? placeDateOk,
            bool? descriptionOk, bool? idChecked)
        {
            DbHelper.ExecuteProcedure("usp_DeclineClaim",
                new SqlParameter("@ClaimID", claimID),
                new SqlParameter("@ReviewedBy", reviewedBy),
                new SqlParameter("@DeclineReason", reason),
                new SqlParameter("@MarksMatch", (object)marksMatch),
                new SqlParameter("@PlaceDateOk", (object)placeDateOk),
                new SqlParameter("@DescriptionOk", (object)descriptionOk),
                new SqlParameter("@IDChecked", (object)idChecked));
        }

        public static void AskMoreProof(int claimID, int reviewedBy, string message)
        {
            DbHelper.ExecuteProcedure("usp_AskMoreProof",
                new SqlParameter("@ClaimID", claimID),
                new SqlParameter("@ReviewedBy", reviewedBy),
                new SqlParameter("@Message", message));
        }

        public static void AddMessage(int claimID, int fromUserID, string message)
        {
            DbHelper.ExecuteNonQuery(
                "INSERT INTO ClaimMessages (ClaimID, FromUserID, Message) VALUES (@ClaimID, @FromUserID, @Message)",
                new SqlParameter("@ClaimID", claimID),
                new SqlParameter("@FromUserID", fromUserID),
                new SqlParameter("@Message", message));
        }

        // The newest message the office wrote on a claim since a date, or "" when there is none.
        // since = null for any date.
        public static string GetOfficeNote(int claimID, int claimantID, DateTime? since)
        {
            object note = DbHelper.ExecuteScalar(
                "SELECT TOP 1 Message FROM ClaimMessages " +
                "WHERE ClaimID = @ClaimID AND FromUserID <> @ClaimantID AND (@Since IS NULL OR DateSent >= @Since) " +
                "ORDER BY DateSent DESC, MessageID DESC",
                new SqlParameter("@ClaimID", claimID),
                new SqlParameter("@ClaimantID", claimantID),
                new SqlParameter("@Since", since.HasValue ? (object)since.Value : DBNull.Value));
            return note == null || note == DBNull.Value ? "" : note.ToString();
        }

        public static DataTable GetMessages(int claimID)
        {
            return DbHelper.GetDataTable(
                "SELECT M.MessageID, M.Message, M.DateSent, U.FullName AS FromName, U.Role AS FromRole " +
                "FROM ClaimMessages M INNER JOIN Users U ON M.FromUserID = U.UserID " +
                "WHERE M.ClaimID = @ClaimID ORDER BY M.DateSent",
                new SqlParameter("@ClaimID", claimID));
        }
    }
}
