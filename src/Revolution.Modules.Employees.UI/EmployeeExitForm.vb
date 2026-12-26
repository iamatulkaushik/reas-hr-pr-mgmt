Imports System.Drawing
Imports System.Globalization
Imports System.Windows.Forms
Imports Revolution.Modules.Employees

''' <summary>
''' Disable / Retire screen, plain version for testing (Brave; Sigma restyles it). Search an employee, then record that the employee left, retired, died or absconded, with an exit date (not before joining),
''' or reactivate one who has left. The rules are the service's: Edit permission on Employees, an active employee, exit date on or after the joining date. Full and final settlement is a separate screen.
''' </summary>
Friend NotInheritable Class EmployeeExitForm
    Inherits BaseForm

    Private Const FormWidth As Integer = 1100
    Private Const FormHeight As Integer = 680
    Private Const DateFormat As String = "dd-MM-yyyy"
    Private Const Caption As String = "Disable / Retire"
    Private Shared ReadOnly LeftReasons As SeparationReason() = {SeparationReason.Resignation, SeparationReason.Termination, SeparationReason.ContractEnd, SeparationReason.Retrenchment, SeparationReason.Disablement}

    Private ReadOnly _services As EmployeesServices
    Private ReadOnly _canEdit As Boolean
    Private ReadOnly _canOverrule As Boolean
    Private ReadOnly _openSettlement As Action(Of Integer, Date)
    Private ReadOnly _search As New TextBox()
    Private ReadOnly _includeLeft As New CheckBox()
    Private ReadOnly _reason As New ComboBox()
    Private ReadOnly _leaveType As New ComboBox()
    Private ReadOnly _noticePeriod As New NumericUpDown()
    Private ReadOnly _noticeServed As New NumericUpDown()
    Private ReadOnly _exitDate As New DateTimePicker()
    Private ReadOnly _grid As New DataGridView()
    Private ReadOnly _find As New Button()
    Private ReadOnly _record As New Button()
    Private ReadOnly _reactivate As New Button()
    Private ReadOnly _settle As New Button()
    Private ReadOnly _exit As New Button()

    ''' <summary>openSettlement (employee id, exit date) opens the Full and Final screen; without it that button is not shown. canOverrule is Approve on Employees.</summary>
    Public Sub New(services As EmployeesServices, canEdit As Boolean, Optional canOverrule As Boolean = False, Optional openSettlement As Action(Of Integer, Date) = Nothing)
        MyBase.New(Caption, "Record that an employee left, or bring one back.")
        If services Is Nothing Then Throw New ArgumentNullException(NameOf(services))
        _services = services
        _canEdit = canEdit
        _canOverrule = canOverrule
        _openSettlement = openSettlement
        ClientSize = New Size(FormWidth, FormHeight)
        BuildLayout()
    End Sub

    Private Sub BuildLayout()
        ConfigureGrid()

        _search.MaxLength = 100
        _includeLeft.Text = "Include employees who have left"
        _includeLeft.AutoSize = True
        _reason.DropDownStyle = ComboBoxStyle.DropDownList
        _reason.Items.Add(EmployeeStatus.Left.ToString())
        _reason.Items.Add(EmployeeStatus.Retired.ToString())
        _reason.Items.Add(EmployeeStatus.Deceased.ToString())
        _reason.Items.Add(EmployeeStatus.Absconded.ToString())
        _reason.SelectedIndex = 0
        _leaveType.DropDownStyle = ComboBoxStyle.DropDownList
        For Each kind As SeparationReason In LeftReasons
            _leaveType.Items.Add(kind)
        Next
        _leaveType.SelectedIndex = 0
        _noticePeriod.Maximum = SeparationInfo.MaxNoticeDays
        _noticePeriod.Value = SeparationInfo.DefaultNoticeDays
        _noticeServed.Maximum = SeparationInfo.MaxNoticeDays
        AddHandler _reason.SelectedIndexChanged, Sub(sender As Object, e As EventArgs) _leaveType.Enabled = (_reason.SelectedIndex = 0)

        Dim fields As New FieldGrid() With {.MaxColumns = 4, .MinColumnWidth = 200}
        AddField(fields, "Search (name or code)", _search)
        AddField(fields, "List", _includeLeft)
        AddField(fields, "Reason for leaving", _reason)
        AddField(fields, "If left, how", _leaveType)
        AddField(fields, "Exit date", _exitDate)
        AddField(fields, "Notice period (days)", _noticePeriod)
        AddField(fields, "Notice served (days)", _noticeServed)

        Dim buttons As New List(Of Button)()
        AddButton(buttons, _find, "Find", Sub() DoFind())
        AddButton(buttons, _record, "Record exit", Sub() DoRecordExit())
        AddButton(buttons, _reactivate, "Reactivate", Sub() DoReactivate())
        If _openSettlement IsNot Nothing Then AddButton(buttons, _settle, "Open Full and Final", Sub() DoSettle())
        _exit.Text = "Exit"
        _exit.DialogResult = DialogResult.Cancel
        buttons.Add(_exit)
        _record.Enabled = _canEdit
        _reactivate.Enabled = _canEdit
        CancelButton = _exit
        AcceptButton = _find
        BuildStandardLayout(fields, buttons, _grid)
    End Sub

    Private Shared Sub AddButton(buttons As List(Of Button), button As Button, text As String, action As Action)
        button.Text = text
        buttons.Add(button)
        AddHandler button.Click, Sub(sender As Object, e As EventArgs) action()
    End Sub

    Private Sub ConfigureGrid()
        _grid.Dock = DockStyle.Fill
        _grid.ReadOnly = True
        _grid.AllowUserToAddRows = False
        _grid.AllowUserToDeleteRows = False
        _grid.RowHeadersVisible = False
        _grid.AutoGenerateColumns = False
        _grid.MultiSelect = False
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        AddColumn(NameOf(Line.Code), "Code", 10)
        AddColumn(NameOf(Line.Name), "Name", 22)
        AddColumn(NameOf(Line.Unit), "Unit", 14)
        AddColumn(NameOf(Line.Department), "Department", 14)
        AddColumn(NameOf(Line.Designation), "Designation", 14)
        AddColumn(NameOf(Line.Joined), "Joined", 10)
        AddColumn(NameOf(Line.State), "Status", 10)
    End Sub

    Private Sub AddColumn(property_ As String, header As String, weight As Single)
        _grid.Columns.Add(New DataGridViewTextBoxColumn With {.DataPropertyName = property_, .HeaderText = header, .FillWeight = weight, .Name = property_})
    End Sub

    Private Sub DoFind()
        ClearValidation()
        Dim result As OperationResult(Of IReadOnlyList(Of EmployeeSummary)) = _services.Employees.List(_search.Text, Nothing, Not _includeLeft.Checked)
        If Not result.Succeeded Then
            ShowError(result.Message)
            Return
        End If
        _grid.DataSource = result.Value.Select(Function(e) New Line(e)).ToList()
        ShowStatus($"{result.Value.Count.ToString(CultureInfo.InvariantCulture)} employees.")
    End Sub

    Private Function Picked() As Line
        Dim line As Line = TryCast(If(_grid.CurrentRow Is Nothing, Nothing, _grid.CurrentRow.DataBoundItem), Line)
        If line Is Nothing Then ShowError("Pick an employee in the list first.")
        Return line
    End Function

    Private Sub DoRecordExit()
        ClearValidation()
        Dim line As Line = Picked()
        If line Is Nothing Then Return
        Dim status As EmployeeStatus = CType(_reason.SelectedIndex + EmployeeStatus.Left, EmployeeStatus)
        Dim advice As OperationResult(Of ExitAdvice) = _services.Employees.CheckExit(line.EmployeeId, _exitDate.Value.Date)
        If Not advice.Succeeded Then
            ShowError(advice.Message)
            Return
        End If
        Dim overrule As Boolean = False
        If advice.Value.IsBlocked Then
            If Not _canOverrule Then
                SetFieldError(_exitDate, advice.Value.Blocked)
                Return
            End If
            Dim sure As String = advice.Value.Blocked & Environment.NewLine & Environment.NewLine & "Record the exit anyway, as the Owner?"
            If MessageBox.Show(Me, sure, Caption, MessageBoxButtons.YesNo, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then Return
            overrule = True
        End If
        Dim ask As String = $"Record {status} on {_exitDate.Value.Date.ToString(DateFormat, CultureInfo.InvariantCulture)} for {line.Code} {line.Name}?"
        If advice.Value.Warning.Length > 0 Then ask &= Environment.NewLine & Environment.NewLine & advice.Value.Warning
        If MessageBox.Show(Me, ask, Caption, MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then Return
        Finish(_services.Employees.RecordExit(line.EmployeeId, _exitDate.Value.Date, status, overrule, Separation(status)), _exitDate,
               If(_openSettlement Is Nothing, "The exit is recorded.", "The exit is recorded. Use Open Full and Final to settle the employee."))
    End Sub

    Private Function Separation(status As EmployeeStatus) As SeparationInfo
        Dim reason As SeparationReason = If(status = EmployeeStatus.Left, CType(_leaveType.SelectedItem, SeparationReason), SeparationInfo.DefaultReason(status))
        Return New SeparationInfo(reason, CInt(_noticePeriod.Value), CInt(_noticeServed.Value))
    End Function

    Private Sub DoSettle()
        Dim line As Line = Picked()
        If line Is Nothing Then Return
        _openSettlement(line.EmployeeId, _exitDate.Value.Date)
    End Sub

    Private Sub DoReactivate()
        ClearValidation()
        Dim line As Line = Picked()
        If line Is Nothing Then Return
        Dim ask As String = $"Reactivate {line.Code} {line.Name}?"
        If MessageBox.Show(Me, ask, Caption, MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then Return
        Finish(_services.Employees.Reactivate(line.EmployeeId), _grid, "The employee is active again.")
    End Sub

    Private Sub Finish(result As OperationResult, field As Control, done As String)
        If Not result.Succeeded Then
            SetFieldError(field, result.Message)
            Return
        End If
        DoFind()
        ShowStatus(done)
    End Sub

    Protected Overrides Sub OnRefreshRequested()
        DoFind()
    End Sub

    Private NotInheritable Class Line
        Public Sub New(item As EmployeeSummary)
            EmployeeId = item.EmployeeId
            Code = item.EmpCode
            Name = item.FullName
            Unit = item.FactoryName
            Department = item.DepartmentName
            Designation = item.DesignationName
            Joined = item.JoinDate.ToString(DateFormat, CultureInfo.InvariantCulture)
            State = item.Status.ToString()
        End Sub

        Public ReadOnly Property EmployeeId As Integer
        Public ReadOnly Property Code As String
        Public ReadOnly Property Name As String
        Public ReadOnly Property Unit As String
        Public ReadOnly Property Department As String
        Public ReadOnly Property Designation As String
        Public ReadOnly Property Joined As String
        Public ReadOnly Property State As String
    End Class
End Class
