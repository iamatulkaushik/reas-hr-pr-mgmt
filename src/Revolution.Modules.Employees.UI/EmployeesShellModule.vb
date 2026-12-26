Imports System.Windows.Forms
Imports Revolution.Modules.Employees

''' <summary>The Employees module's menu items for the shell (ADR 0016). Employee screens are added here as they ship.</summary>
Public NotInheritable Class EmployeesShellModule
    Implements IShellModule

    Private Const MastersGroup As String = "Masters"
    Public Const BulkMultipleKey As String = "employees.bulk.multiple"
    Public Const BulkImportKey As String = "employees.bulk.import"
    Private Const BulkMultipleSort As Integer = 210
    Private Const BulkImportSort As Integer = 220
    Public Const AddKey As String = "employees.add"
    Public Const ExitKey As String = "employees.exit"
    Public Const EducationKey As String = "employees.education"
    Private Const EducationSort As Integer = 230
    Public Const DeleteKey As String = "employees.delete"
    Private Const DeleteSort As Integer = 290
    Private Const ExitSort As Integer = 280

    Private ReadOnly _services As EmployeesServices
    Private ReadOnly _permissions As IPermissionService
    Private ReadOnly _importer As ITableImporter
    Private ReadOnly _exporter As ITableExporter
    Private ReadOnly _session As ISessionContext
    Private ReadOnly _openSettlement As Action(Of Integer, Date)
    Private ReadOnly _includeEducationAndDelete As Boolean
    Private ReadOnly _companyName As Func(Of String)
    Private ReadOnly _items As IReadOnlyList(Of ShellItem)

    Public Sub New(services As EmployeesServices, permissions As IPermissionService)
        Me.New(services, permissions, Nothing, Nothing, Nothing)
    End Sub

    ''' <summary>
    ''' With an importer, an exporter and the session, the Multiple Employee, Bulk Import Employee and Disable / Retire screens are offered too ("employees.bulk.multiple", "employees.bulk.import" and "employees.exit"); with includeEducationAndDelete also the Education and Delete screens ("employees.education" and "employees.delete"), which need their own menu layout lines first.
    ''' Without them those screens are not offered, and the menu layout keeps them as planned.
    ''' </summary>
    Public Sub New(services As EmployeesServices, permissions As IPermissionService, importer As ITableImporter, exporter As ITableExporter, session As ISessionContext,
                   Optional openSettlement As Action(Of Integer, Date) = Nothing, Optional includeEducationAndDelete As Boolean = False,
                   Optional companyName As Func(Of String) = Nothing)
        If services Is Nothing Then Throw New ArgumentNullException(NameOf(services))
        If permissions Is Nothing Then Throw New ArgumentNullException(NameOf(permissions))
        _services = services
        _permissions = permissions
        _importer = importer
        _exporter = exporter
        _session = session
        _openSettlement = openSettlement
        _includeEducationAndDelete = includeEducationAndDelete
        _companyName = companyName
        _items = BuildItems()
    End Sub

    Public ReadOnly Property Items As IReadOnlyList(Of ShellItem) Implements IShellModule.Items
        Get
            Return _items
        End Get
    End Property

    Private Function BuildItems() As IReadOnlyList(Of ShellItem)
        Dim items As New List(Of ShellItem) From {
            New ShellItem(MasterEntry("masters.employee", "Employee", 5), Function() CType(New EmployeeForm(_services, CanEditEmployees()), Form)),
            New ShellItem(EmployeeEntry(AddKey, "Single Employee", 200), Function() CType(New employee(_services, CanEditEmployees()), Form)),
            New ShellItem(MasterEntry("masters.factory", "Factory", 10), Function() CType(New FactoryForm(_services, CanEditMasters()), Form)),
            New ShellItem(MasterEntry("masters.department", "Department", 20), Function() CType(New department(_services, CanEditMasters(), If(_companyName Is Nothing, String.Empty, _companyName())), Form)),
            New ShellItem(MasterEntry("masters.designation", "Designation", 30), Function() CType(New DesignationForm(_services, CanEditMasters()), Form))}
        If _importer IsNot Nothing AndAlso _exporter IsNot Nothing AndAlso _session IsNot Nothing Then
            items.Add(New ShellItem(EmployeeEntry(BulkMultipleKey, "Multiple Employee", BulkMultipleSort), Function() BulkForm("Multiple Employee", False)))
            items.Add(New ShellItem(EmployeeEntry(BulkImportKey, "Bulk Import Employee", BulkImportSort), Function() BulkForm("Bulk Import Employee", True)))
            If _includeEducationAndDelete Then
                items.Add(New ShellItem(EmployeeEntry(EducationKey, "Education", EducationSort), Function() CType(New EmployeeEducationForm(_services, CanEditEmployees()), Form)))
                items.Add(New ShellItem(EmployeeEntry(DeleteKey, "Delete", DeleteSort), Function() CType(New EmployeeDeleteForm(_services, _permissions.IsAllowed(ModuleKey.Employees, PermissionAction.Delete)), Form)))
            End If
            items.Add(New ShellItem(EmployeeEntry(ExitKey, "Disable / Retire", ExitSort), Function() CType(New EmployeeExitForm(_services, CanEditEmployees(), _permissions.IsAllowed(ModuleKey.Employees, PermissionAction.Approve), _openSettlement), Form)))
        End If
        Return items
    End Function

    Private Function BulkForm(title As String, startWithFile As Boolean) As Form
        Dim user As String = If(_session.Current Is Nothing, String.Empty, _session.Current.UserName)
        Return New BulkEntryForm(title, EmployeeBulkTemplate.Build(), _services.CreateBulkHandler(), _importer, _exporter, startWithFile, user)
    End Function

    Private Shared Function EmployeeEntry(key As String, title As String, sortOrder As Integer) As MenuEntry
        Return New MenuEntry(key, MastersGroup, title, ModuleKey.Employees, PlanFeature.Employees, sortOrder)
    End Function

    Private Shared Function MasterEntry(key As String, title As String, sortOrder As Integer) As MenuEntry
        Return New MenuEntry(key, MastersGroup, title, ModuleKey.Masters, PlanFeature.Employees, sortOrder)
    End Function

    Private Function CanEditEmployees() As Boolean
        Return _permissions.IsAllowed(ModuleKey.Employees, PermissionAction.Edit) OrElse
               _permissions.IsAllowed(ModuleKey.Employees, PermissionAction.Create)
    End Function

    ''' <summary>Create and Edit are checked again in the service. This only enables or disables the buttons.</summary>
    Private Function CanEditMasters() As Boolean
        Return _permissions.IsAllowed(ModuleKey.Masters, PermissionAction.Edit) OrElse
               _permissions.IsAllowed(ModuleKey.Masters, PermissionAction.Create)
    End Function
End Class
