# Phase 5 fix list for Brave (Sigma, 2026-12-19)

From the four Sigma reviews of 2026-12-16 and 2026-12-19 (run service and 0310, TDS services, TDS data layer, run screens). Brave lane, in this order. Each item names the test that proves it. Owner decisions are marked and are not part of the list until answered.

1. **MarkPaid saves recoveries first** (run service finding 1, High). `PayrollRunService.MarkPaid` calls `SaveRecoveries(header)` (already idempotent) before the status change and refuses when it fails. Test: Lock with a failing loan ledger, then MarkPaid must fail and leave the run Locked.
2. **Mark paid and Reopen ask for confirmation** (screens 1 and 2). Mark paid shows run number, employee count and net pay, default No; Reopen shows the run and the reason.
3. **Reopen reverses recoveries inside the same transaction** (run service finding 2). Do status 5 to 1 and the reversal in `usp_Run_ChangeStatus`, or reverse first and change the status only when that worked. Test: a failing reverse leaves the run Locked.
4. **`@UserID` from the session** (TDS services finding 1, data layer 4). New migration in the 0310 pattern for the six 0314 procedures: read `SESSION_CONTEXT(N'UserID')`, drop the parameter, 50330 when there is none; `SqlTdsRepository` stops passing it (six places).
5. **Carry-forward from the regular run only** (data layer 1). New migration that redefines `pay.usp_RunInput_List` (last definition 0347) with `AND r.RunNo = 1` in the `cf` lookup. Test: previous month RunNo 1 carry-forward 500 and a RunNo 2 line with 0 gives 500. Keep `MigrationOrderTests` green.
6. **Process refuses while an earlier regular run is not Locked or Paid** (data layer 2). Owner confirms refuse or warn; Sigma recommends refuse. Test: month 2 cannot be processed while month 1 is Approved.
7. **Run list says the kind** (screens 3): Regular, Arrears or Bonus from the listing procedure; the Lock screen shows it.
8. **Busy handling and amounts** (screens 4 and 5): `RunBusyAsync` around Process, Lock, Mark paid and the lists; two decimals on payroll amounts.
9. **Employee code and name on run lines** (screens 6).
10. **Declaration save in one transaction** (TDS services finding 3) and **keep the landlord PAN when the box is left blank** (finding 4, needs the repository to keep the stored encrypted value).
11. **Audit message after a committed change** (run service 3, TDS services 5): say "saved, audit entry failed" instead of a plain failure.

Open for the Owner (not in the list): maker and checker on locking a TDS declaration (TDS services finding 2); the three CA numbers (HRA 10 percent share, landlord PAN threshold, previous employer PF and PT).
