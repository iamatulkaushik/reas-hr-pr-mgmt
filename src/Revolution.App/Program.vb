Imports System.Windows.Forms
Imports Microsoft.Data.SqlClient
Imports Revolution.Data
Imports Revolution.Modules.Arrears
Imports Revolution.Modules.Arrears.UI
Imports Revolution.Modules.Assets
Imports Revolution.Modules.Assets.UI
Imports Revolution.Modules.Attendance
Imports Revolution.Modules.Attendance.UI
Imports Revolution.Modules.Employees
Imports Revolution.Modules.Employees.UI
Imports Revolution.Modules.Expenses
Imports Revolution.Modules.Expenses.UI
Imports Revolution.Modules.Payroll
Imports Revolution.Modules.Payroll.UI
Imports Revolution.Reports
Imports Revolution.Reports.UI
Imports Revolution.Services
Imports Revolution.UI.Common

Public Module Program
    <STAThread>
    Public Sub Main()
        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2)
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)

        Dim connection = AppSettings.LoadConnectionString()
        If String.IsNullOrWhiteSpace(connection) Then
            ShowStartupError("appsettings.json is missing or has no ConnectionStrings:Hrms setting. Copy appsettings.example.json and edit it.")
            Return
        End If

        Dim built = AppServices.Build(connection, DpapiFieldKeyStore.DefaultPath())
        If Not built.Succeeded Then
            ShowStartupError(built.Message)
            Return
        End If
        Dim services = built.Value
        Dim modules = BuildModules(services)
        Dim serverInfo = DescribeServer(connection)

        Dim signedOut As Boolean
        Do
            If Not SignInAndSelectCompany(services) Then
                Return
            End If
            Using shell As New ShellForm(services, modules, serverInfo)
                Application.Run(shell)
                signedOut = shell.SignOutRequested
            End Using
            If signedOut Then
                services.Session.SignOut()
            End If
        Loop While signedOut
    End Sub

    ''' <summary>
    ''' Feature modules are composed here and offer their screens to MenuLayoutModule, which places them in the menu.
    ''' A new module is added to the sources list (ADR 0016); its menu positions are set in MenuLayoutModule.
    ''' </summary>
    Private Function BuildModules(services As AppServices) As List(Of IShellModule)
        Dim employees = EmployeesModule.Compose(services.Host)
        Dim payroll = PayrollModule.Compose(services.Host, employees.Export)
        Dim sources As New List(Of IShellModule) From {
            New EmployeesShellModule(employees, services.Permissions, New ExcelTableImporter(), services.Host.Exporter, services.Session,
                openSettlement:=Sub(employeeId, exitDate) OpenSettlement(services, payroll, employeeId), includeEducationAndDelete:=True,
                companyName:=Function() CurrentCompanyName(services)),
            New AttendanceShellModule(AttendanceModule.Compose(services.Host), services.Permissions, New ExcelTableImporter(), services.Host.Exporter, services.Session),
            New PayrollShellModule(payroll, services.Permissions),
            New ArrearsShellModule(ArrearsModule.Compose(services.Host, employees.Export)),
            New ExpensesShellModule(ExpensesModule.Compose(services.Host), services.Permissions),
            New AssetsShellModule(AssetsModule.Compose(services.Host)),
            New ReportsShellModule(New SqlReportDataSource(services.Factory), Function() services.Entitlements.IsEnabled(PlanFeature.Tds)),
            New CompanyAdminShellModule(services.AssociateAdmin, services.Session, Function() CurrentCompanyName(services),
                New CompanyProfileService(New SqlCompanyProfileRepository(services.Factory), services.Permissions, services.Audit, services.Session), services.Permissions,
                AddressOf New SqlStatutoryRuleReader(services.Factory).Load)}
        Dim layout As New MenuLayoutModule(sources)
        Return New List(Of IShellModule) From {
            layout,
            New LicenceShellModule(services.LicenceAdmin, services.LicenceIssue),
            New ReferenceSetupShellModule(New SqlReferenceSetupRepository(services.Factory)),
            New UserAdminShellModule(services.UserPasswordAdmin, services.Session),
            New IconMapShellModule(Function() layout.Items, Function() sources.SelectMany(Function(m) m.Items).ToList(), services.Permissions)}
    End Function

    ''' <summary>The button on Disable / Retire skips the menu, so the menu's plan and role checks are repeated here.</summary>
    Private Sub OpenSettlement(services As AppServices, payroll As PayrollServices, employeeId As Integer)
        If Not services.Entitlements.IsEnabled(PlanFeature.FullAndFinal) OrElse
                Not services.Permissions.IsAllowed(ModuleKey.Payroll, PermissionAction.View) Then
            MessageBox.Show("Full and final is not available for your plan or role.", "Revolution HRMS", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        PayrollShellModule.ShowSettlement(payroll, employeeId)
    End Sub

    Private Function CurrentCompanyName(services As AppServices) As String
        Dim companies = services.Auth.ListCompanies()
        Dim current = services.Session.Current
        If current Is Nothing OrElse Not companies.Succeeded Then
            Return String.Empty
        End If
        Dim match = companies.Value.FirstOrDefault(Function(c) c.CompanyId = current.CompanyId)
        Return If(match Is Nothing, String.Empty, match.CompanyName)
    End Function

    ''' <summary>Login, then the company picker for a user who works on several companies. False when the user cancels.</summary>
    Private Function SignInAndSelectCompany(services As AppServices) As Boolean
        Using login As New LoginForm1(services.Auth, services.Session)
            If login.ShowDialog() <> DialogResult.OK Then
                Return False
            End If
        End Using
        If services.Session.Current.Role = UserRole.Associate AndAlso services.Session.Current.CompanyId = 0 Then
            Using picker As New CompanySelection(services.Auth, services.AssociateAdmin)
                Return picker.ShowDialog() = DialogResult.OK
            End Using
        End If
        Return True
    End Function

    ''' <summary>Server and database name for the status bar. Only these two parts of the connection string are shown, never the password.</summary>
    Private Function DescribeServer(connection As String) As String
        Try
            Dim builder As New SqlConnectionStringBuilder(connection)
            Return $"{builder.DataSource} / {builder.InitialCatalog}"
        Catch ex As ArgumentException
            Return "unknown"
        End Try
    End Function

    Private Sub ShowStartupError(message As String)
        MessageBox.Show(message, "Revolution HRMS", MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub
End Module
