/* 0035_sec_associate_create_company_details.sql
   An Associate creates a company with its employer details in one step, from the running app (no setup tool needed after sale).
   sec.usp_Associate_CreateCompanyWithProfile: the same checks as sec.usp_Associate_CreateCompany (0019: only an active Associate, a name, the
   company cap of the plan or licence override), then the company, the link to the Associate and its mst.CompanyProfile row in one transaction.
   Details are all optional except the name; the app checks formats, the table keeps its own CHECKs. Errors: 50030, 50031, 50034 (as 0019).
   Idempotent (CREATE OR ALTER). Never edit after merge. The old one-parameter procedure stays for the setup tool and old callers. */
SET XACT_ABORT ON;
GO
CREATE OR ALTER PROCEDURE sec.usp_Associate_CreateCompanyWithProfile
    @CompanyName NVARCHAR(200), @LegalName NVARCHAR(200) = NULL,
    @AddressLine1 NVARCHAR(150) = NULL, @AddressLine2 NVARCHAR(150) = NULL, @City NVARCHAR(100) = NULL,
    @StateID TINYINT = NULL, @Pincode CHAR(6) = NULL, @Pan CHAR(10) = NULL, @Tan CHAR(10) = NULL, @Gstin CHAR(15) = NULL,
    @EpfEstablishmentCode NVARCHAR(30) = NULL, @EsiEmployerCode CHAR(17) = NULL, @PtRegistrationNo NVARCHAR(30) = NULL,
    @EmployeeCodePrefix NVARCHAR(10) = N'EMP'
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    DECLARE @UserID INT = TRY_CONVERT(INT, SESSION_CONTEXT(N'UserID'));
    IF @UserID IS NULL OR NOT EXISTS (SELECT 1 FROM sec.[User] WHERE UserID = @UserID AND RoleID = 3 AND IsActive = 1)
        THROW 50030, N'Only an Associate can create a company here.', 1;
    DECLARE @Name NVARCHAR(200) = LTRIM(RTRIM(@CompanyName));
    IF @Name IS NULL OR LEN(@Name) = 0
        THROW 50031, N'A company needs a name.', 1;
    DECLARE @Legal NVARCHAR(200) = COALESCE(NULLIF(LTRIM(RTRIM(@LegalName)), N''), @Name);
    DECLARE @Prefix NVARCHAR(10) = UPPER(COALESCE(NULLIF(LTRIM(RTRIM(@EmployeeCodePrefix)), N''), N'EMP'));
    DECLARE @CompanyID INT;
    BEGIN TRAN;
        DECLARE @Plan TINYINT;
        DECLARE @Override SMALLINT;
        SELECT @Plan = COALESCE(AssociatePlanTierID, 1), @Override = MaxCompaniesOverride
        FROM sec.[User] WITH (UPDLOCK, HOLDLOCK) WHERE UserID = @UserID;
        DECLARE @Max INT = COALESCE(@Override, (SELECT MaxCompanies FROM cfg.PlanQuota WHERE PlanTierID = @Plan));
        DECLARE @Held INT = (SELECT COUNT(*) FROM sec.UserCompany uc JOIN mst.Company c ON c.CompanyID = uc.CompanyID
                             WHERE uc.UserID = @UserID AND c.IsActive = 1);
        IF @Max IS NULL OR @Held >= @Max
        BEGIN
            DECLARE @Msg NVARCHAR(200) = CONCAT(N'Your licence or plan allows ', COALESCE(@Max, 0), N' companies and you work on ', @Held,
                                                N'. Ask the Developer to raise your plan or issue a new licence.');
            THROW 50034, @Msg, 1;
        END
        INSERT mst.Company (CompanyName, PlanTierID) VALUES (@Name, 1);
        SET @CompanyID = CAST(SCOPE_IDENTITY() AS INT);
        INSERT sec.UserCompany (UserID, CompanyID) VALUES (@UserID, @CompanyID);
        INSERT mst.CompanyProfile (CompanyID, LegalName, AddressLine1, AddressLine2, City, StateID, Pincode, Pan, Tan, Gstin,
                                   EpfEstablishmentCode, EsiEmployerCode, PtRegistrationNo, EmployeeCodePrefix)
        VALUES (@CompanyID, @Legal, NULLIF(LTRIM(RTRIM(@AddressLine1)), N''), NULLIF(LTRIM(RTRIM(@AddressLine2)), N''),
                NULLIF(LTRIM(RTRIM(@City)), N''), @StateID, NULLIF(@Pincode, ''), NULLIF(@Pan, ''), NULLIF(@Tan, ''), NULLIF(@Gstin, ''),
                NULLIF(LTRIM(RTRIM(@EpfEstablishmentCode)), N''), NULLIF(@EsiEmployerCode, ''), NULLIF(LTRIM(RTRIM(@PtRegistrationNo)), N''), @Prefix);
    COMMIT;
    SELECT @CompanyID;
END
GO
