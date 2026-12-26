Imports System.ComponentModel
Imports System.Windows.Forms

''' <summary>Shared by the Designer dialogs: run a service call off the UI thread and show messages.</summary>
Friend Module DialogTasks
    ''' <summary>Returns Nothing after showing failMessage when the call throws (usually the database connection).</summary>
    Friend Async Function TryRunAsync(Of T As Class)(owner As Form, messageLabel As Label, failMessage As String, work As Func(Of T)) As Task(Of T)
        owner.UseWaitCursor = True
        owner.Enabled = False
        Try
            Return Await Task.Run(work)
        Catch ex As Exception
            Notify(owner, messageLabel, failMessage)
            Return Nothing
        Finally
            owner.Enabled = True
            owner.UseWaitCursor = False
        End Try
    End Function

    ''' <summary>Writes to the form's message label, or a message box when the design has none.</summary>
    Friend Sub Notify(owner As Form, messageLabel As Label, text As String)
        If messageLabel Is Nothing Then
            MessageBox.Show(owner, text, owner.Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            messageLabel.Text = text
        End If
    End Sub
End Module
