# Change request 0035: Disable / Retire guards and the Full and Final button

- Requested by: Brave
- Needed by module / phase: Phase 3b step 2 (docs/phase3b-plan-sigma.md section 4), Sigma answers 11 and 12
- What is missing or wrong in the shared code: `EmployeeService.CheckExit` and `RecordExit(..., overrule)` now refuse an exit date inside a Locked or Paid payroll run the employee is in, and warn when the date sits in a run that is still open (new read-only procedure `pay.usp_Run_ForExitDate`, migration 0355). The Owner (Approve on Employees) can record it anyway; that is written in the audit entry. `EmployeeExitForm` shows the refusal or the warning and offers the overrule to the Owner.
- The "Open Full and Final" button only appears when the App hands the shell module an action that opens the settlement screen, because the Employees UI cannot reference the Payroll UI.
- Proposed change (Sigma's files): in `Program.vb`, the six-argument `EmployeesShellModule` constructor takes an optional last argument `openSettlement As Action(Of Integer, Date)` (employee id, exit date). Pass a lambda that opens the Full and Final screen for that employee. Until then the button is not shown. This goes with the CR 0034 wiring.
- Differences from the answer: refusal is by the Locked or Paid run only when the employee has a line in it; an exit date inside an open run is a warning, never a refusal; the settlement is not opened automatically.
- Workaround until done: none needed; the guards work without the button.
- Sigma's decision (accepted / changed / rejected) and date:
