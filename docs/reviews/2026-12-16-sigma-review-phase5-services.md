# Sigma review, Phase 5 run service and migration 0310 (2026-12-16)

Scope: `PayrollRunService.vb` (all of it) and `0310_pay_run_maker_checker.sql`. Read, not run: no Windows, SQL Server or NuGet here. Not yet reviewed: `TdsDeclarationService`, `SqlTdsRepository`, `TdsProjectionService`, `SqlPayrollRunRepository`, the Payroll screens. They stay open on `phase5-gate-checklist.md` item F.

## What is right
- Every use case checks the BasicPayroll feature, then the permission (Approve when a second person is needed, otherwise Edit; Reopen for reopen).
- 0310: acting user from `SESSION_CONTEXT`, no user means no change (50330), submitter cannot approve (50329), checksum checked on Submitted to Approved (50315), reason of 10 characters on reopen (50316). The status table is in the procedure, so a second path cannot skip it.
- Oct 14 findings 1, 3, 4, 5 are closed in code. Finding 2 (EPF ceiling in a split month) still waits for the CA; `LoadRates` makes one `GetEpfRate(period.RateDate)` call.

## Findings
| # | Severity | Where | Problem | Fix |
|---|---|---|---|---|
| 1 | High | `MarkPaid` | `Lock` can leave the run Locked with loan recoveries not saved (the message says use Apply loan recoveries). `MarkPaid` does not check. Paid has no way out (status table), and `ApplyLoanRecoveries` works only on Locked. A run marked paid after a failed save loses its EMI recoveries for good. | `MarkPaid` calls `SaveRecoveries(header)` first (it already treats "already applied" as done) and refuses when it fails. Test: lock with a failing ledger, then MarkPaid must fail. |
| 2 | Medium | `Reopen` | Status goes to Draft first, then `ReverseRecoveries`. If the reverse fails the run is Draft with recoveries still on. After a new Process and Lock, `SaveRecoveries` meets error 50328 and returns Ok, so the new EMI amounts are never written. | Reverse in the same database transaction as the status change (do the 5 to 1 case inside `usp_Run_ChangeStatus`), or reverse first and change the status only when it worked. |
| 3 | Low | `Submit`, `Approve`, `Lock`, `MarkPaid` | When the audit write fails after the status changed, the caller gets a failure although the change is saved. | Say so in the message ("saved, audit entry failed") or make the audit part of the same unit of work. |
| 4 | Low | `Process` | Only `PayrollRuleException` is caught around `Reserve` and `ReplaceLines`. Any other failure leaves the claims reserved and the run Processed with old lines. | Catch the data layer's other exception type too and call `AbandonRecoveries`. |
| 5 | Low | `TdsWarnings`, `RecoveryNotes` | State kept on the service instance, valid only right after `Process`. Two screens sharing the service can read each other's lists. | Return them from `Process` in a result object when next touched. |

## Decisions for the Owner
None. Finding 1 should be fixed before a real payroll is marked paid; it is Brave's module, so Sigma writes the change request if you want it that way, or takes it over as on Nov 4.
