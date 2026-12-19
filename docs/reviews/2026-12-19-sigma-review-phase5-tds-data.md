# Sigma review, Phase 5 TDS data layer (2026-12-19)

Scope: `0312_pay_tds_tables.sql`, `0313_pay_tds_security_policy.sql`, `0323_pay_run_line_tds.sql`, `0324_pay_run_tax_procs.sql`, the last definition of `pay.usp_RunInput_List` (0347), and `SqlTdsRepository.vb`. Read, not run: no SQL Server here.
Not yet reviewed: the Payroll run screens (checklist item F).

## What is right
- Every procedure in 0323 and 0324 reads the company from `SESSION_CONTEXT`, never from a parameter, and refuses with 50002 when there is none.
- 0312: the table checks match the service rules (regime 1 or 2, status 1 to 3, amounts not negative, rent range From not after To, landlord PAN stored as a pair or not at all, previous employer figures not negative). Child tables join their parent on company and declaration, so a row cannot point at another company's declaration.
- 0313 puts a tenant filter on all five TDS tables.
- 0323 is safe for old data: `TdsAmount` and `IsHra` default to 0, a head cannot be HRA and Basic or DA at once, and `usp_Component_Save` keeps the stored value when `@IsHra` is not passed.
- `SqlTdsRepository` turns database rule errors into `PayrollRuleException` through one map and sends lists as JSON, with no string-built SQL.

## Findings
| # | Severity | Where | Problem | Fix |
|---|---|---|---|---|
| 1 | Medium | `pay.usp_RunInput_List`, last definition 0347, the carry-forward lookup (`cf`) | It takes the latest earlier Locked or Paid run of the employee by `PeriodFrom DESC, RunNo DESC`. If the previous month had a bonus or arrears run (RunNo 2 or more), that run wins, and its line carries no carry-forward of the regular pay. A negative-pay carry-forward from the regular run is then lost. The ESI cover lookup just below it already uses `RunNo = 1`; the carry-forward lookup does not. | New migration that redefines the procedure with `AND r.RunNo = 1` in the `cf` lookup, and a database test: previous month RunNo 1 with carry-forward 500 and a RunNo 2 line with 0, expected 500. Extend `MigrationOrderTests` so the last definition keeps the patch. |
| 2 | Medium | `pay.usp_RunTax_Facts` (0324) and `PayrollRunService.Process` | By its header comment, the tax already deducted comes from Locked or Paid runs only. If last month is Approved but not yet Locked when this month is processed, last month's TDS is not counted, so this month's TDS is too high. I found no rule in the run service that stops processing while an earlier regular run is unlocked. | `Process` refuses (or warns) when an earlier regular run of the company is not yet Locked or Paid. This is also what the monthly order Attendance, Lock, Process means. |
| 3 | Low | 0313 | Filter predicate only, no block predicate. A write with another company's id would not be stopped by the policy. Safe today because every procedure takes the company from the session. | In a later change, add `BLOCK AFTER INSERT` and `AFTER UPDATE` predicates for all tenant tables together (one ADR), as a second line of defence. |
| 4 | Low | `SqlTdsRepository` | Six calls pass `@UserID` from the caller (Save, SetStatus, items, rents, previous employer save and clear). Same as finding 1 of the TDS service review; the fix touches these six places. | Part of the `@UserID` change request. |

## Decision for the Owner
None for finding 1. For finding 2: should Process refuse, or only warn? I recommend refuse, because the wrong TDS goes into the pay.
