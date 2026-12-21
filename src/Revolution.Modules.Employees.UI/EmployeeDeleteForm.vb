Imports System.Drawing
Imports System.Globalization
Imports System.Windows.Forms
Imports Revolution.Modules.Employees

''' <summary>
''' Delete screen, plain version for testing (Brave; Sigma restyles it). Owner only. For an employee entered by mistake: Check shows what refers to the employee as counts per kind (never values);
''' the employee code is typed to confirm; Delete removes the employee and the rows that hang on it. An employee with history is refused: use Disable / Retire instead.
''' </summary>
Friend NotInheritable Class EmployeeDeleteForm
    Inherits BaseForm

    Private Const FormWidth As Integer = 1000
    Private Const FormHeight As Integer = 640
    Private Const Caption As String = "Delete employee"

    Private ReadOnly _services As EmployeesServices
    Private ReadOnly _canDelete As Boolean
    Private ReadOnly _search As New TextBox()
    Private ReadOnly _includeLeft As New CheckBox()
    Private ReadOnly _typedCode As New TextBox()
    Private ReadOnly _grid As New DataGridView()
    Private ReadOnly _blockers As New TextBox()
    Private ReadOnly _find As New Button()
    Private ReadOnly _check As New Button()
    Private ReadOnly _delete As New Button()
    Private ReadOnly _exit As New Button()

    Public Sub New(services As EmployeesServices, canDelete As Boolean)
        MyBase.New(Caption, "For an employee entered by mistake. An employee with history is disabled or retired instead.")
        If services Is Nothing Then Throw New ArgumentNullException(NameOf(services))
        _services = services
        _canDelete = canDelete
        ClientSize = New Size(FormWidth, FormHeight)
        BuildLayout()
    End Sub

    Private Sub BuildLayout()
        ConfigureGrid()
        Content.Controls.Add(_grid)
        _search.MaxLength = 100
        _includeLeft.Text = "Include employees who have left"
        _includeLeft.AutoSize = True
        _typedCode.MaxLength = 30
        _blockers.ReadOnly = True
        _blockers.Multiline = True
        _blockers.Height = 60

        Dim layout As TableLayoutPanel = CreateFormLayout()
        AddField(layout, "Search (name or code)", _search)
        AddField(layout, "List", _includeLeft)
        AddField(layout, "What refers to the employee", _blockers)
        AddField(layout, "Type the employee code to confirm", _typedCode)

        Dim bar As FlowLayoutPanel = CreateButtonBar()
        _exit.Text = "Exit"
        _exit.DialogResult = DialogResult.Cancel
        CancelButton = _exit
        bar.Controls.Add(_exit)
        AddButton(bar, _delete, "Delete", Sub() DoDelete())
        AddButton(bar, _check, "Check", Sub() DoCheck())
        AddButton(bar, _find, "Find", Sub() DoFind())
        _delete.Enabled = _canDelete
        _check.Enabled = _canDelete
    End Sub

    Private Shared Sub AddButton(bar As FlowLayoutPanel, button As Button, text As String, action As Action)
        button.Text = text
        button.AutoSize = True
        bar.Controls.Add(button)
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
        AddColumn(NameOf(Line.Code), "Code", 12)
        AddColumn(NameOf(Line.Name), "Name", 30)
        AddColumn(NameOf(Line.Unit), "Unit", 20)
        AddColumn(NameOf(Line.Joined), "Joined", 14)
        AddColumn(NameOf(Line.State), "Status", 14)
        AddHandler _grid.SelectionChanged, Sub(sender As Object, e As EventArgs) ClearConfirmation()
    End Sub

    Private Sub AddColumn(property_ As String, header As String, weight As Single)
        _grid.Columns.Add(New DataGridViewTextBoxColumn With {.DataPropertyName = property_, .HeaderText = header, .FillWeight = weight, .Name = property_})
    End Sub

    Private Sub ClearConfirmation()
        _typedCode.Clear()
        _blockers.Clear()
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

    Private Sub DoCheck()
        ClearValidation()
        Dim line As Line = Picked()
        If line Is Nothing Then Return
        Dim found As OperationResult(Of IReadOnlyList(Of DeleteBlocker)) = _services.Employees.CheckDelete(line.EmployeeId)
        If Not found.Succeeded Then
            ShowError(found.Message)
            Return
        End If
        If found.Value.Count = 0 Then
            _blockers.Text = "Nothing refers to this employee. It can be deleted."
        Else
            _blockers.Text = String.Join(", ", found.Value.Select(Function(b) $"{b.Kind} {b.Count.ToString(CultureInfo.InvariantCulture)}")) & ". Use Disable / Retire instead."
        End If
    End Sub

    Private Sub DoDelete()
        ClearValidation()
        Dim line As Line = Picked()
        If line Is Nothing Then Return
        Dim ask As String = $"Delete {line.Code} {line.Name} for good? This cannot be undone."
        If MessageBox.Show(Me, ask, Caption, MessageBoxButtons.YesNo, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then Return
        Dim result As OperationResult = _services.Employees.Delete(line.EmployeeId, _typedCode.Text)
        If Not result.Succeeded Then
            SetFieldError(_typedCode, result.Message)
            ShowError(result.Message)
            Return
        End If
        ClearConfirmation()
        DoFind()
        ShowStatus("The employee is deleted.")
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
            Joined = item.JoinDate.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture)
            State = item.Status.ToString()
        End Sub

        Public ReadOnly Property EmployeeId As Integer
        Public ReadOnly Property Code As String
        Public ReadOnly Property Name As String
        Public ReadOnly Property Unit As String
        Public ReadOnly Property Joined As String
        Public ReadOnly Property State As String
    End Class
End Class
