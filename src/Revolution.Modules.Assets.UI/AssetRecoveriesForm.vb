Imports System.Drawing
Imports System.Globalization
Imports System.Windows.Forms
Imports Revolution.Modules.Assets

''' <summary>
''' Asset recoveries screen, plain version for testing (Brave; Sigma restyles it). A lost or damaged asset that was issued is recovered from its holder at the depreciated value. Quote shows that value;
''' Add records it (amount 0 means the depreciated value; another amount needs a reason). An open recovery can be cancelled with a reason until a payroll run or the settlement takes it.
''' </summary>
Friend NotInheritable Class AssetRecoveriesForm
    Inherits BaseForm

    Private Const FormWidth As Integer = 1150
    Private Const FormHeight As Integer = 700
    Private Const AllStatuses As String = "All"
    Private Const ReasonLength As Integer = 200
    Private Const DateFormat As String = "dd-MM-yyyy"

    Private Shared ReadOnly Indian As CultureInfo = CultureInfo.GetCultureInfo("en-IN")

    Private ReadOnly _services As AssetsServices
    Private ReadOnly _employeeId As New NumericUpDown()
    Private ReadOnly _status As New ComboBox()
    Private ReadOnly _assetId As New NumericUpDown()
    Private ReadOnly _amount As New NumericUpDown()
    Private ReadOnly _reason As New TextBox()
    Private ReadOnly _grid As New DataGridView()
    Private ReadOnly _load As New Button()
    Private ReadOnly _quote As New Button()
    Private ReadOnly _add As New Button()
    Private ReadOnly _cancel As New Button()
    Private ReadOnly _exit As New Button()

    Public Sub New(services As AssetsServices)
        MyBase.New("Asset recoveries", "Recover the depreciated value of a lost or damaged asset from the employee who held it.")
        If services Is Nothing Then Throw New ArgumentNullException(NameOf(services))
        _services = services
        ClientSize = New Size(FormWidth, FormHeight)
        BuildLayout()
    End Sub

    Private Sub BuildLayout()
        ConfigureGrid()
        Content.Controls.Add(_grid)

        _employeeId.Minimum = 0D
        _employeeId.Maximum = Integer.MaxValue
        _status.DropDownStyle = ComboBoxStyle.DropDownList
        _status.Items.Add(AllStatuses)
        For Each value As AssetRecoveryStatus In [Enum].GetValues(GetType(AssetRecoveryStatus))
            _status.Items.Add(value.ToString())
        Next
        _status.SelectedIndex = 0
        _assetId.Minimum = 0D
        _assetId.Maximum = Integer.MaxValue
        _amount.Minimum = 0D
        _amount.Maximum = AssetService.MaxValue
        _reason.MaxLength = ReasonLength

        Dim layout As TableLayoutPanel = CreateFormLayout()
        AddField(layout, "Employee id (0 for everyone)", _employeeId)
        AddField(layout, "Status", _status)
        AddField(layout, "Asset id (to quote or add)", _assetId)
        AddField(layout, "Amount in rupees (0 for the depreciated value)", _amount)
        AddField(layout, "Reason (other amount, or cancel)", _reason)

        Dim bar As FlowLayoutPanel = CreateButtonBar()
        _exit.Text = "Exit"
        _exit.DialogResult = DialogResult.Cancel
        CancelButton = _exit
        bar.Controls.Add(_exit)
        AddButton(bar, _cancel, "Cancel recovery", Sub() DoCancel())
        AddButton(bar, _add, "Add recovery", Sub() DoAdd())
        AddButton(bar, _quote, "Quote", Sub() DoQuote())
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
        AddColumn(NameOf(RecoveryLine.RecoveryNo), "No", 5, True)
        AddColumn(NameOf(RecoveryLine.Asset), "Asset", 14, False)
        AddColumn(NameOf(RecoveryLine.Employee), "Employee", 16, False)
        AddColumn(NameOf(RecoveryLine.Basis), "As of", 8, False)
        AddColumn(NameOf(RecoveryLine.Depreciated), "Depreciated value", 10, True)
        AddColumn(NameOf(RecoveryLine.Amount), "Amount", 10, True)
        AddColumn(NameOf(RecoveryLine.State), "Status", 12, False)
        AddColumn(NameOf(RecoveryLine.Reason), "Reason", 25, False)
    End Sub

    Private Sub AddColumn(property_ As String, header As String, weight As Single, right As Boolean)
        Dim column As New DataGridViewTextBoxColumn With {.DataPropertyName = property_, .HeaderText = header, .FillWeight = weight, .Name = property_}
        If right Then column.DefaultCellStyle = New DataGridViewCellStyle With {.Alignment = DataGridViewContentAlignment.MiddleRight}
        _grid.Columns.Add(column)
    End Sub

    Private Sub DoLoad()
        ClearValidation()
        Dim employee As Integer? = If(_employeeId.Value > 0D, CType(CInt(_employeeId.Value), Integer?), Nothing)
        Dim status As AssetRecoveryStatus? = Nothing
        If _status.SelectedIndex > 0 Then status = CType(_status.SelectedIndex, AssetRecoveryStatus)
        Dim result As OperationResult(Of IReadOnlyList(Of AssetRecoveryItem)) = _services.Recoveries.List(employee, status)
        If Not result.Succeeded Then
            ShowError(result.Message)
            Return
        End If
        _grid.DataSource = result.Value.Select(Function(r) New RecoveryLine(r)).ToList()
        ShowStatus($"{result.Value.Count.ToString(CultureInfo.InvariantCulture)} recoveries.")
    End Sub

    Private Sub DoQuote()
        ClearValidation()
        Dim result As OperationResult(Of AssetRecoveryQuote) = _services.Recoveries.Quote(CInt(_assetId.Value))
        If Not result.Succeeded Then
            SetFieldError(_assetId, result.Message)
            ShowError(result.Message)
            Return
        End If
        Dim quote As AssetRecoveryQuote = result.Value
        ShowStatus($"{quote.Source.TagNo} held by {quote.Source.EmpCode} {quote.Source.EmployeeName}: depreciated value {quote.DepreciatedValue.ToString("C0", Indian)} on {quote.AsOf.ToString(DateFormat, CultureInfo.InvariantCulture)}.")
    End Sub

    Private Sub DoAdd()
        ClearValidation()
        Dim amount As Decimal? = If(_amount.Value > 0D, CType(_amount.Value, Decimal?), Nothing)
        Dim result As OperationResult(Of Integer) = _services.Recoveries.Add(CInt(_assetId.Value), amount, _reason.Text)
        If Not result.Succeeded Then
            SetFieldError(_reason, result.Message)
            ShowError(result.Message)
            Return
        End If
        _reason.Clear()
        DoLoad()
        ShowStatus($"Recovery {result.Value.ToString(CultureInfo.InvariantCulture)} is recorded.")
    End Sub

    Private Sub DoCancel()
        ClearValidation()
        Dim line As RecoveryLine = TryCast(If(_grid.CurrentRow Is Nothing, Nothing, _grid.CurrentRow.DataBoundItem), RecoveryLine)
        If line Is Nothing Then
            ShowError("Pick a recovery in the list first.")
            Return
        End If
        Dim result As OperationResult = _services.Recoveries.Cancel(line.RecoveryId, _reason.Text)
        If Not result.Succeeded Then
            SetFieldError(_reason, result.Message)
            ShowError(result.Message)
            Return
        End If
        _reason.Clear()
        DoLoad()
        ShowStatus("The recovery is cancelled.")
    End Sub

    Protected Overrides Sub OnRefreshRequested()
        DoLoad()
    End Sub

    Private Shared Function Money(value As Decimal) As String
        Return value.ToString("C0", Indian)
    End Function

    Private NotInheritable Class RecoveryLine
        Public Sub New(item As AssetRecoveryItem)
            RecoveryId = item.RecoveryId
            RecoveryNo = item.RecoveryId.ToString(CultureInfo.InvariantCulture)
            Asset = $"{item.TagNo} {item.TypeName}".Trim()
            Employee = $"{item.EmpCode} {item.EmployeeName}".Trim()
            Basis = item.BasisDate.ToString(DateFormat, CultureInfo.InvariantCulture)
            Depreciated = Money(item.DepreciatedValue)
            Amount = Money(item.Amount)
            State = If(item.Status = AssetRecoveryStatus.Recovered AndAlso item.AppliedRunId.HasValue,
                       "Recovered, run id " & item.AppliedRunId.Value.ToString(CultureInfo.InvariantCulture), item.Status.ToString())
            Reason = item.Reason
        End Sub

        Public ReadOnly Property RecoveryId As Integer
        Public ReadOnly Property RecoveryNo As String
        Public ReadOnly Property Asset As String
        Public ReadOnly Property Employee As String
        Public ReadOnly Property Basis As String
        Public ReadOnly Property Depreciated As String
        Public ReadOnly Property Amount As String
        Public ReadOnly Property State As String
        Public ReadOnly Property Reason As String
    End Class
End Class
