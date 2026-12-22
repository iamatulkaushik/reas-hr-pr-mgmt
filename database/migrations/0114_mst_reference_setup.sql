/* 0114_mst_reference_setup.sql
   Primary setup: more banks, bank format files, and the list and save procedures. Only the Developer may save (51070). Idempotent. Never edit after merge. */
SET XACT_ABORT ON;
GO
IF OBJECT_ID(N'mst.BankFileFormat', N'U') IS NULL
    CREATE TABLE mst.BankFileFormat
    (
        FormatID   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_BankFileFormat PRIMARY KEY,
        BankID     INT            NOT NULL CONSTRAINT FK_BankFileFormat_Bank REFERENCES mst.Bank (BankID),
        FormatName NVARCHAR(100)  NOT NULL,
        FileName   NVARCHAR(200)  NOT NULL,
        Content    VARBINARY(MAX) NOT NULL,
        IsActive   BIT            NOT NULL CONSTRAINT DF_BankFileFormat_IsActive DEFAULT 1,
        CONSTRAINT UQ_BankFileFormat_Name UNIQUE (BankID, FormatName)
    );
GO
INSERT mst.Bank (BankName, IfscPrefix)
SELECT v.BankName, v.IfscPrefix
FROM (VALUES
    (N'IDBI Bank', 'IBKL'),
    (N'Bandhan Bank', 'BDBL'),
    (N'CSB Bank', 'CSBK'),
    (N'City Union Bank', 'CIUB'),
    (N'DCB Bank', 'DCBL'),
    (N'Dhanlaxmi Bank', 'DLXB'),
    (N'Jammu and Kashmir Bank', 'JAKA'),
    (N'Karur Vysya Bank', 'KVBL'),
    (N'Tamilnad Mercantile Bank', 'TMBL'),
    (N'Nainital Bank', 'NTBL'),
    (N'Equitas Small Finance Bank', 'ESFB'),
    (N'Ujjivan Small Finance Bank', 'UJVN'),
    (N'Jana Small Finance Bank', 'JSFB'),
    (N'ESAF Small Finance Bank', 'ESMF'),
    (N'Suryoday Small Finance Bank', 'SURY'),
    (N'Utkarsh Small Finance Bank', 'UTKS'),
    (N'Capital Small Finance Bank', 'CLBL'),
    (N'DBS Bank India', 'DBSS'),
    (N'HSBC', 'HSBC'),
    (N'Standard Chartered Bank', 'SCBL'),
    (N'Citibank', 'CITI'),
    (N'Deutsche Bank', 'DEUT'),
    (N'India Post Payments Bank', 'IPOS'),
    (N'Airtel Payments Bank', 'AIRP')
) v (BankName, IfscPrefix)
WHERE NOT EXISTS (SELECT 1 FROM mst.Bank b WHERE b.IfscPrefix = v.IfscPrefix OR b.BankName = v.BankName);
GO
CREATE OR ALTER PROCEDURE mst.usp_Ref_List
    @Kind NVARCHAR(10), @ParentID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @Kind = N'State'
        SELECT CAST(StateID AS INT) AS ID, StateName AS Name, CAST(NULL AS NVARCHAR(200)) AS Code, IsActive FROM mst.[State] ORDER BY StateName;
    ELSE IF @Kind = N'District'
        SELECT DistrictID AS ID, DistrictName AS Name, CAST(NULL AS NVARCHAR(200)) AS Code, IsActive FROM mst.District WHERE StateID = @ParentID ORDER BY DistrictName;
    ELSE IF @Kind = N'Bank'
        SELECT BankID AS ID, BankName AS Name, CAST(IfscPrefix AS NVARCHAR(200)) AS Code, IsActive FROM mst.Bank ORDER BY BankName;
    ELSE IF @Kind = N'Format'
        SELECT FormatID AS ID, FormatName AS Name, FileName AS Code, IsActive FROM mst.BankFileFormat WHERE BankID = @ParentID ORDER BY FormatName;
END
GO
CREATE OR ALTER PROCEDURE mst.usp_Ref_Save
    @Kind NVARCHAR(10), @ID INT = NULL, @IsNew BIT, @ParentID INT = NULL, @Name NVARCHAR(150), @Code NVARCHAR(200) = NULL,
    @IsActive BIT = 1, @Content VARBINARY(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF ISNULL(TRY_CONVERT(BIT, SESSION_CONTEXT(N'IsDeveloper')), 0) <> 1 THROW 51070, N'Only the developer can change primary setup.', 1;
    SET @Name = LTRIM(RTRIM(@Name));
    IF ISNULL(@Name, N'') = N'' THROW 51071, N'Enter a name.', 1;
    IF @Kind = N'Bank' AND ISNULL(@Code, N'') NOT LIKE N'[A-Z][A-Z][A-Z][A-Z]' THROW 51072, N'IFSC prefix must be 4 letters.', 1;
    IF @Kind = N'State'
    BEGIN
        IF @IsNew = 1 INSERT mst.[State] (StateID, StateName, IsActive) VALUES (@ID, @Name, @IsActive);
        ELSE UPDATE mst.[State] SET StateName = @Name, IsActive = @IsActive WHERE StateID = @ID;
    END
    ELSE IF @Kind = N'District'
    BEGIN
        IF @IsNew = 1 INSERT mst.District (StateID, DistrictName, IsActive) VALUES (@ParentID, @Name, @IsActive);
        ELSE UPDATE mst.District SET DistrictName = @Name, IsActive = @IsActive WHERE DistrictID = @ID;
    END
    ELSE IF @Kind = N'Bank'
    BEGIN
        IF @IsNew = 1 INSERT mst.Bank (BankName, IfscPrefix, IsActive) VALUES (@Name, UPPER(@Code), @IsActive);
        ELSE UPDATE mst.Bank SET BankName = @Name, IfscPrefix = UPPER(@Code), IsActive = @IsActive WHERE BankID = @ID;
    END
    ELSE IF @Kind = N'Format'
    BEGIN
        IF @IsNew = 1
        BEGIN
            IF @Content IS NULL THROW 51073, N'Choose the format file.', 1;
            INSERT mst.BankFileFormat (BankID, FormatName, FileName, Content, IsActive) VALUES (@ParentID, @Name, @Code, @Content, @IsActive);
        END
        ELSE UPDATE mst.BankFileFormat SET FormatName = @Name, FileName = ISNULL(@Code, FileName), Content = ISNULL(@Content, Content), IsActive = @IsActive WHERE FormatID = @ID;
    END
END
GO
CREATE OR ALTER PROCEDURE mst.usp_BankFileFormat_Get
    @FormatID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Content FROM mst.BankFileFormat WHERE FormatID = @FormatID;
END
GO
