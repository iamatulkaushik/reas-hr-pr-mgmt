''' <summary>Reads and saves the open company's name and employer details (mst.usp_CompanyBasic_Get and _Save). The company comes from the session, never from a parameter.</summary>
Public Interface ICompanyProfileRepository
    ''' <summary>The open company's details, or Nothing when the company is not found.</summary>
    Function [Get]() As NewCompanyDetails
    ''' <summary>Saves the name and details of the open company in one transaction. Rule failures come back as a failed result.</summary>
    Function Save(details As NewCompanyDetails) As OperationResult
    Function ListStates() As IReadOnlyList(Of StateOption)
End Interface
