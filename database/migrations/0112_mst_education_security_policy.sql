/* 0112_mst_education_security_policy.sql
   Row-level tenant filter on mst.EmployeeEducation (ADR 0007, guard 6). Uses sec.fn_TenantPredicate from 0005. Idempotent. Needs 0111. */
SET XACT_ABORT ON;
GO
IF NOT EXISTS (SELECT 1 FROM sys.security_policies WHERE name = N'TenantPolicy_Education')
    EXEC (N'CREATE SECURITY POLICY mst.TenantPolicy_Education
            ADD FILTER PREDICATE sec.fn_TenantPredicate(CompanyID) ON mst.EmployeeEducation
            WITH (STATE = ON)');
GO
