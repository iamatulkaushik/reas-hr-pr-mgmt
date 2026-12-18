''' <summary>What an Associate enters when creating a company: the name and the employer details that reports, returns and challans print. Only the name is required.</summary>
Public NotInheritable Class NewCompanyDetails
    Public Property CompanyName As String = String.Empty
    Public Property LegalName As String = String.Empty
    Public Property AddressLine1 As String = String.Empty
    Public Property AddressLine2 As String = String.Empty
    Public Property City As String = String.Empty
    Public Property StateId As Integer?
    Public Property Pincode As String = String.Empty
    Public Property Pan As String = String.Empty
    Public Property Tan As String = String.Empty
    Public Property Gstin As String = String.Empty
    Public Property EpfEstablishmentCode As String = String.Empty
    Public Property EsiEmployerCode As String = String.Empty
    Public Property PtRegistrationNo As String = String.Empty
    Public Property EmployeeCodePrefix As String = "EMP"
End Class
