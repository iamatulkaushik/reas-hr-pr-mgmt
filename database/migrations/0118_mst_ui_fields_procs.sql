/* 0118_mst_ui_fields_procs.sql
   Read and save for the fields of 0116. The existing procedures are unchanged: each form saves its main record first, then calls these.
   Idempotent. Needs 0116. */
SET XACT_ABORT ON;
GO
CREATE OR ALTER PROCEDURE mst.usp_CompanyDetail_Get
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @CompanyID INT = TRY_CONVERT(INT, SESSION_CONTEXT(N'CompanyID'));
    IF @CompanyID IS NULL THROW 50002, N'No company in session.', 1;
    SELECT Tagline, Cin, StartDate, Logo, Initials, FinancialYearStartMonth, Website, Email, AlternateEmail, Mobile, AlternateMobile, Phone
    FROM mst.CompanyProfile
    WHERE CompanyID = @CompanyID;
END
GO
CREATE OR ALTER PROCEDURE mst.usp_CompanyDetail_Save
    @Tagline NVARCHAR(200) = NULL, @Cin CHAR(21) = NULL, @StartDate DATE = NULL, @Logo VARBINARY(MAX) = NULL, @Initials NVARCHAR(10) = NULL, @FinancialYearStartMonth TINYINT = NULL, @Website NVARCHAR(200) = NULL, @Email NVARCHAR(200) = NULL, @AlternateEmail NVARCHAR(200) = NULL, @Mobile NVARCHAR(15) = NULL, @AlternateMobile NVARCHAR(15) = NULL, @Phone NVARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @CompanyID INT = TRY_CONVERT(INT, SESSION_CONTEXT(N'CompanyID'));
    IF @CompanyID IS NULL THROW 50002, N'No company in session.', 1;
    UPDATE mst.CompanyProfile
    SET Tagline = @Tagline, Cin = @Cin, StartDate = @StartDate, Logo = @Logo, Initials = @Initials, FinancialYearStartMonth = @FinancialYearStartMonth, Website = @Website, Email = @Email, AlternateEmail = @AlternateEmail, Mobile = @Mobile, AlternateMobile = @AlternateMobile, Phone = @Phone
    WHERE CompanyID = @CompanyID;
    IF @@ROWCOUNT = 0 THROW 51005, N'Record not found.', 1;
END
GO
CREATE OR ALTER PROCEDURE mst.usp_BranchContact_Get
    @FactoryID INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @CompanyID INT = TRY_CONVERT(INT, SESSION_CONTEXT(N'CompanyID'));
    IF @CompanyID IS NULL THROW 50002, N'No company in session.', 1;
    SELECT Email, Mobile
    FROM mst.Factory
    WHERE CompanyID = @CompanyID AND FactoryID = @FactoryID;
END
GO
CREATE OR ALTER PROCEDURE mst.usp_BranchContact_Save
    @FactoryID INT, @Email NVARCHAR(200) = NULL, @Mobile NVARCHAR(15) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @CompanyID INT = TRY_CONVERT(INT, SESSION_CONTEXT(N'CompanyID'));
    IF @CompanyID IS NULL THROW 50002, N'No company in session.', 1;
    UPDATE mst.Factory
    SET Email = @Email, Mobile = @Mobile
    WHERE CompanyID = @CompanyID AND FactoryID = @FactoryID;
    IF @@ROWCOUNT = 0 THROW 51005, N'Record not found.', 1;
END
GO
CREATE OR ALTER PROCEDURE mst.usp_DesignationPay_Get
    @DesignationID INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @CompanyID INT = TRY_CONVERT(INT, SESSION_CONTEXT(N'CompanyID'));
    IF @CompanyID IS NULL THROW 50002, N'No company in session.', 1;
    SELECT IsDailyWage, MinimumBasic, MinimumDA, MonthlyBasic, MonthlyDA, MonthlyHRA
    FROM mst.Designation
    WHERE CompanyID = @CompanyID AND DesignationID = @DesignationID;
END
GO
CREATE OR ALTER PROCEDURE mst.usp_DesignationPay_Save
    @DesignationID INT, @IsDailyWage BIT = NULL, @MinimumBasic DECIMAL(12,2) = NULL, @MinimumDA DECIMAL(12,2) = NULL, @MonthlyBasic DECIMAL(12,2) = NULL, @MonthlyDA DECIMAL(12,2) = NULL, @MonthlyHRA DECIMAL(12,2) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @CompanyID INT = TRY_CONVERT(INT, SESSION_CONTEXT(N'CompanyID'));
    IF @CompanyID IS NULL THROW 50002, N'No company in session.', 1;
    UPDATE mst.Designation
    SET IsDailyWage = @IsDailyWage, MinimumBasic = @MinimumBasic, MinimumDA = @MinimumDA, MonthlyBasic = @MonthlyBasic, MonthlyDA = @MonthlyDA, MonthlyHRA = @MonthlyHRA
    WHERE CompanyID = @CompanyID AND DesignationID = @DesignationID;
    IF @@ROWCOUNT = 0 THROW 51005, N'Record not found.', 1;
