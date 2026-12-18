''' <summary>What an Associate does about companies: create one, create the Owner login for one. Needs Create on Security.</summary>
Public Interface IAssociateAdminService
    Function CreateCompany(companyName As String) As OperationResult(Of Integer)
    ''' <summary>Creates a company with its employer details (name required, the rest optional). Details are cleaned and checked first.</summary>
    Function CreateCompany(details As NewCompanyDetails) As OperationResult(Of Integer)
    Function ListStates() As OperationResult(Of IReadOnlyList(Of StateOption))
    ''' <summary>Closes the open company for good (reason of 5 to 200 characters). It cannot be opened again.</summary>
    Function CloseCompany(companyId As Integer, reason As String) As OperationResult
    Function CreateOwner(companyId As Integer, userName As String, temporaryPassword As String) As OperationResult(Of Integer)
End Interface
