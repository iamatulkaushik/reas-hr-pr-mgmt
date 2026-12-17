# Change request 0034: switch on Multiple Employee and Bulk Import Employee

- Requested by: Brave
- Needed by module / phase: Phase 3b step 1 (docs/phase3b-plan-sigma.md section 2)
- What is missing or wrong in the shared code: Brave built the handler (`EmployeeBulkHandler`, template `EmployeeBulkTemplate`, `EmployeesServices.CreateBulkHandler`) and `EmployeesShellModule` now offers the two list screens, but only when it is given an importer, an exporter and the session. Program.vb still builds it with two arguments, so the two entries stay planned in the menu.
- Proposed signature or schema change (Sigma's files):
  1. `Program.vb`: `New EmployeesShellModule(employees, services.Permissions, New ExcelTableImporter(), services.Host.Exporter, services.Session)` (same three values as the Attendance line).
  2. `MenuLayoutModule.vb`: add `Private Const BulkMultipleEmployeeScreen As String = "employees.bulk.multiple"` and `BulkImportEmployeeScreen = "employees.bulk.import"`, and change the two lines to `AddScreen("employee.add.multiple", AddEmployeeGroup, "Multiple Employee", ModuleKey.Employees, feature, 210, BulkMultipleEmployeeScreen)` and `AddScreen("employee.add.import", AddEmployeeGroup, "Bulk Import Employee", ModuleKey.Employees, feature, 220, BulkImportEmployeeScreen)`. Do both steps together: a shell item with no layout position stops the App.
- Differences from the work order: no Section and Grade columns (the company has no section or grade masters to look them up in). Bank Account and IFSC are saved through EmployeeBankService after the employee is created (bank transfer, no bank id); a refusal there leaves the employee saved and says so in the row note. Masters are read once per form and kept until it is closed.
- Workaround until done: none, the two entries stay planned.
- Sigma's decision (accepted / changed / rejected) and date:
