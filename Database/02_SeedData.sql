/* =========================================================
   iFOUND - 02 Seed Data
   Sample story as of Tuesday, December 2, 2026, 2:15 PM.
   The last batch moves every date so that moment becomes "now".
   ========================================================= */

INSERT INTO Categories (CategoryName)
VALUES (N'Electronics'), (N'IDs and cards'), (N'Bags'), (N'Bottles'), (N'Clothing'),
       (N'Keys'), (N'Umbrellas'), (N'Books and notes'), (N'Accessories'), (N'Other');
GO

INSERT INTO Locations (LocationName)
VALUES (N'Library, 2nd floor'), (N'Canteen'), (N'Gym'), (N'Lobby'), (N'Computer Lab 1'),
       (N'Computer Lab 2'), (N'Room 210'), (N'Room 304'), (N'Parking area');
GO

-- Phones, IDs, keys and wallets go in drawers
INSERT INTO Lockers (LockerCode, LockerType)
VALUES ('L-01', 'Locker'), ('L-02', 'Locker'), ('L-03', 'Locker'), ('L-04', 'Locker'),
       ('L-05', 'Locker'), ('L-06', 'Locker'), ('L-07', 'Locker'), ('L-08', 'Locker'),
       ('L-09', 'Locker'), ('L-10', 'Locker'), ('L-11', 'Locker'), ('L-12', 'Locker'),
       ('L-13', 'Locker'), ('L-14', 'Locker'), ('L-15', 'Locker'), ('L-16', 'Locker'),
       ('D-01', 'Drawer'), ('D-02', 'Drawer'), ('D-03', 'Drawer'), ('D-04', 'Drawer');
GO

-- Every seeded account uses the dev password ChangeMe123 and must change it at first sign-in
INSERT INTO Users (IDNumber, FullName, Role, CourseOrDept, ContactNumber, Email, PasswordHash, PasswordSalt,
                   MustChangePassword, PasswordChangedOn, IsActive, LastSignIn, DateCreated)
SELECT V.IDNumber, V.FullName, V.Role, V.CourseOrDept, V.ContactNumber, V.Email, P.PasswordHash, P.PasswordSalt,
       1, V.PasswordChangedOn, V.IsActive, V.LastSignIn, V.DateCreated
FROM (VALUES
    ('EMP-0201',    N'R. Villanueva',  'Admin',   N'Student Affairs',           NULL,            NULL,                    NULL,               1, NULL,               '2025-07-01'),
    ('EMP-0214',    N'M. Santos',      'Faculty', N'Student Affairs',           NULL,            NULL,                    NULL,               1, NULL,               '2025-07-01'),
    ('EMP-0221',    N'P. Garcia',      'Faculty', N'Student Affairs',           NULL,            NULL,                    NULL,               1, NULL,               '2025-07-01'),
    ('02000187654', N'Ana Lopez',      'Student', N'BS Accountancy',            '09453187264', 'ana.lopez@tarlac.sti.edu.ph', '2026-11-03 10:00', 1, '2026-12-02 13:12', '2026-08-03'),
    ('02000191122', N'Paolo Sy',       'Student', N'BS Information Technology', '09178240142', NULL,                    NULL,               1, NULL,               '2026-08-03'),
    ('02000183310', N'Carla Diaz',     'Student', N'BS Tourism Management',     '09089630110', NULL,                    NULL,               1, NULL,               '2026-08-03'),
    ('02000179985', N'Joel Ramos',     'Student', N'BS Information Technology', '09696470133', NULL,                    NULL,               1, NULL,               '2026-08-03'),
    ('02000188801', N'Mark Tan',       'Student', N'BS Hospitality Management', '09228120177', NULL,                    NULL,               1, NULL,               '2026-08-03'),
    ('02000176543', N'Liza Cruz',      'Student', N'AB Communication',          '09215730168', NULL,                    NULL,               1, NULL,               '2026-08-03'),
    ('02000190007', N'Pedro Reyes',    'Student', N'BS Computer Science',       '09998840191', NULL,                    NULL,               1, NULL,               '2026-08-03'),
    ('02000185512', N'Kim Lim',        'Student', N'BS Computer Science',       '09164910156', NULL,                    NULL,               1, NULL,               '2026-08-03'),
    ('02000184444', N'Jose Mendoza',   'Student', N'BS Information Technology', '09276380129', NULL,                    NULL,               1, NULL,               '2026-08-03'),
    ('02000186120', N'Andrea Reyes',   'Student', N'BS Accountancy',            '09287450185', NULL,                    NULL,               1, NULL,               '2026-08-03'),
    ('02000182233', N'Juan Dela Cruz', 'Student', N'BS Computer Science',       '09955260104', NULL,                    NULL,               1, NULL,               '2026-08-03'),
    ('02000150021', N'Ramon Uy',       'Student', N'BS Accountancy',            NULL,            NULL,                    NULL,               0, NULL,               '2022-08-01')
) AS V (IDNumber, FullName, Role, CourseOrDept, ContactNumber, Email, PasswordChangedOn, IsActive, LastSignIn, DateCreated)
CROSS JOIN (SELECT 0x5B48EB0D92BF4794BA6B01F010B3CD3A5267D99BC20CE1F5C4CA965135D0C6CC AS PasswordHash,
                   0x69464F554E442D44657653616C743031 AS PasswordSalt) AS P;
GO

-- Other staff, so the account totals are 12 faculty and 2 admins
INSERT INTO Users (IDNumber, FullName, Role, CourseOrDept, PasswordHash, PasswordSalt, DateCreated)
SELECT V.IDNumber, V.FullName, V.Role, N'Student Affairs', U.PasswordHash, U.PasswordSalt, '2025-07-01'
FROM (VALUES
    ('EMP-0205', N'S. Manalo',   'Admin'),
    ('EMP-0210', N'J. Bautista', 'Faculty'), ('EMP-0211', N'L. Mercado',  'Faculty'),
    ('EMP-0212', N'A. Navarro',  'Faculty'), ('EMP-0213', N'C. Ramirez',  'Faculty'),
    ('EMP-0215', N'D. Torres',   'Faculty'), ('EMP-0216', N'E. Aquino',   'Faculty'),
    ('EMP-0217', N'F. Castillo', 'Faculty'), ('EMP-0218', N'G. Domingo',  'Faculty'),
    ('EMP-0219', N'H. Flores',   'Faculty'), ('EMP-0220', N'I. Ocampo',   'Faculty')
) AS V (IDNumber, FullName, Role)
CROSS JOIN Users U
WHERE U.IDNumber = 'EMP-0201';
GO

-- Other students, so the totals are 1,204 students and 3 deactivated accounts
DECLARE @v_First TABLE (Seq INT IDENTITY(1,1), Name NVARCHAR(30));
DECLARE @v_Last TABLE (Seq INT IDENTITY(1,1), Name NVARCHAR(30));
DECLARE @v_Course TABLE (Seq INT IDENTITY(1,1), Name NVARCHAR(100));
DECLARE @v_Prefix TABLE (Seq INT IDENTITY(1,1), Prefix CHAR(4));
DECLARE @v_Hash VARBINARY(32), @v_Salt VARBINARY(16), @v_i INT = 1, @v_Name NVARCHAR(100),
        @v_CourseName NVARCHAR(100), @v_Created DATETIME, @v_Contact VARCHAR(11);

-- Common Globe, Smart and DITO prefixes
INSERT INTO @v_Prefix (Prefix)
VALUES ('0917'), ('0908'), ('0969'), ('0922'), ('0915'), ('0919'), ('0927'), ('0909'), ('0956'), ('0998'),
       ('0905'), ('0912'), ('0966'), ('0947'), ('0995'), ('0939'), ('0977'), ('0951'), ('0926'), ('0991');

INSERT INTO @v_First (Name)
VALUES (N'Aaron'), (N'Abigail'), (N'Adrian'), (N'Alyssa'), (N'Angelo'), (N'Bea'), (N'Benjo'), (N'Bianca'),
       (N'Carlo'), (N'Cathy'), (N'Daniel'), (N'Diane'), (N'Edward'), (N'Elaine'), (N'Francis'), (N'Gabriel'),
       (N'Grace'), (N'Hannah'), (N'Ian'), (N'Isabel'), (N'Jasmine'), (N'Jerome'), (N'Joanna'), (N'Kevin'),
       (N'Kristine'), (N'Lance'), (N'Leah'), (N'Marco'), (N'Nicole'), (N'Nathan'), (N'Patricia'), (N'Paul'),
       (N'Rachel'), (N'Renz'), (N'Samantha'), (N'Sean'), (N'Trisha'), (N'Vincent'), (N'Yvonne'), (N'Zach');

