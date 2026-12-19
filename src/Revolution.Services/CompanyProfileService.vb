''' <summary>
''' Company Basic and Statutory for the open company. View on Masters reads, Edit on Masters saves. Details are cleaned and checked with the same rules as a new
''' company (CompanyDetailsValidator) before they reach the database. The audit entry holds the company name only, no registration numbers.
''' </summary>
Public NotInheritable Class CompanyProfileService
    Implements ICompanyProfileService

    Private ReadOnly _repository As ICompanyProfileRepository
    Private ReadOnly _permissions As IPermissionService
    Private ReadOnly _audit As IAuditService
    Private ReadOnly _session As ISessionContext

    Public Sub New(repository As ICompanyProfileRepository, permissions As IPermissionService, audit As IAuditService, session As ISessionContext)
        If repository Is Nothing Then Throw New ArgumentNullException(NameOf(repository))
        If permissions Is Nothing Then Throw New ArgumentNullException(NameOf(permissions))
        If audit Is Nothing Then Throw New ArgumentNullException(NameOf(audit))
        If session Is Nothing Then Throw New ArgumentNullException(NameOf(session))
        _repository = repository
        _permissions = permissions
        _audit = audit
        _session = session
    End Sub

    Public Function Load() As OperationResult(Of NewCompanyDetails) Implements ICompanyProfileService.Load
        If Not _permissions.IsAllowed(ModuleKey.Masters, PermissionAction.View) Then
            Return OperationResult(Of NewCompanyDetails).Fail("You do not have permission to view the company details.")
        End If
        Dim details = _repository.[Get]()
        If details Is Nothing Then
            Return OperationResult(Of NewCompanyDetails).Fail("The company was not found.")
        End If
        Return OperationResult(Of NewCompanyDetails).Ok(details)
    End Function

    Public Function Save(details As NewCompanyDetails) As OperationResult Implements ICompanyProfileService.Save
        If Not _permissions.IsAllowed(ModuleKey.Masters, PermissionAction.Edit) Then
            Return OperationResult.Fail("You do not have permission to change the company details.")
        End If
        If details Is Nothing Then
            Return OperationResult.Fail("Enter the company details.")
        End If
        Dim clean = CompanyDetailsValidator.Normalise(details)
        Dim problems = CompanyDetailsValidator.Check(clean)
        If problems.Count > 0 Then
            Return OperationResult.Fail(problems(0).Message)
        End If
        Dim saved = _repository.Save(clean)
        If saved.Succeeded Then
            Dim companyId = If(_session.Current Is Nothing, 0, _session.Current.CompanyId)
            _audit.Record(New AuditEntry(ModuleKey.Masters, "CompanyProfileSaved", "Company", companyId.ToString(Globalization.CultureInfo.InvariantCulture), clean.CompanyName))
        End If
        Return saved
    End Function

    Public Function ListStates() As OperationResult(Of IReadOnlyList(Of StateOption)) Implements ICompanyProfileService.ListStates
        If Not _permissions.IsAllowed(ModuleKey.Masters, PermissionAction.View) Then
            Return OperationResult(Of IReadOnlyList(Of StateOption)).Fail("You do not have permission to view the company details.")
        End If
        Return OperationResult(Of IReadOnlyList(Of StateOption)).Ok(_repository.ListStates())
    End Function
End Class
