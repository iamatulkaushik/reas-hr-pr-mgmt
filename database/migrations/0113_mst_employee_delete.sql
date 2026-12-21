/* 0113_mst_employee_delete.sql
   Phase 3b step 4 (docs/phase3b-plan-sigma.md section 5). Number 0113 chosen by Brave after Sigma's 0111 and 0112; Sigma to confirm. Idempotent (CREATE OR ALTER). Never edit after merge.
   Needs 0105, 0111, 0203, 0204, 0210, 0300, 0303, 0306, 0312, 0317, 0320, 0327, 0500, 0600, 0603 and 0608 (every table that refers to an employee).
   mst.usp_Employee_DeleteBlockers lists what refers to the employee as a kind and a count, never a value. mst.usp_Employee_Delete removes an employee that has no history, with the family, nominees, bank,
   ids and statutory flags, address, documents and education, in one transaction. Employee codes are not reused (mst.EmployeeCodeSeq is not touched). The Delete permission is checked by the service. */
SET XACT_ABORT ON;
GO
CREATE OR ALTER PROCEDURE mst.usp_Employee_DeleteBlockers
    @EmployeeID INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @CompanyID INT = TRY_CONVERT(INT, SESSION_CONTEXT(N'CompanyID'));
    IF @CompanyID IS NULL THROW 50002, N'No company in session.', 1;
    SELECT Kind, Cnt
    FROM (
        SELECT N'daily attendance' AS Kind, (SELECT COUNT(*) FROM att.AttendanceDaily WHERE CompanyID = @CompanyID AND EmployeeID = @EmployeeID) AS Cnt
        UNION ALL SELECT N'monthly attendance', (SELECT COUNT(*) FROM att.AttendanceMonthly WHERE CompanyID = @CompanyID AND EmployeeID = @EmployeeID)
        UNION ALL SELECT N'punches', (SELECT COUNT(*) FROM att.Punch WHERE CompanyID = @CompanyID AND EmployeeID = @EmployeeID)
        UNION ALL SELECT N'roster shifts', (SELECT COUNT(*) FROM att.EmployeeShift WHERE CompanyID = @CompanyID AND EmployeeID = @EmployeeID)
        UNION ALL SELECT N'cards', (SELECT COUNT(*) FROM att.RfidCard WHERE CompanyID = @CompanyID AND EmployeeID = @EmployeeID)
        UNION ALL SELECT N'salary', (SELECT COUNT(*) FROM pay.EmployeeSalary WHERE CompanyID = @CompanyID AND EmployeeID = @EmployeeID)
        UNION ALL SELECT N'payroll lines', (SELECT COUNT(*) FROM pay.PayrollRunLine WHERE CompanyID = @CompanyID AND EmployeeID = @EmployeeID)
        UNION ALL SELECT N'loans', (SELECT COUNT(*) FROM pay.Loan WHERE CompanyID = @CompanyID AND EmployeeID = @EmployeeID)
        UNION ALL SELECT N'tax declarations', (SELECT COUNT(*) FROM pay.TdsDeclaration WHERE CompanyID = @CompanyID AND EmployeeID = @EmployeeID)
        UNION ALL SELECT N'tax month lines', (SELECT COUNT(*) FROM pay.TdsMonthLine WHERE CompanyID = @CompanyID AND EmployeeID = @EmployeeID)
        UNION ALL SELECT N'leave ledger', (SELECT COUNT(*) FROM pay.LeaveLedger WHERE CompanyID = @CompanyID AND EmployeeID = @EmployeeID)
        UNION ALL SELECT N'settlements', (SELECT COUNT(*) FROM pay.FnfSettlement WHERE CompanyID = @CompanyID AND EmployeeID = @EmployeeID)
        UNION ALL SELECT N'arrears', (SELECT COUNT(*) FROM pay.ArrearsClaim WHERE CompanyID = @CompanyID AND EmployeeID = @EmployeeID)
        UNION ALL SELECT N'assets issued', (SELECT COUNT(*) FROM ast.AssetIssue WHERE CompanyID = @CompanyID AND EmployeeID = @EmployeeID)
        UNION ALL SELECT N'asset recoveries', (SELECT COUNT(*) FROM ast.AssetRecovery WHERE CompanyID = @CompanyID AND EmployeeID = @EmployeeID)
        UNION ALL SELECT N'expense claims', (SELECT COUNT(*) FROM ast.ExpenseClaim WHERE CompanyID = @CompanyID AND EmployeeID = @EmployeeID)
        UNION ALL SELECT N'separation', (SELECT COUNT(*) FROM mst.EmployeeSeparation WHERE CompanyID = @CompanyID AND EmployeeID = @EmployeeID)
        UNION ALL SELECT N'people reporting to this employee', (SELECT COUNT(*) FROM mst.Employee WHERE CompanyID = @CompanyID AND ReportingToEmployeeID = @EmployeeID)
    ) x
    WHERE Cnt > 0
    ORDER BY Kind;
END
GO
CREATE OR ALTER PROCEDURE mst.usp_Employee_Delete
    @EmployeeID INT, @RowVer BINARY(8) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    DECLARE @CompanyID INT = TRY_CONVERT(INT, SESSION_CONTEXT(N'CompanyID'));
    IF @CompanyID IS NULL THROW 50002, N'No company in session.', 1;
    IF NOT EXISTS (SELECT 1 FROM mst.Employee WHERE EmployeeID = @EmployeeID AND CompanyID = @CompanyID) THROW 51002, N'Employee not found.', 1;
    IF @RowVer IS NOT NULL AND NOT EXISTS (SELECT 1 FROM mst.Employee WHERE EmployeeID = @EmployeeID AND CompanyID = @CompanyID AND RowVer = @RowVer)
        THROW 51006, N'The employee was changed by someone else. Reload and try again.', 1;
    BEGIN TRANSACTION;
    DECLARE @Found TABLE (Kind NVARCHAR(40), Cnt INT);
    INSERT @Found EXEC mst.usp_Employee_DeleteBlockers @EmployeeID = @EmployeeID;
    IF EXISTS (SELECT 1 FROM @Found)
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 51009, N'This employee has history. Use Disable / Retire instead.', 1;
    END
    DELETE FROM mst.EmployeeNominee WHERE CompanyID = @CompanyID AND EmployeeID = @EmployeeID;
    DELETE FROM mst.EmployeeFamily WHERE CompanyID = @CompanyID AND EmployeeID = @EmployeeID;
    DELETE FROM mst.EmployeeEducation WHERE CompanyID = @CompanyID AND EmployeeID = @EmployeeID;
    DELETE FROM mst.EmployeeDocument WHERE CompanyID = @CompanyID AND EmployeeID = @EmployeeID;
    DELETE FROM mst.EmployeeAddress WHERE CompanyID = @CompanyID AND EmployeeID = @EmployeeID;
    DELETE FROM mst.EmployeeBank WHERE CompanyID = @CompanyID AND EmployeeID = @EmployeeID;
    DELETE FROM mst.EmployeeStatutory WHERE CompanyID = @CompanyID AND EmployeeID = @EmployeeID;
    DELETE FROM mst.Employee WHERE CompanyID = @CompanyID AND EmployeeID = @EmployeeID;
    COMMIT TRANSACTION;
END
GO
