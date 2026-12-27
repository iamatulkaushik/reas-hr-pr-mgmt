/* 0357_pay_exit_with_separation.sql
   Brave, CR 0035 (Sigma 2026-12-26): Disable / Retire must save the separation record, and Full and Final must open by employee. Idempotent (CREATE OR ALTER). Never edit after merge. Needs 0105, 0108 and 0109.
   pay.usp_Exit_Record records the exit (as mst.usp_Employee_Exit) and the separation (mst.EmployeeSeparation) in ONE transaction and returns the SeparationID. The pay lane writes the separation, as usp_Fnf_Save already writes its status.
     - Status 3 Left takes ReasonID 1 Resignation, 4 Disablement, 5 Termination, 7 Contract end or 8 Retrenchment; 4 Retired takes 2; 5 Deceased takes 3; 6 Absconded takes 6 (reasons are listed in 0105).
     - LastWorkingDay is the exit date. An open separation of the employee (settlement not approved or paid) is updated; otherwise a new one is added with settlement status 1.
     - The acting user comes from SESSION_CONTEXT(N'UserID'), as in ADR 0014.
   pay.usp_Fnf_SeparationForEmployee returns the employee's latest separation (SeparationID, FnFStatusID, LastWorkingDay), or no row. */
SET XACT_ABORT ON;
GO
DROP PROCEDURE IF EXISTS mst.usp_EmployeeSeparation_Save; /* no caller, removed 2026-12-27 */
GO
CREATE OR ALTER PROCEDURE pay.usp_Exit_Record
    @EmployeeID INT, @ExitDate DATE, @StatusID TINYINT, @ReasonID TINYINT, @NoticePeriodDays SMALLINT = 30, @NoticeServedDays SMALLINT = 0
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    DECLARE @CompanyID INT = TRY_CONVERT(INT, SESSION_CONTEXT(N'CompanyID'));
    IF @CompanyID IS NULL THROW 50002, N'No company in session.', 1;
    DECLARE @UserID INT = TRY_CONVERT(INT, SESSION_CONTEXT(N'UserID'));
    IF @StatusID NOT IN (3, 4, 5, 6) THROW 51007, N'Exit status must be Left, Retired, Deceased or Absconded.', 1;
    IF NOT ((@StatusID = 3 AND @ReasonID IN (1, 4, 5, 7, 8)) OR (@StatusID = 4 AND @ReasonID = 2) OR (@StatusID = 5 AND @ReasonID = 3) OR (@StatusID = 6 AND @ReasonID = 6))
        THROW 51007, N'The reason for leaving does not fit the exit status.', 1;
    IF @NoticePeriodDays < 0 OR @NoticeServedDays < 0 THROW 51006, N'Notice days cannot be negative.', 1;
    BEGIN TRANSACTION;
    UPDATE mst.Employee
    SET ExitDate = @ExitDate, StatusID = @StatusID, IsActive = 0, UpdatedUtc = SYSUTCDATETIME(), UpdatedByUserID = @UserID
    WHERE EmployeeID = @EmployeeID AND CompanyID = @CompanyID;
    IF @@ROWCOUNT = 0 THROW 51002, N'Employee not found.', 1;
    DECLARE @SeparationID INT;
    SELECT TOP (1) @SeparationID = SeparationID
    FROM mst.EmployeeSeparation WITH (UPDLOCK)
    WHERE CompanyID = @CompanyID AND EmployeeID = @EmployeeID AND FnFStatusID < 3
    ORDER BY SeparationID DESC;
    IF @SeparationID IS NULL
    BEGIN
        INSERT mst.EmployeeSeparation (CompanyID, EmployeeID, ReasonID, NoticeDate, LastWorkingDay, NoticePeriodDays, NoticeServedDays, FnFStatusID, ExitInterviewDone, CreatedByUserID)
        VALUES (@CompanyID, @EmployeeID, @ReasonID, NULL, @ExitDate, @NoticePeriodDays, @NoticeServedDays, 1, 0, @UserID);
        SET @SeparationID = CAST(SCOPE_IDENTITY() AS INT);
    END
    ELSE
        UPDATE mst.EmployeeSeparation
        SET ReasonID = @ReasonID, LastWorkingDay = @ExitDate, NoticePeriodDays = @NoticePeriodDays, NoticeServedDays = @NoticeServedDays
        WHERE SeparationID = @SeparationID AND CompanyID = @CompanyID;
    COMMIT TRANSACTION;
    SELECT @SeparationID AS SeparationID;
END
GO
CREATE OR ALTER PROCEDURE pay.usp_Fnf_SeparationForEmployee
    @EmployeeID INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @CompanyID INT = TRY_CONVERT(INT, SESSION_CONTEXT(N'CompanyID'));
    IF @CompanyID IS NULL THROW 50002, N'No company in session.', 1;
    SELECT TOP (1) SeparationID, FnFStatusID, LastWorkingDay
    FROM mst.EmployeeSeparation
    WHERE CompanyID = @CompanyID AND EmployeeID = @EmployeeID
    ORDER BY SeparationID DESC;
END
GO
