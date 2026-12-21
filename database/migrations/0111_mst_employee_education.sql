/* 0111_mst_employee_education.sql
   Phase 3b step 3 (docs/phase3b-plan-sigma.md section 3). Number given by Sigma 2026-12-18 (mst lane 0100-0199). Idempotent. Never edit after merge. Needs 0105 and 0108.
   mst.EmployeeEducation: the qualifications of one employee, many rows, in order. Saved as a whole: mst.usp_EmployeeEducation_Replace deletes the employee's rows and inserts the new ones in one transaction.
   The tenant policy is in 0112. Year of passing and result are never written to the audit. */
SET XACT_ABORT ON;
GO
IF OBJECT_ID(N'mst.EmployeeEducation', N'U') IS NULL
BEGIN
    CREATE TABLE mst.EmployeeEducation
    (
        EducationID        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_EmployeeEducation PRIMARY KEY,
        CompanyID          INT           NOT NULL,
        EmployeeID         INT           NOT NULL,
        SortNo             TINYINT       NOT NULL,
        Qualification      NVARCHAR(100) NOT NULL,
        Institute          NVARCHAR(150) NULL,
        BoardOrUniversity  NVARCHAR(150) NULL,
        PassYear           SMALLINT      NULL CONSTRAINT CK_EmployeeEducation_Year CHECK (PassYear BETWEEN 1950 AND 2200),
        Result             NVARCHAR(30)  NULL,
        CONSTRAINT FK_EmployeeEducation_Employee FOREIGN KEY (CompanyID, EmployeeID) REFERENCES mst.Employee (CompanyID, EmployeeID),
        CONSTRAINT UQ_EmployeeEducation_Order UNIQUE (CompanyID, EmployeeID, SortNo)
    );
END
GO
CREATE OR ALTER PROCEDURE mst.usp_EmployeeEducation_List
    @EmployeeID INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @CompanyID INT = TRY_CONVERT(INT, SESSION_CONTEXT(N'CompanyID'));
    IF @CompanyID IS NULL THROW 50002, N'No company in session.', 1;
    SELECT EducationID, SortNo, Qualification, Institute, BoardOrUniversity, PassYear, Result
    FROM mst.EmployeeEducation
    WHERE EmployeeID = @EmployeeID AND CompanyID = @CompanyID
    ORDER BY SortNo;
END
GO
CREATE OR ALTER PROCEDURE mst.usp_EmployeeEducation_Replace
    @EmployeeID INT, @RowsJson NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    DECLARE @CompanyID INT = TRY_CONVERT(INT, SESSION_CONTEXT(N'CompanyID'));
    IF @CompanyID IS NULL THROW 50002, N'No company in session.', 1;
    IF NOT EXISTS (SELECT 1 FROM mst.Employee WHERE EmployeeID = @EmployeeID AND CompanyID = @CompanyID)
        THROW 51002, N'Employee not found.', 1;
    IF ISJSON(@RowsJson) <> 1 THROW 51006, N'The education rows are not valid.', 1;
    IF (SELECT COUNT(*) FROM OPENJSON(@RowsJson)) > 20 THROW 51006, N'An employee can have at most 20 education rows.', 1;
    BEGIN TRANSACTION;
    DELETE FROM mst.EmployeeEducation WHERE CompanyID = @CompanyID AND EmployeeID = @EmployeeID;
    INSERT mst.EmployeeEducation (CompanyID, EmployeeID, SortNo, Qualification, Institute, BoardOrUniversity, PassYear, Result)
    SELECT @CompanyID, @EmployeeID, CAST(j.No AS TINYINT), j.Qualification, j.Institute, j.BoardOrUniversity, j.PassYear, j.Result
    FROM OPENJSON(@RowsJson)
         WITH (No INT '$.No', Qualification NVARCHAR(100) '$.Qualification', Institute NVARCHAR(150) '$.Institute',
               BoardOrUniversity NVARCHAR(150) '$.BoardOrUniversity', PassYear SMALLINT '$.PassYear', Result NVARCHAR(30) '$.Result') j;
    COMMIT TRANSACTION;
END
GO
