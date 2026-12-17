Imports System.Drawing
Imports System.Globalization
Imports System.Windows.Forms
Imports Revolution.Modules.Assets

''' <summary>
''' Asset types screen, plain version for testing (Brave; Sigma restyles it). A type has a name and a useful life in months, which sets the depreciation. Pick a type to edit it; types are made inactive, never deleted.
''' </summary>
Friend NotInheritable Class AssetTypesForm
    Inherits BaseForm

    Private Const FormWidth As Integer = 900
    Private Const FormHeight As Integer = 600
    Private Const NameLength As Integer = 60

    Private ReadOnly _services As AssetsServices
    Private ReadOnly _name As New TextBox()
    Private ReadOnly _life As New NumericUpDown()
    Private ReadOnly _active As New CheckBox()
    Private ReadOnly _showInactive As New CheckBox()
    Private ReadOnly _grid As New DataGridView()
    Private ReadOnly _save As New Button()
    Private ReadOnly _newOne As New Button()
    Private ReadOnly _load As New Button()
    Private ReadOnly _exit As New Button()
    Private _pickedId As Integer?

    Public Sub New(services As AssetsServices)
        MyBase.New("Asset types", "Add or change the kinds of asset, with the useful life used for depreciation.")
        If services Is Nothing Then Throw New ArgumentNullException(NameOf(services))
        _services = services
        ClientSize = New Size(FormWidth, FormHeight)
        BuildLayout()
        DoLoad()
    End Sub

    Private Sub BuildLayout()
        ConfigureGrid()
        Content.Controls.Add(_grid)
        _name.MaxLength = NameLength
        _life.Minimum = 1D
        _life.Maximum = AssetService.MaxLifeMonths
        _life.Value = 36D
        _active.Text = "Active"
        _active.Checked = True
        _active.AutoSize = True
        _showInactive.Text = "Show inactive types"
        _showInactive.AutoSize = True

        Dim layout As TableLayoutPanel = CreateFormLayout()
        AddField(layout, "Name", _name)
        AddField(layout, "Useful life (months)", _life)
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
        AddColumn(NameOf(TypeLine.Name), "Type", 50, False)
        AddColumn(NameOf(TypeLine.Life), "Useful life (months)", 25, True)
        AddColumn(NameOf(TypeLine.State), "Status", 25, False)
    End Sub

    Private Sub AddColumn(property_ As String, header As String, weight As Single, right As Boolean)
        Dim column As New DataGridViewTextBoxColumn With {.DataPropertyName = property_, .HeaderText = header, .FillWeight = weight, .Name = property_}
        If right Then column.DefaultCellStyle = New DataGridViewCellStyle With {.Alignment = DataGridViewContentAlignment.MiddleRight}
        _grid.Columns.Add(column)
    End Sub

    Private Sub DoLoad()
        ClearValidation()
        Dim result As OperationResult(Of IReadOnlyList(Of AssetTypeItem)) = _services.Assets.ListTypes(_showInactive.Checked)
        If Not result.Succeeded Then
            ShowError(result.Message)
            Return
        End If
        _grid.DataSource = result.Value.Select(Function(t) New TypeLine(t)).ToList()
        ShowStatus($"{result.Value.Count.ToString(CultureInfo.InvariantCulture)} types.")
    End Sub

    Private Sub OnPick()
        Dim line As TypeLine = TryCast(If(_grid.CurrentRow Is Nothing, Nothing, _grid.CurrentRow.DataBoundItem), TypeLine)
        If line Is Nothing Then Return
        _pickedId = line.TypeId
        _name.Text = line.Name
        _life.Value = Math.Max(_life.Minimum, Math.Min(_life.Maximum, line.LifeMonths))
        _active.Checked = line.IsActive
    End Sub

    Private Sub ClearEditor()
        _pickedId = Nothing
        _name.Clear()
        _life.Value = 36D
        _active.Checked = True
        _grid.ClearSelection()
    End Sub

    Private Sub DoSave()
        ClearValidation()
        Dim assetType As New AssetTypeWrite With {.AssetTypeId = _pickedId, .Name = _name.Text, .UsefulLifeMonths = CInt(_life.Value), .IsActive = _active.Checked}
        Dim result As OperationResult(Of Integer) = _services.Assets.SaveType(assetType)
        If Not result.Succeeded Then
            SetFieldError(_name, result.Message)
            ShowError(result.Message)
            Return
        End If
        ClearEditor()
        DoLoad()
        ShowStatus("The type is saved.")
    End Sub

    Protected Overrides Sub OnRefreshRequested()
        DoLoad()
    End Sub

    Private NotInheritable Class TypeLine
        Public Sub New(item As AssetTypeItem)
            TypeId = item.AssetTypeId
            Name = item.Name
            LifeMonths = item.UsefulLifeMonths
            Life = item.UsefulLifeMonths.ToString(CultureInfo.InvariantCulture)
            IsActive = item.IsActive
            State = If(item.IsActive, "Active", "Inactive")
        End Sub

        Public ReadOnly Property TypeId As Integer
        Public ReadOnly Property Name As String
        Public ReadOnly Property LifeMonths As Integer
        Public ReadOnly Property Life As String
        Public ReadOnly Property IsActive As Boolean
        Public ReadOnly Property State As String
    End Class
End Class
