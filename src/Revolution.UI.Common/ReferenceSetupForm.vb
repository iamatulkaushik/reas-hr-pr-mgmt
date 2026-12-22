Imports System.Data
Imports System.Drawing
Imports System.IO
Imports System.Windows.Forms
Imports Revolution.Core

''' <summary>Administration > Primary Setup (Developer): states, districts, banks and bank format files. Add and change; untick Active instead of deleting.</summary>
Public NotInheritable Class ReferenceSetupForm
    Inherits BaseForm

    Private Const MaxFileBytes As Integer = 5 * 1024 * 1024
    Private ReadOnly _repository As IReferenceSetupRepository
    Private ReadOnly _kind As New ComboBox() With {.DropDownStyle = ComboBoxStyle.DropDownList}
    Private ReadOnly _parent As New ComboBox() With {.DropDownStyle = ComboBoxStyle.DropDownList, .DisplayMember = "Name", .ValueMember = "ID"}
    Private ReadOnly _id As New TextBox()
    Private ReadOnly _name As New TextBox() With {.MaxLength = 150}
    Private ReadOnly _code As New TextBox() With {.MaxLength = 200}
    Private ReadOnly _active As New CheckBox() With {.Text = "Active", .AutoSize = True}
    Private ReadOnly _grid As New DataGridView() With {.ReadOnly = True, .AllowUserToAddRows = False, .AllowUserToDeleteRows = False,
        .MultiSelect = False, .SelectionMode = DataGridViewSelectionMode.FullRowSelect, .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill}
    Private ReadOnly _new As New Button() With {.Text = "New"}
    Private ReadOnly _save As New Button() With {.Text = "Save"}
    Private ReadOnly _choose As New Button() With {.Text = "Choose file"}
    Private ReadOnly _download As New Button() With {.Text = "Download"}
    Private ReadOnly _close As New Button() With {.Text = "Close", .DialogResult = DialogResult.Cancel}
    Private _editing As Integer?
    Private _content As Byte()

    Public Sub New(repository As IReferenceSetupRepository)
        MyBase.New("Primary Setup", "States, districts, banks and bank format files.")
        If repository Is Nothing Then Throw New ArgumentNullException(NameOf(repository))
        _repository = repository
        ClientSize = New Size(960, 600)
        Dim fields As New FieldGrid() With {.MaxColumns = 3, .Dock = DockStyle.Top}
        fields.AddField("List", _kind)
        fields.AddField("State / Bank", _parent)
        fields.AddField("State code (new state)", _id)
        fields.AddField("Name", _name)
        fields.AddField("IFSC prefix / File name", _code)
        fields.AddField("Status", _active)
        _kind.Items.AddRange(New Object() {"State", "District", "Bank", "Format"})
        AddHandler _kind.SelectedIndexChanged, Sub() Guard(AddressOf LoadParents)
        AddHandler _parent.SelectedIndexChanged, Sub() Guard(AddressOf LoadRows)
        AddHandler _grid.CellClick, AddressOf OnRowClick
        AddHandler _new.Click, Sub() ClearEntry()
        AddHandler _save.Click, Sub() Guard(AddressOf SaveEntry)
        AddHandler _choose.Click, Sub() Guard(AddressOf ChooseFile)
        AddHandler _download.Click, Sub() Guard(AddressOf DownloadFile)
        CancelButton = _close
        BuildStandardLayout(fields, New List(Of Button) From {_new, _save, _choose, _download, _close}, _grid)
    End Sub

    Protected Overrides Sub OnLoad(e As EventArgs)
        MyBase.OnLoad(e)
        _kind.SelectedIndex = 0
    End Sub

    Private ReadOnly Property Kind As String
        Get
            Return CStr(_kind.SelectedItem)
        End Get
    End Property

    Private ReadOnly Property ParentKey As Integer?
        Get
            Dim row = TryCast(_parent.SelectedItem, DataRowView)
            Return If(row Is Nothing, New Integer?(), New Integer?(CInt(row("ID"))))
        End Get
    End Property

    Private Sub Guard(work As Action)
        Try
            ClearValidation()
            work()
        Catch
            ShowError("That could not be done. Check the database connection or the file and try again.")
        End Try
    End Sub

    Private Sub LoadParents()
        Dim parentKind = If(Kind = "District", "State", If(Kind = "Format", "Bank", Nothing))
        _parent.DataSource = If(parentKind Is Nothing, Nothing, _repository.List(parentKind, Nothing))
        _parent.Enabled = parentKind IsNot Nothing
        _choose.Enabled = Kind = "Format"
        _download.Enabled = Kind = "Format"
        LoadRows()
    End Sub

    Private Sub LoadRows()
        _grid.DataSource = _repository.List(Kind, ParentKey)
        ClearEntry()
    End Sub

    Private Sub ClearEntry()
        _editing = Nothing
        _content = Nothing
        _id.Clear()
        _name.Clear()
        _code.Clear()
        _active.Checked = True
        _id.Enabled = Kind = "State"
        _code.Enabled = Kind = "Bank"
    End Sub

    Private Sub OnRowClick(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 Then Return
        Dim row = DirectCast(_grid.Rows(e.RowIndex).DataBoundItem, DataRowView)
        ClearEntry()
        _editing = CInt(row("ID"))
        _id.Text = CStr(_editing.Value)
        _id.Enabled = False
        _name.Text = CStr(row("Name"))
        _code.Text = Convert.ToString(row("Code")).Trim()
        _active.Checked = CBool(row("IsActive"))
    End Sub

    Private Sub SaveEntry()
        Dim isNew = Not _editing.HasValue
        Dim id = _editing
        If isNew AndAlso Kind = "State" Then
            Dim typed As Byte
            If Not Byte.TryParse(_id.Text, typed) OrElse typed = 0 Then
                ShowError("Enter the GST state code (1 to 255).")
                Return
            End If
            id = typed
        End If
        If (Kind = "District" OrElse Kind = "Format") AndAlso Not ParentKey.HasValue Then
            ShowError("Choose the state or bank first.")
            Return
        End If
        Dim problem = _repository.Save(Kind, id, isNew, ParentKey, _name.Text, _code.Text.Trim(), _active.Checked, _content)
        If problem.Length > 0 Then
            ShowError(problem)
            Return
        End If
        LoadRows()
        ShowStatus("Saved.")
    End Sub

    Private Sub ChooseFile()
        Using dialog As New OpenFileDialog()
            If dialog.ShowDialog(Me) <> DialogResult.OK Then Return
            If New FileInfo(dialog.FileName).Length > MaxFileBytes Then
                ShowError("The file must be 5 MB or smaller.")
                Return
            End If
            _content = File.ReadAllBytes(dialog.FileName)
            _code.Text = Path.GetFileName(dialog.FileName)
            ShowStatus("File chosen. Press Save.")
        End Using
    End Sub

    Private Sub DownloadFile()
        If Not _editing.HasValue Then
            ShowError("Select a format first.")
            Return
        End If
        Using dialog As New SaveFileDialog() With {.FileName = _code.Text}
            If dialog.ShowDialog(Me) <> DialogResult.OK Then Return
            File.WriteAllBytes(dialog.FileName, _repository.GetFile(_editing.Value))
            ShowStatus("File saved.")
        End Using
    End Sub
End Class
