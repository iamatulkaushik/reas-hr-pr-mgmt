# Change request 0036: switch on Education and Delete

- Requested by: Brave
- Needed by module / phase: Phase 3b steps 3 and 4 (docs/phase3b-plan-sigma.md sections 3 and 5)
- What is missing or wrong in the shared code: Brave built the Education screen (`EmployeeEducationForm`, `EmployeeEducationService`, migrations 0111 and 0112) and the Delete screen (`EmployeeDeleteForm`, `EmployeeService.CheckDelete` and `Delete`, migration 0113, Owner only). `EmployeesShellModule` offers them only when `includeEducationAndDelete` is True, so CR 0034 can go in first as accepted (three entries) and this one after it.
- Proposed change (Sigma's files), after CR 0034:
  1. `Program.vb`: pass `True` as the last argument of `New EmployeesShellModule(...)`, after the `openSettlement` argument (CR 0035); use `Nothing` for `openSettlement` if the Full and Final screen is not there yet.
  2. `MenuLayoutModule.vb`: add `EducationEmployeeScreen = "employees.education"` and `DeleteEmployeeScreen = "employees.delete"`; change `AddPlanned("employee.update.education", ..., 270)` and `AddPlanned("employee.delete", ..., 290)` to `AddScreen` with those keys. Do 1 and 2 together: a shell item with no layout position stops the App.
- Notes: migration 0113 is a number Brave chose after Sigma's 0111 and 0112; Sigma to confirm. Delete refuses when anything refers to the employee and gives counts per kind only. Kinds blocked beyond Sigma's list: roster shifts, cards, salary, tax declarations and month lines, leave ledger, assets, expense claims.
- Workaround until done: none, the two entries stay planned.
- Sigma's decision (accepted / changed / rejected) and date: accepted 2026-12-26. Program.vb and MenuLayoutModule.vb done as proposed. Migration 0113 is confirmed: only 0113_mst_employee_delete.sql uses the number.
