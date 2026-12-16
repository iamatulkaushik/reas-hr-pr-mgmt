Imports System.Drawing
Imports System.Globalization
Imports System.Windows.Forms
Imports Revolution.Modules.Payroll

''' <summary>
''' The Monthly Pack screen (ADR 0027): pick a month, see every statutory item of the open company (EPF, ESIC, professional tax, TDS, labour welfare) with its status, amount and due date,
''' write the files in one click, and record the filing or payment reference. Figures come from the approved or locked payroll only; the service decides, this screen only shows.
''' </summary>
Friend NotInheritable Class MonthlyPackForm
    Inherits BaseForm

    Private Const FormWidth As Integer = 1100
    Private Const FormHeight As Integer = 640
    Private Const MonthFormat As String = "MMMM yyyy"
    Private Const NoPermission As String = "You can see the pack but you are not allowed to make files or record filings."

    Private Shared ReadOnly Indian As CultureInfo = CultureInfo.GetCultureInfo("en-IN")

    Private ReadOnly _services As PayrollServices
    Private ReadOnly _canChange As Boolean
    Private ReadOnly _month As New DateTimePicker()
    Private ReadOnly _markAs As New ComboBox()
    Private ReadOnly _reference As New TextBox()
    Private ReadOnly _onDate As New DateTimePicker()
    Private ReadOnly _grid As New DataGridView()
    Private ReadOnly _load As New Button()
    Private ReadOnly _generate As New Button()
    Private ReadOnly _generateAll As New Button()
    Private ReadOnly _mark As New Button()
    Private ReadOnly _exit As New Button()
    Private _pack As MonthlyPack

    Public Sub New(services As PayrollServices, canChange As Boolean)
        MyBase.New("Monthly Pack", "The month's EPF, ESIC, professional tax, TDS and labour welfare: files, due dates and filing records.")
        If services Is Nothing Then Throw New ArgumentNullException(NameOf(services))
        _services = services
        _canChange = canChange
        ClientSize = New Size(FormWidth, FormHeight)
        BuildLayout()
    End Sub

    Private Sub BuildLayout()
        ConfigureGrid()
        _month.Format = DateTimePickerFormat.Custom
        _month.CustomFormat = MonthFormat
        _month.ShowUpDown = True
        Dim previous As Date = Date.Today.AddMonths(-1)
        _month.Value = New Date(previous.Year, previous.Month, 1)
        _markAs.DropDownStyle = ComboBoxStyle.DropDownList
        _markAs.Items.Add(PackStatus.Filed)
        _markAs.Items.Add(PackStatus.Paid)
        _markAs.SelectedIndex = 0
        _reference.MaxLength = 50
        _onDate.Format = DateTimePickerFormat.Custom
        _onDate.CustomFormat = "dd-MM-yyyy"

        Dim fields As New FieldGrid() With {.MaxColumns = 4, .Dock = DockStyle.Top}
        fields.AddField("Month", _month)
        fields.AddField("Record selected line as", _markAs)
        fields.AddField("Reference (acknowledgement or challan number)", _reference)
        fields.AddField("On date", _onDate)

        _load.Text = "Load"
        _generate.Text = "Make file for selected"
        _generateAll.Text = "Make all files..."
        _mark.Text = "Record"
        _exit.Text = "Exit"
        CancelButton = _exit
        AddHandler _load.Click, Sub(sender As Object, e As EventArgs) LoadPack()
        AddHandler _generate.Click, Sub(sender As Object, e As EventArgs) GenerateSelected()
        AddHandler _generateAll.Click, Sub(sender As Object, e As EventArgs) GenerateEverything()
        AddHandler _mark.Click, Sub(sender As Object, e As EventArgs) MarkSelected()
        AddHandler _exit.Click, Sub(sender As Object, e As EventArgs) Close()
        BuildStandardLayout(fields, New Button() {_load, _generate, _generateAll, _mark, _exit}, _grid)
        SetButtons()
    End Sub

    Private Sub ConfigureGrid()
        _grid.ReadOnly = True
        _grid.AllowUserToAddRows = False
        _grid.AllowUserToDeleteRows = False
        _grid.RowHeadersVisible = False
        _grid.MultiSelect = False
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        AddColumn("Item", 16, False)
        AddColumn("Status", 9, False)
        AddColumn("Employees", 8, True)
        AddColumn("Amount payable", 12, True)
        AddColumn("Due", 12, False)
        AddColumn("Reference", 14, False)
        AddColumn("Note", 29, False)
    End Sub

    Private Sub AddColumn(header As String, weight As Single, right As Boolean)
        Dim column As New DataGridViewTextBoxColumn With {.HeaderText = header, .Name = header, .FillWeight = weight}
        If right Then column.DefaultCellStyle = New DataGridViewCellStyle With {.Alignment = DataGridViewContentAlignment.MiddleRight}
        _grid.Columns.Add(column)
    End Sub

    Protected Overrides Sub OnLoad(e As EventArgs)
        MyBase.OnLoad(e)
        LoadPack()
    End Sub

    Protected Overrides Sub OnRefreshRequested()
        LoadPack()
    End Sub

    Private Function Period() As Date
        Return New Date(_month.Value.Year, _month.Value.Month, 1)
    End Function

    Private Sub LoadPack()
        ClearValidation()
        _grid.Rows.Clear()
        _pack = Nothing
        Dim result As OperationResult(Of MonthlyPack) = _services.Pack.GetPack(Period())
        If Not result.Succeeded Then
            ShowError(result.Message)
            SetButtons()
            Return
        End If
        _pack = result.Value
        For Each line As MonthlyPackLine In _pack.Lines
            Dim index As Integer = _grid.Rows.Add(line.Title, StatusText(line.Status), line.EmployeeCount.ToString(Indian),
                                                  AmountText(line), DueText(line), line.Reference, line.Message)
            _grid.Rows(index).Tag = line
        Next
        If _pack.PayrollMessage.Length > 0 Then
            ShowStatus(_pack.PayrollMessage)
        Else
            ShowStatus($"{_pack.Lines.Count.ToString(Indian)} items. Ready to make: {_pack.ReadyCount.ToString(Indian)}.")
        End If
        SetButtons()
    End Sub

    Private Sub SetButtons()
        Dim any As Boolean = _pack IsNot Nothing AndAlso _pack.Lines.Count > 0
        _generate.Enabled = _canChange AndAlso any
        _generateAll.Enabled = _canChange AndAlso any AndAlso _pack.ReadyCount > 0
        _mark.Enabled = _canChange AndAlso any
    End Sub

    Private Function SelectedLine() As MonthlyPackLine
        If _grid.CurrentRow Is Nothing Then
            ShowError("Pick a line first.")
            Return Nothing
        End If
        Return DirectCast(_grid.CurrentRow.Tag, MonthlyPackLine)
    End Function

    Private Sub GenerateSelected()
        If Not _canChange Then
            ShowError(NoPermission)
            Return
        End If
        Dim line As MonthlyPackLine = SelectedLine()
        If line Is Nothing Then Return
        Dim folder As String = AskFolder()
        If folder Is Nothing Then Return
        Dim made As OperationResult(Of String) = Nothing
        UseWaitCursor = True
        Try
            made = _services.Pack.Generate(Period(), line, folder)
        Finally
            UseWaitCursor = False
        End Try
        If Not made.Succeeded Then
            ShowError(made.Message)
            Return
        End If
        LoadPack()
        ShowStatus($"Saved {made.Value}.")
    End Sub

    Private Sub GenerateEverything()
        If Not _canChange Then
            ShowError(NoPermission)
            Return
        End If
        Dim folder As String = AskFolder()
        If folder Is Nothing Then Return
        Dim made As OperationResult(Of IReadOnlyList(Of String)) = Nothing
        UseWaitCursor = True
        Try
            made = _services.Pack.GenerateAll(Period(), folder)
        Finally
            UseWaitCursor = False
        End Try
        If Not made.Succeeded Then
            ShowError(made.Message)
            Return
        End If
        LoadPack()
        ShowStatus($"Saved {made.Value.Count.ToString(Indian)} files.")
    End Sub

    Private Sub MarkSelected()
        ClearValidation()
        If Not _canChange Then
            ShowError(NoPermission)
            Return
        End If
        Dim line As MonthlyPackLine = SelectedLine()
        If line Is Nothing Then Return
        If _reference.Text.Trim().Length = 0 Then
            SetFieldError(_reference, "Enter the reference.")
            Return
        End If
        Dim result As OperationResult = _services.Pack.Mark(Period(), line, DirectCast(_markAs.SelectedItem, PackStatus), _reference.Text.Trim(), _onDate.Value.Date)
        If Not result.Succeeded Then
            ShowError(result.Message)
            Return
        End If
        _reference.Clear()
        LoadPack()
    End Sub

    Private Function AskFolder() As String
        Using dialog As New FolderBrowserDialog With {.Description = "Choose the folder for the files.", .UseDescriptionForTitle = True}
            If dialog.ShowDialog(Me) <> DialogResult.OK Then Return Nothing
            Return dialog.SelectedPath
        End Using
    End Function

    Private Shared Function StatusText(status As PackStatus) As String
        Select Case status
            Case PackStatus.NotReady : Return "Not ready"
            Case PackStatus.Ready : Return "Ready"
            Case PackStatus.Generated : Return "File made"
            Case PackStatus.Filed : Return "Filed"
            Case PackStatus.Paid : Return "Paid"
            Case Else : Return "Changed, make again"
        End Select
    End Function

    Private Shared Function AmountText(line As MonthlyPackLine) As String
        Return If(line.AmountPayable.HasValue, line.AmountPayable.Value.ToString("N2", Indian), String.Empty)
    End Function

    Private Shared Function DueText(line As MonthlyPackLine) As String
        Return If(line.DueDate.HasValue, line.DueDate.Value.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture), line.DueNote)
    End Function
End Class
