Imports System.ComponentModel
Imports System.Windows.Forms

''' <summary>New company. Only what the database stores can be typed; the rest of the design is disabled so nothing is typed and lost.</summary>
Public Class CompanyCreation
    Private ReadOnly _admin As IAssociateAdminService

    Public Sub New(admin As IAssociateAdminService)
        InitializeComponent()
        _admin = admin
        txtboxcompanyLegalName.MaxLength = 200
        addressLine1.MaxLength = 150
        addressLine2.MaxLength = 150
        companyPIN.MaxLength = 6
        companyPAN.MaxLength = 10
        companyTAN.MaxLength = 10
        empPrefix.MaxLength = 10
        empPrefix.Text = "EMP"
        addressState.DropDownStyle = ComboBoxStyle.DropDownList
        addressState.DisplayMember = NameOf(StateOption.Name)
        addressDistrict.DropDownStyle = ComboBoxStyle.DropDown
        addressDistrict.MaxLength = 100
        For Each unused In New Control() {txtboxTagline, companyCIN, companyStartDate, PictureBox1, companyInitials, financialyearselection, contactPage, bankPage}
            unused.Enabled = False
        Next
        licenseFrom.ReadOnly = True
        licenseTo.ReadOnly = True
        licenseproof.ReadOnly = True
    End Sub

    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property CreatedCompanyId As Integer

    Private Async Sub CompanyCreation_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Dim result = Await TryRunAsync(Me, Nothing, "The list of states could not be loaded. You can create the company and choose the state later.",
                                       Function() _admin.ListStates())
        If result Is Nothing Then Return
        If Not result.Succeeded Then
            Notify(Me, Nothing, result.Message)
            Return
        End If
        For Each state In result.Value
            addressState.Items.Add(state)
        Next
    End Sub

    ''' <summary>Takes GSTIN, EPF, ESI and Professional Tax numbers from the grid. Returns the reason when a row cannot be saved.</summary>
    Private Function ReadStatutory(details As NewCompanyDetails) As String
        DataGridView1.EndEdit()
        Dim seen As New HashSet(Of String)()
        For Each row As DataGridViewRow In DataGridView1.Rows
            Dim kind = Convert.ToString(row.Cells(Statuary.Index).Value)
            Dim number = Convert.ToString(row.Cells(licenseNumber.Index).Value).Trim()
            If number.Length = 0 Then Continue For
            If Not seen.Add(kind) Then Return $"{kind} is entered twice."
            Select Case kind
                Case "GSTIN" : details.Gstin = number
                Case "EPF" : details.EpfEstablishmentCode = number
                Case "ESI" : details.EsiEmployerCode = number
                Case "Professional Tax" : details.PtRegistrationNo = number
                Case "" : Return "Choose the type for every registration number."
                Case Else : Return $"{kind} numbers cannot be saved yet. Clear that row."
            End Select
        Next
        Return Nothing
    End Function

    Private Async Sub savebtn_Click(sender As Object, e As EventArgs) Handles savebtn.Click
        Dim chosen = TryCast(addressState.SelectedItem, StateOption)
        Dim entered As New NewCompanyDetails With {
            .CompanyName = txtboxcompanyLegalName.Text,
            .LegalName = String.Empty,
            .AddressLine1 = addressLine1.Text,
            .AddressLine2 = addressLine2.Text,
            .City = addressDistrict.Text,
            .StateId = If(chosen Is Nothing, New Integer?(), New Integer?(chosen.StateId)),
            .Pincode = companyPIN.Text,
            .Pan = companyPAN.Text,
            .Tan = companyTAN.Text,
            .Gstin = String.Empty,
            .EpfEstablishmentCode = String.Empty,
            .EsiEmployerCode = String.Empty,
            .PtRegistrationNo = String.Empty,
            .EmployeeCodePrefix = empPrefix.Text}
        Dim refused = ReadStatutory(entered)
        If refused IsNot Nothing Then
            Notify(Me, Nothing, refused)
            Return
        End If
        Dim details = CompanyDetailsValidator.Normalise(entered)
        Dim problems = CompanyDetailsValidator.Check(details)
        If problems.Count > 0 Then
            Notify(Me, Nothing, String.Join(Environment.NewLine, problems.Select(Function(p) p.Message)))
            Return
        End If
        Dim result = Await TryRunAsync(Me, Nothing, "The company could not be created. Check the database connection and try again.",
                                       Function() _admin.CreateCompany(details))
        If result Is Nothing Then Return
        If result.Succeeded Then
            CreatedCompanyId = result.Value
            DialogResult = DialogResult.OK
        Else
            Notify(Me, Nothing, result.Message)
        End If
    End Sub

End Class
