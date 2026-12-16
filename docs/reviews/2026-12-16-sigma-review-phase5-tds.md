# Sigma review, Phase 5 TDS services (2026-12-16)

Scope: `TdsDeclarationService.vb`, `TdsProjectionService.vb`, `TdsDeclarationValidator.vb` (rent and PAN rules), the status and lock rules in `0314_pay_tds_declaration_procs.sql`, and how `TdsDeclarationForm.vb` handles the landlord PAN. Read, not run.
Not yet reviewed: `SqlTdsRepository.vb`, `0312`, `0313`, `0323`, `0324`, the Payroll run screens. They stay open on `phase5-gate-checklist.md` item F.

## What is right
- Plan feature (Tds) and permission checked on every use case; Create for new, Edit for change or submit, Approve for lock, Reopen for taking back.
- The database refuses edits on a Locked declaration in every step (50340) and holds the status table (50341), so the service is not the only guard.
- Landlord PAN is encrypted with a context of company, declaration and row (ADR 0011), only the last four characters are stored in clear, and the audit text holds no PAN and no amount.
- The projection is pure. Month order April to March, remaining months (April gives 12, March gives 1), run month inside the year, no negative amounts, and a failed or unsigned rate lookup stops TDS for the run. Nothing is guessed.
- Old regime takes declared deductions and HRA only when a declaration exists; no declaration means the new regime.

## Findings
| # | Severity | Where | Problem | Fix |
|---|---|---|---|---|
| 1 | Medium | 0314 procedures | Save, SetStatus, Item_Replace, HraRent_Replace, PrevEmployer_Save and Clear take `@UserID` from the caller. ADR 0014 and 0310 take the user from `SESSION_CONTEXT`. A wrong caller can stamp another user as the editor. | New migration, same pattern as 0310: read `SESSION_CONTEXT(N'UserID')`, drop the parameter, 50330 when there is none. The service stops passing it. |
| 2 | Medium | `SetStatus`, `usp_TdsDeclaration_SetStatus` | No maker and checker. One person with both Edit and Approve can submit and lock their own declaration. Runs have this rule (50329); declarations do not, and the declaration drives the tax taken from pay. | Owner decides. If wanted: record who submitted (a column or an event row) and refuse the same user on 2 to 3. Today `UpdatedByUserID` is overwritten by every change, so it cannot serve. |
| 3 | Low | `Save` | Five separate calls, no transaction. If the declaration is locked or the database fails part-way, the header and some parts are new and the rest old. A locked declaration cannot be saved again to finish it. | One procedure with one transaction for the whole save, or check the status once before the first write. |
| 4 | Low | `Protect`, `TdsDeclarationForm` | The form never shows the PAN, and a blank PAN is saved as no PAN. Changing the rent amount on a row without retyping the PAN drops the stored PAN. Rent over 1,00,000 a year forces a retype (validator); below that it is dropped silently. The form note says to retype it. | A blank PAN on a row that had one keeps the stored value; a "remove PAN" action clears it. Needs the repository to keep the encrypted column. |
| 5 | Low | `Save`, `SetStatus` | When the audit write fails after the data is saved, the caller gets a failure for a change that happened (same as finding 3 of the run service review). | Say so in the message. |

## Still open, not code
These three numbers are flagged in the code and wait for the CA: `HraRentSharePct` 10 (CR 0018, no stat table), `LandlordPanRentThreshold` 1,00,000 (no stat table), and the previous employer's provident fund and professional tax not added to deductions.