INSERT INTO @v_Last (Name)
VALUES (N'Aguilar'), (N'Alvarez'), (N'Aquino'), (N'Bautista'), (N'Castillo'), (N'Castro'), (N'Del Rosario'),
       (N'Domingo'), (N'Enriquez'), (N'Fernandez'), (N'Flores'), (N'Gonzales'), (N'Hernandez'), (N'Jimenez'),
       (N'Lacson'), (N'Manalo'), (N'Marquez'), (N'Mercado'), (N'Morales'), (N'Navarro'), (N'Ocampo'),
       (N'Pascual'), (N'Perez'), (N'Quinto'), (N'Ramirez'), (N'Salazar'), (N'Santiago'), (N'Torres'),
       (N'Valdez'), (N'Villareal');

INSERT INTO @v_Course (Name)
VALUES (N'BS Accountancy'), (N'BS Information Technology'), (N'BS Computer Science'),
       (N'BS Hospitality Management'), (N'BS Tourism Management'), (N'AB Communication');

SELECT @v_Hash = PasswordHash, @v_Salt = PasswordSalt FROM Users WHERE IDNumber = 'EMP-0201';

BEGIN TRY
    BEGIN TRANSACTION;

    WHILE @v_i <= 1192
    BEGIN
        SELECT @v_Name = F.Name + N' ' + L.Name
        FROM @v_First F CROSS JOIN @v_Last L
        WHERE F.Seq = (@v_i - 1) % 40 + 1 AND L.Seq = (@v_i - 1) / 40 % 30 + 1;

        SELECT @v_CourseName = Name FROM @v_Course WHERE Seq = (@v_i - 1) % 6 + 1;

        -- 1-2 graduated, 3-400 from earlier years, the last 34 came from the Dec 1 class list
        SET @v_Created = CASE WHEN @v_i <= 2    THEN '2022-08-01'
                              WHEN @v_i <= 400  THEN '2024-08-05'
                              WHEN @v_i <= 1158 THEN '2026-08-03'
                              ELSE '2026-12-01 15:10' END;

        -- a real prefix and seven digits that look random but are the same on every rebuild
        SELECT @v_Contact = Prefix + FORMAT((@v_i * 7919 + 1048573) % 10000000, '0000000')
        FROM @v_Prefix WHERE Seq = (@v_i - 1) % 20 + 1;

        INSERT INTO Users (IDNumber, FullName, Role, CourseOrDept, ContactNumber, PasswordHash, PasswordSalt,
                           IsActive, DateCreated)
        VALUES ('0200016' + FORMAT(@v_i, '0000'), @v_Name, 'Student', @v_CourseName,
                @v_Contact, @v_Hash, @v_Salt,
                CASE WHEN @v_i <= 2 THEN 0 ELSE 1 END, @v_Created);

        SET @v_i = @v_i + 1;
    END

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH
GO

-- Every account has a school email (first.last@tarlac.sti.edu.ph) and a contact number
UPDATE Users
SET Email = LOWER(REPLACE(REPLACE(FullName, '. ', '.'), ' ', '.')) + '@tarlac.sti.edu.ph'
WHERE Email IS NULL;

UPDATE Users
SET ContactNumber = CHOOSE(UserID % 5 + 1, '0917', '0908', '0969', '0922', '0998')
                    + FORMAT((UserID * 7919 + 2097143) % 10000000, '0000000')
WHERE ContactNumber IS NULL;
GO

INSERT INTO Settings (SettingKey, SettingValue, UpdatedBy, DateUpdated)
SELECT V.SettingKey, V.SettingValue, U.UserID, V.DateUpdated
FROM (VALUES
    ('ArchiveAfterDays', N'60',                              '2025-07-01 09:00'),
    ('TicketExpiryDays', N'7',                               '2026-12-02 09:02'),
    ('MaxOpenClaims',    N'3',                               '2025-07-01 09:00'),
    ('OfficeHours',      N'Mon to Fri, 8:00 AM to 5:00 PM', '2025-07-01 09:00')
) AS V (SettingKey, SettingValue, DateUpdated)
CROSS JOIN Users U
WHERE U.IDNumber = 'EMP-0201';
GO

/* Older history behind the design totals (195 items, 118 returned, 23 archived, 214 log rows).
   LB- items came from the paper logbook (Jan to Jul 2025); LF- numbering started Aug 2025.
   All of it is older than, or numbered below, the named records, so it never shows first in a list.
   The activity log covers 2026 only. */
DECLARE @v_Names TABLE (Seq INT IDENTITY(1,1), ItemName NVARCHAR(100), CategoryName NVARCHAR(50));
DECLARE @v_Colors TABLE (Seq INT IDENTITY(1,1), Color NVARCHAR(10));
DECLARE @v_Places TABLE (Seq INT IDENTITY(1,1), LocationID INT);
DECLARE @v_LockerSet TABLE (Seq INT IDENTITY(1,1), LockerID INT, LockerText NVARCHAR(30));
DECLARE @v_DrawerSet TABLE (Seq INT IDENTITY(1,1), LockerID INT, LockerText NVARCHAR(30));
DECLARE @v_Weekdays TABLE (Seq INT IDENTITY(1,1), DayLogged DATETIME);
DECLARE @v_Recent TABLE (Seq INT IDENTITY(1,1), ItemNumber VARCHAR(10), ItemName NVARCHAR(100),
                         CategoryName NVARCHAR(50), LocationName NVARCHAR(100), DateLogged DATETIME, ReleaseDays INT);
DECLARE @v_Plan TABLE (Seq INT IDENTITY(1,1), ItemNumber VARCHAR(10), ItemName NVARCHAR(100), CategoryID INT,
                       LocationID INT, LockerID INT, LockerText NVARCHAR(30), DateLogged DATETIME, Status VARCHAR(12),
                       ArchivedOn DATETIME, ReleaseDays INT, ClaimantID INT, ClaimNumber VARCHAR(15),
                       SlipNumber VARCHAR(15), WithLog BIT);
DECLARE @v_Log TABLE (UserID INT, Action VARCHAR(50), RecordType VARCHAR(20), RecordID INT,
                      Details NVARCHAR(500), LogDate DATETIME);

DECLARE @v_k INT = 1, @v_j INT, @v_Num INT = 67, @v_Seq2025 INT = 0, @v_Claim2026 INT = 0, @v_Slip2026 INT = 0,
        @v_ItemNumber VARCHAR(10), @v_ItemName NVARCHAR(100), @v_CategoryName NVARCHAR(50), @v_CategoryID INT,
        @v_LocationID INT, @v_LockerID INT, @v_LockerText NVARCHAR(30), @v_Logged DATETIME, @v_Status VARCHAR(12),
        @v_ArchivedOn DATETIME, @v_ReleaseDays INT, @v_ClaimantID INT, @v_ClaimNumber VARCHAR(15),
        @v_SlipNumber VARCHAR(15), @v_WithLog BIT, @v_PG INT, @v_RV INT;

SELECT @v_PG = UserID FROM Users WHERE IDNumber = 'EMP-0221';
SELECT @v_RV = UserID FROM Users WHERE IDNumber = 'EMP-0201';

INSERT INTO @v_Names (ItemName, CategoryName)
VALUES (N'USB flash drive', N'Electronics'), (N'{c} backpack', N'Bags'), (N'{c} water bottle', N'Bottles'),
       (N'{c} jacket', N'Clothing'), (N'Student ID', N'IDs and cards'), (N'{c} folding umbrella', N'Umbrellas'),
       (N'Phone charger', N'Electronics'), (N'{c} notebook', N'Books and notes'), (N'{c} tote bag', N'Bags'),
       (N'Key ring', N'Keys'), (N'{c} tumbler', N'Bottles'), (N'{c} wallet', N'Accessories'),
       (N'Power bank', N'Electronics'), (N'PE shirt', N'Clothing'), (N'Beep card', N'IDs and cards'),
       (N'{c} lunch box', N'Other'), (N'Wireless earbuds', N'Electronics'), (N'Textbook', N'Books and notes'),
       (N'{c} sling bag', N'Bags'), (N'Eyeglasses', N'Accessories'), (N'Calculator', N'Electronics'),
       (N'{c} cap', N'Clothing'), (N'{c} pencil case', N'Other'), (N'Wristwatch', N'Accessories');

INSERT INTO @v_Colors (Color)
VALUES (N'Black'), (N'Blue'), (N'White'), (N'Gray'), (N'Red'), (N'Green'), (N'Navy'), (N'Brown');

