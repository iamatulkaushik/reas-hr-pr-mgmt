# Change request 0032: wire the Expenses UI project into the App

- Requested by: Brave
- Needed by module / phase: Phase 9, Expenses screens (Platinum plan, Owner only)
- What is missing or wrong in the shared code: new project `Revolution.Modules.Expenses.UI` (ExpensesShellModule, ExpenseClaimsForm, ExpenseClaimAddForm, ExpenseCategoriesForm) is not in the solution, the App project or the menu layout. A shell item with no layout position stops the App, so do all three together.
- Proposed signature or schema change (Sigma's files, no code change on Brave's side):
  1. `Revolution.slnx`: add `src/Revolution.Modules.Expenses.UI/Revolution.Modules.Expenses.UI.vbproj`.
  2. `Revolution.App.vbproj`: ProjectReference to `Revolution.Modules.Expenses` and `Revolution.Modules.Expenses.UI`.
  3. `Program.vb`: `Imports Revolution.Modules.Expenses` and `.UI`; in the module list add `New ExpensesShellModule(ExpensesModule.Compose(services.Host))`.
  4. `MenuLayoutModule.vb`: screen keys `expenses.claims` and `expenses.categories`; `AddScreen("expenses.claims", ProcessGroup, "Expense claims", ModuleKey.Expenses, PlanFeature.AssetsAndExpenses, 600, ExpenseClaimsScreen)` and `AddScreen("expenses.categories", ProcessGroup, "Expense categories", ModuleKey.Expenses, PlanFeature.AssetsAndExpenses, 610, ExpenseCategoriesScreen)`. Sort numbers 600 and 610 are free; change them if you prefer.
  5. Review and restyle the plain forms.
- Workaround until done: none, the screens cannot be opened.
- Sigma's decision (accepted / changed / rejected) and date: accepted 2026-12-18. Sort 600 and 610 are free in the Process group (sort numbers are per group; 600 and 610 also exist in Compliance|Monthly, no clash). Process group is right for now. Associates do not see these items (migration 0034 removes their rows for Assets and Expenses; the Operator keeps Expenses View and Create only, so the Operator sees Expense claims but not Assets). Sigma wires solution, App project, Program.vb and MenuLayoutModule in one patch after the UI projects are on main.
