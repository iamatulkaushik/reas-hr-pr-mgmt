Imports System.Windows.Forms
Imports Revolution.Modules.Expenses

''' <summary>The Expenses module's menu items for the shell (ADR 0016): the claims screen and the categories screen. Sigma places them in the menu layout (CR 0032).</summary>
Public NotInheritable Class ExpensesShellModule
    Implements IShellModule

    Private Const ProcessGroup As String = "Process"
    Private Const ClaimsSort As Integer = 600
    Private Const CategoriesSort As Integer = 610

    Private ReadOnly _items As IReadOnlyList(Of ShellItem)

    ''' <summary>With the permission service the buttons the signed-in user may not use are disabled (the service still refuses them). Without it every button is enabled.</summary>
    Public Sub New(services As ExpensesServices, Optional permissions As IPermissionService = Nothing)
        If services Is Nothing Then Throw New ArgumentNullException(NameOf(services))
        Dim canCreate As Boolean = permissions Is Nothing OrElse permissions.IsAllowed(ModuleKey.Expenses, PermissionAction.Create)
        Dim canEdit As Boolean = permissions Is Nothing OrElse permissions.IsAllowed(ModuleKey.Expenses, PermissionAction.Edit)
        Dim canApprove As Boolean = permissions Is Nothing OrElse permissions.IsAllowed(ModuleKey.Expenses, PermissionAction.Approve)
        _items = New List(Of ShellItem) From {
            New ShellItem(New MenuEntry("expenses.claims", ProcessGroup, "Expense claims", ModuleKey.Expenses, PlanFeature.AssetsAndExpenses, ClaimsSort),
                          Function() CType(New ExpenseClaimsForm(services, canCreate, canApprove, canEdit), Form)),
            New ShellItem(New MenuEntry("expenses.categories", ProcessGroup, "Expense categories", ModuleKey.Expenses, PlanFeature.AssetsAndExpenses, CategoriesSort),
                          Function() CType(New ExpenseCategoriesForm(services, canCreate OrElse canEdit), Form))}
    End Sub

    Public ReadOnly Property Items As IReadOnlyList(Of ShellItem) Implements IShellModule.Items
        Get
            Return _items
        End Get
    End Property
End Class
