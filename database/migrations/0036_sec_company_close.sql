/* 0036_sec_company_close.sql
   An Associate shuts a company for good. The company stays in the database with all its history (statutory records must be kept) but nobody
   can open it, sign in to it or reopen it. mst.Company.IsActive = 0 already stops the company picker, Select Company, the plan lookup at
   login and Owner creation (0003, 0015); this adds who and when, the procedure, and a trigger that refuses any later reopening.
   Errors: 50030 not an Associate, 50057 not your company or already closed, 50058 open the company first (the payroll check needs its session),
   50059 payroll runs not paid yet, 50063 a closed company cannot be opened again, 50064 reason of 5 to 200 characters.
   Idempotent. Never edit after merge. The pay.PayrollRun check is resolved when the procedure runs, so this file works on an empty database in order. */
SET XACT_ABORT ON;
GO
IF COL_LENGTH(N'mst.Company', N'ClosedUtc') IS NULL
    ALTER TABLE mst.Company ADD ClosedUtc DATETIME2(0) NULL, ClosedByUserID INT NULL, CloseReason NVARCHAR(200) NULL;
GO
CREATE OR ALTER TRIGGER mst.trg_Company_NoReopen ON mst.Company AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM inserted i JOIN deleted d ON d.CompanyID = i.CompanyID WHERE d.IsActive = 0 AND i.IsActive = 1)
        THROW 50063, N'A closed company cannot be opened again.', 1;
END
GO
CREATE OR ALTER PROCEDURE sec.usp_Associate_CloseCompany @CompanyID INT, @Reason NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    DECLARE @UserID INT = TRY_CONVERT(INT, SESSION_CONTEXT(N'UserID'));
    IF @UserID IS NULL OR NOT EXISTS (SELECT 1 FROM sec.[User] WHERE UserID = @UserID AND RoleID = 3 AND IsActive = 1)
        THROW 50030, N'Only an Associate can close a company.', 1;
    IF NOT EXISTS (SELECT 1 FROM sec.UserCompany uc JOIN mst.Company c ON c.CompanyID = uc.CompanyID
                   WHERE uc.UserID = @UserID AND uc.CompanyID = @CompanyID AND c.IsActive = 1)
        THROW 50057, N'You do not work on this company, or it is already closed.', 1;
    IF TRY_CONVERT(INT, SESSION_CONTEXT(N'CompanyID')) IS NULL OR TRY_CONVERT(INT, SESSION_CONTEXT(N'CompanyID')) <> @CompanyID
        THROW 50058, N'Open the company first, then close it.', 1;
    DECLARE @Why NVARCHAR(200) = LTRIM(RTRIM(@Reason));
    IF @Why IS NULL OR LEN(@Why) < 5
        THROW 50064, N'Enter the reason for closing, at least 5 characters.', 1;
    DECLARE @Open INT = (SELECT COUNT(*) FROM pay.PayrollRun WHERE CompanyID = @CompanyID AND StatusID BETWEEN 2 AND 5);
    IF @Open > 0
    BEGIN
        DECLARE @Msg NVARCHAR(200) = CONCAT(@Open, N' payroll run(s) are not paid yet. Mark them paid, or reopen and delete them, before closing the company.');
        THROW 50059, @Msg, 1;
    END
    UPDATE mst.Company SET IsActive = 0, ClosedUtc = SYSUTCDATETIME(), ClosedByUserID = @UserID, CloseReason = @Why
    WHERE CompanyID = @CompanyID AND IsActive = 1;
END
GO
