# Sigma review, Phase 5 run screens (2026-12-19)

Scope: `PayrollRunForm.vb`, `PayrollLockForm.vb` (the screens that create, process, submit, approve, lock, reopen and pay a run). Read, not run. With this and the two earlier reviews, checklist item F (Sigma review) is done for the run service, 0310, the TDS services, the TDS data layer and these screens. `PayrollRunDetailsForm`, `PayslipListForm`, `PayrollExportForm` were not read.

## What is right
- Each action button follows the run status, and every action is checked again by `PayrollRunService` (the screens hold no state).
- Lock asks for confirmation with Yes and No, No being the default, and shows the net pay and employee count first.
- Reopen needs a written reason of 10 characters (database 50316), and TDS and arrears-recovery notes after Process are shown to the user.

## Findings
| # | Severity | Where | Problem | Fix |
|---|---|---|---|---|
| 1 | High | `PayrollRunForm` Mark paid | Mark paid has no confirmation and a paid run has no way back (status table). One mis-click on a Locked run ends it for good, and together with finding 1 of the run service review the loan recoveries may be lost. | Confirmation with the run number, employee count and net pay, default No. Do it together with the service fix (save recoveries first, refuse on failure). |
| 2 | Medium | `PayrollRunForm` and `PayrollLockForm`, Reopen | Reopen has no confirmation. It reverses loan recoveries and puts the run back to Draft. | Confirmation naming the run and the reason entered. |
| 3 | Medium | `PayrollLockForm` `RunRow.Kind` | Every run with RunNo above 1 is labelled "Arrears n", although the screen text says arrears and bonus runs. A bonus run shows as an arrears run, so the wrong run can be locked. | The run list returns the kind (Regular, Arrears, Bonus) from the bonus and arrears tables; show that. It replaces my earlier answer 8: no flag on the run itself, but the listing must say the kind. |
| 4 | Medium | both forms | Every service call (Process, Lock, Mark paid, list) runs on the screen thread. Process for a few hundred employees freezes the window with no wait cursor or message. `BaseForm.RunBusyAsync` exists. | Run these calls through `RunBusyAsync`, as the Monthly Pack, New Company and Close Company screens now do. |
| 5 | Low | both forms `Money()` | Amounts use `C0`, so paise are rounded away in the grid, the status line and the Lock confirmation. A column total can differ by a rupee from the lines. | Show two decimals (`C2` or `N2`) on payroll amounts. |
| 6 | Low | `PayrollRunForm` grid | Lines show "Employee id" (an internal number), not the employee code and name, so a clerk cannot check who a line belongs to. | Add employee code and name columns (the list procedure joins `mst.Employee`). |
| 7 | Low | `PayrollRunForm` | The run id is typed into a number box. A wrong id opens another month's run. | After Create, keep the id; for older runs open from the Lock screen list. |

No finding stops Phase 5 by itself, but 1 and 2 should be fixed before a real payroll is locked and paid.
