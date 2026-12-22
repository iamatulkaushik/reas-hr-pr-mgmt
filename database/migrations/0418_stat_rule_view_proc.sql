/* 0418_stat_rule_view_proc.sql
   Read-only listing of one statutory rule table for Master > Company > Statutory Rates. Static SQL so ownership chaining applies. Idempotent. Never edit after merge. */
CREATE OR ALTER PROCEDURE stat.usp_RuleTable_List
    @TableName NVARCHAR(40)
AS
BEGIN
    SET NOCOUNT ON;
    IF @TableName = N'EpfRate' SELECT * FROM stat.EpfRate;
    ELSE IF @TableName = N'EsiRate' SELECT * FROM stat.EsiRate;
    ELSE IF @TableName = N'PtRule' SELECT s.StateName, t.* FROM stat.PtRule t LEFT JOIN mst.[State] s ON s.StateID = t.StateID;
    ELSE IF @TableName = N'PtSlab' SELECT s.StateName, t.* FROM stat.PtSlab t LEFT JOIN mst.[State] s ON s.StateID = t.StateID;
    ELSE IF @TableName = N'PtDueMonth' SELECT s.StateName, t.* FROM stat.PtDueMonth t LEFT JOIN mst.[State] s ON s.StateID = t.StateID;
    ELSE IF @TableName = N'LabourWelfareRule' SELECT s.StateName, t.* FROM stat.LabourWelfareRule t LEFT JOIN mst.[State] s ON s.StateID = t.StateID;
    ELSE IF @TableName = N'MinimumWage' SELECT s.StateName, t.* FROM stat.MinimumWage t LEFT JOIN mst.[State] s ON s.StateID = t.StateID;
    ELSE IF @TableName = N'BonusRule' SELECT * FROM stat.BonusRule;
    ELSE IF @TableName = N'GratuityRule' SELECT * FROM stat.GratuityRule;
    ELSE IF @TableName = N'WageRule' SELECT * FROM stat.WageRule;
    ELSE IF @TableName = N'OvertimeLimit' SELECT s.StateName, t.* FROM stat.OvertimeLimit t LEFT JOIN mst.[State] s ON s.StateID = t.StateID;
    ELSE IF @TableName = N'DueDateRule' SELECT s.StateName, t.* FROM stat.DueDateRule t LEFT JOIN mst.[State] s ON s.StateID = t.StateID;
    ELSE IF @TableName = N'TdsParam' SELECT * FROM stat.TdsParam;
    ELSE IF @TableName = N'TdsSlab' SELECT * FROM stat.TdsSlab;
    ELSE IF @TableName = N'TdsSurcharge' SELECT * FROM stat.TdsSurcharge;
    ELSE IF @TableName = N'TdsDeductionLimit' SELECT * FROM stat.TdsDeductionLimit;
    ELSE IF @TableName = N'TdsEmployerNps' SELECT * FROM stat.TdsEmployerNps;
    ELSE IF @TableName = N'TdsRuleValue' SELECT * FROM stat.TdsRuleValue;
    ELSE IF @TableName = N'HraMetroCity' SELECT * FROM stat.HraMetroCity;
    ELSE IF @TableName = N'TaxForm' SELECT * FROM stat.TaxForm;
    ELSE IF @TableName = N'TaxSectionRef' SELECT * FROM stat.TaxSectionRef;
    ELSE IF @TableName = N'RuleChangeLog' SELECT * FROM stat.RuleChangeLog;
END
GO
