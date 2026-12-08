/* =========================================================
   iFOUND - 03 Views and Stored Procedures
   Role checks for admin-only actions are done in C#.
   Every procedure runs in one transaction and writes ActivityLog.
   ========================================================= */

-- What students may see: no hidden details, serial, finder or locker
CREATE VIEW vw_PublicItems
AS
SELECT I.ItemID, I.ItemNumber, I.ItemName, C.CategoryName, L.LocationName AS FoundAt,
       I.DateFound, I.PublicDescription, I.Status,
       CAST(CASE WHEN EXISTS (SELECT 1 FROM ItemPhotos P WHERE P.ItemID = I.ItemID)
                 THEN 1 ELSE 0 END AS BIT) AS HasPhoto
FROM Items I
INNER JOIN Categories C ON I.CategoryID = C.CategoryID
INNER JOIN Locations L ON I.FoundLocationID = L.LocationID
WHERE I.Status IN ('InOffice', 'UnderReview');
GO

-- A view can't keep an ORDER BY; select with ORDER BY DateSubmitted for oldest first
CREATE VIEW vw_ClaimQueue
AS
SELECT CL.ClaimID, CL.ClaimNumber, CL.Status, CL.DateSubmitted,
       DATEDIFF(DAY, CL.DateSubmitted, GETDATE()) AS DaysWaiting,
       CL.ClaimantID, U.FullName AS ClaimantName, U.IDNumber AS ClaimantIDNumber, U.CourseOrDept,
       I.ItemID, I.ItemNumber, I.ItemName, K.LockerCode, CL.OwnerDetails,
       (SELECT COUNT(*)
        FROM Claims O
        WHERE O.ItemID = CL.ItemID
          AND O.ClaimID <> CL.ClaimID
          AND O.Status IN ('Pending', 'MoreProof', 'OnHold', 'Approved')) AS OtherClaimsOnItem
FROM Claims CL
INNER JOIN Users U ON CL.ClaimantID = U.UserID
INNER JOIN Items I ON CL.ItemID = I.ItemID
LEFT JOIN Lockers K ON I.LockerID = K.LockerID
WHERE CL.Status IN ('Pending', 'MoreProof');
GO

CREATE VIEW vw_Dashboard
AS
SELECT
    (SELECT COUNT(*) FROM Items WHERE Status = 'InOffice')    AS InOffice,
    (SELECT COUNT(*) FROM Items WHERE Status = 'UnderReview') AS UnderReview,
    (SELECT COUNT(*) FROM Items WHERE Status = 'ReadyPickup') AS ReadyPickup,
    (SELECT COUNT(*) FROM Releases
     WHERE DateReleased >= DATEADD(DAY, -30, GETDATE()))     AS ReturnedLast30Days,
    (SELECT COUNT(*) FROM Releases)                          AS ReturnedAll,
    (SELECT COUNT(*) FROM Reports
     WHERE ReportType = 'Found' AND Status = 'NotTurnedIn')   AS NotTurnedInReports,
    (SELECT COUNT(*) FROM Claims
     WHERE Status IN ('Pending', 'MoreProof'))                AS WaitingClaims;
GO

-- Items that reach the archive limit within the next 7 days (or already passed it).
-- The clock counts from KeptSince when the item was restored or came back from an expired ticket.
CREATE VIEW vw_ItemsNearArchive
AS
SELECT I.ItemID, I.ItemNumber, I.ItemName, I.DateFound, K.LockerCode,
       DATEDIFF(DAY, ISNULL(I.KeptSince, I.DateFound), GETDATE()) AS DaysInOffice,
       DATEADD(DAY, S.ArchiveAfterDays, CAST(ISNULL(I.KeptSince, I.DateFound) AS DATE)) AS ArchiveDate
FROM Items I
LEFT JOIN Lockers K ON I.LockerID = K.LockerID
CROSS JOIN (SELECT CAST(SettingValue AS INT) AS ArchiveAfterDays
            FROM Settings
            WHERE SettingKey = 'ArchiveAfterDays') S
WHERE I.Status = 'InOffice'
  AND DATEDIFF(DAY, ISNULL(I.KeptSince, I.DateFound), GETDATE()) >= S.ArchiveAfterDays - 7;
GO