END
GO
CREATE OR ALTER PROCEDURE mst.usp_EmployeeExtra_Get
    @EmployeeID INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @CompanyID INT = TRY_CONVERT(INT, SESSION_CONTEXT(N'CompanyID'));
    IF @CompanyID IS NULL THROW 50002, N'No company in session.', 1;
    SELECT MotherName, EmergencyContact, EmploymentStartDate, EmploymentEndDate
    FROM mst.Employee
    WHERE CompanyID = @CompanyID AND EmployeeID = @EmployeeID;
END
GO
CREATE OR ALTER PROCEDURE mst.usp_EmployeeExtra_Save
    @EmployeeID INT, @MotherName NVARCHAR(120) = NULL, @EmergencyContact NVARCHAR(100) = NULL, @EmploymentStartDate DATE = NULL, @EmploymentEndDate DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @CompanyID INT = TRY_CONVERT(INT, SESSION_CONTEXT(N'CompanyID'));
    IF @CompanyID IS NULL THROW 50002, N'No company in session.', 1;
    UPDATE mst.Employee
    SET MotherName = @MotherName, EmergencyContact = @EmergencyContact, EmploymentStartDate = @EmploymentStartDate, EmploymentEndDate = @EmploymentEndDate
    WHERE CompanyID = @CompanyID AND EmployeeID = @EmployeeID;
    IF @@ROWCOUNT = 0 THROW 51005, N'Record not found.', 1;
END
GO
CREATE OR ALTER PROCEDURE mst.usp_EmployeeDates_Get
    @EmployeeID INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @CompanyID INT = TRY_CONVERT(INT, SESSION_CONTEXT(N'CompanyID'));
    IF @CompanyID IS NULL THROW 50002, N'No company in session.', 1;
    SELECT EsiJoinDate, LwfJoinDate, LabourID
    FROM mst.EmployeeStatutory
    WHERE CompanyID = @CompanyID AND EmployeeID = @EmployeeID;
END
GO
CREATE OR ALTER PROCEDURE mst.usp_EmployeeDates_Save
    @EmployeeID INT, @EsiJoinDate DATE = NULL, @LwfJoinDate DATE = NULL, @LabourID NVARCHAR(30) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @CompanyID INT = TRY_CONVERT(INT, SESSION_CONTEXT(N'CompanyID'));
    IF @CompanyID IS NULL THROW 50002, N'No company in session.', 1;
    UPDATE mst.EmployeeStatutory
    SET EsiJoinDate = @EsiJoinDate, LwfJoinDate = @LwfJoinDate, LabourID = @LabourID
    WHERE CompanyID = @CompanyID AND EmployeeID = @EmployeeID;
    IF @@ROWCOUNT = 0 THROW 51005, N'Record not found.', 1;
END
GO
CREATE OR ALTER PROCEDURE mst.usp_CompanyBank_List
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @CompanyID INT = TRY_CONVERT(INT, SESSION_CONTEXT(N'CompanyID'));
    IF @CompanyID IS NULL THROW 50002, N'No company in session.', 1;
    SELECT BankAccountID, BankName, Ifsc, AccountEnc, AccountLast4, IdKeyVersion, BranchAddress
    FROM mst.CompanyBankAccount
    WHERE CompanyID = @CompanyID;
END
GO
CREATE OR ALTER PROCEDURE mst.usp_CompanyBank_Add
    @BankName NVARCHAR(100), @Ifsc CHAR(11), @AccountEnc VARBINARY(256), @AccountLast4 CHAR(4), @IdKeyVersion INT, @BranchAddress NVARCHAR(300)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @CompanyID INT = TRY_CONVERT(INT, SESSION_CONTEXT(N'CompanyID'));
    IF @CompanyID IS NULL THROW 50002, N'No company in session.', 1;
    INSERT mst.CompanyBankAccount (CompanyID, BankName, Ifsc, AccountEnc, AccountLast4, IdKeyVersion, BranchAddress)
    VALUES (@CompanyID, @BankName, @Ifsc, @AccountEnc, @AccountLast4, @IdKeyVersion, @BranchAddress);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS BankAccountID;
END
GO
CREATE OR ALTER PROCEDURE mst.usp_CompanyBank_Delete
    @BankAccountID INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @CompanyID INT = TRY_CONVERT(INT, SESSION_CONTEXT(N'CompanyID'));
    IF @CompanyID IS NULL THROW 50002, N'No company in session.', 1;
    DELETE mst.CompanyBankAccount WHERE BankAccountID = @BankAccountID AND CompanyID = @CompanyID;
END
GO
CREATE OR ALTER PROCEDURE mst.usp_DesignationPayItem_List
    @DesignationID INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @CompanyID INT = TRY_CONVERT(INT, SESSION_CONTEXT(N'CompanyID'));
    IF @CompanyID IS NULL THROW 50002, N'No company in session.', 1;
    SELECT PayItemID, Kind, ItemName, Amount
    FROM mst.DesignationPayItem
    WHERE CompanyID = @CompanyID AND DesignationID = @DesignationID;
