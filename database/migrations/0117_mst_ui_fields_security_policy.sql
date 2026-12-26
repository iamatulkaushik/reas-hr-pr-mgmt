/* 0117_mst_ui_fields_security_policy.sql
   Row-level tenant filter on the tables of 0116 (ADR 0007, guard 6). Uses sec.fn_TenantPredicate from 0005. Idempotent. Needs 0116. */
SET XACT_ABORT ON;
GO
IF NOT EXISTS (SELECT 1 FROM sys.security_policies WHERE name = N'TenantPolicy_UiFields')
    EXEC (N'CREATE SECURITY POLICY mst.TenantPolicy_UiFields
            ADD FILTER PREDICATE sec.fn_TenantPredicate(CompanyID) ON mst.CompanyRegistration,
            ADD FILTER PREDICATE sec.fn_TenantPredicate(CompanyID) ON mst.CompanyBankAccount,
            ADD FILTER PREDICATE sec.fn_TenantPredicate(CompanyID) ON mst.DesignationPayItem,
            ADD FILTER PREDICATE sec.fn_TenantPredicate(CompanyID) ON mst.EmployeeExperience
            WITH (STATE = ON)');
GO
