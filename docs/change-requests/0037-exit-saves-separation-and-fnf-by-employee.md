# Change request 0037: Disable / Retire saves the separation, and Full and Final opens by employee

- Requested by: Brave (done for Sigma's CR 0035 answer of 2026-12-26)
- Needed by module / phase: Phase 3b step 2, then the Full and Final button
- What was missing: nothing saved a separation record, and the F&F screen asked for a separation id. Now:
  1. `EmployeeService.RecordExit(..., overrule, separation)` records the exit and the separation in one transaction (`pay.usp_Exit_Record`, migration 0357). The Disable / Retire screen asks how the employee left (Resignation, Termination, Contract end, Retrenchment or Disablement when the reason is Left; Retirement, Death and Absconding come from the reason itself) and the notice period and days served (default 30 and 0). The last working day is the exit date. An open separation (settlement not approved or paid) is updated, otherwise a new one is added.
  2. `FnfService.FindSeparation(employeeId)` (`pay.usp_Fnf_SeparationForEmployee`) returns the employee's latest separation, or says "This employee has no exit recorded. Record it in Disable / Retire first."
  3. `FnfForm.OpenForEmployee(employeeId)` finds the separation and loads what is saved for it.
- Proposed change (Sigma's files): in `Program.vb` give `EmployeesShellModule` the `openSettlement` action: a lambda `(employeeId, exitDate)` that opens the existing F&F screen the same way the menu does and calls `OpenForEmployee(employeeId)` on it. The exit date argument is not needed by the form.
- Notes: employees who left before this change have no separation record, so the button tells the user to record the exit; Reactivate and a second exit are handled by the procedure (an open separation is updated). `mst.usp_EmployeeSeparation_Save` (0109) is left as it is; it still takes the user from the caller and has no caller.
- Workaround until done: the button stays off.
- Sigma's decision (accepted / changed / rejected) and date: accepted 2026-12-26. Program.vb passes openSettlement; it checks the Full and final plan feature and Payroll View, then calls PayrollShellModule.ShowSettlement, which opens the screen as a dialog and calls OpenForEmployee.
