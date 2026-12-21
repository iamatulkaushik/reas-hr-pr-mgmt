Imports System.Globalization
Imports Revolution.Core

''' <summary>
''' The qualifications of an employee. The whole list is saved at once: blank rows are dropped, a qualification is required, the year (if given) is between 1950 and this year, at most 20 rows.
''' View to read, Edit to save, on Employees. The audit entry EducationSave holds the number of rows only, never a value.
''' </summary>
Public NotInheritable Class EmployeeEducationService
    Public Const MaxRows As Integer = 20
    Public Const FirstYear As Integer = 1950
    Private Const NotAllowed As String = "You are not allowed to do this."
    Private Const PickEmployee As String = "Pick an employee."

    Private ReadOnly _repository As IEmployeeEducationRepository
    Private ReadOnly _permissions As IPermissionService
    Private ReadOnly _audit As IAuditService
    Private ReadOnly _today As Func(Of Date)

    Public Sub New(repository As IEmployeeEducationRepository, permissions As IPermissionService, audit As IAuditService, today As Func(Of Date))
        If repository Is Nothing Then Throw New ArgumentNullException(NameOf(repository))
        If permissions Is Nothing Then Throw New ArgumentNullException(NameOf(permissions))
        If audit Is Nothing Then Throw New ArgumentNullException(NameOf(audit))
        If today Is Nothing Then Throw New ArgumentNullException(NameOf(today))
        _repository = repository
        _permissions = permissions
        _audit = audit
        _today = today
    End Sub

    Public Function List(employeeId As Integer) As OperationResult(Of IReadOnlyList(Of EducationRow))
        If Not _permissions.IsAllowed(ModuleKey.Employees, PermissionAction.View) Then Return OperationResult(Of IReadOnlyList(Of EducationRow)).Fail(NotAllowed)
        If employeeId <= 0 Then Return OperationResult(Of IReadOnlyList(Of EducationRow)).Fail(PickEmployee)
        Try
            Return OperationResult(Of IReadOnlyList(Of EducationRow)).Ok(_repository.List(employeeId))
        Catch ex As EmployeeRuleException
            Return OperationResult(Of IReadOnlyList(Of EducationRow)).Fail(ex.Message)
        End Try
    End Function

    ''' <summary>Saves the whole list for the employee. Returns the number of rows saved.</summary>
    Public Function Save(employeeId As Integer, rows As IReadOnlyList(Of EducationRow)) As OperationResult(Of Integer)
        If Not _permissions.IsAllowed(ModuleKey.Employees, PermissionAction.Edit) Then Return OperationResult(Of Integer).Fail(NotAllowed)
        If rows Is Nothing Then Throw New ArgumentNullException(NameOf(rows))
        If employeeId <= 0 Then Return OperationResult(Of Integer).Fail(PickEmployee)
        Dim clean As New List(Of EducationRow)()
        For Each row As EducationRow In rows
            If IsBlank(row) Then Continue For
            Dim problem As String = Check(row, clean.Count + 1)
            If problem.Length > 0 Then Return OperationResult(Of Integer).Fail(problem)
            clean.Add(New EducationRow With {.Qualification = row.Qualification.Trim(), .Institute = Trimmed(row.Institute), .BoardOrUniversity = Trimmed(row.BoardOrUniversity),
                                             .PassYear = row.PassYear, .Result = Trimmed(row.Result)})
        Next
        If clean.Count > MaxRows Then Return OperationResult(Of Integer).Fail($"At most {MaxRows.ToString(CultureInfo.InvariantCulture)} education rows can be saved.")
        Try
            _repository.Replace(employeeId, clean)
        Catch ex As EmployeeRuleException
            Return OperationResult(Of Integer).Fail(ex.Message)
        End Try
        Dim recorded As OperationResult = _audit.Record(New AuditEntry(ModuleKey.Employees, "EducationSave", "Employee", employeeId.ToString(CultureInfo.InvariantCulture),
                                                                      $"{clean.Count.ToString(CultureInfo.InvariantCulture)} rows"))
        If Not recorded.Succeeded Then Return OperationResult(Of Integer).Fail("The education was saved, but the audit entry failed: " & recorded.Message)
        Return OperationResult(Of Integer).Ok(clean.Count)
    End Function

    Private Function Check(row As EducationRow, number As Integer) As String
        Dim label As String = "Row " & number.ToString(CultureInfo.InvariantCulture) & ": "
        If String.IsNullOrWhiteSpace(row.Qualification) Then Return label & "the qualification is required."
        If row.Qualification.Trim().Length > 100 Then Return label & "the qualification is at most 100 characters."
        If Trimmed(row.Institute).Length > 150 Then Return label & "the institute is at most 150 characters."
        If Trimmed(row.BoardOrUniversity).Length > 150 Then Return label & "the board or university is at most 150 characters."
        If Trimmed(row.Result).Length > 30 Then Return label & "the result is at most 30 characters."
        If row.PassYear.HasValue AndAlso (row.PassYear.Value < FirstYear OrElse row.PassYear.Value > _today().Year) Then
            Return label & "the year of passing must be between " & FirstYear.ToString(CultureInfo.InvariantCulture) & " and " & _today().Year.ToString(CultureInfo.InvariantCulture) & "."
        End If
        Return String.Empty
    End Function

    Private Shared Function IsBlank(row As EducationRow) As Boolean
        Return String.IsNullOrWhiteSpace(row.Qualification) AndAlso String.IsNullOrWhiteSpace(row.Institute) AndAlso String.IsNullOrWhiteSpace(row.BoardOrUniversity) AndAlso
               Not row.PassYear.HasValue AndAlso String.IsNullOrWhiteSpace(row.Result)
    End Function

    Private Shared Function Trimmed(text As String) As String
        Return If(text, String.Empty).Trim()
    End Function
End Class