INSERT INTO @v_Places (LocationID) SELECT LocationID FROM Locations ORDER BY LocationID;

-- L-03 is left out so the "L-03" search only finds the Casio and the earphones
INSERT INTO @v_LockerSet (LockerID, LockerText)
SELECT LockerID, N'Locker ' + LockerCode FROM Lockers
WHERE LockerCode IN ('L-02', 'L-05', 'L-07', 'L-08', 'L-09', 'L-12', 'L-14') ORDER BY LockerCode;

INSERT INTO @v_DrawerSet (LockerID, LockerText)
SELECT LockerID, N'Drawer ' + LockerCode FROM Lockers
WHERE LockerCode IN ('D-01', 'D-02', 'D-03') ORDER BY LockerCode;

INSERT INTO @v_Weekdays (DayLogged)
VALUES ('2026-10-15'), ('2026-10-16'), ('2026-10-19'), ('2026-10-20'), ('2026-10-21'), ('2026-10-22'),
       ('2026-10-23'), ('2026-10-26'), ('2026-10-27'), ('2026-10-28'), ('2026-10-29'), ('2026-10-30');

-- Logged in the last 30 days; with the named items these give the Reports page totals
INSERT INTO @v_Recent (ItemNumber, ItemName, CategoryName, LocationName, DateLogged, ReleaseDays)
VALUES ('LF-0108', N'Black power bank',          N'Electronics',   N'Library, 2nd floor', '2026-11-03 09:30', NULL),
       ('LF-0109', N'Gray backpack',             N'Bags',          N'Gym',                '2026-11-03 14:00', NULL),
       ('LF-0110', N'Library card',              N'IDs and cards', N'Library, 2nd floor', '2026-11-04 10:00', NULL),
       ('LF-0111', N'Green water bottle',        N'Bottles',       N'Canteen',            '2026-11-04 15:00', NULL),
       ('LF-0112', N'Denim jacket',              N'Clothing',      N'Gym',                '2026-11-05 09:00', NULL),
       ('LF-0113', N'USB flash drive, 32GB',     N'Electronics',   N'Computer Lab 2',     '2026-11-05 13:30', NULL),
       ('LF-0114', N'Brown tote bag',            N'Bags',          N'Canteen',            '2026-11-06 08:30', NULL),
       ('LF-0116', N'White phone charger',       N'Electronics',   N'Library, 2nd floor', '2026-11-06 14:00', 3),
       ('LF-0117', N'Student ID, BSCS',          N'IDs and cards', N'Canteen',            '2026-11-09 09:00', 3),
       ('LF-0118', N'Navy drawstring bag',       N'Bags',          N'Gym',                '2026-11-09 11:30', 3),
       ('LF-0119', N'Wireless mouse',            N'Electronics',   N'Computer Lab 2',     '2026-11-09 14:30', 2),
       ('LF-0120', N'Pink tumbler',              N'Bottles',       N'Library, 2nd floor', '2026-11-10 09:30', 3),
       ('LF-0121', N'Student ID, BSHM',          N'IDs and cards', N'Lobby',              '2026-11-10 13:00', 3),
       ('LF-0122', N'Black laptop sleeve',       N'Bags',          N'Library, 2nd floor', '2026-11-10 14:30', 2),
       ('LF-0123', N'Bluetooth earbuds',         N'Electronics',   N'Canteen',            '2026-11-11 10:00', 2),
       ('LF-0124', N'Beep card',                 N'IDs and cards', N'Gym',                '2026-11-11 14:00', 2),
       ('LF-0125', N'Red backpack',              N'Bags',          N'Canteen',            '2026-11-13 08:30', 3),
       ('LF-0126', N'Scientific calculator',     N'Electronics',   N'Room 304',           '2026-11-13 10:00', 3),
       ('LF-0127', N'PE shirt, size L',          N'Clothing',      N'Gym',                '2026-11-13 11:30', 3),
       ('LF-0128', N'Steel water bottle',        N'Bottles',       N'Lobby',              '2026-11-13 14:00', 3),
       ('LF-0129', N'Student ID, BSTM',          N'IDs and cards', N'Canteen',            '2026-11-13 15:00', 3),
       ('LF-0131', N'Smartwatch',                N'Electronics',   N'Library, 2nd floor', '2026-11-16 10:00', 3),
       ('LF-0132', N'Gray sling bag',            N'Bags',          N'Computer Lab 2',     '2026-11-17 09:30', 3);

