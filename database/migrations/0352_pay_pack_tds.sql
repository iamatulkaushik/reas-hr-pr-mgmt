/* 0352_pay_pack_tds.sql
   ADR 0027, Monthly Pack. Brave lane 0300-0399. Idempotent (CREATE OR ALTER). Never edit after merge. Needs 0323 and 0351.
   pay.usp_Pack_Figures: same four result sets as 0351; result set 3 gains TdsAmount (sum of the run lines' TdsAmount) and TdsCount (lines with tax deducted),
   EPF, ESI and professional tax read the regular run only (RunNo 1): arrears and bonus runs (RunNo 2 and up) could replace it, which would have shown their totals as the month's figures.
   TDS is different: tax deducted in any run is due by the 7th. TdsAmount sums every approved, locked or paid run whose period ends in the month, and TdsCount counts the employees taxed.
   TdsRuns is how many runs the month has and TdsRunsOpen how many of them are not yet approved; the TDS line is Ready only when TdsRuns > 0 and TdsRunsOpen = 0. */
SET XACT_ABORT ON;
GO
CREATE OR ALTER PROCEDURE pay.usp_Pack_Figures @PeriodStart DATE
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @CompanyID INT = TRY_CONVERT(INT, SESSION_CONTEXT(N'CompanyID'));
    IF @CompanyID IS NULL THROW 50002, N'No company in session.', 1;
    IF @PeriodStart IS NULL OR DAY(@PeriodStart) <> 1 THROW 53650, N'The month must start on the first day.', 1;
    DECLARE @RunID INT, @Status TINYINT, @From DATE, @To DATE;
    SELECT TOP (1) @RunID = r.RunID, @Status = r.StatusID, @From = r.PeriodFrom, @To = r.PeriodTo
    FROM pay.PayrollRun r
    WHERE r.CompanyID = @CompanyID AND r.RunNo = 1 AND r.PeriodTo >= @PeriodStart AND r.PeriodTo <= EOMONTH(@PeriodStart)
    ORDER BY CASE WHEN r.StatusID >= 4 THEN 0 ELSE 1 END, r.RunNo DESC;
    DECLARE @Approved BIT = CASE WHEN @RunID IS NOT NULL AND @Status >= 4 THEN 1 ELSE 0 END;
    DECLARE @TdsAmount DECIMAL(14,2), @TdsCount INT, @TdsRuns INT, @TdsRunsOpen INT;
    SELECT @TdsRuns = COUNT(*), @TdsRunsOpen = ISNULL(SUM(CASE WHEN r.StatusID < 4 THEN 1 ELSE 0 END), 0)
    FROM pay.PayrollRun r
    WHERE r.CompanyID = @CompanyID AND r.PeriodTo >= @PeriodStart AND r.PeriodTo <= EOMONTH(@PeriodStart);
    SELECT @TdsAmount = CAST(ISNULL(SUM(l.TdsAmount), 0) AS DECIMAL(14,2)),
           @TdsCount = CAST(COUNT(DISTINCT CASE WHEN l.TdsAmount > 0 THEN l.EmployeeID END) AS INT)
    FROM pay.PayrollRunLine l
    JOIN pay.PayrollRun r ON r.CompanyID = l.CompanyID AND r.RunID = l.RunID
    WHERE l.CompanyID = @CompanyID AND r.StatusID >= 4 AND r.PeriodTo >= @PeriodStart AND r.PeriodTo <= EOMONTH(@PeriodStart);

    SELECT c.CompanyName FROM mst.Company c WHERE c.CompanyID = @CompanyID;

    SELECT @RunID AS RunID, @Status AS StatusID, @From AS PeriodFrom, @To AS PeriodTo WHERE @RunID IS NOT NULL;

    SELECT CAST(ISNULL(SUM(l.EpfEmployee), 0) AS DECIMAL(14,2)) AS EpfEmployee,
           CAST(ISNULL(SUM(l.EpfEmployerEpf), 0) AS DECIMAL(14,2)) AS EpfEmployerEpf,
           CAST(ISNULL(SUM(l.EpfEmployerEps), 0) AS DECIMAL(14,2)) AS EpfEmployerEps,
           CAST(ISNULL(SUM(l.Edli), 0) AS DECIMAL(14,2)) AS Edli,
           CAST(ISNULL(SUM(l.EpfAdmin), 0) AS DECIMAL(14,2)) AS EpfAdmin,
           CAST(ISNULL(SUM(CASE WHEN l.EpfEmployee + l.EpfEmployerEpf + l.EpfEmployerEps > 0 THEN 1 ELSE 0 END), 0) AS INT) AS EpfCount,
           CAST(ISNULL(SUM(l.EsiEmployee), 0) AS DECIMAL(14,2)) AS EsiEmployee,
           CAST(ISNULL(SUM(l.EsiEmployer), 0) AS DECIMAL(14,2)) AS EsiEmployer,
           CAST(ISNULL(SUM(CASE WHEN l.EsiEmployee + l.EsiEmployer > 0 THEN 1 ELSE 0 END), 0) AS INT) AS EsiCount,
           @TdsAmount AS TdsAmount, @TdsCount AS TdsCount, @TdsRuns AS TdsRuns, @TdsRunsOpen AS TdsRunsOpen
    FROM pay.PayrollRunLine l
    WHERE l.CompanyID = @CompanyID AND l.RunID = @RunID AND @Approved = 1;

    SELECT f.StateID, s.StateName,
           CAST(SUM(l.ProfessionalTax) AS DECIMAL(14,2)) AS Amount,
           CAST(SUM(CASE WHEN l.ProfessionalTax > 0 THEN 1 ELSE 0 END) AS INT) AS EmployeeCount
    FROM pay.PayrollRunLine l
    JOIN mst.Factory f ON f.CompanyID = l.CompanyID AND f.FactoryID = l.FactoryID
    JOIN mst.[State] s ON s.StateID = f.StateID
    WHERE l.CompanyID = @CompanyID AND l.RunID = @RunID AND @Approved = 1
    GROUP BY f.StateID, s.StateName
    HAVING SUM(l.ProfessionalTax) > 0
    ORDER BY s.StateName;
END
GO
