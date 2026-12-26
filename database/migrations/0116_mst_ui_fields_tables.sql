/* 0116_mst_ui_fields_tables.sql
   Fields of the new Company, Branch, Designation and Employee forms that had nowhere to be stored. All new columns are NULL.
   Idempotent. Never edit after merge. Tenant policy is in 0117, procedures in 0118. Company bank account numbers are encrypted in the application.
   RegistrationTypeID 1 Shop Act, 2 Labour, 3 PSARA, 4 Factory (GSTIN, EPF, ESI and PT stay in mst.CompanyProfile). PayItem Kind 1 Allowance, 2 Deduction. */
SET XACT_ABORT ON;
GO
IF COL_LENGTH(N'mst.CompanyProfile', N'Tagline') IS NULL ALTER TABLE mst.CompanyProfile ADD Tagline NVARCHAR(200) NULL;
IF COL_LENGTH(N'mst.CompanyProfile', N'Cin') IS NULL ALTER TABLE mst.CompanyProfile ADD Cin CHAR(21) NULL;
IF COL_LENGTH(N'mst.CompanyProfile', N'StartDate') IS NULL ALTER TABLE mst.CompanyProfile ADD StartDate DATE NULL;
IF COL_LENGTH(N'mst.CompanyProfile', N'Logo') IS NULL ALTER TABLE mst.CompanyProfile ADD Logo VARBINARY(MAX) NULL;
IF COL_LENGTH(N'mst.CompanyProfile', N'Initials') IS NULL ALTER TABLE mst.CompanyProfile ADD Initials NVARCHAR(10) NULL;
IF COL_LENGTH(N'mst.CompanyProfile', N'FinancialYearStartMonth') IS NULL ALTER TABLE mst.CompanyProfile ADD FinancialYearStartMonth TINYINT NULL;
IF COL_LENGTH(N'mst.CompanyProfile', N'Website') IS NULL ALTER TABLE mst.CompanyProfile ADD Website NVARCHAR(200) NULL;
IF COL_LENGTH(N'mst.CompanyProfile', N'Email') IS NULL ALTER TABLE mst.CompanyProfile ADD Email NVARCHAR(200) NULL;
IF COL_LENGTH(N'mst.CompanyProfile', N'AlternateEmail') IS NULL ALTER TABLE mst.CompanyProfile ADD AlternateEmail NVARCHAR(200) NULL;
IF COL_LENGTH(N'mst.CompanyProfile', N'Mobile') IS NULL ALTER TABLE mst.CompanyProfile ADD Mobile NVARCHAR(15) NULL;
IF COL_LENGTH(N'mst.CompanyProfile', N'AlternateMobile') IS NULL ALTER TABLE mst.CompanyProfile ADD AlternateMobile NVARCHAR(15) NULL;
IF COL_LENGTH(N'mst.CompanyProfile', N'Phone') IS NULL ALTER TABLE mst.CompanyProfile ADD Phone NVARCHAR(20) NULL;
GO
IF COL_LENGTH(N'mst.Factory', N'Email') IS NULL ALTER TABLE mst.Factory ADD Email NVARCHAR(200) NULL;
IF COL_LENGTH(N'mst.Factory', N'Mobile') IS NULL ALTER TABLE mst.Factory ADD Mobile NVARCHAR(15) NULL;
GO
IF COL_LENGTH(N'mst.Designation', N'IsDailyWage') IS NULL ALTER TABLE mst.Designation ADD IsDailyWage BIT NULL;
IF COL_LENGTH(N'mst.Designation', N'MinimumBasic') IS NULL ALTER TABLE mst.Designation ADD MinimumBasic DECIMAL(12,2) NULL;
IF COL_LENGTH(N'mst.Designation', N'MinimumDA') IS NULL ALTER TABLE mst.Designation ADD MinimumDA DECIMAL(12,2) NULL;
IF COL_LENGTH(N'mst.Designation', N'MonthlyBasic') IS NULL ALTER TABLE mst.Designation ADD MonthlyBasic DECIMAL(12,2) NULL;
IF COL_LENGTH(N'mst.Designation', N'MonthlyDA') IS NULL ALTER TABLE mst.Designation ADD MonthlyDA DECIMAL(12,2) NULL;
IF COL_LENGTH(N'mst.Designation', N'MonthlyHRA') IS NULL ALTER TABLE mst.Designation ADD MonthlyHRA DECIMAL(12,2) NULL;
GO
IF COL_LENGTH(N'mst.Employee', N'MotherName') IS NULL ALTER TABLE mst.Employee ADD MotherName NVARCHAR(120) NULL;
IF COL_LENGTH(N'mst.Employee', N'EmergencyContact') IS NULL ALTER TABLE mst.Employee ADD EmergencyContact NVARCHAR(100) NULL;
IF COL_LENGTH(N'mst.Employee', N'EmploymentStartDate') IS NULL ALTER TABLE mst.Employee ADD EmploymentStartDate DATE NULL;
IF COL_LENGTH(N'mst.Employee', N'EmploymentEndDate') IS NULL ALTER TABLE mst.Employee ADD EmploymentEndDate DATE NULL;
GO
IF COL_LENGTH(N'mst.EmployeeStatutory', N'EsiJoinDate') IS NULL ALTER TABLE mst.EmployeeStatutory ADD EsiJoinDate DATE NULL;
IF COL_LENGTH(N'mst.EmployeeStatutory', N'LwfJoinDate') IS NULL ALTER TABLE mst.EmployeeStatutory ADD LwfJoinDate DATE NULL;
IF COL_LENGTH(N'mst.EmployeeStatutory', N'LabourID') IS NULL ALTER TABLE mst.EmployeeStatutory ADD LabourID NVARCHAR(30) NULL;
GO
IF OBJECT_ID(N'mst.CompanyRegistration', N'U') IS NULL
BEGIN
    CREATE TABLE mst.CompanyRegistration
    (
        CompanyID          INT           NOT NULL CONSTRAINT FK_CompanyRegistration_Company REFERENCES mst.Company (CompanyID),
        RegistrationTypeID TINYINT       NOT NULL CONSTRAINT CK_CompanyRegistration_Type CHECK (RegistrationTypeID BETWEEN 1 AND 4),
        RegistrationNo     NVARCHAR(50)  NOT NULL,
        ValidFrom          DATE          NULL,
        ValidTo            DATE          NULL,
        ProofFile          VARBINARY(MAX) NULL,
        ProofName          NVARCHAR(200) NULL,
        CONSTRAINT PK_CompanyRegistration PRIMARY KEY (CompanyID, RegistrationTypeID),
        CONSTRAINT CK_CompanyRegistration_Dates CHECK (ValidTo >= ValidFrom)
    );