END
GO
CREATE OR ALTER PROCEDURE mst.usp_DesignationPayItem_Add
    @DesignationID INT, @Kind TINYINT, @ItemName NVARCHAR(100), @Amount DECIMAL(12,2)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @CompanyID INT = TRY_CONVERT(INT, SESSION_CONTEXT(N'CompanyID'));
    IF @CompanyID IS NULL THROW 50002, N'No company in session.', 1;
    IF NOT EXISTS (SELECT 1 FROM mst.Designation WHERE DesignationID = @DesignationID AND CompanyID = @CompanyID) THROW 51005, N'Designation not found.', 1;
    INSERT mst.DesignationPayItem (CompanyID, DesignationID, Kind, ItemName, Amount)
    VALUES (@CompanyID, @DesignationID, @Kind, @ItemName, @Amount);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS PayItemID;
END
GO
CREATE OR ALTER PROCEDURE mst.usp_DesignationPayItem_Delete
    @PayItemID INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @CompanyID INT = TRY_CONVERT(INT, SESSION_CONTEXT(N'CompanyID'));
    IF @CompanyID IS NULL THROW 50002, N'No company in session.', 1;
    DELETE mst.DesignationPayItem WHERE PayItemID = @PayItemID AND CompanyID = @CompanyID;
END
GO
CREATE OR ALTER PROCEDURE mst.usp_EmployeeExperience_List
    @EmployeeID INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @CompanyID INT = TRY_CONVERT(INT, SESSION_CONTEXT(N'CompanyID'));
    IF @CompanyID IS NULL THROW 50002, N'No company in session.', 1;
    SELECT ExperienceID, DesignationHeld, FromDate, ToDate, Remarks
    FROM mst.EmployeeExperience
    WHERE CompanyID = @CompanyID AND EmployeeID = @EmployeeID;
END
GO
CREATE OR ALTER PROCEDURE mst.usp_EmployeeExperience_Add
    @EmployeeID INT, @DesignationHeld NVARCHAR(100), @FromDate DATE, @ToDate DATE, @Remarks NVARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @CompanyID INT = TRY_CONVERT(INT, SESSION_CONTEXT(N'CompanyID'));
    IF @CompanyID IS NULL THROW 50002, N'No company in session.', 1;
    INSERT mst.EmployeeExperience (CompanyID, EmployeeID, DesignationHeld, FromDate, ToDate, Remarks)
    VALUES (@CompanyID, @EmployeeID, @DesignationHeld, @FromDate, @ToDate, @Remarks);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS ExperienceID;
END
GO
CREATE OR ALTER PROCEDURE mst.usp_EmployeeExperience_Delete
    @ExperienceID INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @CompanyID INT = TRY_CONVERT(INT, SESSION_CONTEXT(N'CompanyID'));
    IF @CompanyID IS NULL THROW 50002, N'No company in session.', 1;
    DELETE mst.EmployeeExperience WHERE ExperienceID = @ExperienceID AND CompanyID = @CompanyID;
END
GO
CREATE OR ALTER PROCEDURE mst.usp_CompanyRegistration_List
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @CompanyID INT = TRY_CONVERT(INT, SESSION_CONTEXT(N'CompanyID'));
    IF @CompanyID IS NULL THROW 50002, N'No company in session.', 1;
    SELECT RegistrationTypeID, RegistrationNo, ValidFrom, ValidTo, ProofFile, ProofName
    FROM mst.CompanyRegistration
    WHERE CompanyID = @CompanyID;
END
GO
CREATE OR ALTER PROCEDURE mst.usp_CompanyRegistration_Save
    @RegistrationTypeID TINYINT, @RegistrationNo NVARCHAR(50), @ValidFrom DATE = NULL, @ValidTo DATE = NULL,
    @ProofFile VARBINARY(MAX) = NULL, @ProofName NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @CompanyID INT = TRY_CONVERT(INT, SESSION_CONTEXT(N'CompanyID'));
    IF @CompanyID IS NULL THROW 50002, N'No company in session.', 1;
    /* An empty number removes the registration. A missing proof keeps the stored one. */
    IF ISNULL(@RegistrationNo, N'') = N''
        DELETE mst.CompanyRegistration WHERE CompanyID = @CompanyID AND RegistrationTypeID = @RegistrationTypeID;
    ELSE
    BEGIN
        UPDATE mst.CompanyRegistration
        SET RegistrationNo = @RegistrationNo, ValidFrom = @ValidFrom, ValidTo = @ValidTo,
            ProofFile = ISNULL(@ProofFile, ProofFile), ProofName = ISNULL(@ProofName, ProofName)
        WHERE CompanyID = @CompanyID AND RegistrationTypeID = @RegistrationTypeID;
        IF @@ROWCOUNT = 0
            INSERT mst.CompanyRegistration (CompanyID, RegistrationTypeID, RegistrationNo, ValidFrom, ValidTo, ProofFile, ProofName)
            VALUES (@CompanyID, @RegistrationTypeID, @RegistrationNo, @ValidFrom, @ValidTo, @ProofFile, @ProofName);
    END
END
GO
