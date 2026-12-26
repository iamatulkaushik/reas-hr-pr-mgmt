Imports System.ComponentModel
Imports System.Windows.Forms

Public Class ChangePassword
    Private ReadOnly _auth As IAuthService
    Private ReadOnly _userName As String

    ''' <summary>knownCurrentPassword is given at a forced change, so it is not typed twice.</summary>
    Public Sub New(auth As IAuthService, userName As String, Optional knownCurrentPassword As String = Nothing)
        InitializeComponent()
        _auth = auth
        _userName = userName
        For Each box In {currentpassword, newpassword, confirmpassword}
            box.MaxLength = 128
        Next
        If knownCurrentPassword IsNot Nothing Then
            currentpassword.Text = knownCurrentPassword
            currentpassword.Enabled = False
        End If
        Message.Text = String.Empty
    End Sub

    Private Async Sub savebtn_Click(sender As Object, e As EventArgs) Handles savebtn.Click
        Message.Text = String.Empty
        Dim current = currentpassword.Text
        Dim newValue = newpassword.Text
        If current.Length = 0 OrElse newValue.Length = 0 Then
            Message.Text = "Enter the current and the new password."
            Return
        End If
        If newValue <> confirmpassword.Text Then
            Message.Text = "The two new passwords do not match."
            Return
        End If
        Dim result = Await TryRunAsync(Me, Message, "The password could not be changed. Check the database connection and try again.",
                                       Function() _auth.ChangePassword(_userName, current, newValue))
        If result Is Nothing Then Return
        If result.Succeeded Then
            DialogResult = DialogResult.OK
        Else
            Message.Text = result.Message
            newpassword.Focus()
        End If
    End Sub
End Class
