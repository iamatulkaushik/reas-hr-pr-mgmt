Imports Revolution.Core
Imports Revolution.Services
Imports Xunit

''' <summary>
''' Who sees the Expenses and Assets menu entries (change requests 0032 and 0033). Grants are read from the migration scripts, so 0034 is what is tested.
''' The entries repeat the module, feature and sort of MenuLayoutModule, which is in the Windows App and cannot be referenced here.
''' </summary>
Public Class AssociateMenuTests
    Private Shared ReadOnly Entries As MenuEntry() = {
        Entry("payroll.run", "Payroll", ModuleKey.Payroll, PlanFeature.BasicPayroll, 500),
        Entry("expenses.claims", "Expense claims", ModuleKey.Expenses, PlanFeature.AssetsAndExpenses, 600),
        Entry("expenses.categories", "Expense categories", ModuleKey.Expenses, PlanFeature.AssetsAndExpenses, 610),
        Entry("assets.list", "Assets", ModuleKey.Assets, PlanFeature.AssetsAndExpenses, 620),
        Entry("assets.types", "Asset types", ModuleKey.Assets, PlanFeature.AssetsAndExpenses, 630),
        Entry("assets.recoveries", "Asset recoveries", ModuleKey.Assets, PlanFeature.AssetsAndExpenses, 640)}

    Private Shared Function Entry(key As String, title As String, moduleKey As ModuleKey, feature As PlanFeature, sortOrder As Integer) As MenuEntry
        Return New MenuEntry(key, "Process", title, moduleKey, feature, sortOrder)
    End Function

    Private Shared Function VisibleKeys(role As UserRole) As String()
        Dim seeded = SeedGrantReader.ReadGrants()
        Dim repository As New FakePermissionRepository()
        For Each moduleKey In [Enum].GetValues(Of ModuleKey)()
            For Each action In [Enum].GetValues(Of PermissionAction)()
                If seeded.Contains(MatrixSpec.Key(role, moduleKey, action)) Then repository.Grant(role, moduleKey, action)
            Next
        Next
        Dim session As New SessionContext()
        session.SignIn(TestData.Session(role, PlanTier.Platinum))
        Dim licence As New FakeLicenceService()
        Dim visible = MenuFilter.Visible(Entries, New PermissionService(session, repository, licence), New EntitlementService(session, licence))
        Return visible.Select(Function(item) item.EntryKey).ToArray()
    End Function

    <Fact>
    Public Sub Associate_SeesNoExpensesOrAssets()
        Assert.Equal({"payroll.run"}, VisibleKeys(UserRole.Associate))
    End Sub

    <Fact>
    Public Sub Operator_SeesExpensesButNotAssets()
        Assert.Equal({"expenses.claims", "expenses.categories"}, VisibleKeys(UserRole.Operator))
    End Sub

    <Fact>
    Public Sub Owner_SeesAll()
        Assert.Equal(Entries.Select(Function(item) item.EntryKey).ToArray(), VisibleKeys(UserRole.Owner))
    End Sub
End Class
