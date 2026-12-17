Imports System.Drawing
Imports System.Globalization
Imports System.Windows.Forms
Imports Revolution.Modules.Expenses

''' <summary>Enter one expense claim, plain version for testing (Brave; Sigma restyles it). The bill is noted as details only: number, date and vendor.</summary>
Friend NotInheritable Class ExpenseClaimAddForm
    Inherits BaseForm

    Private Const FormWidth As Integer = 560
    Private Const FormHeight As Integer = 520
    Private Const TextLength As Integer = 200

    Private ReadOnly _services As ExpensesServices
    Private ReadOnly _employeeId As New NumericUpDown()
    Private ReadOnly _category As New ComboBox()
    Private ReadOnly _expenseDate As New DateTimePicker()
    Private ReadOnly _amount As New NumericUpDown()
    Private ReadOnly _billNo As New TextBox()
    Private ReadOnly _hasBillDate As New CheckBox()
    Private ReadOnly _billDate As New DateTimePicker()
    Private ReadOnly _vendor As New TextBox()
    Private ReadOnly _note As New TextBox()
    Private ReadOnly _save As New Button()
    Private ReadOnly _exit As New Button()

    Public Sub New(services As ExpensesServices)
        MyBase.New("New expense claim", "Enter a claim for an employee. The Owner approves it.")
        If services Is Nothing Then Throw New ArgumentNullException(NameOf(services))
        _services = services
        ClientSize = New Size(FormWidth, FormHeight)
        BuildLayout()
        LoadCategories()
    End Sub

    Private Sub BuildLayout()
        _employeeId.Minimum = 1D
        _employeeId.Maximum = Integer.MaxValue
        _category.DropDownStyle = ComboBoxStyle.DropDownList
        _amount.DecimalPlaces = 2
        _amount.Minimum = 0D
        _amount.Maximum = ExpenseService.MaxAmount
        _hasBillDate.Text = "The bill has a date"
        _hasBillDate.AutoSize = True
        _billNo.MaxLength = TextLength
        _vendor.MaxLength = TextLength
        _note.MaxLength = TextLength

        Dim layout As TableLayoutPanel = CreateFormLayout()
        AddField(layout, "Employee id", _employeeId)
        AddField(layout, "Category", _category)
        AddField(layout, "Expense date", _expenseDate)
        AddField(layout, "Amount (rupees)", _amount)
        AddField(layout, "Bill number", _billNo)
        AddField(layout, "Bill date", _hasBillDate)
        AddField(layout, "Date on the bill", _billDate)
        AddField(layout, "Vendor", _vendor)
        AddField(layout, "Note", _note)

        Dim bar As FlowLayoutPanel = CreateButtonBar()
        _exit.Text = "Exit"
        _exit.DialogResult = DialogResult.Cancel
        CancelButton = _exit
        _save.Text = "Save claim"
        _save.AutoSize = True
        bar.Controls.Add(_exit)
        bar.Controls.Add(_save)
        AddHandler _save.Click, Sub(sender As Object, e As EventArgs) DoSave()
    End Sub

    Private Sub LoadCategories()
        Dim result As OperationResult(Of IReadOnlyList(Of ExpenseCategoryItem)) = _services.Expenses.ListCategories(False)
        If Not result.Succeeded Then
            ShowError(result.Message)
            Return
        End If
        _category.DisplayMember = NameOf(ExpenseCategoryItem.Name)
        _category.ValueMember = NameOf(ExpenseCategoryItem.CategoryId)
        _category.DataSource = result.Value.ToList()
    End Sub

    Private Sub DoSave()
        ClearValidation()
        If _category.SelectedValue Is Nothing Then
            SetFieldError(_category, "Pick a category.")
            ShowError("Pick a category. Add one in Expense categories first if the list is empty.")
            Return
        End If
        Dim claim As New ExpenseClaimWrite With {
            .EmployeeId = CInt(_employeeId.Value),
            .CategoryId = CInt(_category.SelectedValue),
            .ExpenseDate = _expenseDate.Value.Date,
            .Amount = _amount.Value,
            .BillNo = _billNo.Text,
            .BillDate = If(_hasBillDate.Checked, CType(_billDate.Value.Date, Date?), Nothing),
            .Vendor = _vendor.Text,
            .Note = _note.Text}
        Dim result As OperationResult(Of Integer) = _services.Expenses.AddClaim(claim)
        If Not result.Succeeded Then
            SetFieldError(_amount, result.Message)
            ShowError(result.Message)
            Return
        End If
        ShowStatus($"Claim {result.Value.ToString(CultureInfo.InvariantCulture)} is saved.")
        DialogResult = DialogResult.OK
    End Sub
End Class