END
GO
IF OBJECT_ID(N'mst.CompanyBankAccount', N'U') IS NULL
BEGIN
    CREATE TABLE mst.CompanyBankAccount
    (
        BankAccountID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CompanyBankAccount PRIMARY KEY,
        CompanyID     INT            NOT NULL CONSTRAINT FK_CompanyBankAccount_Company REFERENCES mst.Company (CompanyID),
        BankName      NVARCHAR(100)  NOT NULL,
        Ifsc          CHAR(11)       NOT NULL,
        AccountEnc    VARBINARY(256) NOT NULL,
        AccountLast4  CHAR(4)        NOT NULL,
        IdKeyVersion  INT            NOT NULL,
        BranchAddress NVARCHAR(300)  NULL
    );
END
GO
IF OBJECT_ID(N'mst.DesignationPayItem', N'U') IS NULL
BEGIN
    CREATE TABLE mst.DesignationPayItem
    (
        PayItemID     INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_DesignationPayItem PRIMARY KEY,
        CompanyID     INT           NOT NULL CONSTRAINT FK_DesignationPayItem_Company REFERENCES mst.Company (CompanyID),
        DesignationID INT           NOT NULL CONSTRAINT FK_DesignationPayItem_Designation REFERENCES mst.Designation (DesignationID) ON DELETE CASCADE,
        Kind          TINYINT       NOT NULL CONSTRAINT CK_DesignationPayItem_Kind CHECK (Kind IN (1, 2)),
        ItemName      NVARCHAR(100) NOT NULL,
        Amount        DECIMAL(12,2) NOT NULL CONSTRAINT CK_DesignationPayItem_Amount CHECK (Amount >= 0),
        CONSTRAINT UQ_DesignationPayItem UNIQUE (CompanyID, DesignationID, Kind, ItemName)
    );
END
GO
IF OBJECT_ID(N'mst.EmployeeExperience', N'U') IS NULL
BEGIN
    CREATE TABLE mst.EmployeeExperience
    (
        ExperienceID    INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_EmployeeExperience PRIMARY KEY,
        CompanyID       INT           NOT NULL,
        EmployeeID      INT           NOT NULL,
        DesignationHeld NVARCHAR(100) NOT NULL,
        FromDate        DATE          NOT NULL,
        ToDate          DATE          NOT NULL,
        Remarks         NVARCHAR(500) NULL,
        CONSTRAINT CK_EmployeeExperience_Dates CHECK (ToDate >= FromDate),
        CONSTRAINT FK_EmployeeExperience_Employee FOREIGN KEY (CompanyID, EmployeeID) REFERENCES mst.Employee (CompanyID, EmployeeID) ON DELETE CASCADE
    );
END
GO