BEGIN TRY
    BEGIN TRANSACTION;

    /* k 1-54: LB items, Jan to Jul 2025          k 55-108: LF-0001 to LF-0054, Aug to Nov 2025
       k 109: LF-0055, Feb 2026                    k 110-121: LF-0056 to LF-0067, archived in 2026
       k 122-156: in the office, logged Oct 15-30  k 157-179: logged in the last 30 days (@v_Recent) */
    WHILE @v_k <= 179
    BEGIN
        SET @v_ArchivedOn = NULL;
        SET @v_ReleaseDays = NULL;
        SET @v_ClaimNumber = NULL;
        SET @v_SlipNumber = NULL;
        SET @v_LockerID = NULL;
        SET @v_WithLog = 1;
        SET @v_Status = 'Returned';

        IF @v_k <= 156
        BEGIN
            SELECT @v_ItemName = REPLACE(N.ItemName, N'{c}', C.Color), @v_CategoryName = N.CategoryName
            FROM @v_Names N CROSS JOIN @v_Colors C
            WHERE N.Seq = (@v_k - 1) % 24 + 1 AND C.Seq = (@v_k - 1) / 24 % 8 + 1;

            SELECT @v_LocationID = LocationID FROM @v_Places WHERE Seq = (@v_k - 1) % 9 + 1;
        END
        ELSE
        BEGIN
            SELECT @v_ItemNumber = R.ItemNumber, @v_ItemName = R.ItemName, @v_CategoryName = R.CategoryName,
                   @v_LocationID = L.LocationID, @v_Logged = R.DateLogged, @v_ReleaseDays = R.ReleaseDays
            FROM @v_Recent R
            INNER JOIN Locations L ON L.LocationName = R.LocationName
            WHERE R.Seq = @v_k - 156;

            IF @v_ReleaseDays IS NULL
                SET @v_Status = 'InOffice';
        END

        IF @v_k <= 54
        BEGIN
            SET @v_ItemNumber = 'LB-' + FORMAT(@v_k, '0000');
            SET @v_Logged = DATEADD(MINUTE, @v_k % 4 * 75, DATEADD(DAY, (@v_k - 1) * 3, CAST('2025-01-06 09:00' AS DATETIME)));
            SET @v_WithLog = 0;
            IF @v_k % 5 = 0
                SET @v_Status = 'Archived';
            ELSE
                SET @v_ReleaseDays = 1 + @v_k % 4;
        END
        ELSE IF @v_k <= 108
        BEGIN
            SET @v_j = @v_k - 54;
            SET @v_ItemNumber = 'LF-' + FORMAT(@v_j, '0000');
            SET @v_Logged = DATEADD(MINUTE, @v_j % 4 * 75, DATEADD(DAY, (@v_j - 1) * 2, CAST('2025-08-04 09:00' AS DATETIME)));
            SET @v_WithLog = 0;
            SET @v_ReleaseDays = 1 + @v_j % 4;
        END
        ELSE IF @v_k = 109
        BEGIN
            SET @v_ItemNumber = 'LF-0055';
            SET @v_Logged = '2026-02-16 10:00';
            SET @v_ReleaseDays = 3;
        END
        ELSE IF @v_k <= 121
        BEGIN
            SET @v_j = @v_k - 109;
            SET @v_ItemNumber = 'LF-' + FORMAT(@v_j + 55, '0000');
            SET @v_Logged = DATEADD(DAY, (@v_j - 1) * 14, CAST('2026-03-02 10:00' AS DATETIME));
            SET @v_Status = 'Archived';
        END
        ELSE IF @v_k <= 156
        BEGIN
            SET @v_j = @v_k - 121;
            SET @v_Num = @v_Num + 1;
            IF @v_Num IN (71, 89, 98, 102)
                SET @v_Num = @v_Num + 1;
            SET @v_ItemNumber = 'LF-' + FORMAT(@v_Num, '0000');
            SELECT @v_Logged = DATEADD(HOUR, 9 + (@v_j - 1) % 3 * 3, DayLogged)
            FROM @v_Weekdays
            WHERE Seq = (@v_j - 1) / 3 + 1;
            SET @v_Status = 'InOffice';
        END

        SELECT @v_CategoryID = CategoryID FROM Categories WHERE CategoryName = @v_CategoryName;

        IF @v_CategoryName IN (N'Electronics', N'IDs and cards', N'Keys', N'Accessories')
            SELECT @v_LockerID = LockerID, @v_LockerText = LockerText FROM @v_DrawerSet WHERE Seq = (@v_k - 1) % 3 + 1;
        ELSE
            SELECT @v_LockerID = LockerID, @v_LockerText = LockerText FROM @v_LockerSet WHERE Seq = (@v_k - 1) % 7 + 1;

        -- only items still in the office keep a locker
        IF @v_Status <> 'InOffice'
            SET @v_LockerID = NULL;

        IF @v_Status = 'Archived'
            SET @v_ArchivedOn = DATEADD(HOUR, 1, DATEADD(DAY, 63, @v_Logged));

        IF @v_ReleaseDays IS NOT NULL
        BEGIN
            IF @v_k <= 108
            BEGIN
                SET @v_Seq2025 = @v_Seq2025 + 1;
                SET @v_ClaimNumber = 'CL-2025-' + FORMAT(@v_Seq2025, '0000');
                SET @v_SlipNumber = 'RS-2025-' + FORMAT(@v_Seq2025, '0000');
                SELECT @v_ClaimantID = UserID FROM Users WHERE IDNumber = '0200016' + FORMAT(3 + @v_k % 398, '0000');
            END
            ELSE
            BEGIN
                -- CL-2026-0012 and RS-2026-0009 belong to Ana's student ID
                SET @v_Claim2026 = @v_Claim2026 + 1;
                IF @v_Claim2026 = 12
                    SET @v_Claim2026 = 13;
                SET @v_Slip2026 = @v_Slip2026 + 1;
                IF @v_Slip2026 = 9
                    SET @v_Slip2026 = 10;
                SET @v_ClaimNumber = 'CL-2026-' + FORMAT(@v_Claim2026, '0000');
                SET @v_SlipNumber = 'RS-2026-' + FORMAT(@v_Slip2026, '0000');
                SELECT @v_ClaimantID = UserID FROM Users
                WHERE IDNumber = '0200016' + FORMAT(CASE WHEN @v_k = 109 THEN 111 ELSE 401 + @v_k % 700 END, '0000');
            END
        END

        INSERT INTO @v_Plan (ItemNumber, ItemName, CategoryID, LocationID, LockerID, LockerText, DateLogged, Status,
                             ArchivedOn, ReleaseDays, ClaimantID, ClaimNumber, SlipNumber, WithLog)
        VALUES (@v_ItemNumber, @v_ItemName, @v_CategoryID, @v_LocationID, @v_LockerID, @v_LockerText, @v_Logged,
                @v_Status, @v_ArchivedOn, @v_ReleaseDays, @v_ClaimantID, @v_ClaimNumber, @v_SlipNumber, @v_WithLog);

        SET @v_k = @v_k + 1;
    END

    INSERT INTO Items (ItemNumber, ItemName, CategoryID, FoundLocationID, DateFound, PublicDescription, LockerID,
                       Status, TurnedInBy, LoggedBy, DateLogged, ArchivedBy, ArchiveReason, DateArchived)
    SELECT ItemNumber, ItemName, CategoryID, LocationID, DATEADD(MINUTE, -40, DateLogged), ItemName + N'.', LockerID,
           Status, N'Not recorded', @v_PG, DateLogged,
           CASE WHEN Status = 'Archived' THEN @v_RV END,
           CASE WHEN Status = 'Archived' THEN N'Not claimed after 60 days' END,
           ArchivedOn
    FROM @v_Plan
    ORDER BY Seq;

    -- claim 1 hour after logging, approval 1 hour later, give back after ReleaseDays
    INSERT INTO Claims (ClaimNumber, ItemID, ClaimantID, LostLocationID, DateLost, OwnerDetails, Status,
                        MarksMatch, PlaceDateOk, ReviewedBy, DateReviewed, DateSubmitted)
    SELECT P.ClaimNumber, I.ItemID, P.ClaimantID, P.LocationID, CAST(I.DateFound AS DATE),
           N'I can describe the marks on it and what was inside.', 'Returned', 1, 1, @v_PG,
           DATEADD(HOUR, 2, P.DateLogged), DATEADD(HOUR, 1, P.DateLogged)
    FROM @v_Plan P
    INNER JOIN Items I ON I.ItemNumber = P.ItemNumber
    WHERE P.ClaimNumber IS NOT NULL
    ORDER BY P.Seq;

    INSERT INTO ClaimTickets (TicketNumber, ClaimID, DateIssued, ExpiresOn, TicketStatus)
    SELECT 'CT-' + SUBSTRING(C.ClaimNumber, 4, 12), C.ClaimID, C.DateReviewed,
           DATEADD(HOUR, 17, CAST(DATEADD(DAY, 7, CAST(C.DateReviewed AS DATE)) AS DATETIME)), 'Used'
    FROM @v_Plan P
    INNER JOIN Claims C ON C.ClaimNumber = P.ClaimNumber
    ORDER BY P.Seq;

    INSERT INTO Releases (SlipNumber, ItemID, ClaimID, TicketID, ReceivedByName, ReceivedByIDNumber, ReceivedByUserID,
                          ContactNumber, CourseOrDept, IDChecked, ItemComplete, GivenBy, IsOverride, DateReleased)
    SELECT P.SlipNumber, C.ItemID, C.ClaimID, T.TicketID, U.FullName, U.IDNumber, U.UserID,
           U.ContactNumber, U.CourseOrDept, 1, 1, @v_PG, 0, DATEADD(DAY, P.ReleaseDays, P.DateLogged)
    FROM @v_Plan P
    INNER JOIN Claims C ON C.ClaimNumber = P.ClaimNumber
    INNER JOIN ClaimTickets T ON T.ClaimID = C.ClaimID
    INNER JOIN Users U ON U.UserID = P.ClaimantID
    ORDER BY P.Seq;

    INSERT INTO @v_Log (UserID, Action, RecordType, RecordID, Details, LogDate)
    SELECT @v_PG, 'LogItem', 'Item', I.ItemID,
           N'Logged ' + P.ItemName + N' (' + P.ItemNumber + N') into ' + P.LockerText, P.DateLogged
    FROM @v_Plan P
    INNER JOIN Items I ON I.ItemNumber = P.ItemNumber
    WHERE P.WithLog = 1;

    INSERT INTO @v_Log (UserID, Action, RecordType, RecordID, Details, LogDate)
    SELECT @v_RV, 'ArchiveItem', 'Item', I.ItemID,
           N'Moved ' + P.ItemName + N' (' + P.ItemNumber + N') to the archive after 60 days - '
           + P.LockerText + N' is free', P.ArchivedOn
    FROM @v_Plan P
    INNER JOIN Items I ON I.ItemNumber = P.ItemNumber
    WHERE P.WithLog = 1 AND P.Status = 'Archived';

    INSERT INTO @v_Log (UserID, Action, RecordType, RecordID, Details, LogDate)
    SELECT P.ClaimantID, 'SubmitClaim', 'Claim', C.ClaimID,
           N'Sent a claim for ' + P.ItemName + N' (' + C.ClaimNumber + N')', C.DateSubmitted
    FROM @v_Plan P
    INNER JOIN Claims C ON C.ClaimNumber = P.ClaimNumber
    WHERE P.WithLog = 1;

    INSERT INTO @v_Log (UserID, Action, RecordType, RecordID, Details, LogDate)
    SELECT @v_PG, 'ApproveClaim', 'Claim', C.ClaimID,
           N'Approved ' + U.FullName + N'''s claim for the ' + P.ItemName + N' (' + C.ClaimNumber
           + N') - ticket CT-' + SUBSTRING(C.ClaimNumber, 4, 12), C.DateReviewed
    FROM @v_Plan P
    INNER JOIN Claims C ON C.ClaimNumber = P.ClaimNumber
    INNER JOIN Users U ON U.UserID = P.ClaimantID
    WHERE P.WithLog = 1;

    INSERT INTO @v_Log (UserID, Action, RecordType, RecordID, Details, LogDate)
    SELECT @v_PG, 'GiveBack', 'Release', R.ReleaseID,
           N'Gave back ' + P.ItemName + N' (' + P.ItemNumber + N') to ' + R.ReceivedByName
           + N' - slip ' + R.SlipNumber, R.DateReleased
    FROM @v_Plan P
    INNER JOIN Releases R ON R.SlipNumber = P.SlipNumber
    WHERE P.WithLog = 1;

    -- 33 class lists at the start of the school year: 10 of 24 and 23 of 23 students
    SET @v_j = 1;
    WHILE @v_j <= 33
    BEGIN
        INSERT INTO @v_Log (UserID, Action, RecordType, RecordID, Details, LogDate)
        VALUES (@v_RV, 'CreateAccounts', 'User', NULL,
                N'Created ' + CASE WHEN @v_j <= 10 THEN N'24' ELSE N'23' END + N' student accounts from a class list',
                DATEADD(HOUR, 9 + (@v_j - 1) % 7, DATEADD(DAY, (@v_j - 1) / 7, CAST('2026-08-03' AS DATETIME))));
        SET @v_j = @v_j + 1;
    END

    INSERT INTO @v_Log (UserID, Action, RecordType, RecordID, Details, LogDate)
    SELECT @v_RV, 'DeactivateUser', 'User', UserID,
           N'Deactivated the account of ' + FullName + N' (' + IDNumber + N')',
           DATEADD(MINUTE, ROW_NUMBER() OVER (ORDER BY IDNumber) * 5, CAST('2026-06-15 10:00' AS DATETIME))
    FROM Users
    WHERE IsActive = 0;

    INSERT INTO ActivityLog (UserID, Action, RecordType, RecordID, Details, LogDate)
    SELECT UserID, Action, RecordType, RecordID, Details, LogDate
    FROM @v_Log
    ORDER BY LogDate;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH
GO

INSERT INTO Items (ItemNumber, ItemName, CategoryID, FoundLocationID, DateFound, PublicDescription,
                   HiddenDetails, SerialNumber, LockerID, Status, TurnedInBy, TurnedInByIDNumber,
                   TurnedInByUserID, LoggedBy, DateLogged, ArchivedBy, ArchiveReason, DateArchived)
SELECT V.ItemNumber, V.ItemName, C.CategoryID, L.LocationID, V.DateFound, V.PublicDescription,
       V.HiddenDetails, V.SerialNumber, K.LockerID, V.Status, V.TurnedInBy, V.TurnedInByIDNumber,
       T.UserID, G.UserID, V.DateLogged, A.UserID, V.ArchiveReason, V.DateArchived
FROM (VALUES
    ('LF-0071', N'Red umbrella', N'Umbrellas', N'Lobby', '2026-10-01 10:00',
        N'Red umbrella.', NULL, NULL, NULL, 'Archived', N'Not recorded', NULL,
        'EMP-0221', '2026-10-01 10:30', 'EMP-0201', N'Not claimed after 60 days', '2026-12-01 11:20'),
    ('LF-0089', N'Student ID, BSA', N'IDs and cards', N'Lobby', '2026-10-09 09:00',
        N'Student ID of a BS Accountancy student.', NULL, NULL, NULL, 'Returned', N'Not recorded', NULL,
        'EMP-0221', '2026-10-09 09:30', NULL, NULL, NULL),
    ('LF-0098', N'Gray hoodie, size M', N'Clothing', N'Gym', '2026-10-06 16:00',
        N'Gray hoodie, size M.', NULL, NULL, 'L-14', 'InOffice', N'Not recorded', NULL,
        'EMP-0221', '2026-10-06 16:30', NULL, NULL, NULL),
    ('LF-0102', N'Blue lunch box', N'Other', N'Canteen', '2026-10-09 12:30',
        N'Blue lunch box.', NULL, NULL, 'L-09', 'InOffice', N'Not recorded', NULL,
        'EMP-0221', '2026-10-09 13:00', NULL, NULL, NULL),
    ('LF-0107', N'Math 101 notebook', N'Books and notes', N'Room 210', '2026-10-14 15:00',
        N'Notebook for Math 101.', NULL, NULL, 'L-02', 'InOffice', N'Not recorded', NULL,
        'EMP-0221', '2026-10-14 15:30', NULL, NULL, NULL),
    ('LF-0115', N'White earbuds case', N'Electronics', N'Computer Lab 1', '2026-11-06 10:00',
        N'White earbuds case.', NULL, NULL, 'L-08', 'InOffice', N'Not recorded', NULL,
        'EMP-0221', '2026-11-06 10:30', NULL, NULL, NULL),
    ('LF-0130', N'Calculus book', N'Books and notes', N'Room 210', '2026-11-14 10:00',
        N'Calculus book.', NULL, NULL, NULL, 'Returned', N'Not recorded', NULL,
        'EMP-0221', '2026-11-14 10:30', NULL, NULL, NULL),
    ('LF-0135', N'Wired earphones', N'Electronics', N'Lobby', '2026-11-18 08:15',
        N'Wired earphones.', NULL, NULL, 'L-03', 'UnderReview', N'Not recorded', NULL,
        'EMP-0221', '2026-11-18 09:00', NULL, NULL, NULL),
    ('LF-0136', N'Navy foldable umbrella', N'Umbrellas', N'Canteen', '2026-11-18 12:00',
        N'Navy foldable umbrella.', NULL, NULL, NULL, 'Returned', N'Not recorded', NULL,
        'EMP-0221', '2026-11-18 12:30', NULL, NULL, NULL),
    ('LF-0138', N'Samsung Galaxy A15', N'Electronics', N'Computer Lab 2', '2026-11-20 14:00',
        N'Samsung Galaxy A15 phone.', NULL, NULL, 'D-02', 'UnderReview', N'Not recorded', NULL,
        'EMP-0221', '2026-11-20 14:30', NULL, NULL, NULL),
    ('LF-0139', N'Black JanSport backpack', N'Bags', N'Gym', '2026-11-21 17:20',
        N'Black JanSport backpack.',
        N'Cat keychain on the zipper, notebooks labeled "M. Tan", blue pen in the front pocket',
        NULL, 'L-12', 'UnderReview', N'Not recorded', NULL,
        'EMP-0221', '2026-11-21 17:40', NULL, NULL, NULL),
    ('LF-0140', N'Student ID, BSIT', N'IDs and cards', N'Canteen', '2026-11-22 11:00',
        N'Student ID of a BSIT student.', NULL, NULL, 'D-01', 'ReadyPickup', N'Not recorded', NULL,
        'EMP-0221', '2026-11-22 11:20', NULL, NULL, NULL),
    ('LF-0141', N'Casio fx-991ES Plus', N'Electronics', N'Room 304', '2026-11-22 16:10',
        N'Casio fx-991ES Plus scientific calculator.',
        N'"A.L." inside the battery cover, cracked top-left corner', N'7Z14A0391',
        'L-03', 'ReadyPickup', N'Not recorded', NULL,
        'EMP-0221', '2026-11-22 16:40', NULL, NULL, NULL),
    ('LF-0142', N'Blue Aquaflask 32oz', N'Bottles', N'Library, 2nd floor', '2026-11-23 09:30',
        N'Blue Aquaflask, 32oz.', NULL, NULL, 'L-07', 'UnderReview', N'Juan Dela Cruz', '02000182233',
        'EMP-0214', '2026-11-23 10:15', NULL, NULL, NULL),
    ('LF-0143', N'Silver house keys', N'Keys', N'Parking area', '2026-12-02 08:50',
        N'Silver house keys.', NULL, NULL, 'D-03', 'InOffice', N'Not recorded', NULL,
        'EMP-0214', '2026-12-02 13:30', NULL, NULL, NULL),
    ('LF-0144', N'Black umbrella, wooden handle', N'Umbrellas', N'Canteen', '2026-11-28 12:40',
        N'Black umbrella with a wooden handle, found under a table.', NULL, NULL, 'L-05', 'InOffice',
        N'Juan Dela Cruz', '02000182233',
        'EMP-0214', '2026-11-28 13:10', NULL, NULL, NULL)
) AS V (ItemNumber, ItemName, CategoryName, LocationName, DateFound, PublicDescription,
        HiddenDetails, SerialNumber, LockerCode, Status, TurnedInBy, TurnedInByIDNumber,
        LoggedByIDNumber, DateLogged, ArchivedByIDNumber, ArchiveReason, DateArchived)
INNER JOIN Categories C ON C.CategoryName = V.CategoryName
INNER JOIN Locations L ON L.LocationName = V.LocationName
LEFT JOIN Lockers K ON K.LockerCode = V.LockerCode
LEFT JOIN Users T ON T.IDNumber = V.TurnedInByIDNumber
INNER JOIN Users G ON G.IDNumber = V.LoggedByIDNumber
LEFT JOIN Users A ON A.IDNumber = V.ArchivedByIDNumber
ORDER BY V.ItemNumber;
GO

INSERT INTO Reports (ReportNumber, ReportType, ReportedBy, ItemName, CategoryID, LocationID,
                     EventDate, PublicDescription, HiddenDetails, Status, DateReported)
SELECT V.ReportNumber, V.ReportType, U.UserID, V.ItemName, C.CategoryID, L.LocationID,
       V.EventDate, V.PublicDescription, V.HiddenDetails, V.Status, V.DateReported
FROM (VALUES
    ('RP-2026-0011', 'Lost',  '02000187654', N'Casio calculator', N'Electronics', N'Room 304',
        '2026-11-22 15:00', N'Casio fx-991ES Plus scientific calculator.', N'"A.L." inside the battery cover',
        'Matched', '2026-11-22 18:00'),
    ('RP-2026-0018', 'Lost',  '02000187654', N'Black umbrella, wooden handle', N'Umbrellas', N'Canteen',
        '2026-11-28 12:00', N'Black umbrella with a wooden handle.', NULL,
        'Matched', '2026-11-28 15:00'),
    ('RP-2026-0019', 'Found', '02000187654', N'Pink pencil case', N'Other', N'Room 210',
        '2026-11-30 15:00', N'Pink pencil case.', NULL,
        'NotTurnedIn', '2026-11-30 15:10'),
    ('RP-2026-0021', 'Found', '02000186120', N'Green tumbler', N'Bottles', N'Library, 2nd floor',
        '2026-12-01 16:00', N'Green tumbler.', NULL,
        'NotTurnedIn', '2026-12-01 16:10'),
    ('RP-2026-0022', 'Found', '02000185512', N'Car key with red lanyard', N'Keys', N'Parking area',
        '2026-12-02 09:30', N'Car key with a red lanyard.', NULL,
        'NotTurnedIn', '2026-12-02 09:30')
) AS V (ReportNumber, ReportType, ReportedByIDNumber, ItemName, CategoryName, LocationName,
        EventDate, PublicDescription, HiddenDetails, Status, DateReported)
INNER JOIN Users U ON U.IDNumber = V.ReportedByIDNumber
INNER JOIN Categories C ON C.CategoryName = V.CategoryName
INNER JOIN Locations L ON L.LocationName = V.LocationName;
GO

INSERT INTO ReportMatches (ReportID, ItemID, MatchStatus, DateSuggested)
SELECT R.ReportID, I.ItemID, V.MatchStatus, V.DateSuggested
FROM (VALUES
    ('RP-2026-0011', 'LF-0141', 'Claimed',   '2026-11-22 18:00'),
    ('RP-2026-0018', 'LF-0144', 'Suggested', '2026-11-28 15:00')
) AS V (ReportNumber, ItemNumber, MatchStatus, DateSuggested)
INNER JOIN Reports R ON R.ReportNumber = V.ReportNumber
INNER JOIN Items I ON I.ItemNumber = V.ItemNumber;
GO

INSERT INTO Claims (ClaimNumber, ItemID, ClaimantID, ReportID, LostLocationID, DateLost, OwnerDetails,
                    Status, MarksMatch, PlaceDateOk, ReviewedBy, DateReviewed, DeclineReason, DateSubmitted)
SELECT V.ClaimNumber, I.ItemID, S.UserID, R.ReportID, L.LocationID, V.DateLost, V.OwnerDetails,
       V.Status, V.MarksMatch, V.PlaceDateOk, W.UserID, V.DateReviewed, V.DeclineReason, V.DateSubmitted
FROM (VALUES
    ('CL-2026-0012', 'LF-0089', '02000187654', NULL, N'Lobby', '2026-10-09',
        N'My student ID, BS Accountancy, with my name and photo', 'Returned', 1, 1,
        'EMP-0221', '2026-10-13 09:00', NULL, '2026-10-10 10:00'),
    ('CL-2026-0019', 'LF-0115', '02000187654', NULL, N'Computer Lab 1', '2026-11-06',
        N'White earbuds case, left in Computer Lab 1', 'Expired', 1, 1,
        'EMP-0221', '2026-11-13 10:00', NULL, '2026-11-12 14:00'),
    ('CL-2026-0024', 'LF-0098', '02000187654', NULL, N'Gym', '2026-10-06',
        N'Gray hoodie, size M', 'Declined', 0, 1,
        'EMP-0221', '2026-11-27 10:00', N'Hidden marks didn''t match', '2026-11-25 11:00'),
    ('CL-2026-0028', 'LF-0136', '02000183310', NULL, N'Canteen', '2026-11-18',
        N'Navy foldable umbrella, left in the Canteen', 'Returned', 1, 1,
        'EMP-0221', '2026-11-28 09:00', NULL, '2026-11-26 15:00'),
    ('CL-2026-0029', 'LF-0140', '02000184444', NULL, N'Canteen', '2026-11-22',
        N'My BSIT student ID with my name and photo', 'Approved', 1, 1,
        'EMP-0201', '2026-12-01 10:00', NULL, '2026-11-27 09:00'),
    ('CL-2026-0030', 'LF-0139', '02000179985', NULL, N'Gym', NULL,
        N'Black JanSport with my BSIT notebooks, bought last June', 'Pending', NULL, NULL,
        NULL, NULL, NULL, '2026-11-29 10:05'),
    ('CL-2026-0031', 'LF-0141', '02000187654', 'RP-2026-0011', N'Room 304', '2026-11-22',
        N'"A.L." written inside the battery cover, cracked top-left corner', 'Approved', 1, 1,
        'EMP-0201', '2026-12-02 10:05', NULL, '2026-11-28 15:42'),
    ('CL-2026-0032', 'LF-0141', '02000191122', NULL, N'Room 304', NULL,
        N'Casio fx-991ES Plus, lost in Room 304', 'OnHold', NULL, NULL,
        NULL, NULL, NULL, '2026-12-01 11:30'),
    ('CL-2026-0033', 'LF-0139', '02000188801', NULL, N'Gym', NULL,
        N'Cat keychain on the zipper, my notebooks say M. Tan', 'Pending', NULL, NULL,
        NULL, NULL, NULL, '2026-11-30 13:20'),
    ('CL-2026-0034', 'LF-0135', '02000176543', NULL, N'Lobby', NULL,
        N'Wired earphones, lost in the Lobby', 'Pending', NULL, NULL,
        NULL, NULL, NULL, '2026-11-30 15:50'),
    ('CL-2026-0035', 'LF-0142', '02000185512', NULL, N'Library, 2nd floor', NULL,
        N'Blue Aquaflask 32oz, left in the Library', 'Pending', NULL, NULL,
        NULL, NULL, NULL, '2026-12-01 14:00'),
    ('CL-2026-0036', 'LF-0138', '02000190007', NULL, N'Computer Lab 2', NULL,
        N'Samsung Galaxy A15, left in Computer Lab 2', 'Pending', NULL, NULL,
        NULL, NULL, NULL, '2026-12-02 09:20')
) AS V (ClaimNumber, ItemNumber, ClaimantIDNumber, ReportNumber, LostLocationName, DateLost, OwnerDetails,
        Status, MarksMatch, PlaceDateOk, ReviewedByIDNumber, DateReviewed, DeclineReason, DateSubmitted)
INNER JOIN Items I ON I.ItemNumber = V.ItemNumber
INNER JOIN Users S ON S.IDNumber = V.ClaimantIDNumber
LEFT JOIN Reports R ON R.ReportNumber = V.ReportNumber
LEFT JOIN Locations L ON L.LocationName = V.LostLocationName
LEFT JOIN Users W ON W.IDNumber = V.ReviewedByIDNumber
ORDER BY V.ClaimNumber;
GO

INSERT INTO ClaimProofs (ClaimID, ProofType, Notes)
SELECT C.ClaimID, V.ProofType, V.Notes
FROM (VALUES
    ('CL-2026-0031', 'NameInside', N'"A.L." written inside the battery cover'),
    ('CL-2026-0033', 'NameInside', N'Notebooks labeled M. Tan')
) AS V (ClaimNumber, ProofType, Notes)
INNER JOIN Claims C ON C.ClaimNumber = V.ClaimNumber;
GO

-- Ticket numbers reuse the claim's number; pick-up is due at 5:00 PM, 7 days after approval
INSERT INTO ClaimTickets (TicketNumber, ClaimID, DateIssued, ExpiresOn, TicketStatus)
SELECT V.TicketNumber, C.ClaimID, V.DateIssued, V.ExpiresOn, V.TicketStatus
FROM (VALUES
    ('CT-2026-0012', 'CL-2026-0012', '2026-10-13 09:00', '2026-10-20 17:00', 'Used'),
    ('CT-2026-0019', 'CL-2026-0019', '2026-11-13 10:00', '2026-11-20 17:00', 'Expired'),
    ('CT-2026-0028', 'CL-2026-0028', '2026-11-28 09:00', '2026-12-05 17:00', 'Used'),
    ('CT-2026-0029', 'CL-2026-0029', '2026-12-01 10:00', '2026-12-08 17:00', 'Active'),
    ('CT-2026-0031', 'CL-2026-0031', '2026-12-02 10:05', '2026-12-09 17:00', 'Active')
) AS V (TicketNumber, ClaimNumber, DateIssued, ExpiresOn, TicketStatus)
INNER JOIN Claims C ON C.ClaimNumber = V.ClaimNumber
ORDER BY V.TicketNumber;
GO

INSERT INTO Releases (SlipNumber, ItemID, ClaimID, TicketID, ReceivedByName, ReceivedByIDNumber,
                      ReceivedByUserID, ContactNumber, CourseOrDept, IDChecked, SerialChecked,
                      ItemComplete, VerificationNotes, GivenBy, IsOverride, OverrideReason, DateReleased)
SELECT V.SlipNumber, I.ItemID, C.ClaimID, T.TicketID, V.ReceivedByName, V.ReceivedByIDNumber,
       R.UserID, V.ContactNumber, V.CourseOrDept, 1, NULL,
       1, NULL, G.UserID, V.IsOverride, V.OverrideReason, V.DateReleased
FROM (VALUES
    ('RS-2026-0009', 'LF-0089', 'CL-2026-0012', 'CT-2026-0012', N'Ana Lopez', '02000187654',
        '09453187264', N'BS Accountancy', 'EMP-0221', 0, NULL, '2026-10-14 10:00'),
    ('RS-2026-0019', 'LF-0130', NULL, NULL, N'Prof. L. Reyes', 'Not recorded',
        NULL, NULL, 'EMP-0201', 1, N'Teacher returned it to the student in class', '2026-12-01 16:45'),
    ('RS-2026-0020', 'LF-0136', 'CL-2026-0028', 'CT-2026-0028', N'Carla Diaz', '02000183310',
        '09089630110', N'BS Tourism Management', 'EMP-0221', 0, NULL, '2026-12-02 11:05')
) AS V (SlipNumber, ItemNumber, ClaimNumber, TicketNumber, ReceivedByName, ReceivedByIDNumber,
        ContactNumber, CourseOrDept, GivenByIDNumber, IsOverride, OverrideReason, DateReleased)
INNER JOIN Items I ON I.ItemNumber = V.ItemNumber
LEFT JOIN Claims C ON C.ClaimNumber = V.ClaimNumber
LEFT JOIN ClaimTickets T ON T.TicketNumber = V.TicketNumber
LEFT JOIN Users R ON R.IDNumber = V.ReceivedByIDNumber
INNER JOIN Users G ON G.IDNumber = V.GivenByIDNumber
ORDER BY V.SlipNumber;
GO

-- M. Santos has only the three rows her "My activity" page shows.
-- Paolo Sy's claim (Dec 1, 11:30 AM) and Andrea Reyes's report (Dec 1, 4:10 PM) have no rows,
-- because the first page of the log ends at Dec 1, 11:20 AM without them.
INSERT INTO ActivityLog (UserID, Action, RecordType, RecordID, Details, IsOverride, LogDate)
SELECT U.UserID, V.Action, V.RecordType,
       CASE V.RecordType
            WHEN 'Item'    THEN (SELECT ItemID FROM Items WHERE ItemNumber = V.RecordKey)
            WHEN 'Claim'   THEN (SELECT ClaimID FROM Claims WHERE ClaimNumber = V.RecordKey)
            WHEN 'Report'  THEN (SELECT ReportID FROM Reports WHERE ReportNumber = V.RecordKey)
            WHEN 'Release' THEN (SELECT ReleaseID FROM Releases WHERE SlipNumber = V.RecordKey)
       END,
       V.Details, V.IsOverride, V.LogDate
FROM (VALUES
    ('EMP-0221',    'LogItem',          'Item',    'LF-0071',
        N'Logged Red umbrella (LF-0071) into Locker L-10', 0, '2026-10-01 10:30'),
    ('EMP-0221',    'LogItem',          'Item',    'LF-0098',
        N'Logged Gray hoodie, size M (LF-0098) into Locker L-14', 0, '2026-10-06 16:30'),
    ('EMP-0221',    'LogItem',          'Item',    'LF-0089',
        N'Logged Student ID, BSA (LF-0089) into Drawer D-01', 0, '2026-10-09 09:30'),
    ('EMP-0221',    'LogItem',          'Item',    'LF-0102',
        N'Logged Blue lunch box (LF-0102) into Locker L-09', 0, '2026-10-09 13:00'),
    ('02000187654', 'SubmitClaim',      'Claim',   'CL-2026-0012',
        N'Sent a claim for Student ID, BSA (CL-2026-0012)', 0, '2026-10-10 10:00'),
    ('EMP-0221',    'ApproveClaim',     'Claim',   'CL-2026-0012',
        N'Approved Ana Lopez''s claim for the Student ID, BSA (CL-2026-0012) - ticket CT-2026-0012', 0, '2026-10-13 09:00'),
    ('EMP-0221',    'GiveBack',         'Release', 'RS-2026-0009',
        N'Gave back Student ID, BSA (LF-0089) to Ana Lopez - slip RS-2026-0009', 0, '2026-10-14 10:00'),
    ('EMP-0221',    'LogItem',          'Item',    'LF-0107',
        N'Logged Math 101 notebook (LF-0107) into Locker L-02', 0, '2026-10-14 15:30'),
    ('EMP-0221',    'LogItem',          'Item',    'LF-0115',
        N'Logged White earbuds case (LF-0115) into Locker L-08', 0, '2026-11-06 10:30'),
    ('02000187654', 'SubmitClaim',      'Claim',   'CL-2026-0019',
        N'Sent a claim for White earbuds case (CL-2026-0019)', 0, '2026-11-12 14:00'),
    ('EMP-0221',    'ApproveClaim',     'Claim',   'CL-2026-0019',
        N'Approved Ana Lopez''s claim for the White earbuds case (CL-2026-0019) - ticket CT-2026-0019', 0, '2026-11-13 10:00'),
    ('EMP-0221',    'LogItem',          'Item',    'LF-0130',
        N'Logged Calculus book (LF-0130) into Locker L-04', 0, '2026-11-14 10:30'),
    ('EMP-0221',    'LogItem',          'Item',    'LF-0135',
        N'Logged Wired earphones (LF-0135) into Locker L-03', 0, '2026-11-18 09:00'),
    ('EMP-0221',    'LogItem',          'Item',    'LF-0136',
        N'Logged Navy foldable umbrella (LF-0136) into Locker L-06', 0, '2026-11-18 12:30'),
    ('EMP-0221',    'LogItem',          'Item',    'LF-0138',
        N'Logged Samsung Galaxy A15 (LF-0138) into Drawer D-02', 0, '2026-11-20 14:30'),
    (NULL,          'ExpireTicket',     'Claim',   'CL-2026-0019',
        N'Ticket CT-2026-0019 expired: Ana Lopez''s claim for the White earbuds case (CL-2026-0019) - item is back in the office', 0, '2026-11-20 17:45'),
    ('EMP-0221',    'LogItem',          'Item',    'LF-0139',
        N'Logged Black JanSport backpack (LF-0139) into Locker L-12', 0, '2026-11-21 17:40'),
    ('EMP-0221',    'LogItem',          'Item',    'LF-0140',
        N'Logged Student ID, BSIT (LF-0140) into Drawer D-01', 0, '2026-11-22 11:20'),
    ('EMP-0221',    'LogItem',          'Item',    'LF-0141',
        N'Logged Casio fx-991ES Plus (LF-0141) into Locker L-03', 0, '2026-11-22 16:40'),
    ('02000187654', 'ReportLost',       'Report',  'RP-2026-0011',
        N'Reported losing a Casio calculator in Room 304', 0, '2026-11-22 18:00'),
    ('EMP-0214',    'LogItem',          'Item',    'LF-0142',
        N'Logged Blue Aquaflask 32oz (LF-0142) into Locker L-07', 0, '2026-11-23 10:15'),
    ('02000187654', 'SubmitClaim',      'Claim',   'CL-2026-0024',
        N'Sent a claim for Gray hoodie, size M (CL-2026-0024)', 0, '2026-11-25 11:00'),
    ('02000183310', 'SubmitClaim',      'Claim',   'CL-2026-0028',
        N'Sent a claim for Navy foldable umbrella (CL-2026-0028)', 0, '2026-11-26 15:00'),
    ('02000184444', 'SubmitClaim',      'Claim',   'CL-2026-0029',
        N'Sent a claim for Student ID, BSIT (CL-2026-0029)', 0, '2026-11-27 09:00'),
    ('EMP-0221',    'DeclineClaim',     'Claim',   'CL-2026-0024',
        N'Declined Ana Lopez''s claim for the Gray hoodie, size M (CL-2026-0024). Reason: Hidden marks didn''t match', 0, '2026-11-27 10:00'),
    ('EMP-0221',    'ApproveClaim',     'Claim',   'CL-2026-0028',
        N'Approved Carla Diaz''s claim for the Navy foldable umbrella (CL-2026-0028) - ticket CT-2026-0028', 0, '2026-11-28 09:00'),
    ('EMP-0214',    'LogItem',          'Item',    'LF-0144',
        N'Logged Black umbrella, wooden handle (LF-0144) into Locker L-05', 0, '2026-11-28 13:10'),
    ('02000187654', 'ReportLost',       'Report',  'RP-2026-0018',
        N'Reported losing a black umbrella at the Canteen', 0, '2026-11-28 15:00'),
    ('02000187654', 'SubmitClaim',      'Claim',   'CL-2026-0031',
        N'Sent a claim for Casio fx-991ES Plus (CL-2026-0031)', 0, '2026-11-28 15:42'),
    ('02000179985', 'SubmitClaim',      'Claim',   'CL-2026-0030',
        N'Sent a claim for Black JanSport backpack (CL-2026-0030)', 0, '2026-11-29 10:05'),
    ('02000188801', 'SubmitClaim',      'Claim',   'CL-2026-0033',
        N'Sent a claim for Black JanSport backpack (CL-2026-0033)', 0, '2026-11-30 13:20'),
    ('02000187654', 'ReportFound',      'Report',  'RP-2026-0019',
        N'Reported finding a pink pencil case in Room 210', 0, '2026-11-30 15:10'),
    ('02000176543', 'SubmitClaim',      'Claim',   'CL-2026-0034',
        N'Sent a claim for Wired earphones (CL-2026-0034)', 0, '2026-11-30 15:50'),
    ('EMP-0201',    'ApproveClaim',     'Claim',   'CL-2026-0029',
        N'Approved Jose Mendoza''s claim for the Student ID, BSIT (CL-2026-0029) - ticket CT-2026-0029', 0, '2026-12-01 10:00'),
    ('EMP-0201',    'ArchiveItem',      'Item',    'LF-0071',
        N'Moved Red umbrella (LF-0071) to the archive after 60 days - Locker L-10 is free', 0, '2026-12-01 11:20'),
    ('02000185512', 'SubmitClaim',      'Claim',   'CL-2026-0035',
        N'Sent a claim for Blue Aquaflask 32oz (CL-2026-0035)', 0, '2026-12-01 14:00'),
    ('EMP-0201',    'CreateAccounts',   'User',    NULL,
        N'Created 34 student accounts from a class list', 0, '2026-12-01 15:10'),
    ('EMP-0201',    'GiveBackOverride', 'Release', 'RS-2026-0019',
        N'Gave back without a claim: Calculus book (LF-0130) to Prof. L. Reyes. Reason: teacher returned it to the student in class', 1, '2026-12-01 16:45'),
    ('EMP-0201',    'ChangeSetting',    'Setting', NULL,
        N'Changed setting: Claim tickets expire after 7 days', 0, '2026-12-02 09:02'),
    ('02000190007', 'SubmitClaim',      'Claim',   'CL-2026-0036',
        N'Sent a claim for Samsung Galaxy A15 (CL-2026-0036)', 0, '2026-12-02 09:20'),
    ('02000185512', 'ReportFound',      'Report',  'RP-2026-0022',
        N'Reported finding a car key at the Parking area', 0, '2026-12-02 09:30'),
    ('EMP-0201',    'ApproveClaim',     'Claim',   'CL-2026-0031',
        N'Approved Ana Lopez''s claim for the Casio fx-991ES Plus (CL-2026-0031) - ticket CT-2026-0031 - Paolo Sy''s claim put on hold', 0, '2026-12-02 10:05'),
    ('EMP-0221',    'GiveBack',         'Release', 'RS-2026-0020',
        N'Gave back Navy foldable umbrella (LF-0136) to Carla Diaz - slip RS-2026-0020', 0, '2026-12-02 11:05'),
    ('EMP-0214',    'LogItem',          'Item',    'LF-0143',
        N'Logged Silver house keys (LF-0143) into Drawer D-03', 0, '2026-12-02 13:30')
) AS V (UserIDNumber, Action, RecordType, RecordKey, Details, IsOverride, LogDate)
LEFT JOIN Users U ON U.IDNumber = V.UserIDNumber
ORDER BY V.LogDate;
GO

-- Items that came back to the office after an expired ticket count their archive days from the expiry,
-- the same as usp_RunMaintenance does
UPDATE I
SET KeptSince = B.BackOn
FROM Items I
INNER JOIN (SELECT C.ItemID, MAX(T.ExpiresOn) AS BackOn
            FROM Claims C
            INNER JOIN ClaimTickets T ON T.ClaimID = C.ClaimID
            WHERE T.TicketStatus = 'Expired'
            GROUP BY C.ItemID) B ON B.ItemID = I.ItemID
WHERE I.Status IN ('InOffice', 'UnderReview');
GO

-- Move every date by whole days so Dec 2, 2026 becomes the day this script runs.
-- Whole days keep the clock times (1:30 PM stays 1:30 PM).
-- Run before the last seeded action's time of day, everything moves back a little more
-- so nothing is stamped later than now.
DECLARE @v_Shift INT = DATEDIFF(DAY, '2026-12-02', CAST(GETDATE() AS DATE)) * 1440;
DECLARE @v_LastLog DATETIME = (SELECT MAX(LogDate) FROM ActivityLog);

IF DATEADD(MINUTE, @v_Shift, @v_LastLog) > GETDATE()
    SET @v_Shift = DATEDIFF(MINUTE, @v_LastLog, GETDATE());

BEGIN TRY
    BEGIN TRANSACTION;

    UPDATE Users
    SET PasswordChangedOn = DATEADD(MINUTE, @v_Shift, PasswordChangedOn),
        LockedUntil       = DATEADD(MINUTE, @v_Shift, LockedUntil),
        LastSignIn        = DATEADD(MINUTE, @v_Shift, LastSignIn),
        DateCreated       = DATEADD(MINUTE, @v_Shift, DateCreated);

    UPDATE Items
    SET DateFound    = DATEADD(MINUTE, @v_Shift, DateFound),
        DateLogged   = DATEADD(MINUTE, @v_Shift, DateLogged),
        DateArchived = DATEADD(MINUTE, @v_Shift, DateArchived),
        KeptSince    = DATEADD(MINUTE, @v_Shift, KeptSince);

    UPDATE ItemPhotos SET DateAdded = DATEADD(MINUTE, @v_Shift, DateAdded);

    UPDATE Reports
    SET EventDate    = DATEADD(MINUTE, @v_Shift, EventDate),
        DateReported = DATEADD(MINUTE, @v_Shift, DateReported);

    UPDATE ReportMatches SET DateSuggested = DATEADD(MINUTE, @v_Shift, DateSuggested);

    UPDATE Claims
    SET DateLost      = CAST(DATEADD(MINUTE, @v_Shift, CAST(DateLost AS DATETIME)) AS DATE),
        DateReviewed  = DATEADD(MINUTE, @v_Shift, DateReviewed),
        DateSubmitted = DATEADD(MINUTE, @v_Shift, DateSubmitted);

    UPDATE ClaimMessages SET DateSent = DATEADD(MINUTE, @v_Shift, DateSent);

    UPDATE ClaimTickets
    SET DateIssued = DATEADD(MINUTE, @v_Shift, DateIssued),
        ExpiresOn  = DATEADD(MINUTE, @v_Shift, ExpiresOn);

    UPDATE Releases SET DateReleased = DATEADD(MINUTE, @v_Shift, DateReleased);
    UPDATE ActivityLog SET LogDate = DATEADD(MINUTE, @v_Shift, LogDate);
    UPDATE Settings SET DateUpdated = DATEADD(MINUTE, @v_Shift, DateUpdated);

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH
GO
