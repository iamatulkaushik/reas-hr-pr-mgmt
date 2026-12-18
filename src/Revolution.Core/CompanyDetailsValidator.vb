Imports System.Globalization
Imports System.Text.RegularExpressions

''' <summary>Cleans and checks the details of a new company. The same rules run in the dialog and in the service, so a wrong format never reaches the database.</summary>
Public NotInheritable Class CompanyDetailsValidator
    Private Const MaxNameLength As Integer = 200
    Private Const MaxAddressLength As Integer = 150
    Private Const MaxCityLength As Integer = 100
    Private Const MaxCodeLength As Integer = 30
    Private Const DefaultPrefix As String = "EMP"
    Private Const GstinStateDigits As Integer = 2
    Private Const GstinPanStart As Integer = 2
    Private Const PanLength As Integer = 10

    Private Shared ReadOnly PincodePattern As New Regex("^[1-9][0-9]{5}$", RegexOptions.CultureInvariant Or RegexOptions.Compiled)
    Private Shared ReadOnly PanPattern As New Regex("^[A-Z]{5}[0-9]{4}[A-Z]$", RegexOptions.CultureInvariant Or RegexOptions.Compiled)
    Private Shared ReadOnly TanPattern As New Regex("^[A-Z]{4}[0-9]{5}[A-Z]$", RegexOptions.CultureInvariant Or RegexOptions.Compiled)
    Private Shared ReadOnly GstinPattern As New Regex("^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z][1-9A-Z]Z[0-9A-Z]$", RegexOptions.CultureInvariant Or RegexOptions.Compiled)
    Private Shared ReadOnly EsiPattern As New Regex("^[0-9]{17}$", RegexOptions.CultureInvariant Or RegexOptions.Compiled)
    Private Shared ReadOnly CodePattern As New Regex("^[A-Za-z0-9/ -]+$", RegexOptions.CultureInvariant Or RegexOptions.Compiled)
    Private Shared ReadOnly PrefixPattern As New Regex("^[A-Z0-9]{1,10}$", RegexOptions.CultureInvariant Or RegexOptions.Compiled)

    Private Sub New()
    End Sub

    ''' <summary>Trims every text, upper-cases PAN, TAN, GSTIN and the employee code prefix, and fills the default prefix.</summary>
    Public Shared Function Normalise(details As NewCompanyDetails) As NewCompanyDetails
        Dim prefix As String = Clean(details.EmployeeCodePrefix).ToUpperInvariant()
        Return New NewCompanyDetails With {
            .CompanyName = Clean(details.CompanyName),
            .LegalName = Clean(details.LegalName),
            .AddressLine1 = Clean(details.AddressLine1),
            .AddressLine2 = Clean(details.AddressLine2),
            .City = Clean(details.City),
            .StateId = details.StateId,
            .Pincode = Clean(details.Pincode),
            .Pan = Clean(details.Pan).ToUpperInvariant(),
            .Tan = Clean(details.Tan).ToUpperInvariant(),
            .Gstin = Clean(details.Gstin).ToUpperInvariant(),
            .EpfEstablishmentCode = Clean(details.EpfEstablishmentCode).ToUpperInvariant(),
            .EsiEmployerCode = Clean(details.EsiEmployerCode),
            .PtRegistrationNo = Clean(details.PtRegistrationNo).ToUpperInvariant(),
            .EmployeeCodePrefix = If(prefix.Length = 0, DefaultPrefix, prefix)
        }
    End Function

    ''' <summary>The problems of already normalised details, at most one per field. Empty when the details are good.</summary>
    Public Shared Function Check(details As NewCompanyDetails) As IReadOnlyList(Of CompanyDetailProblem)
        Dim problems As New List(Of CompanyDetailProblem)()
        If details.CompanyName.Length = 0 Then
            problems.Add(New CompanyDetailProblem("CompanyName", "Enter the company name."))
        End If
        CheckLength(details.CompanyName, MaxNameLength, "CompanyName", "The company name", problems)
        CheckLength(details.LegalName, MaxNameLength, "LegalName", "The legal name", problems)
        CheckLength(details.AddressLine1, MaxAddressLength, "AddressLine1", "Address line 1", problems)
        CheckLength(details.AddressLine2, MaxAddressLength, "AddressLine2", "Address line 2", problems)
        CheckLength(details.City, MaxCityLength, "City", "The city", problems)
        CheckFormat(details.Pincode, PincodePattern, "Pincode", "The pincode must be 6 digits and not start with 0.", problems)
        CheckFormat(details.Pan, PanPattern, "Pan", "The PAN format is wrong (for example AAACR1234F).", problems)
        CheckFormat(details.Tan, TanPattern, "Tan", "The TAN format is wrong (for example RTKR12345A).", problems)
        CheckFormat(details.Gstin, GstinPattern, "Gstin", "The GSTIN format is wrong (15 characters).", problems)
        CheckFormat(details.EsiEmployerCode, EsiPattern, "EsiEmployerCode", "The ESIC employer code is 17 digits.", problems)
        CheckCode(details.EpfEstablishmentCode, "EpfEstablishmentCode", "The EPF establishment code", problems)
        CheckCode(details.PtRegistrationNo, "PtRegistrationNo", "The professional tax registration number", problems)
        If Not PrefixPattern.IsMatch(details.EmployeeCodePrefix) Then
            problems.Add(New CompanyDetailProblem("EmployeeCodePrefix", "The employee code prefix is 1 to 10 letters or digits."))
        End If
        CheckGstinAgainstOthers(details, problems)
        Return problems
    End Function

    Private Shared Sub CheckGstinAgainstOthers(details As NewCompanyDetails, problems As List(Of CompanyDetailProblem))
        If Not GstinPattern.IsMatch(details.Gstin) Then
            Return
        End If
        Dim stateCode As Integer = Integer.Parse(details.Gstin.Substring(0, GstinStateDigits), CultureInfo.InvariantCulture)
        If details.StateId.HasValue AndAlso details.StateId.Value <> stateCode Then
            problems.Add(New CompanyDetailProblem("Gstin", "The first two digits of the GSTIN are a different state from the state chosen."))
        ElseIf details.Pan.Length = PanLength AndAlso Not String.Equals(details.Gstin.Substring(GstinPanStart, PanLength), details.Pan, StringComparison.Ordinal) Then
            problems.Add(New CompanyDetailProblem("Gstin", "The GSTIN does not contain the PAN entered."))
        End If
    End Sub

    Private Shared Sub CheckLength(value As String, maxLength As Integer, field As String, caption As String, problems As List(Of CompanyDetailProblem))
        If value.Length > maxLength AndAlso Not problems.Any(Function(p) p.Field = field) Then
            problems.Add(New CompanyDetailProblem(field, $"{caption} can be up to {maxLength.ToString(CultureInfo.InvariantCulture)} characters."))
        End If
    End Sub

    Private Shared Sub CheckFormat(value As String, pattern As Regex, field As String, message As String, problems As List(Of CompanyDetailProblem))
        If value.Length > 0 AndAlso Not pattern.IsMatch(value) Then
            problems.Add(New CompanyDetailProblem(field, message))
        End If
    End Sub

    Private Shared Sub CheckCode(value As String, field As String, caption As String, problems As List(Of CompanyDetailProblem))
        If value.Length = 0 Then
            Return
        End If
        If value.Length > MaxCodeLength OrElse Not CodePattern.IsMatch(value) Then
            problems.Add(New CompanyDetailProblem(field, $"{caption} is letters, digits, slash or dash, up to {MaxCodeLength.ToString(CultureInfo.InvariantCulture)} characters."))
        End If
    End Sub

    Private Shared Function Clean(value As String) As String
        Return If(value, String.Empty).Trim()
    End Function
End Class
