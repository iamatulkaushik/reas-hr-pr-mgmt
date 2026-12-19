Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Creates a company for the signed-in Associate with its employer details (name, address, state, PAN, TAN, GSTIN, EPF, ESIC, PT, employee code prefix). Only the name is required; the rest can be completed later under Master, Company, Basic. A new company starts on the Copper plan.</summary>
Public NotInheritable Class NewCompanyForm
    Inherits BaseForm

    Private Const DialogWidth As Integer = 700
    Private Const DialogHeight As Integer = 460
    Private Const DialogColumns As Integer = 2
    Private Const ChooseLater As String = "(choose later)"

    Private ReadOnly _admin As IAssociateAdminService
    Private ReadOnly _noState As New StateOption(0, ChooseLater)
    Private ReadOnly _nameBox As New TextBox()
    Private ReadOnly _legalBox As New TextBox()
    Private ReadOnly _address1Box As New TextBox()
    Private ReadOnly _address2Box As New TextBox()
    Private ReadOnly _cityBox As New TextBox()
    Private ReadOnly _stateBox As New ComboBox()
    Private ReadOnly _pincodeBox As New TextBox()
    Private ReadOnly _panBox As New TextBox()
    Private ReadOnly _tanBox As New TextBox()
    Private ReadOnly _gstinBox As New TextBox()
    Private ReadOnly _epfBox As New TextBox()
    Private ReadOnly _esiBox As New TextBox()
    Private ReadOnly _ptBox As New TextBox()
    Private ReadOnly _prefixBox As New TextBox()
    Private ReadOnly _fields As New Dictionary(Of String, Control)()
    Private ReadOnly _save As New Button()
    Private ReadOnly _cancel As New Button()

    Public Sub New(admin As IAssociateAdminService)
        MyBase.New("New company", "Revolution HRMS")
        _admin = admin
        BuildLayout()
    End Sub

    ''' <summary>The id of the company created, after DialogResult.OK.</summary>
    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property CreatedCompanyId As Integer

    Private Sub BuildLayout()
        ClientSize = New Size(DialogWidth, DialogHeight)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        Limit(_nameBox, 200)
        Limit(_legalBox, 200)
        Limit(_address1Box, 150)
        Limit(_address2Box, 150)
        Limit(_cityBox, 100)
        Limit(_pincodeBox, 6)
        Limit(_panBox, 10)
        Limit(_tanBox, 10)
        Limit(_gstinBox, 15)
        Limit(_epfBox, 30)
        Limit(_esiBox, 17)
        Limit(_ptBox, 30)
        Limit(_prefixBox, 10)
        _prefixBox.Text = "EMP"
        _stateBox.DropDownStyle = ComboBoxStyle.DropDownList
        _stateBox.Items.Add(_noState)
        _stateBox.SelectedIndex = 0
        Dim layout = CreateDialogLayout()
        Dim grid As New FieldGrid() With {.MaxColumns = DialogColumns, .Dock = DockStyle.Top}
        layout.Controls.Add(grid)
        Register(grid, "CompanyName", "Company name", _nameBox)
        Register(grid, "LegalName", "Legal name (if different)", _legalBox)
        Register(grid, "AddressLine1", "Address line 1", _address1Box)
        Register(grid, "AddressLine2", "Address line 2", _address2Box)
        Register(grid, "City", "City", _cityBox)
        Register(grid, "State", "State", _stateBox)
        Register(grid, "Pincode", "Pincode", _pincodeBox)
        Register(grid, "Pan", "PAN", _panBox)
        Register(grid, "Tan", "TAN", _tanBox)
        Register(grid, "Gstin", "GSTIN", _gstinBox)
        Register(grid, "EpfEstablishmentCode", "EPF establishment code", _epfBox)
        Register(grid, "EsiEmployerCode", "ESIC employer code (17 digits)", _esiBox)
        Register(grid, "PtRegistrationNo", "Professional tax registration no.", _ptBox)
        Register(grid, "EmployeeCodePrefix", "Employee code prefix", _prefixBox)
        Dim bar = CreateDialogButtonBar()
        _save.Text = "Create"
        _cancel.Text = "Cancel"
        _cancel.DialogResult = DialogResult.Cancel
        bar.Controls.Add(_save)
        bar.Controls.Add(_cancel)
        AcceptButton = _save
        CancelButton = _cancel
        AddHandler _save.Click, AddressOf OnSaveClick
    End Sub

    Private Shared Sub Limit(box As TextBox, maxLength As Integer)
        box.MaxLength = maxLength
    End Sub

    Private Sub Register(grid As FieldGrid, key As String, caption As String, editor As Control)
        _fields(key) = editor
        grid.AddField(caption, editor)
    End Sub

    Protected Overrides Sub OnLoad(e As EventArgs)
        MyBase.OnLoad(e)
        LoadStatesAsync()
    End Sub

    Private Async Sub LoadStatesAsync()
        Dim result As OperationResult(Of IReadOnlyList(Of StateOption)) = Nothing
        Try
            Await RunBusyAsync(Function()
                                   Return Task.Run(Sub()
                                                       result = _admin.ListStates()
                                                   End Sub)
                               End Function)
        Catch
            ShowError("The list of states could not be loaded. You can create the company now and choose the state later.")
            Return
        End Try
        If Not result.Succeeded Then
            ShowError(result.Message)
            Return
        End If
        For Each state In result.Value
            _stateBox.Items.Add(state)
        Next
    End Sub

    Protected Overrides Sub OnSaveRequested()
        _save.PerformClick()
    End Sub

    Private Function ReadDetails() As NewCompanyDetails
        Dim chosen = TryCast(_stateBox.SelectedItem, StateOption)
        Return New NewCompanyDetails With {
            .CompanyName = _nameBox.Text,
            .LegalName = _legalBox.Text,
            .AddressLine1 = _address1Box.Text,
            .AddressLine2 = _address2Box.Text,
            .City = _cityBox.Text,
            .StateId = If(chosen Is Nothing OrElse chosen.StateId = 0, New Integer?(), New Integer?(chosen.StateId)),
            .Pincode = _pincodeBox.Text,
            .Pan = _panBox.Text,
            .Tan = _tanBox.Text,
            .Gstin = _gstinBox.Text,
            .EpfEstablishmentCode = _epfBox.Text,
            .EsiEmployerCode = _esiBox.Text,
            .PtRegistrationNo = _ptBox.Text,
            .EmployeeCodePrefix = _prefixBox.Text
        }
    End Function

    Private Async Sub OnSaveClick(sender As Object, e As EventArgs)
        ClearValidation()
        Dim details = CompanyDetailsValidator.Normalise(ReadDetails())
        Dim problems = CompanyDetailsValidator.Check(details)
        If problems.Count > 0 Then
            For Each problem In problems
                Dim field As Control = Nothing
                If _fields.TryGetValue(problem.Field, field) Then
                    SetFieldError(field, problem.Message)
                End If
            Next
            Return
        End If
        Dim result As OperationResult(Of Integer) = Nothing
        Try
            Await RunBusyAsync(Function()
                                   Return Task.Run(Sub()
                                                       result = _admin.CreateCompany(details)
                                                   End Sub)
                               End Function)
        Catch
            ShowError("The company could not be created. Check the database connection and try again.")
            Return
        End Try
        If result.Succeeded Then
            CreatedCompanyId = result.Value
            DialogResult = DialogResult.OK
        Else
            ShowError(result.Message)
            _nameBox.Focus()
        End If
    End Sub
End Class
