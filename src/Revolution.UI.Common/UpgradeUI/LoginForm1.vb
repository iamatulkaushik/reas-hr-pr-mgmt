Imports System.ComponentModel
Imports System.Windows.Forms

Public Class LoginForm1
    Private ReadOnly _auth As IAuthService
    Private ReadOnly _session As ISessionContext

    Public Sub New(auth As IAuthService, session As ISessionContext)
        InitializeComponent()
        _auth = auth
        _session = session
        txtboxusername.MaxLength = 100
        txtboxpassword.MaxLength = 128
        Message.Text = String.Empty
    End Sub

    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property SignedInSession As UserSession

    Private Async Sub submitbtn_Click(sender As Object, e As EventArgs) Handles submitbtn.Click
        Message.Text = String.Empty
        Dim name = txtboxusername.Text
        Dim password = txtboxpassword.Text
        If String.IsNullOrWhiteSpace(name) OrElse password.Length = 0 Then
            Message.Text = "Enter your user name and password."
            Return
        End If
        Dim result = Await TryRunAsync(Me, Message, "Could not sign in. Check the database connection and try again.",
                                       Function() _auth.Login(name, password))
        If result Is Nothing Then Return
        txtboxpassword.Clear()
        If Not result.Succeeded Then
            Message.Text = result.Message
            txtboxpassword.Focus()
            Return
        End If
        If result.Value.MustChangePassword AndAlso Not ForcePasswordChange(result.Value.UserName, password) Then Return
        SignedInSession = _session.Current
        DialogResult = DialogResult.OK
    End Sub

    Private Function ForcePasswordChange(userName As String, currentPassword As String) As Boolean
        Using dialog As New ChangePassword(_auth, userName, currentPassword)
            If dialog.ShowDialog(Me) = DialogResult.OK Then Return True
        End Using
        _session.SignOut()
        Message.Text = "You must set a new password before you can continue."
        Return False
    End Function
End Class
