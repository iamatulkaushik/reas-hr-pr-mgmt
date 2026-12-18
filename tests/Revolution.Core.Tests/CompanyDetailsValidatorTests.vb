Imports Revolution.Core
Imports Xunit

Public Class CompanyDetailsValidatorTests
    Private Shared Function Good() As NewCompanyDetails
        Return New NewCompanyDetails With {.CompanyName = "Gamma Foods"}
    End Function

    Private Shared Function Problems(details As NewCompanyDetails) As IReadOnlyList(Of CompanyDetailProblem)
        Return CompanyDetailsValidator.Check(CompanyDetailsValidator.Normalise(details))
    End Function

    <Fact>
    Public Sub NameOnly_IsGood_AndPrefixDefaultsToEmp()
        Dim clean = CompanyDetailsValidator.Normalise(New NewCompanyDetails With {.CompanyName = "  Gamma Foods ", .EmployeeCodePrefix = "  "})
        Assert.Equal("Gamma Foods", clean.CompanyName)
        Assert.Equal("EMP", clean.EmployeeCodePrefix)
        Assert.Empty(CompanyDetailsValidator.Check(clean))
    End Sub

    <Fact>
    Public Sub MissingName_IsAProblem()
        Dim details = Good()
        details.CompanyName = "   "
        Assert.Contains(Problems(details), Function(p) p.Field = "CompanyName")
    End Sub

    <Fact>
    Public Sub PanTanGstin_AreUpperCasedAndChecked()
        Dim details = Good()
        details.Pan = "aaacr1234f"
        details.Tan = "rtkr12345a"
        details.Gstin = "06aaacr1234f1z5"
        details.StateId = 6
        Assert.Empty(Problems(details))
    End Sub

    <Theory>
    <InlineData("Pan", "AAACR1234")>
    <InlineData("Tan", "RTKR1234A")>
    <InlineData("Gstin", "06AAACR1234F1Z")>
    <InlineData("Pincode", "012345")>
    <InlineData("EsiEmployerCode", "12345")>
    Public Sub WrongFormat_IsAProblemOnThatField(field As String, value As String)
        Dim details = Good()
        GetType(NewCompanyDetails).GetProperty(field).SetValue(details, value)
        Dim found = Problems(details)
        Assert.Single(found)
        Assert.Equal(field, found(0).Field)
    End Sub

    <Fact>
    Public Sub Gstin_WithOtherStateThanChosen_IsAProblem()
        Dim details = Good()
        details.Gstin = "07AAACR1234F1Z5"
        details.StateId = 6
        Assert.Contains(Problems(details), Function(p) p.Field = "Gstin")
    End Sub

    <Fact>
    Public Sub Gstin_NotContainingThePan_IsAProblem()
        Dim details = Good()
        details.Gstin = "06AAACR1234F1Z5"
        details.Pan = "BBBCR1234F"
        Assert.Contains(Problems(details), Function(p) p.Field = "Gstin")
    End Sub

    <Fact>
    Public Sub PrefixWithSymbols_IsAProblem()
        Dim details = Good()
        details.EmployeeCodePrefix = "EM-P"
        Assert.Contains(Problems(details), Function(p) p.Field = "EmployeeCodePrefix")
    End Sub
End Class
