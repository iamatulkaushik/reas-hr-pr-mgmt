Imports System.Drawing
Imports System.Globalization
Imports System.Windows.Forms
Imports Revolution.Modules.Attendance

''' <summary>Close or reopen one month. Shows the employees that block the close, and the close and reopen history.</summary>
Friend NotInheritable Class MonthCloseForm
    Inherits BaseForm

    Private Const BlockersPercent As Single = 40.0F
    Private Const FormWidth As Integer = 900
    Private Const FormHeight As Integer = 580
    Private Const MonthFormat As String = "MM-yyyy"
    Private Const LocalTimeFormat As String = "dd-MM-yyyy HH:mm"
    Private Const ReasonLabel As String = "Reason for reopening (saved with the month)"

    Private ReadOnly _services As AttendanceServices
    Private ReadOnly _canClose As Boolean
    Private ReadOnly _canReopen As Boolean
    Private ReadOnly _month As New DateTimePicker()
    Private ReadOnly _state As New Label()
    Private ReadOnly _blockers As New ListBox()
    Private ReadOnly _history As New ListView()
    Private ReadOnly _closeButton As New Button()
    Private ReadOnly _reopenButton As New Button()
    Private ReadOnly _exitButton As New Button()
    Private _sheet As CloseSheet

    Public Sub New(services As AttendanceServices, canClose As Boolean, canReopen As Boolean)
        MyBase.New("Month close", "A month closes after it ends and every day of every employee is marked.")
        If services Is Nothing Then Throw New ArgumentNullException(NameOf(services))
        _services = services
        _canClose = canClose
        _canReopen = canReopen
        ClientSize = New Size(FormWidth, FormHeight)
        BuildLayout()
    End Sub

    Private Sub BuildLayout()
        _month.Format = DateTimePickerFormat.Custom
        _month.CustomFormat = MonthFormat
        _month.ShowUpDown = True
        _month.MaxDate = Date.Today
        _state.AutoSize = True
        _state.Margin = New Padding(0, 4, 0, 0)

        _history.View = View.Details
        _history.FullRowSelect = True
        _history.Columns.Add("Action", 90)
        _history.Columns.Add("When", 150)
        _history.Columns.Add("User id", 80)
        _history.Columns.Add("Reason", 480)

        ' The list area: the employees that block the close, then the close and reopen history.
        _blockers.Dock = DockStyle.Fill
        _history.Dock = DockStyle.Fill
        Dim lists As New TableLayoutPanel With {.ColumnCount = 1, .RowCount = 4, .Margin = New Padding(0)}
        lists.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        lists.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        lists.RowStyles.Add(New RowStyle(SizeType.Percent, BlockersPercent))
        lists.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        lists.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F - BlockersPercent))
        lists.Controls.Add(New Label With {.Text = "Employees that block the close", .AutoSize = True, .Margin = New Padding(0, 0, 0, 2)}, 0, 0)
        lists.Controls.Add(_blockers, 0, 1)
        lists.Controls.Add(New Label With {.Text = "Close and reopen history", .AutoSize = True, .Margin = New Padding(0, Theme.Space1, 0, 2)}, 0, 2)
        lists.Controls.Add(_history, 0, 3)

        _closeButton.Text = "Close month"
        _reopenButton.Text = "Reopen..."
        _exitButton.Text = "Exit"
        _exitButton.DialogResult = DialogResult.Cancel
        CancelButton = _exitButton

        Dim fields As New FieldGrid() With {.MaxColumns = 4, .MinColumnWidth = 200}
        AddField(fields, "Month", _month)
        AddField(fields, "State", _state)
        BuildStandardLayout(fields, New Button() {_closeButton, _reopenButton, _exitButton}, lists)

        AddHandler _month.ValueChanged, Sub(sender As Object, e As EventArgs) RefreshView()
        AddHandler _closeButton.Click, Sub(sender As Object, e As EventArgs) CloseSelected()
        AddHandler _reopenButton.Click, Sub(sender As Object, e As EventArgs) ReopenSelected()
    End Sub

    Protected Overrides Sub OnLoad(e As EventArgs)
        MyBase.OnLoad(e)
        RefreshView()
    End Sub

    Protected Overrides Sub OnRefreshRequested()
        RefreshView()
    End Sub

    Private Sub RefreshView()
        ClearValidation()
        Dim year = _month.Value.Year
        Dim month = _month.Value.Month
        Dim loaded = LoadSheet(year, month)
        _blockers.Items.Clear()
        _history.Items.Clear()
        _closeButton.Enabled = False
        _reopenButton.Enabled = False
        If Not loaded.Succeeded Then
            ShowError(loaded.Message)
            Return
        End If
        _sheet = loaded.Value
        _state.Text = If(_sheet.IsClosed, "CLOSED", "OPEN")
        _state.ForeColor = If(_sheet.IsClosed, Theme.Danger, Theme.Accent)
        For Each line In _sheet.Blockers
            _blockers.Items.Add(line)
        Next
        If Not _sheet.IsClosed AndAlso _sheet.Blockers.Count = 0 Then
            ShowStatus($"{_sheet.Summaries.Count} employees ready to close.")
        End If
        _closeButton.Enabled = _canClose AndAlso _sheet.CanClose
        _reopenButton.Enabled = _canReopen AndAlso _sheet.IsClosed
        FillHistory(year, month)
    End Sub

    Private Sub FillHistory(year As Integer, month As Integer)
        Dim history = _services.Board.LoadHistory(year, month)
        If Not history.Succeeded Then
            ShowError(history.Message)
            Return
        End If
        For Each entry In history.Value
            Dim item As New ListViewItem(If(entry.IsReopen, "Reopen", "Close"))
            item.SubItems.Add(DateTime.SpecifyKind(entry.EventUtc, DateTimeKind.Utc).ToLocalTime().ToString(LocalTimeFormat, CultureInfo.InvariantCulture))
            item.SubItems.Add(If(entry.UserId.HasValue, entry.UserId.Value.ToString(CultureInfo.InvariantCulture), String.Empty))
            item.SubItems.Add(entry.Reason)
            _history.Items.Add(item)
        Next
    End Sub

    Private Sub CloseSelected()
        Dim label = _month.Value.ToString(MonthFormat, CultureInfo.InvariantCulture)
        If MessageBox.Show(Me, $"Close attendance for {label}? Nobody can edit it until it is reopened with a reason.", Text,
                           MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then
            Return
        End If
        Dim result = CloseMonthFor(_month.Value.Year, _month.Value.Month)
        If Not result.Succeeded Then
            ShowError(result.Message)
            Return
        End If
        ShowStatus($"Attendance for {label} is closed.")
        RefreshView()
    End Sub

    Private Sub ReopenSelected()
        Dim label = _month.Value.ToString(MonthFormat, CultureInfo.InvariantCulture)
        Dim reason = AskReason($"Reopen attendance {label}")
        If reason Is Nothing Then Return
        Dim result = _services.Board.ReopenMonth(_month.Value.Year, _month.Value.Month, reason)
        If Not result.Succeeded Then
            ShowError(result.Message)
            Return
        End If
        ShowStatus($"Attendance for {label} is reopened.")
        RefreshView()
    End Sub

    ''' <summary>Asks for the reopen reason. Returns Nothing when cancelled. The service checks the length.</summary>
    Private Function AskReason(title As String) As String
        Using dialog As New Form With {.Text = title, .FormBorderStyle = FormBorderStyle.FixedDialog, .StartPosition = FormStartPosition.CenterParent,
                                       .MaximizeBox = False, .MinimizeBox = False, .ShowInTaskbar = False, .ClientSize = New Size(460, 220)}
            Dim prompt As New Label With {.Text = ReasonLabel, .AutoSize = True, .Location = New Point(12, 12)}
            Dim box As New TextBox With {.Multiline = True, .MaxLength = 500, .Location = New Point(12, 36), .Size = New Size(436, 120)}
            Dim ok As New Button With {.Text = "Reopen", .DialogResult = DialogResult.OK, .Location = New Point(268, 176)}
            Dim cancel As New Button With {.Text = "Cancel", .DialogResult = DialogResult.Cancel, .Location = New Point(364, 176)}
            dialog.Controls.AddRange(New Control() {prompt, box, ok, cancel})
            dialog.AcceptButton = ok
            dialog.CancelButton = cancel
            Return If(dialog.ShowDialog(Me) = DialogResult.OK, box.Text, Nothing)
        End Using
    End Function

    ''' <summary>Monthly mode (the default, ADR 0026) reads the month's monthly rows; Daily mode reads the daily marks as before.</summary>
    Private Function LoadSheet(year As Integer, month As Integer) As OperationResult(Of CloseSheet)
        Return If(_services.Monthly.CurrentMode() = AttendanceMode.Monthly, _services.Monthly.LoadCloseSheet(year, month), _services.Board.LoadCloseSheet(year, month))
    End Function

    Private Function CloseMonthFor(year As Integer, month As Integer) As OperationResult
        Return If(_services.Monthly.CurrentMode() = AttendanceMode.Monthly, _services.Monthly.CloseMonth(year, month), _services.Board.CloseMonth(year, month))
    End Function
End Class
