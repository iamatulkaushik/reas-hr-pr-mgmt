Imports System.Globalization
Imports Revolution.Core

''' <summary>
''' Checks and saves one row of the Multiple Employee and Bulk Import Employee list (ADR 0025). A row creates an employee exactly as the single screen does: the same validators run, and
''' EmployeeService.Create checks the permission, encrypts the ids and audits. Masters (unit, department, designation) are matched by name or code, ignoring case, spaces and punctuation, from lists
''' read once and kept for the life of the handler. Messages name the column and never repeat a cell value.
''' </summary>
Public NotInheritable Class EmployeeBulkHandler
    Implements IBulkRowHandler

    Private Const DefaultNationality As String = "Indian"
    Private Const KeyFormat As String = "yyyyMMdd"

    Private ReadOnly _gateway As IEmployeeBulkGateway
    Private ReadOnly _today As Func(Of Date)
    Private _units As IReadOnlyList(Of FactoryItem)
    Private _departments As IReadOnlyList(Of DepartmentItem)
    Private _designations As IReadOnlyList(Of DesignationItem)
    Private _sections As IReadOnlyList(Of SectionItem)
    Private _grades As IReadOnlyList(Of GradeItem)

    Public Sub New(gateway As IEmployeeBulkGateway, today As Func(Of Date))
        If gateway Is Nothing Then Throw New ArgumentNullException(NameOf(gateway))
        If today Is Nothing Then Throw New ArgumentNullException(NameOf(today))
        _gateway = gateway
        _today = today
    End Sub

    Public Function Validate(row As ImportRow) As String Implements IBulkRowHandler.Validate
        Dim parsed As ParsedRow = Nothing
        Return Parse(row, parsed)
    End Function

    Public Function RowKey(row As ImportRow) As String Implements IBulkRowHandler.RowKey
        For Each column As String In New String() {EmployeeBulkTemplate.ColAadhaar, EmployeeBulkTemplate.ColPan, EmployeeBulkTemplate.ColUan}
            Dim id As String = ImportValue.Compact(row.Get(column)).ToUpperInvariant()
            If id.Length > 0 Then Return column & ":" & id
        Next
        Dim name As String = ImportTemplate.Normalize(row.Get(EmployeeBulkTemplate.ColName))
        Dim born As Date
        If name.Length = 0 OrElse Not ImportValue.TryDate(row.Get(EmployeeBulkTemplate.ColDob), born) Then Return String.Empty
        Return "Name:" & name & "|" & born.ToString(KeyFormat, CultureInfo.InvariantCulture)
    End Function

    Public Function Save(row As ImportRow) As OperationResult(Of String) Implements IBulkRowHandler.Save
        Dim parsed As ParsedRow = Nothing
        Dim problem As String = Parse(row, parsed)
        If problem.Length > 0 Then Return OperationResult(Of String).Fail(problem)
        Dim created As OperationResult(Of NewEmployee) = _gateway.Create(parsed.Draft, parsed.Placement)
        If Not created.Succeeded Then Return OperationResult(Of String).Fail(created.Message)
        Dim note As String = "Code " & created.Value.EmpCode
        If created.Value.IdWarning.Length > 0 Then note &= ". The ids were not saved: " & created.Value.IdWarning
        If parsed.Bank IsNot Nothing Then
            Dim bank As OperationResult = _gateway.SaveBank(created.Value.EmployeeId, parsed.Bank)
            If Not bank.Succeeded Then note = "Employee saved, bank failed: " & bank.Message & ". " & note
        End If
        Return OperationResult(Of String).Ok(note)
    End Function

    Private Function Parse(row As ImportRow, ByRef parsed As ParsedRow) As String
        Dim problems As New List(Of String)()
        Dim loaded As String = LoadMasters()
        If loaded.Length > 0 Then Return loaded

        Dim draft As New EmployeeDraft()
        Dim placement As New EmployeePlacement()
        draft.FullName = Cell(row, EmployeeBulkTemplate.ColName)
        If draft.FullName.Length = 0 Then problems.Add(Required(EmployeeBulkTemplate.ColName))
        draft.DateOfBirth = ReadDate(row, EmployeeBulkTemplate.ColDob, problems)
        draft.JoinDate = ReadDate(row, EmployeeBulkTemplate.ColJoin, problems)
        placement.Gender = ReadGender(row, problems)
        placement.EmploymentTypeId = ReadPick(row, EmployeeBulkTemplate.ColEmployment, EmployeeLookups.EmploymentTypes, True, problems)
        placement.WorkerTypeId = ReadPick(row, EmployeeBulkTemplate.ColWorker, EmployeeLookups.WorkerTypes, True, problems)
        draft.PayType = CType(ReadPick(row, EmployeeBulkTemplate.ColPay, EmployeeLookups.PayTypes, True, problems), PayType)
        Dim unit As FactoryItem = ReadUnit(row, problems)
        If unit IsNot Nothing Then placement.FactoryId = unit.FactoryId
        placement.DepartmentId = ReadDepartment(row, unit, problems)
        placement.SectionId = ReadSection(row, placement.DepartmentId, problems)
        placement.DesignationId = ReadDesignation(row, problems)
        placement.GradeId = ReadGrade(row, problems)
        Dim marital As Integer = ReadPick(row, EmployeeBulkTemplate.ColMarital, EmployeeLookups.MaritalStatuses, False, problems)
        If marital > 0 Then placement.MaritalStatusId = marital
        placement.FatherOrSpouseName = Cell(row, EmployeeBulkTemplate.ColFather)
        placement.Nationality = If(Cell(row, EmployeeBulkTemplate.ColNationality).Length = 0, DefaultNationality, Cell(row, EmployeeBulkTemplate.ColNationality))
        placement.Email = Cell(row, EmployeeBulkTemplate.ColEmail)
        draft.Mobile = Cell(row, EmployeeBulkTemplate.ColMobile)
        draft.Pan = ImportValue.Compact(row.Get(EmployeeBulkTemplate.ColPan))
        draft.Aadhaar = ImportValue.Compact(row.Get(EmployeeBulkTemplate.ColAadhaar))
        draft.Uan = ImportValue.Compact(row.Get(EmployeeBulkTemplate.ColUan))
        draft.EsiIp = ImportValue.Compact(row.Get(EmployeeBulkTemplate.ColEsiIp))
        draft.BankAccount = ImportValue.Compact(row.Get(EmployeeBulkTemplate.ColAccount))
        draft.Ifsc = ImportValue.Compact(row.Get(EmployeeBulkTemplate.ColIfsc)).ToUpperInvariant()

        Dim bank As BankDetails = Nothing
        If (draft.BankAccount.Length = 0) <> (draft.Ifsc.Length = 0) Then
            problems.Add($"{EmployeeBulkTemplate.ColAccount} and {EmployeeBulkTemplate.ColIfsc} must both be filled, or both empty.")
        ElseIf draft.BankAccount.Length > 0 Then
            bank = New BankDetails With {.PaymentMode = PaymentMode.BankTransfer, .Ifsc = draft.Ifsc, .Account = IdEdit.ReplaceWith(draft.BankAccount)}
            problems.AddRange(BankDetailsValidator.Validate(bank, False))
        End If

        If problems.Count = 0 Then
            problems.AddRange(EmployeeValidator.Validate(draft, _today()))
            problems.AddRange(PlacementValidator.Validate(placement))
        End If
        If problems.Count > 0 Then Return String.Join(" ", problems.Distinct())
        parsed = New ParsedRow(draft, placement, bank)
        Return String.Empty
    End Function

    Private Function LoadMasters() As String
        If _units Is Nothing Then
            Dim units = _gateway.Factories()
            If Not units.Succeeded Then Return "The units could not be read: " & units.Message
            _units = units.Value
        End If
        If _departments Is Nothing Then
            Dim departments = _gateway.Departments()
            If Not departments.Succeeded Then Return "The departments could not be read: " & departments.Message
            _departments = departments.Value
        End If
        If _designations Is Nothing Then
            Dim designations = _gateway.Designations()
            If Not designations.Succeeded Then Return "The designations could not be read: " & designations.Message
            _designations = designations.Value
        End If
        If _sections Is Nothing Then
            Dim sections = _gateway.Sections()
            If Not sections.Succeeded Then Return "The sections could not be read: " & sections.Message
            _sections = sections.Value
        End If
        If _grades Is Nothing Then
            Dim grades = _gateway.Grades()
            If Not grades.Succeeded Then Return "The grades could not be read: " & grades.Message
            _grades = grades.Value
        End If
        Return String.Empty
    End Function

    Private Shared Function Cell(row As ImportRow, column As String) As String
        Return If(row.Get(column), String.Empty).Trim()
    End Function

    Private Shared Function Required(column As String) As String
        Return column & " is required."
    End Function

    Private Shared Function ReadDate(row As ImportRow, column As String, problems As List(Of String)) As Date
        Dim value As Date
        If Cell(row, column).Length = 0 Then
            problems.Add(Required(column))
        ElseIf Not ImportValue.TryDate(Cell(row, column), value) Then
            problems.Add(column & " is not a date (dd/mm/yyyy).")
        End If
        Return value
    End Function

    Private Shared Function ReadGender(row As ImportRow, problems As List(Of String)) As String
        Dim text As String = ImportTemplate.Normalize(Cell(row, EmployeeBulkTemplate.ColGender))
        If text.Length = 0 Then
            problems.Add(Required(EmployeeBulkTemplate.ColGender))
            Return String.Empty
        End If
        For Each pair As KeyValuePair(Of String, String) In EmployeeLookups.Genders
            If text = ImportTemplate.Normalize(pair.Key) OrElse text = ImportTemplate.Normalize(pair.Value) Then Return pair.Key
        Next
        problems.Add(EmployeeBulkTemplate.ColGender & " must be Male, Female or Other.")
        Return String.Empty
    End Function

    ''' <summary>Returns the id of the listed name, or 0 when the cell is empty or not in the list (a problem is added when it is required or not in the list).</summary>
    Private Shared Function ReadPick(row As ImportRow, column As String, items As IReadOnlyList(Of KeyValuePair(Of Integer, String)),
                                     isRequired As Boolean, problems As List(Of String)) As Integer
        Dim text As String = ImportTemplate.Normalize(Cell(row, column))
        If text.Length = 0 Then
            If isRequired Then problems.Add(Required(column))
            Return 0
        End If
        For Each pair As KeyValuePair(Of Integer, String) In items
            If text = ImportTemplate.Normalize(pair.Value) Then Return pair.Key
        Next
        problems.Add(column & " is not in the list.")
        Return 0
    End Function

    Private Function ReadUnit(row As ImportRow, problems As List(Of String)) As FactoryItem
        Dim text As String = ImportTemplate.Normalize(Cell(row, EmployeeBulkTemplate.ColUnit))
        If text.Length = 0 Then
            problems.Add(Required(EmployeeBulkTemplate.ColUnit))
            Return Nothing
        End If
        Dim found As FactoryItem = _units.FirstOrDefault(Function(u) ImportTemplate.Normalize(u.Code) = text OrElse ImportTemplate.Normalize(u.Name) = text)
        If found Is Nothing Then problems.Add(EmployeeBulkTemplate.ColUnit & " is not in your list.")
        Return found
    End Function

    Private Function ReadDepartment(row As ImportRow, unit As FactoryItem, problems As List(Of String)) As Integer?
        Dim text As String = ImportTemplate.Normalize(Cell(row, EmployeeBulkTemplate.ColDepartment))
        If text.Length = 0 OrElse unit Is Nothing Then Return Nothing
        Dim found As DepartmentItem = _departments.FirstOrDefault(Function(d) d.FactoryId = unit.FactoryId AndAlso
                                          (ImportTemplate.Normalize(d.Code) = text OrElse ImportTemplate.Normalize(d.Name) = text))
        If found Is Nothing Then
            problems.Add(EmployeeBulkTemplate.ColDepartment & " is not in the list for that unit.")
            Return Nothing
        End If
        Return found.DepartmentId
    End Function

    Private Function ReadDesignation(row As ImportRow, problems As List(Of String)) As Integer?
        Dim text As String = ImportTemplate.Normalize(Cell(row, EmployeeBulkTemplate.ColDesignation))
        If text.Length = 0 Then Return Nothing
        Dim found As DesignationItem = _designations.FirstOrDefault(Function(d) ImportTemplate.Normalize(d.Code) = text OrElse ImportTemplate.Normalize(d.Name) = text)
        If found Is Nothing Then
            problems.Add(EmployeeBulkTemplate.ColDesignation & " is not in your list.")
            Return Nothing
        End If
        Return found.DesignationId
    End Function

    Private Function ReadSection(row As ImportRow, departmentId As Integer?, problems As List(Of String)) As Integer?
        Dim text As String = ImportTemplate.Normalize(Cell(row, EmployeeBulkTemplate.ColSection))
        If text.Length = 0 Then Return Nothing
        If Not departmentId.HasValue Then
            If Cell(row, EmployeeBulkTemplate.ColDepartment).Length = 0 Then problems.Add(EmployeeBulkTemplate.ColDepartment & " is required when " & EmployeeBulkTemplate.ColSection & " is filled.")
            Return Nothing
        End If
        Dim found As SectionItem = _sections.FirstOrDefault(Function(s) s.DepartmentId = departmentId.Value AndAlso
                                       (ImportTemplate.Normalize(s.Code) = text OrElse ImportTemplate.Normalize(s.Name) = text))
        If found Is Nothing Then
            problems.Add(EmployeeBulkTemplate.ColSection & " is not in the list for that department.")
            Return Nothing
        End If
        Return found.SectionId
    End Function

    Private Function ReadGrade(row As ImportRow, problems As List(Of String)) As Integer?
        Dim text As String = ImportTemplate.Normalize(Cell(row, EmployeeBulkTemplate.ColGrade))
        If text.Length = 0 Then Return Nothing
        Dim found As GradeItem = _grades.FirstOrDefault(Function(g) ImportTemplate.Normalize(g.Code) = text OrElse ImportTemplate.Normalize(g.Name) = text)
        If found Is Nothing Then
            problems.Add(EmployeeBulkTemplate.ColGrade & " is not in your list.")
            Return Nothing
        End If
        Return found.GradeId
    End Function

    Private NotInheritable Class ParsedRow
        Public Sub New(draft As EmployeeDraft, placement As EmployeePlacement, bank As BankDetails)
            Me.Draft = draft
            Me.Placement = placement
            Me.Bank = bank
        End Sub

        Public ReadOnly Property Draft As EmployeeDraft
        Public ReadOnly Property Placement As EmployeePlacement
        Public ReadOnly Property Bank As BankDetails
    End Class
End Class
