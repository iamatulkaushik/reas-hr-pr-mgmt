Imports System.Globalization
Imports Revolution.Core
Imports Revolution.Modules.Employees

''' <summary>
''' TDS declaration use cases (Form 124). Needs the Tds plan feature and Payroll permissions: View to read, Create for a new declaration, Edit to change one
''' or to submit it, Approve to lock it, Reopen to take it back. The landlord PAN is not collected (the Owner handles it outside the app, 2026-12-27); PANs stored earlier stay in the database untouched.
''' A save writes the header, items, rent rows and previous employer in ONE database transaction. Audit text holds no amount.
''' </summary>
Public NotInheritable Class TdsDeclarationService
    Private Const NotAllowed As String = "You are not allowed to do this."

    Private ReadOnly _repository As ITdsRepository
    Private ReadOnly _crypto As IFieldCrypto
    Private ReadOnly _permissions As IPermissionService
    Private ReadOnly _entitlements As IEntitlementService
    Private ReadOnly _audit As IAuditService
    Private ReadOnly _session As ISessionContext

    Public Sub New(repository As ITdsRepository, crypto As IFieldCrypto, permissions As IPermissionService, entitlements As IEntitlementService,
                   audit As IAuditService, session As ISessionContext)
        If repository Is Nothing Then Throw New ArgumentNullException(NameOf(repository))
        If crypto Is Nothing Then Throw New ArgumentNullException(NameOf(crypto))
        If permissions Is Nothing Then Throw New ArgumentNullException(NameOf(permissions))
        If entitlements Is Nothing Then Throw New ArgumentNullException(NameOf(entitlements))
        If audit Is Nothing Then Throw New ArgumentNullException(NameOf(audit))
        If session Is Nothing Then Throw New ArgumentNullException(NameOf(session))
        _repository = repository
        _crypto = crypto
        _permissions = permissions
        _entitlements = entitlements
        _audit = audit
        _session = session
    End Sub

    ''' <summary>The declaration with items, rent and previous employer, or a success with Nothing when the employee has none for the year.</summary>
    Public Function GetDeclaration(employeeId As Integer, financialYear As Integer) As OperationResult(Of TdsDeclarationBundle)
        Dim allowed As OperationResult = CheckAccess(PermissionAction.View)
        If Not allowed.Succeeded Then Return OperationResult(Of TdsDeclarationBundle).Fail(allowed.Message)
        Try
            Dim header As TdsDeclarationHeader = _repository.GetDeclaration(employeeId, financialYear)
            If header Is Nothing Then Return OperationResult(Of TdsDeclarationBundle).Ok(Nothing)
            Return OperationResult(Of TdsDeclarationBundle).Ok(New TdsDeclarationBundle(header, _repository.ListItems(header.DeclarationId),
                                                                                         _repository.ListRents(header.DeclarationId), _repository.GetPrevEmployer(header.DeclarationId)))
        Catch ex As PayrollRuleException
            Return OperationResult(Of TdsDeclarationBundle).Fail(ex.Message)
        End Try
    End Function

    ''' <summary>Saves the whole declaration. Returns the declaration id.</summary>
    Public Function Save(employeeId As Integer, financialYear As Integer, regime As TdsRegime, items As IReadOnlyList(Of TdsItem),
                         rents As IReadOnlyList(Of TdsRentInput), prev As TdsPrevEmployer) As OperationResult(Of Integer)
        Dim user As UserSession = _session.Current
        If user Is Nothing Then Return OperationResult(Of Integer).Fail(NotAllowed)
        Dim existing As TdsDeclarationHeader
        Try
            existing = _repository.GetDeclaration(employeeId, financialYear)
        Catch ex As PayrollRuleException
            Return OperationResult(Of Integer).Fail(ex.Message)
        End Try
        Dim allowed As OperationResult = CheckAccess(If(existing Is Nothing, PermissionAction.Create, PermissionAction.Edit))
        If Not allowed.Succeeded Then Return OperationResult(Of Integer).Fail(allowed.Message)
        If existing IsNot Nothing AndAlso existing.Status = TdsDeclarationStatus.Locked Then
            Return OperationResult(Of Integer).Fail("The declaration is locked. Reopen it before changing it.")
        End If
        Dim check As OperationResult = ValidateAll(employeeId, financialYear, regime, items, rents, prev)
        If Not check.Succeeded Then Return OperationResult(Of Integer).Fail(check.Message)
        Dim id As Integer
        Try
            ' One database transaction for the header, items, rent rows and previous employer: a failure leaves the old declaration as it was.
            id = _repository.SaveAll(employeeId, financialYear, regime, items, rents, prev)
        Catch ex As PayrollRuleException
            Return OperationResult(Of Integer).Fail(ex.Message)
        End Try
        Dim logged As OperationResult = _audit.Record(New AuditEntry(ModuleKey.Payroll, If(existing Is Nothing, "TdsDeclaration.Add", "TdsDeclaration.Edit"), "TdsDeclaration",
                                                                      id.ToString(CultureInfo.InvariantCulture), $"Employee {employeeId.ToString(CultureInfo.InvariantCulture)}, year {financialYear.ToString(CultureInfo.InvariantCulture)}."))
        If Not logged.Succeeded Then Return OperationResult(Of Integer).Fail("The declaration is saved, but the audit entry failed: " & logged.Message)
        Return OperationResult(Of Integer).Ok(id)
    End Function

    ''' <summary>Moves the declaration: Submitted needs Edit, Locked needs Approve, back to Draft or Submitted needs Reopen.</summary>
    Public Function SetStatus(employeeId As Integer, financialYear As Integer, status As TdsDeclarationStatus) As OperationResult
        Dim user As UserSession = _session.Current
        If user Is Nothing Then Return OperationResult.Fail(NotAllowed)
        Dim header As TdsDeclarationHeader
        Try
            header = _repository.GetDeclaration(employeeId, financialYear)
        Catch ex As PayrollRuleException
            Return OperationResult.Fail(ex.Message)
        End Try
        If header Is Nothing Then Return OperationResult.Fail("Declaration not found.")
        Dim allowed As OperationResult = CheckAccess(ActionFor(header.Status, status))
        If Not allowed.Succeeded Then Return allowed
        Try
            _repository.SetStatus(header.DeclarationId, status)
        Catch ex As PayrollRuleException
            Return OperationResult.Fail(ex.Message)
        End Try
        Return _audit.Record(New AuditEntry(ModuleKey.Payroll, "TdsDeclaration.Status", "TdsDeclaration", header.DeclarationId.ToString(CultureInfo.InvariantCulture),
                                            $"From {header.Status} to {status}."))
    End Function

    Private Shared Function ActionFor(current As TdsDeclarationStatus, target As TdsDeclarationStatus) As PermissionAction
        If target = TdsDeclarationStatus.Locked Then Return PermissionAction.Approve
        Return If(target < current, PermissionAction.Reopen, PermissionAction.Edit)
    End Function

    Private Shared Function ValidateAll(employeeId As Integer, financialYear As Integer, regime As TdsRegime, items As IReadOnlyList(Of TdsItem),
                                        rents As IReadOnlyList(Of TdsRentInput), prev As TdsPrevEmployer) As OperationResult
        If employeeId <= 0 Then Return OperationResult.Fail("Pick an employee.")
        If financialYear < 2000 OrElse financialYear > 2200 Then Return OperationResult.Fail("The financial year is not valid.")
        If regime <> TdsRegime.Old AndAlso regime <> TdsRegime.New Then Return OperationResult.Fail("Pick the tax regime.")
        Dim checks As OperationResult = TdsDeclarationValidator.ValidateItems(items)
        If Not checks.Succeeded Then Return checks
        checks = TdsDeclarationValidator.ValidateRents(rents, financialYear)
        If Not checks.Succeeded Then Return checks
        Return TdsDeclarationValidator.ValidatePrevEmployer(prev)
    End Function

    Private Function CheckAccess(action As PermissionAction) As OperationResult
        If Not _entitlements.IsEnabled(PlanFeature.Tds) Then
            Return OperationResult.Fail("TDS is not part of your plan.")
        End If
        If Not _permissions.IsAllowed(ModuleKey.Payroll, action) Then
            Return OperationResult.Fail(NotAllowed)
        End If
        Return OperationResult.Ok()
    End Function
End Class
