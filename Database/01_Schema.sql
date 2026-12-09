/* =========================================================
   iFOUND - 01 Schema (15 tables)
   Status columns store short codes; C# maps them to screen labels.
   ========================================================= */

CREATE TABLE Users
(
    UserID              INT IDENTITY(1,1) NOT NULL,
    IDNumber            VARCHAR(20)    NOT NULL,
    FullName            NVARCHAR(100)  NOT NULL,
    Role                VARCHAR(10)    NOT NULL,
    CourseOrDept        NVARCHAR(100)  NULL,
    ContactNumber       VARCHAR(20)    NULL,
    Email               VARCHAR(100)   NULL,
    PasswordHash        VARBINARY(32)  NOT NULL,   -- PBKDF2-SHA1, 10,000 iterations (Rfc2898DeriveBytes in C#)
    PasswordSalt        VARBINARY(16)  NOT NULL,
    MustChangePassword  BIT            NOT NULL CONSTRAINT df_Users_MustChangePassword DEFAULT 1,
    PasswordChangedOn   DATETIME       NULL,
    FailedSignIns       TINYINT        NOT NULL CONSTRAINT df_Users_FailedSignIns DEFAULT 0,
    LockedUntil         DATETIME       NULL,       -- 5 minutes after 5 failed sign-ins
    Theme               VARCHAR(10)    NOT NULL CONSTRAINT df_Users_Theme DEFAULT 'System',
    IsActive            BIT            NOT NULL CONSTRAINT df_Users_IsActive DEFAULT 1,
    LastSignIn          DATETIME       NULL,
    DateCreated         DATETIME       NOT NULL CONSTRAINT df_Users_DateCreated DEFAULT GETDATE(),
    CONSTRAINT pk_Users PRIMARY KEY (UserID),
    CONSTRAINT uq_Users_IDNumber UNIQUE (IDNumber),
    CONSTRAINT ck_Users_Role CHECK (Role IN ('Admin', 'Faculty', 'Student')),
    CONSTRAINT ck_Users_Theme CHECK (Theme IN ('Light', 'Dark', 'System')),
    -- 11 digits starting with 09, and only the school's email domain
    CONSTRAINT ck_Users_ContactNumber CHECK (ContactNumber IS NULL
                                             OR ContactNumber LIKE '09[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'),
    CONSTRAINT ck_Users_Email CHECK (Email IS NULL
                                     OR (Email LIKE '_%@tarlac.sti.edu.ph' AND Email NOT LIKE '%@%@%' AND Email NOT LIKE '% %'))
);
GO

-- A UNIQUE constraint would allow only one NULL email
CREATE UNIQUE INDEX ux_Users_Email ON Users (Email) WHERE Email IS NOT NULL;
GO

CREATE TABLE Categories
(
    CategoryID    INT IDENTITY(1,1) NOT NULL,
    CategoryName  NVARCHAR(50)  NOT NULL,
    IsActive      BIT           NOT NULL CONSTRAINT df_Categories_IsActive DEFAULT 1,
    CONSTRAINT pk_Categories PRIMARY KEY (CategoryID),
    CONSTRAINT uq_Categories_CategoryName UNIQUE (CategoryName)
);
GO

CREATE TABLE Locations
(
    LocationID    INT IDENTITY(1,1) NOT NULL,
    LocationName  NVARCHAR(100) NOT NULL,
    IsActive      BIT           NOT NULL CONSTRAINT df_Locations_IsActive DEFAULT 1,
    CONSTRAINT pk_Locations PRIMARY KEY (LocationID),
    CONSTRAINT uq_Locations_LocationName UNIQUE (LocationName)
);
GO

CREATE TABLE Lockers
(
    LockerID      INT IDENTITY(1,1) NOT NULL,
    LockerCode    VARCHAR(10)   NOT NULL,
    LockerType    VARCHAR(10)   NOT NULL,
    IsActive      BIT           NOT NULL CONSTRAINT df_Lockers_IsActive DEFAULT 1,
    CONSTRAINT pk_Lockers PRIMARY KEY (LockerID),
    CONSTRAINT uq_Lockers_LockerCode UNIQUE (LockerCode),
    CONSTRAINT ck_Lockers_LockerType CHECK (LockerType IN ('Locker', 'Drawer'))
);
GO

-- A row exists only after faculty receives the item
CREATE TABLE Items
(
    ItemID              INT IDENTITY(1,1) NOT NULL,
    ItemNumber          VARCHAR(10)    NOT NULL,
    ItemName            NVARCHAR(100)  NOT NULL,
    CategoryID          INT            NOT NULL,
    FoundLocationID     INT            NOT NULL,
    DateFound           DATETIME       NOT NULL,
    PublicDescription   NVARCHAR(500)  NULL,
    HiddenDetails       NVARCHAR(500)  NULL,
    SerialNumber        NVARCHAR(50)   NULL,
    LockerID            INT            NULL,
    Status              VARCHAR(12)    NOT NULL CONSTRAINT df_Items_Status DEFAULT 'InOffice',
    TurnedInBy          NVARCHAR(100)  NOT NULL,
    TurnedInByIDNumber  VARCHAR(20)    NULL,
    TurnedInByUserID    INT            NULL,
    LoggedBy            INT            NOT NULL,
    DateLogged          DATETIME       NOT NULL CONSTRAINT df_Items_DateLogged DEFAULT GETDATE(),
    ArchivedBy          INT            NULL,
    ArchiveReason       NVARCHAR(200)  NULL,
    DateArchived        DATETIME       NULL,
    KeptSince           DATETIME       NULL,       -- the archive clock starts here instead of DateFound after a restore or an expired ticket
    CONSTRAINT pk_Items PRIMARY KEY (ItemID),
    CONSTRAINT uq_Items_ItemNumber UNIQUE (ItemNumber),
    CONSTRAINT fk_Items_Categories FOREIGN KEY (CategoryID) REFERENCES Categories (CategoryID),
    CONSTRAINT fk_Items_Locations FOREIGN KEY (FoundLocationID) REFERENCES Locations (LocationID),
    CONSTRAINT fk_Items_Lockers FOREIGN KEY (LockerID) REFERENCES Lockers (LockerID),
    CONSTRAINT fk_Items_Users_TurnedInBy FOREIGN KEY (TurnedInByUserID) REFERENCES Users (UserID),
    CONSTRAINT fk_Items_Users_LoggedBy FOREIGN KEY (LoggedBy) REFERENCES Users (UserID),
    CONSTRAINT fk_Items_Users_ArchivedBy FOREIGN KEY (ArchivedBy) REFERENCES Users (UserID),
    CONSTRAINT ck_Items_Status CHECK (Status IN ('InOffice', 'UnderReview', 'ReadyPickup', 'Returned', 'Archived')),
    CONSTRAINT ck_Items_Archived CHECK ((Status = 'Archived' AND DateArchived IS NOT NULL)
                                     OR (Status <> 'Archived' AND DateArchived IS NULL)),
    CONSTRAINT ck_Items_DateFound CHECK (DateFound <= DateLogged)
);
GO

CREATE INDEX ix_Items_Status ON Items (Status);
CREATE INDEX ix_Items_DateFound ON Items (DateFound);
GO

-- Kept apart from Items so grid queries stay light (C# resizes to about 200 KB JPEG)
CREATE TABLE ItemPhotos
(
    PhotoID    INT IDENTITY(1,1) NOT NULL,
    ItemID     INT             NOT NULL,
    Photo      VARBINARY(MAX)  NOT NULL,
    DateAdded  DATETIME        NOT NULL CONSTRAINT df_ItemPhotos_DateAdded DEFAULT GETDATE(),
    CONSTRAINT pk_ItemPhotos PRIMARY KEY (PhotoID),
    CONSTRAINT fk_ItemPhotos_Items FOREIGN KEY (ItemID) REFERENCES Items (ItemID)
);
GO

CREATE TABLE Reports
(
    ReportID           INT IDENTITY(1,1) NOT NULL,
    ReportNumber       VARCHAR(15)     NOT NULL,
    ReportType         VARCHAR(5)      NOT NULL,
    ReportedBy         INT             NOT NULL,
    ItemName           NVARCHAR(100)   NOT NULL,
    CategoryID         INT             NOT NULL,
    CategoryOther      NVARCHAR(50)    NULL,       -- typed when the category is Other
    LocationID         INT             NULL,
    LocationOther      NVARCHAR(100)   NULL,       -- typed when the place is not on the list
    EventDate          DATETIME        NOT NULL,
    PublicDescription  NVARCHAR(500)   NULL,
    HiddenDetails      NVARCHAR(500)   NULL,
    Photo              VARBINARY(MAX)  NULL,
    HandedTo           NVARCHAR(100)   NULL,
    HandedToPlace      NVARCHAR(100)   NULL,
    Status             VARCHAR(12)     NOT NULL,
    ItemID             INT             NULL,       -- set when a found report is logged as this item
    DateReported       DATETIME        NOT NULL CONSTRAINT df_Reports_DateReported DEFAULT GETDATE(),
    CONSTRAINT pk_Reports PRIMARY KEY (ReportID),
    CONSTRAINT uq_Reports_ReportNumber UNIQUE (ReportNumber),
    CONSTRAINT fk_Reports_Users FOREIGN KEY (ReportedBy) REFERENCES Users (UserID),
    CONSTRAINT fk_Reports_Categories FOREIGN KEY (CategoryID) REFERENCES Categories (CategoryID),
    CONSTRAINT fk_Reports_Locations FOREIGN KEY (LocationID) REFERENCES Locations (LocationID),
    CONSTRAINT fk_Reports_Items FOREIGN KEY (ItemID) REFERENCES Items (ItemID),
    CONSTRAINT ck_Reports_ReportType CHECK (ReportType IN ('Lost', 'Found')),
    CONSTRAINT ck_Reports_Location CHECK (LocationID IS NOT NULL OR LocationOther IS NOT NULL),
    CONSTRAINT ck_Reports_HandedTo CHECK (ReportType = 'Found' OR (HandedTo IS NULL AND HandedToPlace IS NULL)),
    CONSTRAINT ck_Reports_Status CHECK ((ReportType = 'Lost' AND Status IN ('Open', 'Matched', 'Resolved', 'Cancelled'))
                                     OR (ReportType = 'Found' AND Status IN ('NotTurnedIn', 'TurnedIn', 'Cancelled')))
);
GO

CREATE UNIQUE INDEX ux_Reports_ItemID ON Reports (ItemID) WHERE ItemID IS NOT NULL;
CREATE INDEX ix_Reports_StatusType ON Reports (Status, ReportType);
GO

-- Possible matches for a lost report
CREATE TABLE ReportMatches
(
    MatchID        INT IDENTITY(1,1) NOT NULL,
    ReportID       INT          NOT NULL,
    ItemID         INT          NOT NULL,
    MatchStatus    VARCHAR(10)  NOT NULL CONSTRAINT df_ReportMatches_MatchStatus DEFAULT 'Suggested',
    DateSuggested  DATETIME     NOT NULL CONSTRAINT df_ReportMatches_DateSuggested DEFAULT GETDATE(),
    CONSTRAINT pk_ReportMatches PRIMARY KEY (MatchID),
    CONSTRAINT fk_ReportMatches_Reports FOREIGN KEY (ReportID) REFERENCES Reports (ReportID),
    CONSTRAINT fk_ReportMatches_Items FOREIGN KEY (ItemID) REFERENCES Items (ItemID),
    CONSTRAINT uq_ReportMatches UNIQUE (ReportID, ItemID),
    CONSTRAINT ck_ReportMatches_MatchStatus CHECK (MatchStatus IN ('Suggested', 'NotMine', 'Claimed'))
);
GO

CREATE TABLE Claims
(
    ClaimID         INT IDENTITY(1,1) NOT NULL,
    ClaimNumber     VARCHAR(15)    NOT NULL,
    ItemID          INT            NOT NULL,
    ClaimantID      INT            NOT NULL,
    ReportID        INT            NULL,       -- linked lost report becomes Resolved on give back
    LostLocationID  INT            NULL,
    LostLocationOther NVARCHAR(100) NULL,      -- typed when the place is not on the list
    DateLost        DATE           NULL,
    OwnerDetails    NVARCHAR(500)  NOT NULL,
    Status          VARCHAR(10)    NOT NULL CONSTRAINT df_Claims_Status DEFAULT 'Pending',
    MarksMatch      BIT            NULL,
    PlaceDateOk     BIT            NULL,
    DescriptionOk   BIT            NULL,
    IDChecked       BIT            NULL,
    ReviewedBy      INT            NULL,
    DateReviewed    DATETIME       NULL,
    DeclineReason   NVARCHAR(100)  NULL,
    DateSubmitted   DATETIME       NOT NULL CONSTRAINT df_Claims_DateSubmitted DEFAULT GETDATE(),
    CONSTRAINT pk_Claims PRIMARY KEY (ClaimID),
    CONSTRAINT uq_Claims_ClaimNumber UNIQUE (ClaimNumber),
    CONSTRAINT fk_Claims_Items FOREIGN KEY (ItemID) REFERENCES Items (ItemID),
    CONSTRAINT fk_Claims_Users_Claimant FOREIGN KEY (ClaimantID) REFERENCES Users (UserID),
    CONSTRAINT fk_Claims_Reports FOREIGN KEY (ReportID) REFERENCES Reports (ReportID),
    CONSTRAINT fk_Claims_Locations FOREIGN KEY (LostLocationID) REFERENCES Locations (LocationID),
    CONSTRAINT fk_Claims_Users_ReviewedBy FOREIGN KEY (ReviewedBy) REFERENCES Users (UserID),
    CONSTRAINT ck_Claims_Status CHECK (Status IN ('Pending', 'MoreProof', 'OnHold', 'Approved',
                                                  'Declined', 'Expired', 'Returned', 'Withdrawn')),
    CONSTRAINT ck_Claims_ReviewedBy CHECK (ReviewedBy IS NULL OR ReviewedBy <> ClaimantID),
    CONSTRAINT ck_Claims_DeclineReason CHECK (Status <> 'Declined' OR DeclineReason IS NOT NULL)
);
GO

-- One winner per item
CREATE UNIQUE INDEX ux_Claims_OneApproved ON Claims (ItemID) WHERE Status = 'Approved';
-- A student has at most one open claim on the same item
CREATE UNIQUE INDEX ux_Claims_OneOpenPerStudent ON Claims (ItemID, ClaimantID)
    WHERE Status IN ('Pending', 'MoreProof', 'OnHold', 'Approved');
CREATE INDEX ix_Claims_ItemStatus ON Claims (ItemID, Status);
GO

-- "Ask for more proof" and the student's reply
CREATE TABLE ClaimMessages
(
    MessageID   INT IDENTITY(1,1) NOT NULL,
    ClaimID     INT            NOT NULL,
    FromUserID  INT            NOT NULL,
    Message     NVARCHAR(500)  NOT NULL,
    DateSent    DATETIME       NOT NULL CONSTRAINT df_ClaimMessages_DateSent DEFAULT GETDATE(),
    CONSTRAINT pk_ClaimMessages PRIMARY KEY (MessageID),
    CONSTRAINT fk_ClaimMessages_Claims FOREIGN KEY (ClaimID) REFERENCES Claims (ClaimID),
    CONSTRAINT fk_ClaimMessages_Users FOREIGN KEY (FromUserID) REFERENCES Users (UserID)
);
GO

CREATE TABLE ClaimProofs
(
    ProofID    INT IDENTITY(1,1) NOT NULL,
    ClaimID    INT             NOT NULL,
    ProofType  VARCHAR(10)     NOT NULL,
    Photo      VARBINARY(MAX)  NULL,
    Notes      NVARCHAR(200)   NULL,
    CONSTRAINT pk_ClaimProofs PRIMARY KEY (ProofID),
    CONSTRAINT fk_ClaimProofs_Claims FOREIGN KEY (ClaimID) REFERENCES Claims (ClaimID),
    CONSTRAINT ck_ClaimProofs_ProofType CHECK (ProofType IN ('Receipt', 'Photo', 'Serial', 'NameInside', 'Other'))
);
GO

CREATE TABLE ClaimTickets
(
    TicketID      INT IDENTITY(1,1) NOT NULL,
    TicketNumber  VARCHAR(15)  NOT NULL,
    ClaimID       INT          NOT NULL,
    DateIssued    DATETIME     NOT NULL CONSTRAINT df_ClaimTickets_DateIssued DEFAULT GETDATE(),
    ExpiresOn     DATETIME     NOT NULL,
    TicketStatus  VARCHAR(10)  NOT NULL CONSTRAINT df_ClaimTickets_TicketStatus DEFAULT 'Active',
    CONSTRAINT pk_ClaimTickets PRIMARY KEY (TicketID),
    CONSTRAINT uq_ClaimTickets_TicketNumber UNIQUE (TicketNumber),
    CONSTRAINT uq_ClaimTickets_ClaimID UNIQUE (ClaimID),
    CONSTRAINT fk_ClaimTickets_Claims FOREIGN KEY (ClaimID) REFERENCES Claims (ClaimID),
    CONSTRAINT ck_ClaimTickets_TicketStatus CHECK (TicketStatus IN ('Active', 'Used', 'Expired')),
    CONSTRAINT ck_ClaimTickets_ExpiresOn CHECK (ExpiresOn > DateIssued)
);
GO

-- Release slips, for both give-backs and admin overrides
CREATE TABLE Releases
(
    ReleaseID           INT IDENTITY(1,1) NOT NULL,
    SlipNumber          VARCHAR(15)    NOT NULL,
    ItemID              INT            NOT NULL,
    ClaimID             INT            NULL,
    TicketID            INT            NULL,
    ReceivedByName      NVARCHAR(100)  NOT NULL,
    ReceivedByIDNumber  VARCHAR(20)    NOT NULL,
    ReceivedByUserID    INT            NULL,
    ContactNumber       VARCHAR(20)    NULL,
    CourseOrDept        NVARCHAR(100)  NULL,
    IDChecked           BIT            NOT NULL CONSTRAINT df_Releases_IDChecked DEFAULT 0,
    SerialChecked       BIT            NULL,
    ItemComplete        BIT            NOT NULL CONSTRAINT df_Releases_ItemComplete DEFAULT 0,
    VerificationNotes   NVARCHAR(500)  NULL,
    GivenBy             INT            NOT NULL,
    IsOverride          BIT            NOT NULL CONSTRAINT df_Releases_IsOverride DEFAULT 0,
    OverrideReason      NVARCHAR(500)  NULL,
    DateReleased        DATETIME       NOT NULL CONSTRAINT df_Releases_DateReleased DEFAULT GETDATE(),
    CONSTRAINT pk_Releases PRIMARY KEY (ReleaseID),
    CONSTRAINT uq_Releases_SlipNumber UNIQUE (SlipNumber),
    CONSTRAINT uq_Releases_ItemID UNIQUE (ItemID),
    CONSTRAINT fk_Releases_Items FOREIGN KEY (ItemID) REFERENCES Items (ItemID),
    CONSTRAINT fk_Releases_Claims FOREIGN KEY (ClaimID) REFERENCES Claims (ClaimID),
    CONSTRAINT fk_Releases_ClaimTickets FOREIGN KEY (TicketID) REFERENCES ClaimTickets (TicketID),
    CONSTRAINT fk_Releases_Users_ReceivedBy FOREIGN KEY (ReceivedByUserID) REFERENCES Users (UserID),
    CONSTRAINT fk_Releases_Users_GivenBy FOREIGN KEY (GivenBy) REFERENCES Users (UserID),
    -- an override has no claim; a normal give back always has one
    CONSTRAINT ck_Releases_Override CHECK ((IsOverride = 1 AND OverrideReason IS NOT NULL AND ClaimID IS NULL)
                                        OR (IsOverride = 0 AND ClaimID IS NOT NULL)),
    CONSTRAINT ck_Releases_ContactNumber CHECK (ContactNumber IS NULL
                                                OR ContactNumber LIKE '09[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]')
);
GO

CREATE UNIQUE INDEX ux_Releases_TicketID ON Releases (TicketID) WHERE TicketID IS NOT NULL;
GO

CREATE TABLE ActivityLog
(
    LogID       INT IDENTITY(1,1) NOT NULL,
    UserID      INT            NULL,       -- NULL = done by the system (e.g. ticket expiry)
    Action      VARCHAR(50)    NOT NULL,
    RecordType  VARCHAR(20)    NULL,
    RecordID    INT            NULL,
    Details     NVARCHAR(500)  NOT NULL,
    IsOverride  BIT            NOT NULL CONSTRAINT df_ActivityLog_IsOverride DEFAULT 0,
    LogDate     DATETIME       NOT NULL CONSTRAINT df_ActivityLog_LogDate DEFAULT GETDATE(),
    CONSTRAINT pk_ActivityLog PRIMARY KEY (LogID),
    CONSTRAINT fk_ActivityLog_Users FOREIGN KEY (UserID) REFERENCES Users (UserID)
);
GO

CREATE INDEX ix_ActivityLog_UserDate ON ActivityLog (UserID, LogDate DESC);
GO

-- Locker counts are not stored here; the Lockers table is the single source
CREATE TABLE Settings
(
    SettingKey    VARCHAR(50)    NOT NULL,
    SettingValue  NVARCHAR(200)  NOT NULL,
    UpdatedBy     INT            NULL,
    DateUpdated   DATETIME       NOT NULL CONSTRAINT df_Settings_DateUpdated DEFAULT GETDATE(),
    CONSTRAINT pk_Settings PRIMARY KEY (SettingKey),
    CONSTRAINT fk_Settings_Users FOREIGN KEY (UpdatedBy) REFERENCES Users (UserID)
);
GO
