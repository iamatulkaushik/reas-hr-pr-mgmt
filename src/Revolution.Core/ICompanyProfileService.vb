''' <summary>Master > Company > Basic and Statutory: view and change the open company's name and employer details. View on Masters to read, Edit on Masters to save.</summary>
Public Interface ICompanyProfileService
    Function Load() As OperationResult(Of NewCompanyDetails)
    ''' <summary>Cleans and checks the details, then saves them and records an audit entry.</summary>
    Function Save(details As NewCompanyDetails) As OperationResult
    Function ListStates() As OperationResult(Of IReadOnlyList(Of StateOption))
End Interface
