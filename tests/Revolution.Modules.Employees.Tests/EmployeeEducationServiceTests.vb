Imports Revolution.Core
Imports Revolution.Modules.Employees
Imports Xunit

Public Class EmployeeEducationServiceTests
    Private ReadOnly _repo As New FakeEducationRepository()
    Private ReadOnly _perms As New FakePermissions()
    Private ReadOnly _audit As New FakeAudit()
    Private ReadOnly _service As EmployeeEducationService

    Public Sub New()
        _perms.Allowed.Add(PermissionAction.View)
        _perms.Allowed.Add(PermissionAction.Edit)
        _service = New EmployeeEducationService(_repo, _perms, _audit, Function() New Date(2026, 10, 12))
    End Sub

    Private Shared Function Row(qualification As String, Optional year As Integer? = Nothing, Optional result As String = "") As EducationRow
        Return New EducationRow With {.Qualification = qualification, .Institute = "ITI Ambala", .PassYear = year, .Result = result}
    End Function

    <Fact>
    Public Sub Save_ValidRows_ReplacesAllAndAuditsTheCountOnly()
        Dim r = _service.Save(7, New List(Of EducationRow) From {Row("10th", 2012, "72%"), Row("ITI Fitter", 2014)})
        Assert.True(r.Succeeded)
        Assert.Equal(2, r.Value)
        Assert.Equal(2, _repo.Saved(7).Count)
        Assert.Equal("EducationSave", _audit.Entries.Single().Action)
        Assert.Equal("2 rows", _audit.Entries.Single().Details)
        Assert.DoesNotContain("ITI", _audit.Entries.Single().Details)
    End Sub

    <Fact>
    Public Sub Save_BlankRowsAreDropped_AndTextIsTrimmed()
        Dim r = _service.Save(7, New List(Of EducationRow) From {New EducationRow(), Row("  12th  "), New EducationRow()})
        Assert.True(r.Succeeded)
        Assert.Equal("12th", _repo.Saved(7).Single().Qualification)
    End Sub

    <Fact>
    Public Sub Save_EmptyList_ClearsTheEmployeesRows()
        _repo.Saved(7) = New List(Of EducationRow) From {Row("10th")}
        Assert.True(_service.Save(7, New List(Of EducationRow)()).Succeeded)
        Assert.Empty(_repo.Saved(7))
    End Sub

    <Fact>
    Public Sub Save_RowWithoutQualification_NamesTheRow_AndWritesNothing()
        Dim bad As New EducationRow With {.Institute = "Some school"}
        Dim r = _service.Save(7, New List(Of EducationRow) From {Row("10th"), bad})
        Assert.False(r.Succeeded)
        Assert.Contains("Row 2: the qualification is required.", r.Message)
        Assert.Equal(0, _repo.ReplaceCalls)
        Assert.Empty(_audit.Entries)
    End Sub

    <Theory>
    <InlineData(1949)>
    <InlineData(2027)>
    Public Sub Save_YearOutsideTheRange_IsRefused(year As Integer)
        Dim r = _service.Save(7, New List(Of EducationRow) From {Row("10th", year)})
        Assert.False(r.Succeeded)
        Assert.Contains("year of passing", r.Message)
    End Sub

    <Fact>
    Public Sub Save_MoreThanTwentyRows_IsRefused()
        Dim many As New List(Of EducationRow)()
        For i As Integer = 1 To 21
            many.Add(Row("Course " & i.ToString()))
        Next
        Assert.False(_service.Save(7, many).Succeeded)
        Assert.Equal(0, _repo.ReplaceCalls)
    End Sub

    <Fact>
    Public Sub Save_WithoutEdit_IsRefused()
        _perms.Allowed.Remove(PermissionAction.Edit)
        Assert.False(_service.Save(7, New List(Of EducationRow) From {Row("10th")}).Succeeded)
        Assert.Equal(0, _repo.ReplaceCalls)
    End Sub

    <Fact>
    Public Sub Save_NoEmployee_IsRefused()
        Assert.False(_service.Save(0, New List(Of EducationRow) From {Row("10th")}).Succeeded)
    End Sub

    <Fact>
    Public Sub Save_AuditFails_SaysTheEducationIsSaved()
        _audit.FailWith = "No disk."
        Dim r = _service.Save(7, New List(Of EducationRow) From {Row("10th")})
        Assert.False(r.Succeeded)
        Assert.Contains("was saved", r.Message)
        Assert.Single(_repo.Saved(7))
    End Sub

    <Fact>
    Public Sub Save_DatabaseRefuses_ReturnsItsMessage()
        _repo.Refusal = "Employee not found."
        Dim r = _service.Save(7, New List(Of EducationRow) From {Row("10th")})
        Assert.False(r.Succeeded)
        Assert.Equal("Employee not found.", r.Message)
        Assert.Empty(_audit.Entries)
    End Sub

    <Fact>
    Public Sub List_NeedsView_AndAnEmployee()
        _repo.Saved(7) = New List(Of EducationRow) From {Row("10th")}
        Assert.Equal(1, _service.List(7).Value.Count)
        Assert.False(_service.List(0).Succeeded)
        _perms.Allowed.Remove(PermissionAction.View)
        Assert.False(_service.List(7).Succeeded)
    End Sub

    Private NotInheritable Class FakeEducationRepository
        Implements IEmployeeEducationRepository

        Public ReadOnly Saved As New Dictionary(Of Integer, List(Of EducationRow))()
        Public ReplaceCalls As Integer
        Public Refusal As String = String.Empty

        Public Function List(employeeId As Integer) As IReadOnlyList(Of EducationRow) Implements IEmployeeEducationRepository.List
            Return If(Saved.ContainsKey(employeeId), CType(Saved(employeeId), IReadOnlyList(Of EducationRow)), New List(Of EducationRow)())
        End Function

        Public Sub Replace(employeeId As Integer, rows As IReadOnlyList(Of EducationRow)) Implements IEmployeeEducationRepository.Replace
            ReplaceCalls += 1
            If Refusal.Length > 0 Then Throw New EmployeeRuleException(Refusal)
            Saved(employeeId) = rows.ToList()
        End Sub
    End Class
End Class