CREATE PROCEDURE usp_LogItem
    @ItemName            NVARCHAR(100),
    @CategoryID          INT,
    @FoundLocationID     INT,
    @DateFound           DATETIME,
    @PublicDescription   NVARCHAR(500) = NULL,
    @HiddenDetails       NVARCHAR(500) = NULL,
    @SerialNumber        NVARCHAR(50)  = NULL,
    @LockerID            INT           = NULL,
    @TurnedInBy          NVARCHAR(100),
    @TurnedInByIDNumber  VARCHAR(20)   = NULL,
    @TurnedInByUserID    INT           = NULL,
    @LoggedBy            INT,
    @ReportID            INT           = NULL,
    @ItemID              INT           = NULL OUTPUT,
    @ItemNumber          VARCHAR(10)   = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    DECLARE @v_Next INT, @v_LockerText NVARCHAR(30), @v_ReportStatus VARCHAR(12),
            @v_ReportType VARCHAR(5), @v_ReportedBy INT;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF @DateFound > GETDATE()
            THROW 50001, 'The date found can''t be later than today.', 1;

        IF @LockerID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM Lockers WHERE LockerID = @LockerID AND IsActive = 1)
            THROW 50002, 'That locker is not available.', 1;

        IF @ReportID IS NOT NULL
        BEGIN
            SELECT @v_ReportType = ReportType, @v_ReportStatus = Status, @v_ReportedBy = ReportedBy
            FROM Reports WITH (UPDLOCK)
            WHERE ReportID = @ReportID;

            IF @v_ReportType IS NULL OR @v_ReportType <> 'Found'
                THROW 50003, 'That found report does not exist.', 1;
            IF @v_ReportStatus = 'Cancelled'
                THROW 50005, 'The student cancelled this found report.', 1;
            IF @v_ReportStatus <> 'NotTurnedIn'
                THROW 50004, 'This found report was already turned in.', 1;

            -- the student who filed the report is the finder, so they can't claim it later
            IF @TurnedInByUserID IS NULL
                SET @TurnedInByUserID = @v_ReportedBy;
        END

        SELECT @v_Next = ISNULL(MAX(CAST(SUBSTRING(ItemNumber, 4, 7) AS INT)), 0) + 1
        FROM Items WITH (UPDLOCK, HOLDLOCK);
        SET @ItemNumber = 'LF-' + FORMAT(@v_Next, '0000');

        INSERT INTO Items (ItemNumber, ItemName, CategoryID, FoundLocationID, DateFound, PublicDescription,
                           HiddenDetails, SerialNumber, LockerID, Status, TurnedInBy, TurnedInByIDNumber,
                           TurnedInByUserID, LoggedBy, KeptSince)
        VALUES (@ItemNumber, @ItemName, @CategoryID, @FoundLocationID, @DateFound, @PublicDescription,
                @HiddenDetails, @SerialNumber, @LockerID, 'InOffice', @TurnedInBy, @TurnedInByIDNumber,
                @TurnedInByUserID, @LoggedBy,
                -- logged a day or more after it was found (copied from the paper logbook): the office has only kept it since today
                CASE WHEN @DateFound < DATEADD(DAY, -1, GETDATE()) THEN GETDATE() END);
        SET @ItemID = SCOPE_IDENTITY();

        IF @ReportID IS NOT NULL
            UPDATE Reports SET Status = 'TurnedIn', ItemID = @ItemID WHERE ReportID = @ReportID;

        -- lost reports sent before the item came in: same category and place, lost on or before the day it was found
        INSERT INTO ReportMatches (ReportID, ItemID)
        SELECT ReportID, @ItemID
        FROM Reports
        WHERE ReportType = 'Lost'
          AND Status IN ('Open', 'Matched')
          AND CategoryID = @CategoryID
          AND LocationID = @FoundLocationID
          AND CAST(EventDate AS DATE) <= @DateFound
          AND (@TurnedInByUserID IS NULL OR ReportedBy <> @TurnedInByUserID);

        UPDATE Reports
        SET Status = 'Matched'
        WHERE Status = 'Open'
          AND ReportID IN (SELECT ReportID FROM ReportMatches WHERE ItemID = @ItemID);

        SELECT @v_LockerText = CASE LockerType WHEN 'Drawer' THEN N' into Drawer ' ELSE N' into Locker ' END + LockerCode
        FROM Lockers
        WHERE LockerID = @LockerID;

        INSERT INTO ActivityLog (UserID, Action, RecordType, RecordID, Details)
        VALUES (@LoggedBy, 'LogItem', 'Item', @ItemID,
                LEFT(N'Logged ' + @ItemName + N' (' + @ItemNumber + N')' + ISNULL(@v_LockerText, N''), 500));

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- Runs inside the caller's transaction after a claim on @ItemID is declined or the item leaves the office.
-- A match only stays live while its claim is open or the suggested item is still in the office.
CREATE PROCEDURE usp_RefreshItemReports
    @ItemID  INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE M
    SET MatchStatus = 'NotMine'
    FROM ReportMatches M
    WHERE M.ItemID = @ItemID
      AND M.MatchStatus = 'Claimed'
      AND EXISTS (SELECT 1 FROM Claims C
                  WHERE C.ReportID = M.ReportID AND C.ItemID = M.ItemID AND C.Status = 'Declined')
      AND NOT EXISTS (SELECT 1 FROM Claims C
                      WHERE C.ReportID = M.ReportID AND C.ItemID = M.ItemID
                        AND C.Status IN ('Pending', 'MoreProof', 'OnHold', 'Approved', 'Returned'));

    UPDATE R
    SET Status = 'Open'
    FROM Reports R
    WHERE R.ReportType = 'Lost'
      AND R.Status = 'Matched'
      AND R.ReportID IN (SELECT ReportID FROM ReportMatches WHERE ItemID = @ItemID)
      AND NOT EXISTS (SELECT 1 FROM ReportMatches M
                      INNER JOIN Items I ON M.ItemID = I.ItemID
                      WHERE M.ReportID = R.ReportID
                        AND (M.MatchStatus = 'Claimed'
                             OR (M.MatchStatus = 'Suggested' AND I.Status IN ('InOffice', 'UnderReview'))));
END;
GO

