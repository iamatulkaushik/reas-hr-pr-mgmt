/* 0029_mst_separation_fnf_lock.sql
   Phase 7 item 4b gave mst.usp_EmployeeSeparation_Save a rule so the F&F status had one writer. The procedure had no caller and is removed (Owner decision 2026-12-27):
   separations are now saved only by pay.usp_Exit_Record (0357), and the F&F status only by usp_Fnf_Save and usp_Fnf_ChangeStatus. This script no longer defines anything.
   It stays so migration numbers do not change. 0357 drops the procedure from a database that still has it. */
SET XACT_ABORT ON;
GO
