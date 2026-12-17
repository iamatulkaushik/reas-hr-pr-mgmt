Imports System.Drawing
Imports System.Globalization
Imports System.Windows.Forms
Imports Revolution.Modules.Assets

''' <summary>Add one asset to stock, plain version for testing (Brave; Sigma restyles it). Any item that can be issued to an employee: laptop, phone, tool.</summary>
Friend NotInheritable Class AssetAddForm
    Inherits BaseForm

    Private Const FormWidth As Integer = 560
    Private Const FormHeight As Integer = 440

    Private ReadOnly _services As AssetsServices
    Private ReadOnly _type As New ComboBox()
    Private ReadOnly _tagNo As New TextBox()
    Private ReadOnly _description As New TextBox()
    Private ReadOnly _serialNo As New TextBox()
    Private ReadOnly _purchaseDate As New DateTimePicker()
    Private ReadOnly _value As New NumericUpDown()
    Private ReadOnly _save As New Button()
    Private ReadOnly _exit As New Button()

    Public Sub New(services As AssetsServices)
        MyBase.New("New asset", "Add an asset to stock.")
        If services Is Nothing Then Throw New ArgumentNullException(NameOf(services))
        _services = services
        ClientSize = New Size(FormWidth, FormHeight)
        BuildLayout()
        LoadTypes()
    End Sub

    Private Sub BuildLayout()
        _type.DropDownStyle = ComboBoxStyle.DropDownList
        _description.MaxLength = 200
        _value.DecimalPlaces = 2
        _value.Minimum = 0D
        _value.Maximum = AssetService.MaxValue

        Dim layout As TableLayoutPanel = CreateFormLayout()
        AddField(layout, "Type", _type)
        AddField(layout, "Tag number", _tagNo)
        AddField(layout, "Description", _description)
        AddField(layout, "Serial number", _serialNo)
        AddField(layout, "Purchase date", _purchaseDate)
        AddField(layout, "Purchase value (rupees)", _value)

        Dim bar As FlowLayoutPanel = CreateButtonBar()
        _exit.Text = "Exit"
        _exit.DialogResult = DialogResult.Cancel
        CancelButton = _exit
        _save.Text = "Save asset"
        _save.AutoSize = True
        bar.Controls.Add(_exit)
        bar.Controls.Add(_save)
        AddHandler _save.Click, Sub(sender As Object, e As EventArgs) DoSave()
    End Sub

    Private Sub LoadTypes()
        Dim result As OperationResult(Of IReadOnlyList(Of AssetTypeItem)) = _services.Assets.ListTypes(False)
        If Not result.Succeeded Then
            ShowError(result.Message)
            Return
        End If
        _type.DisplayMember = NameOf(AssetTypeItem.Name)
        _type.ValueMember = NameOf(AssetTypeItem.AssetTypeId)
        _type.DataSource = result.Value.ToList()
    End Sub

    Private Sub DoSave()
        ClearValidation()
        If _type.SelectedValue Is Nothing Then
            SetFieldError(_type, "Pick a type.")
            ShowError("Pick a type. Add one in Asset types first if the list is empty.")
            Return
        End If
        Dim asset As New AssetWrite With {
            .AssetTypeId = CInt(_type.SelectedValue),
            .TagNo = _tagNo.Text,
            .Description = _description.Text,
            .SerialNo = _serialNo.Text,
            .PurchaseDate = _purchaseDate.Value.Date,
            .PurchaseValue = _value.Value}
        Dim result As OperationResult(Of Integer) = _services.Assets.AddAsset(asset)
        If Not result.Succeeded Then
            SetFieldError(_tagNo, result.Message)
            ShowError(result.Message)
            Return
        End If
        ShowStatus($"Asset {result.Value.ToString(CultureInfo.InvariantCulture)} is saved.")
        DialogResult = DialogResult.OK
    End Sub
End Class
