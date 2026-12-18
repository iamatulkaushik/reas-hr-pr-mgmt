Imports System.Drawing
Imports System.Globalization
Imports System.Windows.Forms
Imports Revolution.Modules.Expenses

''' <summary>
''' Expense categories screen, plain version for testing (Brave; Sigma restyles it). Lists the categories; pick one to edit it, or clear the pick for a new one.
''' A limit of 0 means no limit. Categories are made inactive, never deleted.
''' </summary>
Friend NotInheritable Class ExpenseCategoriesForm
    Inherits BaseForm

    Private Const FormWidth As Integer = 900
    Private Const FormHeight As Integer = 600
    Private Const NameLength As Integer = 100

    Private Shared ReadOnly Indian As CultureInfo = CultureInfo.GetCultureInfo("en-IN")

    Private ReadOnly _services As ExpensesServices
    Private ReadOnly _canSave As Boolean
    Private ReadOnly _name As New TextBox()
    Private ReadOnly _perClaim As New NumericUpDown()
    Private ReadOnly _perMonth As New NumericUpDown()
    Private ReadOnly _active As New CheckBox()
    Private ReadOnly _showInactive As New CheckBox()
    Private ReadOnly _grid As New DataGridView()
    Private ReadOnly _save As New Button()
    Private ReadOnly _newOne As New Button()
    Private ReadOnly _load As New Button()
    Private ReadOnly _exit As New Button()
    Private _pickedId As Integer?

    Public Sub New(services As ExpensesServices, canSave As Boolean)
        MyBase.New("Expense categories", "Add or change the categories claims are made under.")
        If services Is Nothing Then Throw New ArgumentNullException(NameOf(services))
        _services = services
        _canSave = canSave
        ClientSize = New Size(FormWidth, FormHeight)
        BuildLayout()
        DoLoad()
    End Sub

    Private Sub BuildLayout()
        ConfigureGrid()
        Content.Controls.Add(_grid)

        _name.MaxLength = NameLength
        For Each box As NumericUpDown In New NumericUpDown() {_perClaim, _perMonth}
            box.DecimalPlaces = 2
            box.Minimum = 0D
            box.Maximum = ExpenseService.MaxAmount
        Next
        _active.Text = "Active"
        _active.Checked = True
        _active.AutoSize = True
        _showInactive.Text = "Show inactive categories"
        _showInactive.AutoSize = True

        Dim layout As TableLayoutPanel = CreateFormLayout()
        AddField(layout, "Name", _name)
        AddField(layout, "Limit per claim (0 for none)", _perClaim)
        AddField(layout, "Limit per month (0 for none)", _perMonth)
        AddField(layout, "Status", _active)
        AddField(layout, "List", _showInactive)

        Dim bar As FlowLayoutPanel = CreateButtonBar()
        _exit.Text = "Exit"
        _exit.DialogResult = DialogResult.Cancel
        CancelButton = _exit
        bar.Controls.Add(_exit)
        AddButton(bar, _save, "Save", Sub() DoSave())
        AddButton(bar, _newOne, "New", Sub() ClearEditor())
        AddButton(bar, _load, "Load", Sub() DoLoad())
        _save.Enabled = _canSave
        AddHandler _grid.SelectionChanged, Sub(sender As Object, e As EventArgs) OnPick()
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
        AddColumn(NameOf(CategoryLine.Name), "Category", 40, False)
        AddColumn(NameOf(CategoryLine.PerClaim), "Per claim", 20, True)
        AddColumn(NameOf(CategoryLine.PerMonth), "Per month", 20, True)
        AddColumn(NameOf(CategoryLine.State), "Status", 20, False)
    End Sub

    Private Sub AddColumn(property_ As String, header As String, weight As Single, right As Boolean)
        Dim column As New DataGridViewTextBoxColumn With {.DataPropertyName = property_, .HeaderText = header, .FillWeight = weight, .Name = property_}
        If right Then column.DefaultCellStyle = New DataGridViewCellStyle With {.Alignment = DataGridViewContentAlignment.MiddleRight}
        _grid.Columns.Add(column)
    End Sub

    Private Sub DoLoad()
        ClearValidation()
        Dim result As OperationResult(Of IReadOnlyList(Of ExpenseCategoryItem)) = _services.Expenses.ListCategories(_showInactive.Checked)
        If Not result.Succeeded Then
            ShowError(result.Message)
            Return
        End If
        _grid.DataSource = result.Value.Select(Function(c) New CategoryLine(c)).ToList()
        ShowStatus($"{result.Value.Count.ToString(CultureInfo.InvariantCulture)} categories.")
    End Sub

    Private Sub OnPick()
        Dim line As CategoryLine = TryCast(If(_grid.CurrentRow Is Nothing, Nothing, _grid.CurrentRow.DataBoundItem), CategoryLine)
        If line Is Nothing Then Return
        _pickedId = line.CategoryId
        _name.Text = line.Name
        _perClaim.Value = line.PerClaimValue
        _perMonth.Value = line.PerMonthValue
        _active.Checked = line.IsActive
    End Sub

    Private Sub ClearEditor()
        _pickedId = Nothing
        _name.Clear()
        _perClaim.Value = 0D
        _perMonth.Value = 0D
        _active.Checked = True
        _grid.ClearSelection()
    End Sub

    Private Sub DoSave()
        ClearValidation()
        Dim category As New ExpenseCategoryWrite With {
            .CategoryId = _pickedId,
            .Name = _name.Text,
            .PerClaimLimit = If(_perClaim.Value > 0D, CType(_perClaim.Value, Decimal?), Nothing),
            .PerMonthLimit = If(_perMonth.Value > 0D, CType(_perMonth.Value, Decimal?), Nothing),
            .IsActive = _active.Checked}
        Dim result As OperationResult(Of Integer) = _services.Expenses.SaveCategory(category)
        If Not result.Succeeded Then
            SetFieldError(_name, result.Message)
            ShowError(result.Message)
            Return
        End If
        ClearEditor()
        DoLoad()
        ShowStatus("The category is saved.")
    End Sub

    Protected Overrides Sub OnRefreshRequested()
        DoLoad()
    End Sub

    Private Shared Function Limit(value As Decimal?) As String
        Return If(value.HasValue, value.Value.ToString("C2", Indian), "No limit")
    End Function

    Private NotInheritable Class CategoryLine
        Public Sub New(item As ExpenseCategoryItem)
            CategoryId = item.CategoryId
            Name = item.Name
            PerClaim = Limit(item.PerClaimLimit)
            PerMonth = Limit(item.PerMonthLimit)
            PerClaimValue = item.PerClaimLimit.GetValueOrDefault()
            PerMonthValue = item.PerMonthLimit.GetValueOrDefault()
            IsActive = item.IsActive
            State = If(item.IsActive, "Active", "Inactive")
        End Sub

        Public ReadOnly Property CategoryId As Integer
        Public ReadOnly Property Name As String
        Public ReadOnly Property PerClaim As String
        Public ReadOnly Property PerMonth As String
        Public ReadOnly Property PerClaimValue As Decimal
        Public ReadOnly Property PerMonthValue As Decimal
        Public ReadOnly Property IsActive As Boolean
        Public ReadOnly Property State As String
    End Class
End Class
