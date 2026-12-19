/* 0037_mst_company_basic_procs.sql
   Master > Company > Basic and Statutory: read and save the open company's name and employer details in one call.
   mst.usp_CompanyBasic_Get: the company name and the mst.CompanyProfile row (a company made with the setup tool may have no profile yet: the legal name
   then shows the company name and the rest is empty). mst.usp_CompanyBasic_Save: updates the name and upserts the profile, one transaction.
   Both read the company from SESSION_CONTEXT, never from a parameter. A closed company cannot be changed (50066, see 0036).
   Errors: 50002 no company in session (as 0107), 50065 a company needs a name, 50066 the company is closed. Idempotent. Never edit after merge. */
SET XACT_ABORT ON;
GO
CREATE OR ALTER PROCEDURE mst.usp_CompanyBasic_Get
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @CompanyID INT = TRY_CONVERT(INT, SESSION_CONTEXT(N'CompanyID'));
    IF @CompanyID IS NULL THROW 50002, N'No company in session.', 1;
    SELECT c.CompanyName, COALESCE(p.LegalName, c.CompanyName) AS LegalName, p.AddressLine1, p.AddressLine2, p.City, p.StateID, p.Pincode,
           p.Pan, p.Tan, p.Gstin, p.EpfEstablishmentCode, p.EsiEmployerCode, p.PtRegistrationNo, COALESCE(p.EmployeeCodePrefix, N'EMP') AS EmployeeCodePrefix
    FROM mst.Company c
    LEFT JOIN mst.CompanyProfile p ON p.CompanyID = c.CompanyID
    WHERE c.CompanyID = @CompanyID;
END
GO
CREATE OR ALTER PROCEDURE mst.usp_CompanyBasic_Save
    @CompanyName NVARCHAR(200), @LegalName NVARCHAR(200),
    @AddressLine1 NVARCHAR(150) = NULL, @AddressLine2 NVARCHAR(150) = NULL, @City NVARCHAR(100) = NULL,
    @StateID TINYINT = NULL, @Pincode CHAR(6) = NULL, @Pan CHAR(10) = NULL, @Tan CHAR(10) = NULL, @Gstin CHAR(15) = NULL,
    @EpfEstablishmentCode NVARCHAR(30) = NULL, @EsiEmployerCode CHAR(17) = NULL, @PtRegistrationNo NVARCHAR(30) = NULL,
    @EmployeeCodePrefix NVARCHAR(10) = N'EMP'
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    DECLARE @CompanyID INT = TRY_CONVERT(INT, SESSION_CONTEXT(N'CompanyID'));
    IF @CompanyID IS NULL THROW 50002, N'No company in session.', 1;
    DECLARE @Name NVARCHAR(200) = LTRIM(RTRIM(@CompanyName));
    IF @Name IS NULL OR LEN(@Name) = 0 THROW 50065, N'A company needs a name.', 1;
    IF NOT EXISTS (SELECT 1 FROM mst.Company WHERE CompanyID = @CompanyID AND IsActive = 1)
        THROW 50066, N'This company is closed and cannot be changed.', 1;
    DECLARE @Legal NVARCHAR(200) = COALESCE(NULLIF(LTRIM(RTRIM(@LegalName)), N''), @Name);
    DECLARE @Prefix NVARCHAR(10) = UPPER(COALESCE(NULLIF(LTRIM(RTRIM(@EmployeeCodePrefix)), N''), N'EMP'));
    BEGIN TRAN;
        UPDATE mst.Company SET CompanyName = @Name WHERE CompanyID = @CompanyID;
        UPDATE mst.CompanyProfile
        SET LegalName = @Legal, AddressLine1 = NULLIF(LTRIM(RTRIM(@AddressLine1)), N''), AddressLine2 = NULLIF(LTRIM(RTRIM(@AddressLine2)), N''),
            City = NULLIF(LTRIM(RTRIM(@City)), N''), StateID = @StateID, Pincode = NULLIF(@Pincode, ''), Pan = NULLIF(@Pan, ''), Tan = NULLIF(@Tan, ''),
            Gstin = NULLIF(@Gstin, ''), EpfEstablishmentCode = NULLIF(LTRIM(RTRIM(@EpfEstablishmentCode)), N''), EsiEmployerCode = NULLIF(@EsiEmployerCode, ''),
            PtRegistrationNo = NULLIF(LTRIM(RTRIM(@PtRegistrationNo)), N''), EmployeeCodePrefix = @Prefix, UpdatedUtc = SYSUTCDATETIME()
        WHERE CompanyID = @CompanyID;
        IF @@ROWCOUNT = 0
            INSERT mst.CompanyProfile (CompanyID, LegalName, AddressLine1, AddressLine2, City, StateID, Pincode, Pan, Tan, Gstin,
                                       EpfEstablishmentCode, EsiEmployerCode, PtRegistrationNo, EmployeeCodePrefix)
            VALUES (@CompanyID, @Legal, NULLIF(LTRIM(RTRIM(@AddressLine1)), N''), NULLIF(LTRIM(RTRIM(@AddressLine2)), N''), NULLIF(LTRIM(RTRIM(@City)), N''),
                    @StateID, NULLIF(@Pincode, ''), NULLIF(@Pan, ''), NULLIF(@Tan, ''), NULLIF(@Gstin, ''), NULLIF(LTRIM(RTRIM(@EpfEstablishmentCode)), N''),
                    NULLIF(@EsiEmployerCode, ''), NULLIF(LTRIM(RTRIM(@PtRegistrationNo)), N''), @Prefix);
    COMMIT;
END
GO
