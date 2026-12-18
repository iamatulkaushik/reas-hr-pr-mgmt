Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>
''' Shuts the open company for good. The history stays in the database but nobody can open, sign in to or reopen the company. The Associate gives a reason and types the company name to confirm.
''' </summary>
Public NotInheritable Class CloseCompanyForm
    Inherits BaseForm

    Private Const DialogWidth As Integer = 520
    Private Const DialogHeight As Integer = 420
    Private Const WarningWidth As Integer = 330

    Private ReadOnly _admin As IAssociateAdminService
    Private ReadOnly _companyId As Integer
    Private ReadOnly _companyName As String
    Private ReadOnly _reasonBox As New TextBox()
    Private ReadOnly _confirmBox As New TextBox()
    Private ReadOnly _close As New Button()
    Private ReadOnly _cancel As New Button()

    Public Sub New(admin As IAssociateAdminService, companyId As Integer, companyName As String)
        MyBase.New("Close company", companyName)
        If admin Is Nothing Then Throw New ArgumentNullException(NameOf(admin))
        _admin = admin
        _companyId = companyId
        _companyName = If(companyName, String.Empty)
        BuildLayout()
    End Sub

    ''' <summary>True after the company was closed, so the shell can sign the user out of it.</summary>
    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property CompanyWasClosed As Boolean

    Private Sub BuildLayout()
        ClientSize = New Size(DialogWidth, DialogHeight)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        _reasonBox.MaxLength = 200
        Dim warning As New Label With {
            .AutoSize = True,
            .MaximumSize = New Size(WarningWidth, 0),
            .Text = "This closes the company for good. Its records are kept, but nobody can open it, sign in to it or reopen it, and this cannot be undone. Payroll runs must all be paid first."
        }
        Dim layout = CreateDialogLayout()
        AddField(layout, "Warning", warning)
        AddField(layout, "Company", New Label With {.AutoSize = True, .Text = _companyName})
        AddField(layout, "Reason for closing", _reasonBox)
        AddField(layout, "Type the company name to confirm", _confirmBox)
        Dim bar = CreateDialogButtonBar()
        _close.Text = "Close company for good"
        _cancel.Text = "Cancel"
        _cancel.DialogResult = DialogResult.Cancel
        bar.Controls.Add(_close)
        bar.Controls.Add(_cancel)
        CancelButton = _cancel
        AddHandler _close.Click, AddressOf OnCloseClick
    End Sub

    Private Async Sub OnCloseClick(sender As Object, e As EventArgs)
        ClearValidation()
        If _reasonBox.Text.Trim().Length < 5 Then
            SetFieldError(_reasonBox, "Enter the reason for closing, at least 5 characters.")
            Return
        End If
        If Not String.Equals(_confirmBox.Text.Trim(), _companyName.Trim(), StringComparison.OrdinalIgnoreCase) Then
            SetFieldError(_confirmBox, "Type the company name exactly as shown.")
            Return
        End If
        Dim reason = _reasonBox.Text
        Dim result As OperationResult = Nothing
        Try
            Await RunBusyAsync(Function()
                                   Return Task.Run(Sub()
                                                       result = _admin.CloseCompany(_companyId, reason)
                                                   End Sub)
                               End Function)
        Catch
            ShowError("The company could not be closed. Check the database connection and try again.")
            Return
        End Try
        If result.Succeeded Then
            CompanyWasClosed = True
            Close()
        Else
            ShowError(result.Message)
        End If
    End Sub
End Class
