Imports Revolution.Core

''' <summary>An in-memory company profile for the service tests.</summary>
Public NotInheritable Class FakeCompanyProfileRepository
    Implements ICompanyProfileRepository

    Public Property Stored As New NewCompanyDetails With {.CompanyName = "Gamma Foods", .LegalName = "Gamma Foods Pvt Ltd", .EmployeeCodePrefix = "GF"}
    Public Property Saves As New List(Of NewCompanyDetails)()

    Public Function [Get]() As NewCompanyDetails Implements ICompanyProfileRepository.[Get]
        Return Stored
    End Function

    Public Function Save(details As NewCompanyDetails) As OperationResult Implements ICompanyProfileRepository.Save
        Saves.Add(details)
        Stored = details
        Return OperationResult.Ok()
    End Function

    Public Function ListStates() As IReadOnlyList(Of StateOption) Implements ICompanyProfileRepository.ListStates
        Return New List(Of StateOption) From {New StateOption(6, "Haryana")}
    End Function
End Class
