Imports System.ComponentModel
Imports System.Windows.Forms

Public Class OwnerLogin
    Private ReadOnly _admin As IAssociateAdminService
    Private ReadOnly _companyId As Integer

    Public Sub New(admin As IAssociateAdminService, companyId As Integer, companyName As String)
        InitializeComponent()
        _admin = admin
        _companyId = companyId
        selectedCompanyName.Text = companyName
        startDate.Visible = False ' No start date is returned for a company yet.
        txtboxusername.MaxLength = 100
        txtboxpassword.MaxLength = 128
        txtboxConfirmPassword.MaxLength = 128
    End Sub

    Private Async Sub submitbtn_Click(sender As Object, e As EventArgs) Handles submitbtn.Click
        Dim name = txtboxusername.Text
        Dim password = txtboxpassword.Text
        If String.IsNullOrWhiteSpace(name) OrElse password.Length = 0 Then
            Notify(Me, Nothing, "Enter the Owner's user name and a temporary password.")
            Return
        End If
        If password <> txtboxConfirmPassword.Text Then
            Notify(Me, Nothing, "The two passwords do not match.")
            Return
        End If
        Dim result = Await TryRunAsync(Me, Nothing, "The Owner login could not be created. Check the database connection and try again.",
                                       Function() _admin.CreateOwner(_companyId, name, password))
        If result Is Nothing Then Return
        txtboxpassword.Clear()
        txtboxConfirmPassword.Clear()
        If result.Succeeded Then
            DialogResult = DialogResult.OK
        Else
            Notify(Me, Nothing, result.Message)
            txtboxusername.Focus()
        End If
    End Sub
End Class
