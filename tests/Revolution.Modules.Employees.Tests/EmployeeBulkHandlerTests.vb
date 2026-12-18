Imports Revolution.Core
Imports Revolution.Modules.Employees
Imports Xunit

Public Class EmployeeBulkHandlerTests
    Private ReadOnly _gateway As New FakeBulkGateway()
    Private ReadOnly _handler As EmployeeBulkHandler

    Public Sub New()
        _handler = New EmployeeBulkHandler(_gateway, Function() New Date(2026, 10, 12))
    End Sub

    Private Shared Function Valid() As Dictionary(Of String, String)
        Return New Dictionary(Of String, String) From {
            {EmployeeBulkTemplate.ColName, "Ravi Kumar"},
            {EmployeeBulkTemplate.ColDob, "15/08/1995"},
            {EmployeeBulkTemplate.ColJoin, "01/04/2026"},
            {EmployeeBulkTemplate.ColGender, "Male"},
            {EmployeeBulkTemplate.ColEmployment, "Fixed term"},
            {EmployeeBulkTemplate.ColWorker, "worker"},
            {EmployeeBulkTemplate.ColPay, "Monthly salary"},
            {EmployeeBulkTemplate.ColUnit, "u1"},
            {EmployeeBulkTemplate.ColDepartment, "Stitching"},
            {EmployeeBulkTemplate.ColDesignation, "OP"},
            {EmployeeBulkTemplate.ColMobile, "9876543210"}}
    End Function

    Private Shared Function RowOf(values As Dictionary(Of String, String)) As ImportRow
        Return New ImportRow(2, values)
    End Function

    Private Shared Function Without(column As String) As ImportRow
        Dim values = Valid()
        values.Remove(column)
        Return RowOf(values)
    End Function

    Private Shared Function With1(column As String, value As String) As ImportRow
        Dim values = Valid()
        values(column) = value
        Return RowOf(values)
    End Function

    <Fact>
    Public Sub Validate_ValidRow_IsAccepted()
        Assert.Equal(String.Empty, _handler.Validate(RowOf(Valid())))
    End Sub

    <Fact>
    Public Sub Save_ValidRow_CreatesTheEmployeeWithTheMatchedMasters()
        Dim result = _handler.Save(RowOf(Valid()))
        Assert.True(result.Succeeded)
        Assert.Equal("Code EMP-00101", result.Value)
        Assert.Equal(7, _gateway.LastPlacement.FactoryId)
        Assert.Equal(CType(3, Integer?), _gateway.LastPlacement.DepartmentId)
        Assert.Equal(CType(4, Integer?), _gateway.LastPlacement.DesignationId)
        Assert.Equal("M", _gateway.LastPlacement.Gender)
        Assert.Equal(3, _gateway.LastPlacement.EmploymentTypeId)
        Assert.Equal(PayType.MonthlySalary, _gateway.LastDraft.PayType)
        Assert.Equal("Indian", _gateway.LastPlacement.Nationality)
    End Sub

    <Theory>
    <InlineData("Full Name")>
    <InlineData("Date of Birth")>
    <InlineData("Date of Joining")>
    <InlineData("Gender")>
    <InlineData("Employment Type")>
    <InlineData("Worker Type")>
    <InlineData("Pay Type")>
    <InlineData("Unit")>
    Public Sub Validate_MissingRequiredColumn_NamesTheColumn(column As String)
        Dim message = _handler.Validate(Without(column))
        Assert.Contains(column & " is required.", message)
    End Sub

    <Fact>
    Public Sub Validate_UnknownUnit_IsRefused()
        Assert.Contains("Unit is not in your list.", _handler.Validate(With1(EmployeeBulkTemplate.ColUnit, "Nowhere")))
    End Sub

    <Fact>
    Public Sub Validate_DepartmentOfAnotherUnit_IsRefused()
        Assert.Contains("Department is not in the list for that unit.", _handler.Validate(With1(EmployeeBulkTemplate.ColDepartment, "Packing")))
    End Sub

    <Fact>
    Public Sub Validate_BadDate_SaysWhichColumn()
        Assert.Contains("Date of Birth is not a date", _handler.Validate(With1(EmployeeBulkTemplate.ColDob, "not a date")))
    End Sub

    <Fact>
    Public Sub Validate_AccountWithoutIfsc_IsRefused()
        Dim message = _handler.Validate(With1(EmployeeBulkTemplate.ColAccount, "123456789012"))
        Assert.Contains("Bank Account and IFSC must both be filled, or both empty.", message)
    End Sub

    <Fact>
    Public Sub Validate_MessageNeverRepeatsTheCell()
        Dim message = _handler.Validate(With1(EmployeeBulkTemplate.ColUnit, "SecretUnitName"))
        Assert.DoesNotContain("SecretUnitName", message)
    End Sub

    <Fact>
    Public Sub RowKey_PrefersAadhaarThenPanThenUanThenNameAndBirthDate()
        Dim values = Valid()
        values(EmployeeBulkTemplate.ColPan) = "abcde1234f"
        Assert.Equal("PAN:ABCDE1234F", _handler.RowKey(RowOf(values)))
        values(EmployeeBulkTemplate.ColAadhaar) = "1234 5678 9012"
        Assert.Equal("Aadhaar:123456789012", _handler.RowKey(RowOf(values)))
        Assert.Equal("Name:ravikumar|19950815", _handler.RowKey(RowOf(Valid())))
    End Sub

    <Fact>
    Public Sub RowKey_NothingToIdentify_IsEmpty()
        Assert.Equal(String.Empty, _handler.RowKey(Without(EmployeeBulkTemplate.ColName)))
    End Sub

    <Fact>
    Public Sub Save_IdWarning_IsAddedToTheNote()
        _gateway.IdWarning = "That PAN is already used."
        Dim result = _handler.Save(RowOf(Valid()))
        Assert.True(result.Succeeded)
        Assert.Contains("The ids were not saved: That PAN is already used.", result.Value)
    End Sub

    <Fact>
    Public Sub Save_CreateRefused_FailsWithTheMessage()
        _gateway.CreateMessage = "Duplicate Aadhaar."
        Dim result = _handler.Save(RowOf(Valid()))
        Assert.False(result.Succeeded)
        Assert.Equal("Duplicate Aadhaar.", result.Message)
    End Sub

    <Fact>
    Public Sub Save_WithBank_SavesTheBankDetailsAfterTheEmployee()
        Dim values = Valid()
        values(EmployeeBulkTemplate.ColAccount) = "123456789012"
        values(EmployeeBulkTemplate.ColIfsc) = "sbin0001234"
        Dim result = _handler.Save(RowOf(values))
        Assert.True(result.Succeeded)
        Assert.Equal(55, _gateway.BankEmployeeId)
        Assert.Equal("SBIN0001234", _gateway.BankDetails.Ifsc)
    End Sub

    <Fact>
    Public Sub Save_BankRefused_StillSucceedsAndSaysSo()
        _gateway.BankMessage = "Bank is closed."
        Dim values = Valid()
        values(EmployeeBulkTemplate.ColAccount) = "123456789012"
        values(EmployeeBulkTemplate.ColIfsc) = "SBIN0001234"
        Dim result = _handler.Save(RowOf(values))
        Assert.True(result.Succeeded)
        Assert.StartsWith("Employee saved, bank failed: Bank is closed.", result.Value)
        Assert.Contains("Code EMP-00101", result.Value)
    End Sub

    <Fact>
    Public Sub Save_ValidSectionAndGrade_AreMatchedByNameOrCode()
        Dim values = Valid()
        values(EmployeeBulkTemplate.ColSection) = "line a"
        values(EmployeeBulkTemplate.ColGrade) = "G1"
        Assert.True(_handler.Save(RowOf(values)).Succeeded)
        Assert.Equal(CType(5, Integer?), _gateway.LastPlacement.SectionId)
        Assert.Equal(CType(2, Integer?), _gateway.LastPlacement.GradeId)
    End Sub

    <Fact>
    Public Sub Validate_BlankSectionAndGrade_AreAllowed()
        Assert.Equal(String.Empty, _handler.Validate(RowOf(Valid())))
    End Sub

    <Fact>
    Public Sub Validate_UnknownSectionOrGrade_IsARowError()
        Assert.Contains("Section is not in the list for that department.", _handler.Validate(With1(EmployeeBulkTemplate.ColSection, "Nowhere")))
        Assert.Contains("Grade is not in your list.", _handler.Validate(With1(EmployeeBulkTemplate.ColGrade, "Nowhere")))
    End Sub

    <Fact>
    Public Sub Validate_SectionOfAnotherDepartment_IsRefused()
        Dim values = Valid()
        values(EmployeeBulkTemplate.ColSection) = "Dispatch"
        Assert.Contains("Section is not in the list for that department.", _handler.Validate(RowOf(values)))
    End Sub

    <Fact>
    Public Sub Validate_SectionWithoutDepartment_NamesTheDepartmentColumn()
        Dim values = Valid()
        values.Remove(EmployeeBulkTemplate.ColDepartment)
        values(EmployeeBulkTemplate.ColSection) = "Line A"
        Assert.Contains("Department is required when Section is filled.", _handler.Validate(RowOf(values)))
    End Sub

    <Fact>
    Public Sub Validate_MastersUnreadable_SaysSo()
        _gateway.FactoriesMessage = "No access."
        Assert.Contains("The units could not be read", _handler.Validate(RowOf(Valid())))
    End Sub

    <Fact>
    Public Sub Template_HasTheRequiredColumnsOfTheSingleScreen()
        Dim required = EmployeeBulkTemplate.Build().Columns.Where(Function(c) c.Required).Select(Function(c) c.Name).ToList()
        Assert.Equal(8, required.Count)
        Assert.False(required.Contains(EmployeeBulkTemplate.ColSection))
        Assert.Contains(EmployeeBulkTemplate.ColUnit, required)
    End Sub

    Private NotInheritable Class FakeBulkGateway
        Implements IEmployeeBulkGateway

        Public Property LastDraft As EmployeeDraft
        Public Property LastPlacement As EmployeePlacement
        Public Property IdWarning As String = String.Empty
        Public Property CreateMessage As String = String.Empty
        Public Property BankMessage As String = String.Empty
        Public Property FactoriesMessage As String = String.Empty
        Public Property BankEmployeeId As Integer
        Public Property BankDetails As BankDetails

        Public Function Factories() As OperationResult(Of IReadOnlyList(Of FactoryItem)) Implements IEmployeeBulkGateway.Factories
            If FactoriesMessage.Length > 0 Then Return OperationResult(Of IReadOnlyList(Of FactoryItem)).Fail(FactoriesMessage)
            Dim list As IReadOnlyList(Of FactoryItem) = New List(Of FactoryItem) From {
                New FactoryItem With {.FactoryId = 7, .Code = "U1", .Name = "Unit One"},
                New FactoryItem With {.FactoryId = 8, .Code = "U2", .Name = "Unit Two"}}
            Return OperationResult(Of IReadOnlyList(Of FactoryItem)).Ok(list)
        End Function

        Public Function Departments() As OperationResult(Of IReadOnlyList(Of DepartmentItem)) Implements IEmployeeBulkGateway.Departments
            Dim list As IReadOnlyList(Of DepartmentItem) = New List(Of DepartmentItem) From {
                New DepartmentItem With {.DepartmentId = 3, .FactoryId = 7, .Code = "ST", .Name = "Stitching"},
                New DepartmentItem With {.DepartmentId = 9, .FactoryId = 8, .Code = "PK", .Name = "Packing"}}
            Return OperationResult(Of IReadOnlyList(Of DepartmentItem)).Ok(list)
        End Function

        Public Function Designations() As OperationResult(Of IReadOnlyList(Of DesignationItem)) Implements IEmployeeBulkGateway.Designations
            Dim list As IReadOnlyList(Of DesignationItem) = New List(Of DesignationItem) From {
                New DesignationItem With {.DesignationId = 4, .Code = "OP", .Name = "Operator"}}
            Return OperationResult(Of IReadOnlyList(Of DesignationItem)).Ok(list)
        End Function

        Public Function Sections() As OperationResult(Of IReadOnlyList(Of SectionItem)) Implements IEmployeeBulkGateway.Sections
            Dim list As IReadOnlyList(Of SectionItem) = New List(Of SectionItem) From {
                New SectionItem With {.SectionId = 5, .DepartmentId = 3, .Code = "LA", .Name = "Line A"},
                New SectionItem With {.SectionId = 6, .DepartmentId = 9, .Code = "DP", .Name = "Dispatch"}}
            Return OperationResult(Of IReadOnlyList(Of SectionItem)).Ok(list)
        End Function

        Public Function Grades() As OperationResult(Of IReadOnlyList(Of GradeItem)) Implements IEmployeeBulkGateway.Grades
            Dim list As IReadOnlyList(Of GradeItem) = New List(Of GradeItem) From {
                New GradeItem With {.GradeId = 2, .Code = "G1", .Name = "Grade One", .Level = 1}}
            Return OperationResult(Of IReadOnlyList(Of GradeItem)).Ok(list)
        End Function

        Public Function Create(draft As EmployeeDraft, placement As EmployeePlacement) As OperationResult(Of NewEmployee) Implements IEmployeeBulkGateway.Create
            LastDraft = draft
            LastPlacement = placement
            If CreateMessage.Length > 0 Then Return OperationResult(Of NewEmployee).Fail(CreateMessage)
            Return OperationResult(Of NewEmployee).Ok(New NewEmployee(55, "EMP-00101", IdWarning))
        End Function

        Public Function SaveBank(employeeId As Integer, details As BankDetails) As OperationResult Implements IEmployeeBulkGateway.SaveBank
            BankEmployeeId = employeeId
            BankDetails = details
            Return If(BankMessage.Length > 0, OperationResult.Fail(BankMessage), OperationResult.Ok())
        End Function
    End Class
End Class
