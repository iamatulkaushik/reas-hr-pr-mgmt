Imports System.Windows.Forms
Imports Revolution.Modules.Payroll

''' <summary>The Payroll module's menu items for the shell (ADR 0016): the three statutory and bank file exports (ADR 0019) and the full and final screen.</summary>
Public NotInheritable Class PayrollShellModule
    Implements IShellModule

    Private Const PayrollGroup As String = "Payroll"
    Private Const EcrSort As Integer = 400
    Private Const EsicSort As Integer = 410
    Private Const BankSort As Integer = 420
    Private Const FnfSort As Integer = 500
    Private Const RunSort As Integer = 480
    Private Const PayslipSort As Integer = 490
    Private Const LeaveSort As Integer = 510
    Private Const LeaveAccrualSort As Integer = 515
    Private Const LoanSort As Integer = 470
    Private Const TdsSort As Integer = 460
    Private Const LockSort As Integer = 485
    Private Const BonusSort As Integer = 486
    Private Const PackSort As Integer = 405

    Private ReadOnly _items As IReadOnlyList(Of ShellItem)

    Public Sub New(services As PayrollServices, permissions As IPermissionService)
        If services Is Nothing Then Throw New ArgumentNullException(NameOf(services))
        If permissions Is Nothing Then Throw New ArgumentNullException(NameOf(permissions))
        _items = New List(Of ShellItem) From {
            New ShellItem(New MenuEntry("payroll.export.ecr", PayrollGroup, "ECR file (EPFO)", ModuleKey.Statutory, PlanFeature.EpfEsi, EcrSort),
                          Function() CType(New PayrollExportForm(services, PayrollFileKind.Ecr, CanExport(permissions, ModuleKey.Statutory)), Form)),
            New ShellItem(New MenuEntry("payroll.export.esic", PayrollGroup, "ESIC upload sheet", ModuleKey.Statutory, PlanFeature.EpfEsi, EsicSort),
                          Function() CType(New PayrollExportForm(services, PayrollFileKind.Esic, CanExport(permissions, ModuleKey.Statutory)), Form)),
            New ShellItem(New MenuEntry("payroll.export.bank", PayrollGroup, "Bank file", ModuleKey.Payroll, PlanFeature.BankFiles, BankSort),
                          Function() CType(New PayrollExportForm(services, PayrollFileKind.BankFile, CanExport(permissions, ModuleKey.Payroll)), Form)),
            New ShellItem(New MenuEntry("payroll.pack", PayrollGroup, "Monthly Pack", ModuleKey.Statutory, PlanFeature.EpfEsi, PackSort),
                          Function() CType(New MonthlyPackForm(services, CanChange(permissions)), Form)),
            New ShellItem(New MenuEntry("payroll.tds", PayrollGroup, "Income tax declaration", ModuleKey.Payroll, PlanFeature.Tds, TdsSort),
                          Function() CType(New TdsDeclarationForm(services), Form)),
            New ShellItem(New MenuEntry("payroll.loans", PayrollGroup, "Loans", ModuleKey.Payroll, PlanFeature.Loans, LoanSort),
                          Function() CType(New LoansForm(services), Form)),
            New ShellItem(New MenuEntry("payroll.run", PayrollGroup, "Payroll run", ModuleKey.Payroll, PlanFeature.BasicPayroll, RunSort),
                          Function() CType(New PayrollRunForm(services), Form)),
            New ShellItem(New MenuEntry("payroll.lock", PayrollGroup, "Lock payroll", ModuleKey.Payroll, PlanFeature.BasicPayroll, LockSort),
                          Function() CType(New PayrollLockForm(services), Form)),
            New ShellItem(New MenuEntry("payroll.bonus", PayrollGroup, "Bonuses", ModuleKey.Payroll, PlanFeature.BasicPayroll, BonusSort),
                          Function() CType(New BonusRunForm(services), Form)),
            New ShellItem(New MenuEntry("payroll.payslips", PayrollGroup, "Payslips", ModuleKey.Payroll, PlanFeature.Payslips, PayslipSort),
                          Function() CType(New PayslipListForm(services), Form)),
            New ShellItem(New MenuEntry("payroll.leave", PayrollGroup, "Leave ledger", ModuleKey.Payroll, PlanFeature.FullAndFinal, LeaveSort),
                          Function() CType(New LeaveLedgerForm(services), Form)),
            New ShellItem(New MenuEntry("payroll.leaveaccrual", PayrollGroup, "Leave accrual", ModuleKey.Payroll, PlanFeature.FullAndFinal, LeaveAccrualSort),
                          Function() CType(New LeaveAccrualForm(services), Form)),
            New ShellItem(New MenuEntry("payroll.fnf", PayrollGroup, "Full and final", ModuleKey.Payroll, PlanFeature.FullAndFinal, FnfSort),
                          Function() CType(New FnfForm(services), Form))}
    End Sub

    ''' <summary>Opens Full and final for one employee who has left (change request 0037).</summary>
    Public Shared Sub ShowSettlement(services As PayrollServices, employeeId As Integer)
        Using screen As New FnfForm(services)
            AddHandler screen.Shown, Sub(sender, e) screen.OpenForEmployee(employeeId)
            screen.ShowDialog()
        End Using
    End Sub

    ''' <summary>Only enables or disables the button. The service checks Export again.</summary>
    Private Shared Function CanExport(permissions As IPermissionService, moduleKey As ModuleKey) As Boolean
        Return permissions.IsAllowed(moduleKey, PermissionAction.Export)
    End Function

    ''' <summary>Only enables or disables the buttons. The service checks Create or Edit again.</summary>
    Private Shared Function CanChange(permissions As IPermissionService) As Boolean
        Return permissions.IsAllowed(ModuleKey.Statutory, PermissionAction.Create) OrElse permissions.IsAllowed(ModuleKey.Statutory, PermissionAction.Edit)
    End Function

    Public ReadOnly Property Items As IReadOnlyList(Of ShellItem) Implements IShellModule.Items
        Get
            Return _items
        End Get
    End Property
End Class
