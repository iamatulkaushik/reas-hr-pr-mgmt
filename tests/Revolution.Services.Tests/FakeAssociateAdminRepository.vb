Imports Revolution.Core

Friend NotInheritable Class FakeAssociateAdminRepository
    Implements IAssociateAdminRepository

    Public Property CompaniesCreated As New List(Of String)()
    Public Property OwnersCreated As New List(Of String)()
    Public Property LastOwnerCompanyId As Integer
    Public Property LastHash As Byte()
    Public Property TakenUserName As String = "taken"
    Public Property NextId As Integer = 41
    Public Property ClosedCompanies As New List(Of String)()
    Public Property DetailsCreated As New List(Of NewCompanyDetails)()
    Public Property States As New List(Of StateOption)() From {New StateOption(6, "Haryana"), New StateOption(7, "Delhi")}

    Public Function CreateCompany(companyName As String) As OperationResult(Of Integer) Implements IAssociateAdminRepository.CreateCompany
        CompaniesCreated.Add(companyName)
        NextId += 1
        Return OperationResult(Of Integer).Ok(NextId)
    End Function

    Public Function CreateCompany(details As NewCompanyDetails) As OperationResult(Of Integer) Implements IAssociateAdminRepository.CreateCompany
        DetailsCreated.Add(details)
        NextId += 1
        Return OperationResult(Of Integer).Ok(NextId)
    End Function

    Public Function ListStates() As IReadOnlyList(Of StateOption) Implements IAssociateAdminRepository.ListStates
        Return States
    End Function

    Public Function CloseCompany(companyId As Integer, reason As String) As OperationResult Implements IAssociateAdminRepository.CloseCompany
        ClosedCompanies.Add($"{companyId}:{reason}")
        Return OperationResult.Ok()
    End Function

    Public Function CreateOwner(companyId As Integer, userName As String, passwordHash As Byte(), passwordSalt As Byte(),
                                iterations As Integer) As OperationResult(Of Integer) Implements IAssociateAdminRepository.CreateOwner
        If String.Equals(userName, TakenUserName, StringComparison.OrdinalIgnoreCase) Then
            Return OperationResult(Of Integer).Fail("That user name is already taken.")
        End If
        OwnersCreated.Add(userName)
        LastOwnerCompanyId = companyId
        LastHash = passwordHash
        NextId += 1
        Return OperationResult(Of Integer).Ok(NextId)
    End Function
End Class
