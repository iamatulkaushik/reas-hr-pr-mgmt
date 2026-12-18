Imports System.Drawing
Imports System.Globalization
Imports System.Windows.Forms
Imports Revolution.Modules.Expenses

''' <summary>
''' Expense claims screen, plain version for testing (Brave; Sigma restyles it). Lists the claims; the Owner approves or rejects a Submitted claim (reject needs a reason),
''' marks an Approved claim paid in cash or bank with a date and reference, or cancels a claim with a reason. Claims are paid outside payroll. Associates have no access.
''' </summary>
Friend NotInheritable Class ExpenseClaimsForm
    Inherits BaseForm

    Private Const FormWidth As Integer = 1200
    Private Const FormHeight As Integer = 720
    Private Const AllStatuses As String = "All"
    Private Const ReferenceLength As Integer = 40
    Private Const ReasonLength As Integer = 200

    Private Shared ReadOnly Indian As CultureInfo = CultureInfo.GetCultureInfo("en-IN")

    Private ReadOnly _services As ExpensesServices
    Private ReadOnly _canCreate As Boolean
    Private ReadOnly _canApprove As Boolean
    Private ReadOnly _canCancel As Boolean
    Private ReadOnly _employeeId As New NumericUpDown()
    Private ReadOnly _status As New ComboBox()
    Private ReadOnly _useDates As New CheckBox()
    Private ReadOnly _fromDate As New DateTimePicker()
    Private ReadOnly _toDate As New DateTimePicker()
    Private ReadOnly _reason As New TextBox()
    Private ReadOnly _paidDate As New DateTimePicker()
    Private ReadOnly _mode As New ComboBox()
    Private ReadOnly _reference As New TextBox()
    Private ReadOnly _grid As New DataGridView()
    Private ReadOnly _load As New Button()
    Private ReadOnly _newClaim As New Button()
    Private ReadOnly _approve As New Button()
    Private ReadOnly _reject As New Button()
    Private ReadOnly _pay As New Button()
    Private ReadOnly _cancel As New Button()
    Private ReadOnly _exit As New Button()

    Public Sub New(services As ExpensesServices, canCreate As Boolean, canApprove As Boolean, canCancel As Boolean)
        MyBase.New("Expense claims", "Enter, approve, reject, pay or cancel expense claims.")
        If services Is Nothing Then Throw New ArgumentNullException(NameOf(services))
        _services = services
        _canCreate = canCreate
        _canApprove = canApprove
        _canCancel = canCancel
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
        For Each value As ExpenseClaimStatus In [Enum].GetValues(GetType(ExpenseClaimStatus))
            _status.Items.Add(value.ToString())
        Next
        _status.SelectedIndex = 0
        _useDates.Text = "Only these expense dates"
        _useDates.AutoSize = True
        _fromDate.Value = Date.Today.AddMonths(-1)
        _mode.DropDownStyle = ComboBoxStyle.DropDownList
        _mode.Items.Add(ExpensePaymentMode.Cash.ToString())
        _mode.Items.Add(ExpensePaymentMode.Bank.ToString())
        _mode.SelectedIndex = 0
        _reason.MaxLength = ReasonLength
        _reference.MaxLength = ReferenceLength

        Dim layout As TableLayoutPanel = CreateFormLayout()
        AddField(layout, "Employee id (0 for everyone)", _employeeId)
        AddField(layout, "Status", _status)
        AddField(layout, "Dates", _useDates)
        AddField(layout, "From date", _fromDate)
        AddField(layout, "To date", _toDate)
        AddField(layout, "Reason (reject or cancel)", _reason)
        AddField(layout, "Paid on", _paidDate)
        AddField(layout, "Paid by", _mode)
        AddField(layout, "Payment reference", _reference)

        Dim bar As FlowLayoutPanel = CreateButtonBar()
        _exit.Text = "Exit"
        _exit.DialogResult = DialogResult.Cancel
        CancelButton = _exit
        bar.Controls.Add(_exit)
        AddButton(bar, _cancel, "Cancel claim", Sub() DoCancel())
        AddButton(bar, _pay, "Mark paid", Sub() DoPay())
        AddButton(bar, _reject, "Reject", Sub() DoDecide(False))
        AddButton(bar, _approve, "Approve", Sub() DoDecide(True))
        AddButton(bar, _newClaim, "New claim", Sub() DoNewClaim())
        AddButton(bar, _load, "Load", Sub() DoLoad())
        _newClaim.Enabled = _canCreate
        _approve.Enabled = _canApprove
        _reject.Enabled = _canApprove
        _pay.Enabled = _canApprove
        _cancel.Enabled = _canCancel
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
        AddColumn(NameOf(ClaimLine.ClaimNo), "Claim", 5, True)
        AddColumn(NameOf(ClaimLine.EmpCode), "Code", 7, False)
        AddColumn(NameOf(ClaimLine.EmployeeName), "Name", 14, False)
        AddColumn(NameOf(ClaimLine.Category), "Category", 11, False)
        AddColumn(NameOf(ClaimLine.ExpenseDate), "Date", 8, False)
        AddColumn(NameOf(ClaimLine.Amount), "Amount", 9, True)
        AddColumn(NameOf(ClaimLine.Bill), "Bill", 14, False)
        AddColumn(NameOf(ClaimLine.State), "Status", 8, False)
        AddColumn(NameOf(ClaimLine.Detail), "Reason or payment", 24, False)
    End Sub

    Private Sub AddColumn(property_ As String, header As String, weight As Single, right As Boolean)
        Dim column As New DataGridViewTextBoxColumn With {.DataPropertyName = property_, .HeaderText = header, .FillWeight = weight, .Name = property_}
        If right Then column.DefaultCellStyle = New DataGridViewCellStyle With {.Alignment = DataGridViewContentAlignment.MiddleRight}
        _grid.Columns.Add(column)
    End Sub

    Private Sub DoLoad()
        ClearValidation()
        Dim employee As Integer? = If(_employeeId.Value > 0D, CType(CInt(_employeeId.Value), Integer?), Nothing)
        Dim status As ExpenseClaimStatus? = Nothing
        If _status.SelectedIndex > 0 Then status = CType(_status.SelectedIndex, ExpenseClaimStatus)
        Dim fromDate As Date? = If(_useDates.Checked, CType(_fromDate.Value.Date, Date?), Nothing)
        Dim toDate As Date? = If(_useDates.Checked, CType(_toDate.Value.Date, Date?), Nothing)
        Dim result As OperationResult(Of IReadOnlyList(Of ExpenseClaimItem)) = _services.Expenses.ListClaims(employee, status, fromDate, toDate)
        If Not result.Succeeded Then
            ShowError(result.Message)
            Return
        End If
        _grid.DataSource = result.Value.Select(Function(c) New ClaimLine(c)).ToList()
        ShowStatus($"{result.Value.Count.ToString(CultureInfo.InvariantCulture)} claims.")
    End Sub

    Private Sub DoNewClaim()
        Using form As New ExpenseClaimAddForm(_services)
            If form.ShowDialog(Me) = DialogResult.OK Then DoLoad()
        End Using
    End Sub

    Private Function Picked() As ClaimLine
        Dim line As ClaimLine = TryCast(If(_grid.CurrentRow Is Nothing, Nothing, _grid.CurrentRow.DataBoundItem), ClaimLine)
        If line Is Nothing Then ShowError("Pick a claim in the list first.")
        Return line
    End Function

    Private Sub DoDecide(approve As Boolean)
        ClearValidation()
        Dim line As ClaimLine = Picked()
        If line Is Nothing Then Return
        Dim result As OperationResult = _services.Expenses.Decide(line.ClaimId, approve, _reason.Text)
        Finish(result, _reason, If(approve, "The claim is approved.", "The claim is rejected."))
    End Sub

    Private Sub DoPay()
        ClearValidation()
        Dim line As ClaimLine = Picked()
        If line Is Nothing Then Return
        Dim mode As ExpensePaymentMode = CType(_mode.SelectedIndex + 1, ExpensePaymentMode)
        Dim result As OperationResult = _services.Expenses.Pay(line.ClaimId, _paidDate.Value.Date, mode, _reference.Text)
        Finish(result, _reference, "The claim is marked paid.")
    End Sub

    Private Sub DoCancel()
        ClearValidation()
        Dim line As ClaimLine = Picked()
        If line Is Nothing Then Return
        Dim result As OperationResult = _services.Expenses.Cancel(line.ClaimId, _reason.Text)
        Finish(result, _reason, "The claim is cancelled.")
    End Sub

    Private Sub Finish(result As OperationResult, field As Control, done As String)
        If Not result.Succeeded Then
            SetFieldError(field, result.Message)
            ShowError(result.Message)
            Return
        End If
        _reason.Clear()
        _reference.Clear()
        DoLoad()
        ShowStatus(done)
    End Sub

    Protected Overrides Sub OnRefreshRequested()
        DoLoad()
    End Sub

    Private Shared Function Money(value As Decimal) As String
        Return value.ToString("C2", Indian)
    End Function

    Private NotInheritable Class ClaimLine
        Public Sub New(claim As ExpenseClaimItem)
            ClaimId = claim.ClaimId
            ClaimNo = claim.ClaimId.ToString(CultureInfo.InvariantCulture)
            EmpCode = claim.EmpCode
            EmployeeName = claim.EmployeeName
            Category = claim.CategoryName
            ExpenseDate = claim.ExpenseDate.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture)
            Amount = Money(claim.Amount)
            Bill = BillText(claim)
            State = claim.Status.ToString()
            Detail = DetailText(claim)
        End Sub

        Private Shared Function BillText(claim As ExpenseClaimItem) As String
            Dim parts As New List(Of String)()
            If Not String.IsNullOrWhiteSpace(claim.BillNo) Then parts.Add(claim.BillNo)
            If claim.BillDate.HasValue Then parts.Add(claim.BillDate.Value.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture))
            If Not String.IsNullOrWhiteSpace(claim.Vendor) Then parts.Add(claim.Vendor)
            Return String.Join(", ", parts)
        End Function

        Private Shared Function DetailText(claim As ExpenseClaimItem) As String
            If claim.Status = ExpenseClaimStatus.Paid Then
                Dim paid As String = If(claim.PaidDate.HasValue, claim.PaidDate.Value.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture), String.Empty)
                Dim mode As String = If(claim.PaymentMode.HasValue, claim.PaymentMode.Value.ToString(), String.Empty)
                Return $"{paid} {mode} {claim.PaymentRef}".Trim()
            End If
            Return If(claim.DecisionReason, String.Empty)
        End Function

        Public ReadOnly Property ClaimId As Integer
        Public ReadOnly Property ClaimNo As String
        Public ReadOnly Property EmpCode As String
        Public ReadOnly Property EmployeeName As String
        Public ReadOnly Property Category As String
        Public ReadOnly Property ExpenseDate As String
        Public ReadOnly Property Amount As String
        Public ReadOnly Property Bill As String
        Public ReadOnly Property State As String
        Public ReadOnly Property Detail As String
    End Class
End Class