CREATE PROCEDURE usp_SubmitClaim
    @ItemID          INT,
    @ClaimantID      INT,
    @OwnerDetails    NVARCHAR(500),
    @ReportID        INT         = NULL,
    @LostLocationID  INT         = NULL,
    @LostLocationOther NVARCHAR(100) = NULL,
    @DateLost        DATE        = NULL,
    @SubmittedBy     INT         = NULL,    -- faculty at the desk for a walk-in; NULL = the student
    @ClaimID         INT         = NULL OUTPUT,
    @ClaimNumber     VARCHAR(15) = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    DECLARE @v_ItemStatus VARCHAR(12), @v_ItemName NVARCHAR(100), @v_TurnedInByUserID INT,
            @v_ClaimantName NVARCHAR(100), @v_MaxOpen INT, @v_OpenCount INT, @v_Next INT,
            @v_Prefix VARCHAR(8), @v_Msg NVARCHAR(400), @v_Details NVARCHAR(500);

    BEGIN TRY
        BEGIN TRANSACTION;

        SELECT @v_ItemStatus = Status, @v_ItemName = ItemName, @v_TurnedInByUserID = TurnedInByUserID
        FROM Items WITH (UPDLOCK)
        WHERE ItemID = @ItemID;

        IF @v_ItemStatus IS NULL
            THROW 50010, 'This item does not exist.', 1;
        IF @v_ItemStatus NOT IN ('InOffice', 'UnderReview')
            THROW 50011, 'This item can''t be claimed right now.', 1;

        SELECT @v_ClaimantName = FullName FROM Users WHERE UserID = @ClaimantID AND IsActive = 1;
        IF @v_ClaimantName IS NULL
            THROW 50012, 'This account is not active.', 1;

        IF LTRIM(RTRIM(ISNULL(@OwnerDetails, N''))) = N''
            THROW 50013, 'Describe the item so the office can check that it''s yours.', 1;

        -- a finder can't claim their own find
        IF @ClaimantID = @v_TurnedInByUserID
            THROW 50014, 'You turned in this item, so you can''t claim it.', 1;

        IF EXISTS (SELECT 1 FROM Claims
                   WHERE ItemID = @ItemID AND ClaimantID = @ClaimantID
                     AND Status IN ('Pending', 'MoreProof', 'OnHold', 'Approved'))
            THROW 50015, 'You already have an open claim for this item.', 1;

        SELECT @v_MaxOpen = CAST(SettingValue AS INT) FROM Settings WHERE SettingKey = 'MaxOpenClaims';
        SELECT @v_OpenCount = COUNT(*)
        FROM Claims WITH (UPDLOCK, HOLDLOCK)
        WHERE ClaimantID = @ClaimantID
          AND Status IN ('Pending', 'MoreProof', 'OnHold', 'Approved');

        IF @v_OpenCount >= @v_MaxOpen
        BEGIN
            SET @v_Msg = N'You can only have ' + CAST(@v_MaxOpen AS NVARCHAR(10)) + N' open claims at a time.';
            THROW 50016, @v_Msg, 1;
        END

        IF @ReportID IS NOT NULL
           AND NOT EXISTS (SELECT 1 FROM Reports
                           WHERE ReportID = @ReportID AND ReportedBy = @ClaimantID
                             AND ReportType = 'Lost' AND Status IN ('Open', 'Matched'))
            THROW 50017, 'That lost report can''t be linked to this claim.', 1;

        SET @v_Prefix = 'CL-' + CAST(YEAR(GETDATE()) AS VARCHAR(4)) + '-';
        SELECT @v_Next = ISNULL(MAX(CAST(SUBSTRING(ClaimNumber, 9, 7) AS INT)), 0) + 1
        FROM Claims WITH (UPDLOCK, HOLDLOCK)
        WHERE ClaimNumber LIKE @v_Prefix + '%';
        SET @ClaimNumber = @v_Prefix + FORMAT(@v_Next, '0000');

        INSERT INTO Claims (ClaimNumber, ItemID, ClaimantID, ReportID, LostLocationID, LostLocationOther, DateLost, OwnerDetails)
        VALUES (@ClaimNumber, @ItemID, @ClaimantID, @ReportID, @LostLocationID,
                NULLIF(LTRIM(RTRIM(@LostLocationOther)), N''), @DateLost, @OwnerDetails);
        SET @ClaimID = SCOPE_IDENTITY();

        IF @v_ItemStatus = 'InOffice'
            UPDATE Items SET Status = 'UnderReview' WHERE ItemID = @ItemID;

        IF @ReportID IS NOT NULL
        BEGIN
            UPDATE Reports SET Status = 'Matched' WHERE ReportID = @ReportID AND Status = 'Open';

            IF EXISTS (SELECT 1 FROM ReportMatches WHERE ReportID = @ReportID AND ItemID = @ItemID)
                UPDATE ReportMatches SET MatchStatus = 'Claimed' WHERE ReportID = @ReportID AND ItemID = @ItemID;
            ELSE
                INSERT INTO ReportMatches (ReportID, ItemID, MatchStatus) VALUES (@ReportID, @ItemID, 'Claimed');
        END

        IF @SubmittedBy IS NULL OR @SubmittedBy = @ClaimantID
            SET @v_Details = N'Sent a claim for ' + @v_ItemName + N' (' + @ClaimNumber + N')';
        ELSE
            SET @v_Details = N'Created a claim for ' + @v_ClaimantName + N': ' + @v_ItemName + N' (' + @ClaimNumber + N')';

        INSERT INTO ActivityLog (UserID, Action, RecordType, RecordID, Details)
        VALUES (ISNULL(@SubmittedBy, @ClaimantID), 'SubmitClaim', 'Claim', @ClaimID, LEFT(@v_Details, 500));

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE usp_ApproveClaim
    @ClaimID       INT,
    @ReviewedBy    INT,
    @MarksMatch    BIT         = NULL,
    @PlaceDateOk   BIT         = NULL,
    @DescriptionOk BIT         = NULL,
    @IDChecked     BIT         = NULL,
    @TicketNumber  VARCHAR(15) = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    DECLARE @v_ItemID INT, @v_Status VARCHAR(10), @v_ClaimantID INT, @v_ClaimNumber VARCHAR(15),
            @v_ClaimantName NVARCHAR(100), @v_ItemName NVARCHAR(100), @v_Days INT,
            @v_ExpiresOn DATETIME, @v_TicketID INT, @v_OnHold INT, @v_OnHoldName NVARCHAR(100),
            @v_Details NVARCHAR(500);

    BEGIN TRY
        BEGIN TRANSACTION;

        SELECT @v_ItemID = C.ItemID, @v_Status = C.Status, @v_ClaimantID = C.ClaimantID,
               @v_ClaimNumber = C.ClaimNumber, @v_ClaimantName = U.FullName, @v_ItemName = I.ItemName
        FROM Claims C WITH (UPDLOCK)
        INNER JOIN Users U ON C.ClaimantID = U.UserID
        INNER JOIN Items I ON C.ItemID = I.ItemID
        WHERE C.ClaimID = @ClaimID;

        IF @v_ItemID IS NULL
            THROW 50020, 'This claim does not exist.', 1;

        IF EXISTS (SELECT 1 FROM Claims WITH (UPDLOCK)
                   WHERE ItemID = @v_ItemID AND Status = 'Approved' AND ClaimID <> @ClaimID)
            THROW 50021, 'This item already has an approved claim.', 1;

        IF @v_Status NOT IN ('Pending', 'MoreProof')
            THROW 50022, 'Only a claim under review can be approved.', 1;

        IF @ReviewedBy = @v_ClaimantID
            THROW 50023, 'You can''t review your own claim.', 1;

        IF NOT EXISTS (SELECT 1 FROM Users
                       WHERE UserID = @ReviewedBy AND Role IN ('Admin', 'Faculty') AND IsActive = 1)
            THROW 50024, 'Only faculty and admins can review claims.', 1;

        UPDATE Claims
        SET Status = 'Approved', ReviewedBy = @ReviewedBy, DateReviewed = GETDATE(),
            MarksMatch = @MarksMatch, PlaceDateOk = @PlaceDateOk,
            DescriptionOk = @DescriptionOk, IDChecked = @IDChecked
        WHERE ClaimID = @ClaimID;

        -- the other claims wait in case the owner doesn't pick it up
        UPDATE Claims
        SET Status = 'OnHold'
        WHERE ItemID = @v_ItemID AND ClaimID <> @ClaimID AND Status IN ('Pending', 'MoreProof');
        SET @v_OnHold = @@ROWCOUNT;

        -- due at closing time (5:00 PM) on the last day
        SELECT @v_Days = CAST(SettingValue AS INT) FROM Settings WHERE SettingKey = 'TicketExpiryDays';
        SET @v_ExpiresOn = DATEADD(HOUR, 17, CAST(DATEADD(DAY, @v_Days, CAST(GETDATE() AS DATE)) AS DATETIME));
        SET @TicketNumber = 'CT-' + SUBSTRING(@v_ClaimNumber, 4, 12);

        INSERT INTO ClaimTickets (TicketNumber, ClaimID, ExpiresOn)
        VALUES (@TicketNumber, @ClaimID, @v_ExpiresOn);
        SET @v_TicketID = SCOPE_IDENTITY();

        UPDATE Items SET Status = 'ReadyPickup' WHERE ItemID = @v_ItemID;

        SET @v_Details = N'Approved ' + @v_ClaimantName + N'''s claim for the ' + @v_ItemName
                       + N' (' + @v_ClaimNumber + N') - ticket ' + @TicketNumber;

        IF @v_OnHold = 1
        BEGIN
            SELECT @v_OnHoldName = U.FullName
            FROM Claims C
            INNER JOIN Users U ON C.ClaimantID = U.UserID
            WHERE C.ItemID = @v_ItemID AND C.Status = 'OnHold';
            SET @v_Details = @v_Details + N' - ' + @v_OnHoldName + N'''s claim put on hold';
        END
        ELSE IF @v_OnHold > 1
            SET @v_Details = @v_Details + N' - ' + CAST(@v_OnHold AS NVARCHAR(10)) + N' other claims put on hold';

        INSERT INTO ActivityLog (UserID, Action, RecordType, RecordID, Details)
        VALUES (@ReviewedBy, 'ApproveClaim', 'Claim', @ClaimID, LEFT(@v_Details, 500));

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE usp_DeclineClaim
    @ClaimID        INT,
    @ReviewedBy     INT,
    @DeclineReason  NVARCHAR(100),
    @MarksMatch     BIT = NULL,
    @PlaceDateOk    BIT = NULL,
    @DescriptionOk  BIT = NULL,
    @IDChecked      BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    DECLARE @v_ItemID INT, @v_Status VARCHAR(10), @v_ClaimantID INT, @v_ClaimNumber VARCHAR(15),
            @v_ClaimantName NVARCHAR(100), @v_ItemName NVARCHAR(100), @v_ItemStatus VARCHAR(12);

    BEGIN TRY
        BEGIN TRANSACTION;

        IF LTRIM(RTRIM(ISNULL(@DeclineReason, N''))) = N''
            THROW 50030, 'Give a reason for declining this claim.', 1;

        SELECT @v_ItemID = C.ItemID, @v_Status = C.Status, @v_ClaimantID = C.ClaimantID,
               @v_ClaimNumber = C.ClaimNumber, @v_ClaimantName = U.FullName,
               @v_ItemName = I.ItemName, @v_ItemStatus = I.Status
        FROM Claims C WITH (UPDLOCK)
        INNER JOIN Users U ON C.ClaimantID = U.UserID
        INNER JOIN Items I ON C.ItemID = I.ItemID
        WHERE C.ClaimID = @ClaimID;

        IF @v_ItemID IS NULL
            THROW 50031, 'This claim does not exist.', 1;
        IF @v_Status NOT IN ('Pending', 'MoreProof', 'OnHold')
            THROW 50032, 'This claim is no longer under review.', 1;
        IF @ReviewedBy = @v_ClaimantID
            THROW 50033, 'You can''t review your own claim.', 1;
        IF NOT EXISTS (SELECT 1 FROM Users
                       WHERE UserID = @ReviewedBy AND Role IN ('Admin', 'Faculty') AND IsActive = 1)
            THROW 50034, 'Only faculty and admins can review claims.', 1;

        UPDATE Claims
        SET Status = 'Declined', DeclineReason = @DeclineReason, ReviewedBy = @ReviewedBy,
            DateReviewed = GETDATE(), MarksMatch = @MarksMatch, PlaceDateOk = @PlaceDateOk,
            DescriptionOk = @DescriptionOk, IDChecked = @IDChecked
        WHERE ClaimID = @ClaimID;

        IF @v_ItemStatus = 'UnderReview'
           AND NOT EXISTS (SELECT 1 FROM Claims
                           WHERE ItemID = @v_ItemID
                             AND Status IN ('Pending', 'MoreProof', 'OnHold', 'Approved'))
            UPDATE Items SET Status = 'InOffice', KeptSince = GETDATE() WHERE ItemID = @v_ItemID;

        -- the item was not theirs, so the lost report waits again unless another match is still open
        EXEC usp_RefreshItemReports @v_ItemID;

        INSERT INTO ActivityLog (UserID, Action, RecordType, RecordID, Details)
        VALUES (@ReviewedBy, 'DeclineClaim', 'Claim', @ClaimID,
                LEFT(N'Declined ' + @v_ClaimantName + N'''s claim for the ' + @v_ItemName
                     + N' (' + @v_ClaimNumber + N'). Reason: ' + @DeclineReason, 500));

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE usp_AskMoreProof
    @ClaimID     INT,
    @ReviewedBy  INT,
    @Message     NVARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    DECLARE @v_Status VARCHAR(10), @v_ClaimantID INT, @v_ClaimNumber VARCHAR(15),
            @v_ClaimantName NVARCHAR(100), @v_ItemName NVARCHAR(100);

    BEGIN TRY
        BEGIN TRANSACTION;

        IF LTRIM(RTRIM(ISNULL(@Message, N''))) = N''
            THROW 50040, 'Write what proof the student should send.', 1;

        SELECT @v_Status = C.Status, @v_ClaimantID = C.ClaimantID, @v_ClaimNumber = C.ClaimNumber,
               @v_ClaimantName = U.FullName, @v_ItemName = I.ItemName
        FROM Claims C WITH (UPDLOCK)
        INNER JOIN Users U ON C.ClaimantID = U.UserID
        INNER JOIN Items I ON C.ItemID = I.ItemID
        WHERE C.ClaimID = @ClaimID;

        IF @v_Status IS NULL
            THROW 50041, 'This claim does not exist.', 1;
        IF @v_Status NOT IN ('Pending', 'MoreProof')
            THROW 50042, 'This claim is no longer under review.', 1;
        IF @ReviewedBy = @v_ClaimantID
            THROW 50043, 'You can''t review your own claim.', 1;
        IF NOT EXISTS (SELECT 1 FROM Users
                       WHERE UserID = @ReviewedBy AND Role IN ('Admin', 'Faculty') AND IsActive = 1)
            THROW 50044, 'Only faculty and admins can review claims.', 1;

        UPDATE Claims SET Status = 'MoreProof' WHERE ClaimID = @ClaimID;

        INSERT INTO ClaimMessages (ClaimID, FromUserID, Message)
        VALUES (@ClaimID, @ReviewedBy, @Message);

        INSERT INTO ActivityLog (UserID, Action, RecordType, RecordID, Details)
        VALUES (@ReviewedBy, 'AskMoreProof', 'Claim', @ClaimID,
                LEFT(N'Asked ' + @v_ClaimantName + N' for more proof for the ' + @v_ItemName
                     + N' (' + @v_ClaimNumber + N')', 500));

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE usp_GiveBack
    @TicketNumber        VARCHAR(15),
    @ItemID              INT,
    @ReceivedByName      NVARCHAR(100),
    @ReceivedByIDNumber  VARCHAR(20),
    @ReceivedByUserID    INT           = NULL,
    @ContactNumber       VARCHAR(20)   = NULL,
    @CourseOrDept        NVARCHAR(100) = NULL,
    @IDChecked           BIT           = 0,
    @SerialChecked       BIT           = NULL,
    @ItemComplete        BIT           = 0,
    @VerificationNotes   NVARCHAR(500) = NULL,
    @GivenBy             INT,
    @SlipNumber          VARCHAR(15)   = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    DECLARE @v_TicketID INT, @v_TicketStatus VARCHAR(10), @v_ExpiresOn DATETIME, @v_ClaimID INT,
            @v_ClaimItemID INT, @v_ClaimStatus VARCHAR(10), @v_ClaimantID INT, @v_ReportID INT,
            @v_ItemName NVARCHAR(100), @v_ItemNumber VARCHAR(10), @v_Prefix VARCHAR(8),
            @v_Next INT, @v_ReleaseID INT;

    BEGIN TRY
        BEGIN TRANSACTION;

        SELECT @v_TicketID = T.TicketID, @v_TicketStatus = T.TicketStatus, @v_ExpiresOn = T.ExpiresOn,
               @v_ClaimID = C.ClaimID, @v_ClaimItemID = C.ItemID, @v_ClaimStatus = C.Status,
               @v_ClaimantID = C.ClaimantID, @v_ReportID = C.ReportID
        FROM ClaimTickets T WITH (UPDLOCK)
        INNER JOIN Claims C WITH (UPDLOCK) ON T.ClaimID = C.ClaimID
        WHERE T.TicketNumber = @TicketNumber;

        IF @v_TicketID IS NULL
            THROW 50050, 'This claim ticket does not exist.', 1;
        IF @v_ClaimItemID <> @ItemID
            THROW 50051, 'This ticket is for a different item.', 1;
        IF @v_TicketStatus = 'Used'
            THROW 50052, 'This ticket was already used.', 1;
        -- maintenance may not have run yet, so check the date too
        IF @v_TicketStatus = 'Expired' OR @v_ExpiresOn < GETDATE()
            THROW 50053, 'This ticket has expired.', 1;
        IF @v_ClaimStatus <> 'Approved'
            THROW 50054, 'The claim for this ticket is not approved.', 1;
        IF LTRIM(RTRIM(ISNULL(@ReceivedByName, N''))) = N''
           OR LTRIM(RTRIM(ISNULL(@ReceivedByIDNumber, ''))) = ''
            THROW 50055, 'Enter the name and ID number of the person receiving the item.', 1;

        SELECT @v_ItemName = ItemName, @v_ItemNumber = ItemNumber FROM Items WHERE ItemID = @ItemID;

        SET @v_Prefix = 'RS-' + CAST(YEAR(GETDATE()) AS VARCHAR(4)) + '-';
        SELECT @v_Next = ISNULL(MAX(CAST(SUBSTRING(SlipNumber, 9, 7) AS INT)), 0) + 1
        FROM Releases WITH (UPDLOCK, HOLDLOCK)
        WHERE SlipNumber LIKE @v_Prefix + '%';
        SET @SlipNumber = @v_Prefix + FORMAT(@v_Next, '0000');

        INSERT INTO Releases (SlipNumber, ItemID, ClaimID, TicketID, ReceivedByName, ReceivedByIDNumber,
                              ReceivedByUserID, ContactNumber, CourseOrDept, IDChecked, SerialChecked,
                              ItemComplete, VerificationNotes, GivenBy, IsOverride)
        VALUES (@SlipNumber, @ItemID, @v_ClaimID, @v_TicketID, @ReceivedByName, @ReceivedByIDNumber,
                ISNULL(@ReceivedByUserID, @v_ClaimantID), @ContactNumber, @CourseOrDept, @IDChecked,
                @SerialChecked, @ItemComplete, @VerificationNotes, @GivenBy, 0);
        SET @v_ReleaseID = SCOPE_IDENTITY();

        UPDATE ClaimTickets SET TicketStatus = 'Used' WHERE TicketID = @v_TicketID;
        UPDATE Claims SET Status = 'Returned' WHERE ClaimID = @v_ClaimID;
        UPDATE Items SET Status = 'Returned', LockerID = NULL WHERE ItemID = @ItemID;

        IF @v_ReportID IS NOT NULL
            UPDATE Reports SET Status = 'Resolved' WHERE ReportID = @v_ReportID;

        UPDATE Claims
        SET Status = 'Declined', DeclineReason = N'Owner picked it up',
            ReviewedBy = @GivenBy, DateReviewed = GETDATE()
        WHERE ItemID = @ItemID AND ClaimID <> @v_ClaimID
          AND Status IN ('Pending', 'MoreProof', 'OnHold');

        EXEC usp_RefreshItemReports @ItemID;

        INSERT INTO ActivityLog (UserID, Action, RecordType, RecordID, Details)
        VALUES (@GivenBy, 'GiveBack', 'Release', @v_ReleaseID,
                LEFT(N'Gave back ' + @v_ItemName + N' (' + @v_ItemNumber + N') to ' + @ReceivedByName
                     + N' - slip ' + @SlipNumber, 500));

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE usp_GiveBackOverride
    @ItemID              INT,
    @ReceivedByName      NVARCHAR(100),
    @ReceivedByIDNumber  VARCHAR(20),
    @ReceivedByUserID    INT           = NULL,
    @ContactNumber       VARCHAR(20)   = NULL,
    @CourseOrDept        NVARCHAR(100) = NULL,
    @IDChecked           BIT           = 0,
    @SerialChecked       BIT           = NULL,
    @ItemComplete        BIT           = 0,
    @VerificationNotes   NVARCHAR(500) = NULL,
    @GivenBy             INT,
    @OverrideReason      NVARCHAR(500),
    @SlipNumber          VARCHAR(15)   = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    DECLARE @v_ItemStatus VARCHAR(12), @v_ItemName NVARCHAR(100), @v_ItemNumber VARCHAR(10),
            @v_Prefix VARCHAR(8), @v_Next INT, @v_ReleaseID INT;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM Users WHERE UserID = @GivenBy AND Role = 'Admin' AND IsActive = 1)
            THROW 50069, 'Only admins can give an item back without a claim.', 1;
        IF LTRIM(RTRIM(ISNULL(@OverrideReason, N''))) = N''
            THROW 50060, 'Give a reason for giving this item back without a claim.', 1;
        IF LTRIM(RTRIM(ISNULL(@ReceivedByName, N''))) = N''
           OR LTRIM(RTRIM(ISNULL(@ReceivedByIDNumber, ''))) = ''
            THROW 50061, 'Enter the name and ID number of the person receiving the item.', 1;

        SELECT @v_ItemStatus = Status, @v_ItemName = ItemName, @v_ItemNumber = ItemNumber
        FROM Items WITH (UPDLOCK)
        WHERE ItemID = @ItemID;

        IF @v_ItemStatus IS NULL
            THROW 50062, 'This item does not exist.', 1;
        IF @v_ItemStatus = 'Returned'
            THROW 50063, 'This item was already given back.', 1;
        IF @v_ItemStatus = 'Archived'
            THROW 50064, 'Restore this item from the archive first.', 1;

        IF EXISTS (SELECT 1 FROM ClaimTickets T
                   INNER JOIN Claims C ON T.ClaimID = C.ClaimID
                   WHERE C.ItemID = @ItemID AND T.TicketStatus = 'Active')
            THROW 50065, 'This item has an active claim ticket. Give it back with the ticket instead.', 1;

        SET @v_Prefix = 'RS-' + CAST(YEAR(GETDATE()) AS VARCHAR(4)) + '-';
        SELECT @v_Next = ISNULL(MAX(CAST(SUBSTRING(SlipNumber, 9, 7) AS INT)), 0) + 1
        FROM Releases WITH (UPDLOCK, HOLDLOCK)
        WHERE SlipNumber LIKE @v_Prefix + '%';
        SET @SlipNumber = @v_Prefix + FORMAT(@v_Next, '0000');

        INSERT INTO Releases (SlipNumber, ItemID, ClaimID, TicketID, ReceivedByName, ReceivedByIDNumber,
                              ReceivedByUserID, ContactNumber, CourseOrDept, IDChecked, SerialChecked,
                              ItemComplete, VerificationNotes, GivenBy, IsOverride, OverrideReason)
        VALUES (@SlipNumber, @ItemID, NULL, NULL, @ReceivedByName, @ReceivedByIDNumber,
                @ReceivedByUserID, @ContactNumber, @CourseOrDept, @IDChecked, @SerialChecked,
                @ItemComplete, @VerificationNotes, @GivenBy, 1, @OverrideReason);
        SET @v_ReleaseID = SCOPE_IDENTITY();

        UPDATE Claims
        SET Status = 'Declined', DeclineReason = N'Given back by admin override',
            ReviewedBy = @GivenBy, DateReviewed = GETDATE()
        WHERE ItemID = @ItemID AND Status IN ('Pending', 'MoreProof', 'OnHold');

        UPDATE Items SET Status = 'Returned', LockerID = NULL WHERE ItemID = @ItemID;

        EXEC usp_RefreshItemReports @ItemID;

        INSERT INTO ActivityLog (UserID, Action, RecordType, RecordID, Details, IsOverride)
        VALUES (@GivenBy, 'GiveBackOverride', 'Release', @v_ReleaseID,
                LEFT(N'Gave back without a claim: ' + @v_ItemName + N' (' + @v_ItemNumber + N') to '
                     + @ReceivedByName + N'. Reason: ' + @OverrideReason, 500), 1);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE usp_ArchiveItem
    @ItemID         INT,
    @ArchivedBy     INT,
    @ArchiveReason  NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    DECLARE @v_ItemStatus VARCHAR(12), @v_ItemName NVARCHAR(100), @v_ItemNumber VARCHAR(10),
            @v_LockerText NVARCHAR(30);

    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM Users WHERE UserID = @ArchivedBy AND Role = 'Admin' AND IsActive = 1)
            THROW 50077, 'Only admins can move items to the archive.', 1;

        IF LTRIM(RTRIM(ISNULL(@ArchiveReason, N''))) = N''
            THROW 50070, 'Give a reason for archiving this item.', 1;

        SELECT @v_ItemStatus = I.Status, @v_ItemName = I.ItemName, @v_ItemNumber = I.ItemNumber,
               @v_LockerText = CASE K.LockerType WHEN 'Drawer' THEN N'Drawer ' ELSE N'Locker ' END + K.LockerCode
        FROM Items I WITH (UPDLOCK)
        LEFT JOIN Lockers K ON I.LockerID = K.LockerID
        WHERE I.ItemID = @ItemID;

        IF @v_ItemStatus IS NULL
            THROW 50071, 'This item does not exist.', 1;
        IF @v_ItemStatus = 'Archived'
            THROW 50072, 'This item is already archived.', 1;
        IF @v_ItemStatus = 'Returned'
            THROW 50073, 'This item was already given back.', 1;

        IF EXISTS (SELECT 1 FROM Claims
                   WHERE ItemID = @ItemID AND Status IN ('Pending', 'MoreProof', 'OnHold', 'Approved'))
           OR EXISTS (SELECT 1 FROM ClaimTickets T
                      INNER JOIN Claims C ON T.ClaimID = C.ClaimID
                      WHERE C.ItemID = @ItemID AND T.TicketStatus = 'Active')
            THROW 50074, 'This item has an open claim, so it can''t be archived.', 1;

        -- the locker is freed; restoring the item assigns a locker again
        UPDATE Items
        SET Status = 'Archived', ArchivedBy = @ArchivedBy, ArchiveReason = @ArchiveReason,
            DateArchived = GETDATE(), LockerID = NULL
        WHERE ItemID = @ItemID;

        EXEC usp_RefreshItemReports @ItemID;

        INSERT INTO ActivityLog (UserID, Action, RecordType, RecordID, Details)
        VALUES (@ArchivedBy, 'ArchiveItem', 'Item', @ItemID,
                LEFT(N'Moved ' + @v_ItemName + N' (' + @v_ItemNumber + N') to the archive: ' + @ArchiveReason
                     + ISNULL(N' - ' + @v_LockerText + N' is free', N''), 500));

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- Puts an archived item back in the office, in the first empty locker of @LockerType ('Locker' or 'Drawer').
-- @LockerText is NULL when every one of them is in use; staff then pick one with Edit details.
CREATE PROCEDURE usp_RestoreItem
    @ItemID      INT,
    @RestoredBy  INT,
    @LockerType  VARCHAR(10),
    @LockerText  NVARCHAR(30) = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    DECLARE @v_ItemStatus VARCHAR(12), @v_ItemName NVARCHAR(100), @v_ItemNumber VARCHAR(10), @v_LockerID INT;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM Users WHERE UserID = @RestoredBy AND Role = 'Admin' AND IsActive = 1)
            THROW 50078, 'Only admins can bring items back from the archive.', 1;

        SELECT @v_ItemStatus = Status, @v_ItemName = ItemName, @v_ItemNumber = ItemNumber
        FROM Items WITH (UPDLOCK)
        WHERE ItemID = @ItemID;

        IF @v_ItemStatus IS NULL
            THROW 50075, 'This item does not exist.', 1;
        IF @v_ItemStatus <> 'Archived'
            THROW 50076, 'This item is not in the archive.', 1;

        SELECT TOP 1 @v_LockerID = K.LockerID,
               @LockerText = CASE K.LockerType WHEN 'Drawer' THEN N'Drawer ' ELSE N'Locker ' END + K.LockerCode
        FROM Lockers K WITH (UPDLOCK)
        WHERE K.LockerType = @LockerType
          AND K.IsActive = 1
          AND NOT EXISTS (SELECT 1 FROM Items I
                          WHERE I.LockerID = K.LockerID AND I.Status IN ('InOffice', 'UnderReview', 'ReadyPickup'))
        ORDER BY K.LockerCode;

        UPDATE Items
        SET Status = 'InOffice', ArchivedBy = NULL, ArchiveReason = NULL, DateArchived = NULL, LockerID = @v_LockerID,
            KeptSince = GETDATE()
        WHERE ItemID = @ItemID;

        -- lost reports that were still waiting on this item get their match back
        UPDATE Reports SET Status = 'Matched'
        WHERE ReportType = 'Lost' AND Status = 'Open'
          AND ReportID IN (SELECT ReportID FROM ReportMatches WHERE ItemID = @ItemID AND MatchStatus = 'Suggested');

        INSERT INTO ActivityLog (UserID, Action, RecordType, RecordID, Details)
        VALUES (@RestoredBy, 'RestoreItem', 'Item', @ItemID,
                LEFT(N'Brought ' + @v_ItemName + N' (' + @v_ItemNumber + N') back from the archive'
                     + ISNULL(N' into ' + @LockerText, N''), 500));

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- Called by C# at each sign-in, because LocalDB has no SQL Agent
CREATE PROCEDURE usp_RunMaintenance
    @ExpiredCount INT = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    DECLARE @v_Expired TABLE (TicketID INT, ClaimID INT, ItemID INT);
    DECLARE @v_Archived TABLE (ItemID INT);
    DECLARE @v_ArchiveDays INT, @v_Reason NVARCHAR(200), @v_ItemID INT;

    BEGIN TRY
        BEGIN TRANSACTION;

        INSERT INTO @v_Expired (TicketID, ClaimID, ItemID)
        SELECT T.TicketID, T.ClaimID, C.ItemID
        FROM ClaimTickets T WITH (UPDLOCK)
        INNER JOIN Claims C ON T.ClaimID = C.ClaimID
        WHERE T.TicketStatus = 'Active' AND T.ExpiresOn < GETDATE();

        SET @ExpiredCount = @@ROWCOUNT;

        IF @ExpiredCount > 0
        BEGIN
            UPDATE ClaimTickets SET TicketStatus = 'Expired'
            WHERE TicketID IN (SELECT TicketID FROM @v_Expired);

            UPDATE Claims SET Status = 'Expired'
            WHERE ClaimID IN (SELECT ClaimID FROM @v_Expired) AND Status = 'Approved';

            -- the student never picked it up, so the item is only a suggestion for their lost report again
            UPDATE M
            SET MatchStatus = 'Suggested'
            FROM ReportMatches M
            INNER JOIN Claims C ON M.ReportID = C.ReportID AND M.ItemID = C.ItemID
            WHERE C.ClaimID IN (SELECT ClaimID FROM @v_Expired) AND M.MatchStatus = 'Claimed';

            -- UserID NULL = done by the system
            INSERT INTO ActivityLog (UserID, Action, RecordType, RecordID, Details)
            SELECT NULL, 'ExpireTicket', 'Claim', E.ClaimID,
                   LEFT(N'Ticket ' + T.TicketNumber + N' expired: ' + U.FullName + N'''s claim for the '
                        + I.ItemName + N' (' + C.ClaimNumber + N')'
                        + CASE WHEN EXISTS (SELECT 1 FROM Claims H WHERE H.ItemID = E.ItemID AND H.Status = 'OnHold')
                               THEN N' - claims on hold reopened'
                               ELSE N' - item is back in the office' END, 500)
            FROM @v_Expired E
            INNER JOIN ClaimTickets T ON E.TicketID = T.TicketID
            INNER JOIN Claims C ON E.ClaimID = C.ClaimID
            INNER JOIN Users U ON C.ClaimantID = U.UserID
            INNER JOIN Items I ON E.ItemID = I.ItemID;

            -- the item status must be decided before the on-hold claims are reopened.
            -- Back in the office, its archive clock starts again.
            UPDATE Items
            SET Status = CASE WHEN EXISTS (SELECT 1 FROM Claims H
                                           WHERE H.ItemID = Items.ItemID AND H.Status = 'OnHold')
                              THEN 'UnderReview' ELSE 'InOffice' END,
                KeptSince = GETDATE()
            WHERE ItemID IN (SELECT ItemID FROM @v_Expired) AND Status = 'ReadyPickup';

            UPDATE Claims SET Status = 'Pending'
            WHERE Status = 'OnHold' AND ItemID IN (SELECT ItemID FROM @v_Expired);
        END

        -- unclaimed items that reached the archive limit go to the archive and free their locker
        SELECT @v_ArchiveDays = CAST(SettingValue AS INT) FROM Settings WHERE SettingKey = 'ArchiveAfterDays';

        INSERT INTO @v_Archived (ItemID)
        SELECT I.ItemID
        FROM Items I WITH (UPDLOCK)
        WHERE I.Status = 'InOffice'
          AND DATEDIFF(DAY, ISNULL(I.KeptSince, I.DateFound), GETDATE()) >= @v_ArchiveDays
          AND NOT EXISTS (SELECT 1 FROM Claims C
                          WHERE C.ItemID = I.ItemID AND C.Status IN ('Pending', 'MoreProof', 'OnHold', 'Approved'));

        IF @@ROWCOUNT > 0
        BEGIN
            SET @v_Reason = N'Not claimed after ' + CAST(@v_ArchiveDays AS NVARCHAR(10)) + N' days';

            INSERT INTO ActivityLog (UserID, Action, RecordType, RecordID, Details)
            SELECT NULL, 'ArchiveItem', 'Item', I.ItemID,
                   LEFT(N'Moved ' + I.ItemName + N' (' + I.ItemNumber + N') to the archive: ' + @v_Reason
                        + ISNULL(N' - ' + CASE K.LockerType WHEN 'Drawer' THEN N'Drawer ' ELSE N'Locker ' END
                                 + K.LockerCode + N' is free', N''), 500)
            FROM @v_Archived A
            INNER JOIN Items I ON A.ItemID = I.ItemID
            LEFT JOIN Lockers K ON I.LockerID = K.LockerID;

            UPDATE Items
            SET Status = 'Archived', ArchivedBy = NULL, ArchiveReason = @v_Reason,
                DateArchived = GETDATE(), LockerID = NULL
            WHERE ItemID IN (SELECT ItemID FROM @v_Archived);

            SELECT @v_ItemID = MIN(ItemID) FROM @v_Archived;
            WHILE @v_ItemID IS NOT NULL
            BEGIN
                EXEC usp_RefreshItemReports @v_ItemID;
                SELECT @v_ItemID = MIN(ItemID) FROM @v_Archived WHERE ItemID > @v_ItemID;
            END
        END

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

CREATE PROCEDURE usp_DeactivateUser
    @UserID         INT,
    @DeactivatedBy  INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    DECLARE @v_FullName NVARCHAR(100), @v_IDNumber VARCHAR(20), @v_IsActive BIT, @v_Count INT,
            @v_Details NVARCHAR(500);
    DECLARE @v_Withdrawn TABLE (ClaimID INT, ItemID INT, OldStatus VARCHAR(10));

    BEGIN TRY
        BEGIN TRANSACTION;

        IF @UserID = @DeactivatedBy
            THROW 50080, 'You can''t deactivate your own account.', 1;

        SELECT @v_FullName = FullName, @v_IDNumber = IDNumber, @v_IsActive = IsActive
        FROM Users WITH (UPDLOCK)
        WHERE UserID = @UserID;

        IF @v_FullName IS NULL
            THROW 50081, 'This account does not exist.', 1;
        IF @v_IsActive = 0
            THROW 50082, 'This account is already deactivated.', 1;

        UPDATE Claims
        SET Status = 'Withdrawn'
        OUTPUT inserted.ClaimID, inserted.ItemID, deleted.Status INTO @v_Withdrawn (ClaimID, ItemID, OldStatus)
        WHERE ClaimantID = @UserID AND Status IN ('Pending', 'MoreProof', 'OnHold', 'Approved');
        SET @v_Count = @@ROWCOUNT;

        IF @v_Count > 0
        BEGIN
            UPDATE ClaimTickets SET TicketStatus = 'Expired'
            WHERE TicketStatus = 'Active' AND ClaimID IN (SELECT ClaimID FROM @v_Withdrawn);

            -- an approved claim was withdrawn, so the claims waiting behind it get reviewed again.
            -- Back to waiting, the item starts its archive clock again, the same as after an expiry.
            UPDATE Claims SET Status = 'Pending'
            WHERE Status = 'OnHold'
              AND ItemID IN (SELECT ItemID FROM @v_Withdrawn WHERE OldStatus = 'Approved');

            UPDATE Items
            SET Status = CASE WHEN EXISTS (SELECT 1 FROM Claims H
                                           WHERE H.ItemID = Items.ItemID AND H.Status IN ('Pending', 'MoreProof'))
                              THEN 'UnderReview' ELSE 'InOffice' END,
                KeptSince = GETDATE()
            WHERE ItemID IN (SELECT ItemID FROM @v_Withdrawn)
              AND Status IN ('UnderReview', 'ReadyPickup')
              AND NOT EXISTS (SELECT 1 FROM Claims A WHERE A.ItemID = Items.ItemID AND A.Status = 'Approved');
        END

        UPDATE Users SET IsActive = 0 WHERE UserID = @UserID;

        SET @v_Details = N'Deactivated the account of ' + @v_FullName + N' (' + @v_IDNumber + N')';
        IF @v_Count > 0
            SET @v_Details = @v_Details + N' - ' + CAST(@v_Count AS NVARCHAR(10)) + N' open claim(s) withdrawn';

        INSERT INTO ActivityLog (UserID, Action, RecordType, RecordID, Details)
        VALUES (@DeactivatedBy, 'DeactivateUser', 'User', @UserID, @v_Details);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO
