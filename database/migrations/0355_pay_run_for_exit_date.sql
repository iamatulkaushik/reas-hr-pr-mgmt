/* 0355_pay_run_for_exit_date.sql
   Brave, Sigma answer 11 (Disable / Retire). Idempotent (CREATE OR ALTER). Never edit after merge. Needs 0303 and 0305.
   pay.usp_Run_ForExitDate lists the payroll runs of the company (regular, arrears and bonus) whose period holds the exit date, so the Employees module can refuse an exit date
   inside a Locked or Paid run the employee is in, and warn when the date sits in a run that is still open. Read only; the company comes from the session. */
SET XACT_ABORT ON;
GO
CREATE OR ALTER PROCEDURE pay.usp_Run_ForExitDate @EmployeeID INT, @ExitDate DATE
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @CompanyID INT = TRY_CONVERT(INT, SESSION_CONTEXT(N'CompanyID'));
    IF @CompanyID IS NULL THROW 50002, N'No company in session.', 1;
    SELECT r.RunNo, r.StatusID, r.PeriodFrom, r.PeriodTo,
           CAST(CASE WHEN EXISTS (SELECT 1 FROM pay.PayrollRunLine l
                                  WHERE l.CompanyID = r.CompanyID AND l.RunID = r.RunID AND l.EmployeeID = @EmployeeID) THEN 1 ELSE 0 END AS BIT) AS HasLine
    FROM pay.PayrollRun r
    WHERE r.CompanyID = @CompanyID AND @ExitDate >= r.PeriodFrom AND @ExitDate <= r.PeriodTo
    ORDER BY r.PeriodFrom, r.RunNo;
END
GO
