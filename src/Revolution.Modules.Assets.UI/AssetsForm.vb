Imports System.Drawing
Imports System.Globalization
Imports System.Windows.Forms
Imports Revolution.Modules.Assets

''' <summary>
''' Assets screen, plain version for testing (Brave; Sigma restyles it). Lists the assets; pick one to issue it to an employee (employee id, date, condition, expected return), take it back
''' (in stock or damaged), mark it lost, damaged or written off, or see its history. A lost or damaged asset that was issued can then be recovered in Asset recoveries.
''' </summary>
Friend NotInheritable Class AssetsForm
    Inherits BaseForm

    Private Const FormWidth As Integer = 1250
    Private Const FormHeight As Integer = 760
    Private Const AllStatuses As String = "All"
    Private Const ConditionLength As Integer = 100
    Private Const DateFormat As String = "dd-MM-yyyy"

    Private Shared ReadOnly Indian As CultureInfo = CultureInfo.GetCultureInfo("en-IN")

    Private ReadOnly _services As AssetsServices
    Private ReadOnly _status As New ComboBox()
    Private ReadOnly _employeeId As New NumericUpDown()
    Private ReadOnly _heldOnly As New CheckBox()
    Private ReadOnly _issueTo As New NumericUpDown()
    Private ReadOnly _actionDate As New DateTimePicker()
    Private ReadOnly _hasExpected As New CheckBox()
    Private ReadOnly _expected As New DateTimePicker()
    Private ReadOnly _condition As New TextBox()
    Private ReadOnly _returnAs As New ComboBox()
    Private ReadOnly _markAs As New ComboBox()
    Private ReadOnly _grid As New DataGridView()
    Private ReadOnly _load As New Button()
    Private ReadOnly _newAsset As New Button()
    Private ReadOnly _issue As New Button()
    Private ReadOnly _return As New Button()
    Private ReadOnly _mark As New Button()
    Private ReadOnly _history As New Button()
    Private ReadOnly _exit As New Button()

    Public Sub New(services As AssetsServices)
        MyBase.New("Assets", "Add, issue, take back and mark assets.")
        If services Is Nothing Then Throw New ArgumentNullException(NameOf(services))
        _services = services
        ClientSize = New Size(FormWidth, FormHeight)
        BuildLayout()
    End Sub

    Private Sub BuildLayout()
        ConfigureGrid()
        Content.Controls.Add(_grid)

        _status.DropDownStyle = ComboBoxStyle.DropDownList
        _status.Items.Add(AllStatuses)
        For Each value As AssetStatus In [Enum].GetValues(GetType(AssetStatus))
            _status.Items.Add(value.ToString())
        Next
        _status.SelectedIndex = 0
        _employeeId.Minimum = 0D
        _employeeId.Maximum = Integer.MaxValue
        _heldOnly.Text = "Only assets held by an employee"
        _heldOnly.AutoSize = True
        _issueTo.Minimum = 0D
        _issueTo.Maximum = Integer.MaxValue
        _hasExpected.Text = "Has an expected return date"
        _hasExpected.AutoSize = True
        _condition.MaxLength = ConditionLength
        _returnAs.DropDownStyle = ComboBoxStyle.DropDownList
        _returnAs.Items.Add(AssetStatus.InStock.ToString())
        _returnAs.Items.Add(AssetStatus.Damaged.ToString())
        _returnAs.SelectedIndex = 0
        _markAs.DropDownStyle = ComboBoxStyle.DropDownList
        _markAs.Items.Add(AssetStatus.Lost.ToString())
        _markAs.Items.Add(AssetStatus.Damaged.ToString())
        _markAs.Items.Add(AssetStatus.WrittenOff.ToString())
        _markAs.SelectedIndex = 0

        Dim layout As TableLayoutPanel = CreateFormLayout()
        AddField(layout, "Status", _status)
        AddField(layout, "Held by employee id (0 for anyone)", _employeeId)
        AddField(layout, "Holders", _heldOnly)
        AddField(layout, "Issue to employee id", _issueTo)
        AddField(layout, "Date of issue or return", _actionDate)
        AddField(layout, "Return date", _hasExpected)
        AddField(layout, "Expected return", _expected)
        AddField(layout, "Condition", _condition)
        AddField(layout, "On return, the asset is", _returnAs)
        AddField(layout, "Mark the asset", _markAs)

        Dim bar As FlowLayoutPanel = CreateButtonBar()
        _exit.Text = "Exit"
        _exit.DialogResult = DialogResult.Cancel
        CancelButton = _exit
        bar.Controls.Add(_exit)
        AddButton(bar, _history, "History", Sub() DoHistory())
        AddButton(bar, _mark, "Mark", Sub() DoMark())
        AddButton(bar, _return, "Take back", Sub() DoReturn())
        AddButton(bar, _issue, "Issue", Sub() DoIssue())
        AddButton(bar, _newAsset, "New asset", Sub() DoNewAsset())
        AddButton(bar, _load, "Load", Sub() DoLoad())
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
        AddColumn(NameOf(AssetLine.TagNo), "Tag", 8, False)
        AddColumn(NameOf(AssetLine.TypeName), "Type", 10, False)
        AddColumn(NameOf(AssetLine.Description), "Description", 18, False)
        AddColumn(NameOf(AssetLine.SerialNo), "Serial", 10, False)
        AddColumn(NameOf(AssetLine.Purchased), "Bought", 8, False)
        AddColumn(NameOf(AssetLine.Value), "Value", 9, True)
        AddColumn(NameOf(AssetLine.State), "Status", 8, False)
        AddColumn(NameOf(AssetLine.Holder), "Held by", 16, False)
        AddColumn(NameOf(AssetLine.Issued), "Issued", 8, False)
        AddColumn(NameOf(AssetLine.Expected), "Expected back", 8, False)
    End Sub

    Private Sub AddColumn(property_ As String, header As String, weight As Single, right As Boolean)
        Dim column As New DataGridViewTextBoxColumn With {.DataPropertyName = property_, .HeaderText = header, .FillWeight = weight, .Name = property_}
        If right Then column.DefaultCellStyle = New DataGridViewCellStyle With {.Alignment = DataGridViewContentAlignment.MiddleRight}
        _grid.Columns.Add(column)
    End Sub

    Private Sub DoLoad()
        ClearValidation()
        Dim status As AssetStatus? = Nothing
        If _status.SelectedIndex > 0 Then status = CType(_status.SelectedIndex, AssetStatus)
        Dim employee As Integer? = If(_employeeId.Value > 0D, CType(CInt(_employeeId.Value), Integer?), Nothing)
        Dim result As OperationResult(Of IReadOnlyList(Of AssetItem)) = _services.Assets.ListAssets(status, employee, _heldOnly.Checked)
        If Not result.Succeeded Then
            ShowError(result.Message)
            Return
        End If
        _grid.DataSource = result.Value.Select(Function(a) New AssetLine(a)).ToList()
        ShowStatus($"{result.Value.Count.ToString(CultureInfo.InvariantCulture)} assets.")
    End Sub

    Private Sub DoNewAsset()
        Using form As New AssetAddForm(_services)
            If form.ShowDialog(Me) = DialogResult.OK Then DoLoad()
        End Using
    End Sub

    Private Function Picked() As AssetLine
        Dim line As AssetLine = TryCast(If(_grid.CurrentRow Is Nothing, Nothing, _grid.CurrentRow.DataBoundItem), AssetLine)
        If line Is Nothing Then ShowError("Pick an asset in the list first.")
        Return line
    End Function

    Private Sub DoIssue()
        ClearValidation()
        Dim line As AssetLine = Picked()
        If line Is Nothing Then Return
        Dim issue As New AssetIssueWrite With {
            .AssetId = line.AssetId,
            .EmployeeId = CInt(_issueTo.Value),
            .IssueDate = _actionDate.Value.Date,
            .Condition = _condition.Text,
            .ExpectedReturnDate = If(_hasExpected.Checked, CType(_expected.Value.Date, Date?), Nothing)}
        Finish(_services.Assets.IssueAsset(issue), _issueTo, "The asset is issued.")
    End Sub

    Private Sub DoReturn()
        ClearValidation()
        Dim line As AssetLine = Picked()
        If line Is Nothing Then Return
        Dim back As New AssetReturnWrite With {
            .AssetId = line.AssetId,
            .ReturnDate = _actionDate.Value.Date,
            .Condition = _condition.Text,
            .ReturnStatus = If(_returnAs.SelectedIndex = 0, AssetStatus.InStock, AssetStatus.Damaged)}
        Finish(_services.Assets.ReturnAsset(back), _condition, "The asset is back.")
    End Sub

    Private Sub DoMark()
        ClearValidation()
        Dim line As AssetLine = Picked()
        If line Is Nothing Then Return
        Dim status As AssetStatus = AssetStatus.Lost
        Select Case _markAs.SelectedIndex
            Case 1 : status = AssetStatus.Damaged
            Case 2 : status = AssetStatus.WrittenOff
        End Select
        Finish(_services.Assets.MarkAsset(line.AssetId, status), _markAs, "The asset is marked.")
    End Sub

    Private Sub DoHistory()
        Dim line As AssetLine = Picked()
        If line Is Nothing Then Return
        Using form As New AssetHistoryForm(_services, line.AssetId, line.TagNo)
            form.ShowDialog(Me)
        End Using
    End Sub

    Private Sub Finish(result As OperationResult, field As Control, done As String)
        If Not result.Succeeded Then
            SetFieldError(field, result.Message)
            ShowError(result.Message)
            Return
        End If
        DoLoad()
        ShowStatus(done)
    End Sub

    Protected Overrides Sub OnRefreshRequested()
        DoLoad()
    End Sub

    Private Shared Function Day(value As Date?) As String
        Return If(value.HasValue, value.Value.ToString(DateFormat, CultureInfo.InvariantCulture), String.Empty)
    End Function

    Private NotInheritable Class AssetLine
        Public Sub New(asset As AssetItem)
            AssetId = asset.AssetId
            TagNo = asset.TagNo
            TypeName = asset.TypeName
            Description = asset.Description
            SerialNo = asset.SerialNo
            Purchased = asset.PurchaseDate.ToString(DateFormat, CultureInfo.InvariantCulture)
            Value = asset.PurchaseValue.ToString("C2", Indian)
            State = asset.Status.ToString()
            Holder = If(asset.HolderEmployeeId.HasValue, $"{asset.HolderCode} {asset.HolderName}".Trim(), String.Empty)
            Issued = Day(asset.IssueDate)
            Expected = Day(asset.ExpectedReturnDate)
        End Sub

        Public ReadOnly Property AssetId As Integer
        Public ReadOnly Property TagNo As String
        Public ReadOnly Property TypeName As String
        Public ReadOnly Property Description As String
        Public ReadOnly Property SerialNo As String
        Public ReadOnly Property Purchased As String
        Public ReadOnly Property Value As String
        Public ReadOnly Property State As String
        Public ReadOnly Property Holder As String
        Public ReadOnly Property Issued As String
        Public ReadOnly Property Expected As String
    End Class
End Class
