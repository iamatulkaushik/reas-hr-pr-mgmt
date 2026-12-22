Imports System.Windows.Forms
Imports Revolution.UI.Common

''' <summary>The Master, Company entries Basic and Statutory (view and change the company details) and Shut (closes the open company for good). Shown to a user with View on Security; the service and the database let only an Associate who works on the company do it.</summary>
Public NotInheritable Class CompanyAdminShellModule
    Implements IShellModule

    Private ReadOnly _items As IReadOnlyList(Of ShellItem)

    Public Sub New(admin As IAssociateAdminService, session As ISessionContext, companyName As Func(Of String),
                   profile As ICompanyProfileService, permissions As IPermissionService, rules As Func(Of String, System.Data.DataTable))
        If admin Is Nothing Then Throw New ArgumentNullException(NameOf(admin))
        If session Is Nothing Then Throw New ArgumentNullException(NameOf(session))
        If companyName Is Nothing Then Throw New ArgumentNullException(NameOf(companyName))
        If profile Is Nothing Then Throw New ArgumentNullException(NameOf(profile))
        If permissions Is Nothing Then Throw New ArgumentNullException(NameOf(permissions))
        If rules Is Nothing Then Throw New ArgumentNullException(NameOf(rules))
        _items = New List(Of ShellItem) From {
            New ShellItem(New MenuEntry("company.basic", "Master", "Basic", ModuleKey.Masters, sortOrder:=0),
                          Function() CType(New CompanyProfileForm(profile, CompanyProfileForm.ProfileMode.Basic, permissions.IsAllowed(ModuleKey.Masters, PermissionAction.Edit)), Form)),
            New ShellItem(New MenuEntry("company.statutory", "Master", "Statutory", ModuleKey.Masters, sortOrder:=0),
                          Function() CType(New CompanyProfileForm(profile, CompanyProfileForm.ProfileMode.Statutory, permissions.IsAllowed(ModuleKey.Masters, PermissionAction.Edit)), Form)),
            New ShellItem(New MenuEntry("company.rates", "Master", "Statutory Rates", ModuleKey.Masters, sortOrder:=0),
                          Function() CType(New StatutoryRulesForm(rules), Form)),
            New ShellItem(New MenuEntry("company.shut", "Master", "Shut", ModuleKey.Security, sortOrder:=0),
                          Function() CType(New CloseCompanyForm(admin, session.Current.CompanyId, companyName()), Form))
        }
    End Sub

    Public ReadOnly Property Items As IReadOnlyList(Of ShellItem) Implements IShellModule.Items
        Get
            Return _items
        End Get
    End Property
End Class
