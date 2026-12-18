# Change request 0033: wire the Assets UI project into the App

- Requested by: Brave
- Needed by module / phase: Phase 9, Assets screens (Platinum plan, Owner only)
- What is missing or wrong in the shared code: new project `Revolution.Modules.Assets.UI` (AssetsShellModule, AssetsForm, AssetAddForm, AssetHistoryForm, AssetTypesForm, AssetRecoveriesForm) is not in the solution, the App project or the menu layout. A shell item with no layout position stops the App, so do all four together.
- Proposed signature or schema change (Sigma's files, no code change on Brave's side):
  1. `Revolution.slnx`: add `src/Revolution.Modules.Assets.UI/Revolution.Modules.Assets.UI.vbproj`.
  2. `Revolution.App.vbproj`: ProjectReference to `Revolution.Modules.Assets` and `Revolution.Modules.Assets.UI`.
  3. `Program.vb`: `Imports Revolution.Modules.Assets` and `.UI`; in the module list add `New AssetsShellModule(AssetsModule.Compose(services.Host))`.
  4. `MenuLayoutModule.vb`: screen keys `assets.list`, `assets.types`, `assets.recoveries`; `AddScreen` lines in ProcessGroup with `ModuleKey.Assets`, `PlanFeature.AssetsAndExpenses`, titles "Assets", "Asset types", "Asset recoveries", sort 620, 630, 640 (free; change if you prefer). The planned report line `reports.detailed.assets` (770) stays.
  5. Review and restyle the plain forms.
- Workaround until done: none, the screens cannot be opened.
- Sigma's decision (accepted / changed / rejected) and date: accepted 2026-12-18. Sort 620, 630, 640 are free in the Process group (sort numbers are per group). Process group is right for now. Associates do not see these items (migration 0034 removes their rows for Assets and Expenses; the Operator keeps Expenses View and Create only, so the Operator sees Expense claims but not Assets). Sigma wires solution, App project, Program.vb and MenuLayoutModule in one patch after the UI projects are on main.
