Imports System.Drawing
Imports System.Globalization
Imports System.Windows.Forms
Imports Revolution.Modules.Employees

''' <summary>
''' Education screen, plain version for testing (Brave; Sigma restyles it). Search an employee, load the qualifications, change the grid (add rows at the bottom, delete a row with the Delete key) and Save.
''' The whole list is saved at once. The year of passing is optional.
''' </summary>
Friend NotInheritable Class EmployeeEducationForm
    Inherits BaseForm

    Private Const FormWidth As Integer = 1150
    Private Const FormHeight As Integer = 700
    Private Const ColQualification As String = "Qualification"
    Private Const ColInstitute As String = "Institute"
    Private Const ColBoard As String = "BoardOrUniversity"
    Private Const ColYear As String = "PassYear"
    Private Const ColResult As String = "Result"

    Private ReadOnly _services As EmployeesServices
    Private ReadOnly _canEdit As Boolean
    Private ReadOnly _search As New TextBox()
    Private ReadOnly _employees As New ComboBox()
    Private ReadOnly _grid As New DataGridView()
    Private ReadOnly _find As New Button()
    Private ReadOnly _load As New Button()
    Private ReadOnly _save As New Button()
    Private ReadOnly _exit As New Button()

    Public Sub New(services As EmployeesServices, canEdit As Boolean)
        MyBase.New("Education", "Qualifications of an employee. The whole list is saved at once.")
        If services Is Nothing Then Throw New ArgumentNullException(NameOf(services))
        _services = services
        _canEdit = canEdit
        ClientSize = New Size(FormWidth, FormHeight)
        BuildLayout()
    End Sub

    Private Sub BuildLayout()
        ConfigureGrid()
        Content.Controls.Add(_grid)
        _search.MaxLength = 100
        _employees.DropDownStyle = ComboBoxStyle.DropDownList

        Dim layout As TableLayoutPanel = CreateFormLayout()
        AddField(layout, "Search (name or code)", _search)
        AddField(layout, "Employee", _employees)

        Dim bar As FlowLayoutPanel = CreateButtonBar()
        _exit.Text = "Exit"
        _exit.DialogResult = DialogResult.Cancel
        CancelButton = _exit
        bar.Controls.Add(_exit)
        AddButton(bar, _save, "Save", Sub() DoSave())
        AddButton(bar, _load, "Load", Sub() DoLoad())
        AddButton(bar, _find, "Find", Sub() DoFind())
        _save.Enabled = _canEdit
        _grid.ReadOnly = Not _canEdit
        _grid.AllowUserToAddRows = _canEdit
        _grid.AllowUserToDeleteRows = _canEdit
    End Sub

    Private Shared Sub AddButton(bar As FlowLayoutPanel, button As Button, text As String, action As Action)
        button.Text = text
        button.AutoSize = True
        bar.Controls.Add(button)
        AddHandler button.Click, Sub(sender As Object, e As EventArgs) action()
    End Sub

    Private Sub ConfigureGrid()
        _grid.Dock = DockStyle.Fill
        _grid.RowHeadersVisible = False
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        AddColumn(ColQualification, "Qualification", 22)
        AddColumn(ColInstitute, "Institute", 25)
        AddColumn(ColBoard, "Board or university", 25)
        AddColumn(ColYear, "Year of passing", 10)
        AddColumn(ColResult, "Result", 18)
    End Sub

    Private Sub AddColumn(name As String, header As String, weight As Single)
        _grid.Columns.Add(New DataGridViewTextBoxColumn With {.Name = name, .HeaderText = header, .FillWeight = weight})
    End Sub

    Private Sub DoFind()
        ClearValidation()
        Dim result As OperationResult(Of IReadOnlyList(Of EmployeeSummary)) = _services.Employees.List(_search.Text, Nothing, True)
        If Not result.Succeeded Then
            ShowError(result.Message)
            Return
        End If
        _employees.DisplayMember = NameOf(Choice.Text)
        _employees.ValueMember = NameOf(Choice.EmployeeId)
        _employees.DataSource = result.Value.Select(Function(e) New Choice(e.EmployeeId, $"{e.EmpCode} {e.FullName}")).ToList()
        ShowStatus($"{result.Value.Count.ToString(CultureInfo.InvariantCulture)} employees.")
        If result.Value.Count > 0 Then DoLoad()
    End Sub

    Private Function PickedId() As Integer
        If _employees.SelectedValue Is Nothing Then
            ShowError("Find and pick an employee first.")
            Return 0
        End If
        Return CInt(_employees.SelectedValue)
    End Function

    Private Sub DoLoad()
        ClearValidation()
        Dim id As Integer = PickedId()
        If id = 0 Then Return
        Dim result As OperationResult(Of IReadOnlyList(Of EducationRow)) = _services.Education.List(id)
        If Not result.Succeeded Then
            ShowError(result.Message)
            Return
        End If
        _grid.Rows.Clear()
        For Each row As EducationRow In result.Value
            _grid.Rows.Add(row.Qualification, row.Institute, row.BoardOrUniversity, If(row.PassYear.HasValue, row.PassYear.Value.ToString(CultureInfo.InvariantCulture), String.Empty), row.Result)
        Next
        ShowStatus($"{result.Value.Count.ToString(CultureInfo.InvariantCulture)} rows.")
    End Sub

    Private Sub DoSave()
        ClearValidation()
        Dim id As Integer = PickedId()
        If id = 0 Then Return
        _grid.EndEdit()
        Dim rows As New List(Of EducationRow)()
        For Each gridRow As DataGridViewRow In _grid.Rows
            If gridRow.IsNewRow Then Continue For
            Dim year As Integer? = Nothing
            Dim yearText As String = Cell(gridRow, ColYear)
            If yearText.Length > 0 Then
                Dim parsed As Integer
                If Not Integer.TryParse(yearText, NumberStyles.None, CultureInfo.InvariantCulture, parsed) Then
                    ShowError($"Row {(gridRow.Index + 1).ToString(CultureInfo.InvariantCulture)}: the year of passing is not a number.")
                    Return
                End If
                year = parsed
            End If
            rows.Add(New EducationRow With {.Qualification = Cell(gridRow, ColQualification), .Institute = Cell(gridRow, ColInstitute),
                                            .BoardOrUniversity = Cell(gridRow, ColBoard), .PassYear = year, .Result = Cell(gridRow, ColResult)})
        Next
        Dim saved As OperationResult(Of Integer) = _services.Education.Save(id, rows)
        If Not saved.Succeeded Then
            ShowError(saved.Message)
            Return
        End If
        DoLoad()
        ShowStatus($"{saved.Value.ToString(CultureInfo.InvariantCulture)} rows are saved.")
    End Sub

    Private Shared Function Cell(row As DataGridViewRow, column As String) As String
        Dim value As Object = row.Cells(column).Value
        Return If(value Is Nothing, String.Empty, Convert.ToString(value, CultureInfo.InvariantCulture)).Trim()
    End Function

    Protected Overrides Sub OnRefreshRequested()
        DoFind()
    End Sub

    Private NotInheritable Class Choice
        Public Sub New(employeeId As Integer, text As String)
            Me.EmployeeId = employeeId
            Me.Text = text
        End Sub

        Public ReadOnly Property EmployeeId As Integer
        Public ReadOnly Property Text As String
    End Class
End Class
