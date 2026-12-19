Imports System.Drawing
Imports System.Windows.Forms

''' <summary>
''' Master > Company > Basic and Statutory (approved form layout: fields on top in as many columns as the width allows, the message line, then the buttons): the open company's name and employer details. Basic shows name, legal name, address, state, pincode and the employee code prefix;
''' Statutory shows PAN, TAN, GSTIN, EPF, ESIC and professional tax numbers. The half not shown is kept as loaded and saved unchanged.
''' </summary>
Public NotInheritable Class CompanyProfileForm
    Inherits BaseForm

    Public Enum ProfileMode
        Basic
        Statutory
    End Enum

    Private Const ScreenWidth As Integer = 960
    Private Const BasicHeight As Integer = 380
    Private Const StatutoryHeight As Integer = 320
    Private Const MaxFieldColumns As Integer = 3
    Private Const ChooseLater As String = "(not set)"

    Private ReadOnly _service As ICompanyProfileService
    Private ReadOnly _mode As ProfileMode
    Private ReadOnly _canEdit As Boolean
    Private ReadOnly _noState As New StateOption(0, ChooseLater)
    Private ReadOnly _nameBox As New TextBox()
    Private ReadOnly _legalBox As New TextBox()
    Private ReadOnly _address1Box As New TextBox()
    Private ReadOnly _address2Box As New TextBox()
    Private ReadOnly _cityBox As New TextBox()
    Private ReadOnly _stateBox As New ComboBox()
    Private ReadOnly _pincodeBox As New TextBox()
    Private ReadOnly _prefixBox As New TextBox()
    Private ReadOnly _panBox As New TextBox()
    Private ReadOnly _tanBox As New TextBox()
    Private ReadOnly _gstinBox As New TextBox()
    Private ReadOnly _epfBox As New TextBox()
    Private ReadOnly _esiBox As New TextBox()
    Private ReadOnly _ptBox As New TextBox()
    Private ReadOnly _fields As New Dictionary(Of String, Control)()
    Private ReadOnly _save As New Button()
    Private ReadOnly _close As New Button()
    Private _loaded As NewCompanyDetails

    Public Sub New(service As ICompanyProfileService, mode As ProfileMode, canEdit As Boolean)
        MyBase.New(If(mode = ProfileMode.Basic, "Company: Basic", "Company: Statutory"), "Details printed on reports, returns and challans.")
        If service Is Nothing Then Throw New ArgumentNullException(NameOf(service))
        _service = service
        _mode = mode
        _canEdit = canEdit
        BuildLayout()
    End Sub

    Private Sub BuildLayout()
        ClientSize = New Size(ScreenWidth, If(_mode = ProfileMode.Basic, BasicHeight, StatutoryHeight))
        _nameBox.MaxLength = 200
        _legalBox.MaxLength = 200
        _address1Box.MaxLength = 150
        _address2Box.MaxLength = 150
        _cityBox.MaxLength = 100
        _pincodeBox.MaxLength = 6
        _prefixBox.MaxLength = 10
        _panBox.MaxLength = 10
        _tanBox.MaxLength = 10
        _gstinBox.MaxLength = 15
        _epfBox.MaxLength = 30
        _esiBox.MaxLength = 17
        _ptBox.MaxLength = 30
        _stateBox.DropDownStyle = ComboBoxStyle.DropDownList
        _stateBox.Items.Add(_noState)
        _stateBox.SelectedIndex = 0
        Dim fields As New FieldGrid() With {.MaxColumns = MaxFieldColumns, .Dock = DockStyle.Top}
        If _mode = ProfileMode.Basic Then
            Register(fields, "CompanyName", "Company name", _nameBox)
            Register(fields, "LegalName", "Legal name", _legalBox)
            Register(fields, "AddressLine1", "Address line 1", _address1Box)
            Register(fields, "AddressLine2", "Address line 2", _address2Box)
            Register(fields, "City", "City", _cityBox)
            Register(fields, "State", "State", _stateBox)
            Register(fields, "Pincode", "Pincode", _pincodeBox)
            Register(fields, "EmployeeCodePrefix", "Employee code prefix (new employees only)", _prefixBox)
        Else
            Register(fields, "Pan", "PAN", _panBox)
            Register(fields, "Tan", "TAN", _tanBox)
            Register(fields, "Gstin", "GSTIN", _gstinBox)
            Register(fields, "EpfEstablishmentCode", "EPF establishment code", _epfBox)
            Register(fields, "EsiEmployerCode", "ESIC employer code (17 digits)", _esiBox)
            Register(fields, "PtRegistrationNo", "Professional tax registration no.", _ptBox)
        End If
        For Each editor In _fields.Values
            editor.Enabled = _canEdit
        Next
        _save.Text = "Save"
        _save.Enabled = False
        _close.Text = "Close"
        _close.DialogResult = DialogResult.Cancel
        CancelButton = _close
        AddHandler _save.Click, AddressOf OnSaveClick
        Dim buttons As New List(Of Button)()
        If _canEdit Then
            buttons.Add(_save)
            AcceptButton = _save
        End If
        buttons.Add(_close)
        BuildStandardLayout(fields, buttons, New Panel())
    End Sub

    Private Sub Register(grid As FieldGrid, key As String, caption As String, editor As Control)
        _fields(key) = editor
        grid.AddField(caption, editor)
    End Sub

    Protected Overrides Sub OnLoad(e As EventArgs)
        MyBase.OnLoad(e)
        LoadAsync()
    End Sub

    Private Async Sub LoadAsync()
        Dim details As OperationResult(Of NewCompanyDetails) = Nothing
        Dim states As OperationResult(Of IReadOnlyList(Of StateOption)) = Nothing
        Try
            Await RunBusyAsync(Function()
                                   Return Task.Run(Sub()
                                                       details = _service.Load()
                                                       states = _service.ListStates()
                                                   End Sub)
                               End Function)
        Catch
            ShowError("The company details could not be loaded. Check the database connection and open the screen again.")
            Return
        End Try
        If Not details.Succeeded Then
            ShowError(details.Message)
            Return
        End If
        If states.Succeeded Then
            For Each state In states.Value
                _stateBox.Items.Add(state)
            Next
        End If
        _loaded = details.Value
        ShowDetails(_loaded)
        _save.Enabled = _canEdit
    End Sub

    Private Sub ShowDetails(details As NewCompanyDetails)
        _nameBox.Text = details.CompanyName
        _legalBox.Text = details.LegalName
        _address1Box.Text = details.AddressLine1
        _address2Box.Text = details.AddressLine2
        _cityBox.Text = details.City
        _pincodeBox.Text = details.Pincode
        _prefixBox.Text = details.EmployeeCodePrefix
        _panBox.Text = details.Pan
        _tanBox.Text = details.Tan
        _gstinBox.Text = details.Gstin
        _epfBox.Text = details.EpfEstablishmentCode
        _esiBox.Text = details.EsiEmployerCode
        _ptBox.Text = details.PtRegistrationNo
        _stateBox.SelectedItem = _noState
        If details.StateId.HasValue Then
            For Each item In _stateBox.Items
                Dim state = TryCast(item, StateOption)
                If state IsNot Nothing AndAlso state.StateId = details.StateId.Value Then
                    _stateBox.SelectedItem = state
                End If
            Next
        End If
    End Sub

    ''' <summary>The loaded details with only the fields of this screen replaced by what is typed.</summary>
    Private Function ReadDetails() As NewCompanyDetails
        Dim chosen = TryCast(_stateBox.SelectedItem, StateOption)
        Dim result As New NewCompanyDetails With {
            .CompanyName = _loaded.CompanyName, .LegalName = _loaded.LegalName, .AddressLine1 = _loaded.AddressLine1, .AddressLine2 = _loaded.AddressLine2,
            .City = _loaded.City, .StateId = _loaded.StateId, .Pincode = _loaded.Pincode, .Pan = _loaded.Pan, .Tan = _loaded.Tan, .Gstin = _loaded.Gstin,
            .EpfEstablishmentCode = _loaded.EpfEstablishmentCode, .EsiEmployerCode = _loaded.EsiEmployerCode, .PtRegistrationNo = _loaded.PtRegistrationNo,
            .EmployeeCodePrefix = _loaded.EmployeeCodePrefix
        }
        If _mode = ProfileMode.Basic Then
            result.CompanyName = _nameBox.Text
            result.LegalName = _legalBox.Text
            result.AddressLine1 = _address1Box.Text
            result.AddressLine2 = _address2Box.Text
            result.City = _cityBox.Text
            result.StateId = If(chosen Is Nothing OrElse chosen.StateId = 0, New Integer?(), New Integer?(chosen.StateId))
            result.Pincode = _pincodeBox.Text
            result.EmployeeCodePrefix = _prefixBox.Text
        Else
            result.Pan = _panBox.Text
            result.Tan = _tanBox.Text
            result.Gstin = _gstinBox.Text
            result.EpfEstablishmentCode = _epfBox.Text
            result.EsiEmployerCode = _esiBox.Text
            result.PtRegistrationNo = _ptBox.Text
        End If
        Return result
    End Function

    Private Async Sub OnSaveClick(sender As Object, e As EventArgs)
        ClearValidation()
        If _loaded Is Nothing Then
            Return
        End If
        Dim details = CompanyDetailsValidator.Normalise(ReadDetails())
        Dim problems = CompanyDetailsValidator.Check(details)
        If problems.Count > 0 Then
            For Each problem In problems
                Dim field As Control = Nothing
                If _fields.TryGetValue(problem.Field, field) Then
                    SetFieldError(field, problem.Message)
                Else
                    ShowError(problem.Message)
                End If
            Next
            Return
        End If
        Dim result As OperationResult = Nothing
        Try
            Await RunBusyAsync(Function()
                                   Return Task.Run(Sub()
                                                       result = _service.Save(details)
                                                   End Sub)
                               End Function)
        Catch
            ShowError("The details could not be saved. Check the database connection and try again.")
            Return
        End Try
        If result.Succeeded Then
            _loaded = details
            ShowStatus("Saved.")
        Else
            ShowError(result.Message)
        End If
    End Sub
End Class
