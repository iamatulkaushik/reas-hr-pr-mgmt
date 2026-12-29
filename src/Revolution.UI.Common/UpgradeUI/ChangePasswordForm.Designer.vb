<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ChangePassword
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Panel1 = New System.Windows.Forms.Panel()
        Label2 = New System.Windows.Forms.Label()
        Label1 = New System.Windows.Forms.Label()
        currentpassword = New System.Windows.Forms.TextBox()
        Label4 = New System.Windows.Forms.Label()
        newpassword = New System.Windows.Forms.TextBox()
        Label3 = New System.Windows.Forms.Label()
        confirmpassword = New System.Windows.Forms.TextBox()
        Label5 = New System.Windows.Forms.Label()
        Message = New System.Windows.Forms.Label()
        savebtn = New System.Windows.Forms.Button()
        cancelbtn = New System.Windows.Forms.Button()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Drawing.Color.White
        Panel1.Controls.Add(Label2)
        Panel1.Controls.Add(Label1)
        Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Panel1.Location = New System.Drawing.Point(0, 0)
        Panel1.Margin = New System.Windows.Forms.Padding(0)
        Panel1.Name = "Panel1"
        Panel1.Size = New System.Drawing.Size(432, 80)
        Panel1.TabIndex = 1
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New System.Drawing.Font("Ubuntu", 10F)
        Label2.Location = New System.Drawing.Point(12, 47)
        Label2.Name = "Label2"
        Label2.Size = New System.Drawing.Size(145, 21)
        Label2.TabIndex = 2
        Label2.Text = "Revolution HRMS"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New System.Drawing.Font("Ubuntu", 15F)
        Label1.Location = New System.Drawing.Point(12, 9)
        Label1.Name = "Label1"
        Label1.Size = New System.Drawing.Size(214, 31)
        Label1.TabIndex = 1
        Label1.Text = "Password Change"
        ' 
        ' currentpassword
        ' 
        currentpassword.Font = New System.Drawing.Font("Ubuntu", 12F)
        currentpassword.Location = New System.Drawing.Point(24, 132)
        currentpassword.Name = "currentpassword"
        currentpassword.PasswordChar = "*"c
        currentpassword.Size = New System.Drawing.Size(369, 30)
        currentpassword.TabIndex = 6
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New System.Drawing.Font("Ubuntu", 10F)
        Label4.Location = New System.Drawing.Point(24, 104)
        Label4.Name = "Label4"
        Label4.Size = New System.Drawing.Size(152, 21)
        Label4.TabIndex = 5
        Label4.Text = "Current Password"
        ' 
        ' newpassword
        ' 
        newpassword.Font = New System.Drawing.Font("Ubuntu", 12F)
        newpassword.Location = New System.Drawing.Point(24, 208)
        newpassword.Name = "newpassword"
        newpassword.PasswordChar = "*"c
        newpassword.Size = New System.Drawing.Size(369, 30)
        newpassword.TabIndex = 8
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New System.Drawing.Font("Ubuntu", 10F)
        Label3.Location = New System.Drawing.Point(24, 180)
        Label3.Name = "Label3"
        Label3.Size = New System.Drawing.Size(124, 21)
        Label3.TabIndex = 7
        Label3.Text = "New Password"
        ' 
        ' confirmpassword
        ' 
        confirmpassword.Font = New System.Drawing.Font("Ubuntu", 12F)
        confirmpassword.Location = New System.Drawing.Point(24, 288)
        confirmpassword.Name = "confirmpassword"
        confirmpassword.PasswordChar = "*"c
        confirmpassword.Size = New System.Drawing.Size(369, 30)
        confirmpassword.TabIndex = 10
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New System.Drawing.Font("Ubuntu", 10F)
        Label5.Location = New System.Drawing.Point(24, 260)
        Label5.Name = "Label5"
        Label5.Size = New System.Drawing.Size(160, 21)
        Label5.TabIndex = 9
        Label5.Text = "Re-Enter Password"
        ' 
        ' Message
        ' 
        Message.AutoSize = True
        Message.Font = New System.Drawing.Font("Ubuntu", 10F)
        Message.Location = New System.Drawing.Point(24, 340)
        Message.Name = "Message"
        Message.Padding = New System.Windows.Forms.Padding(5)
        Message.Size = New System.Drawing.Size(90, 31)
        Message.TabIndex = 11
        Message.Text = "Message"
        ' 
        ' savebtn
        ' 
        savebtn.Location = New System.Drawing.Point(299, 421)
        savebtn.Name = "savebtn"
        savebtn.Padding = New System.Windows.Forms.Padding(2)
        savebtn.Size = New System.Drawing.Size(94, 40)
        savebtn.TabIndex = 12
        savebtn.Text = "Sa&ve"
        savebtn.UseVisualStyleBackColor = True
        ' 
        ' cancelbtn
        ' 
        cancelbtn.Location = New System.Drawing.Point(199, 421)
        cancelbtn.Name = "cancelbtn"
        cancelbtn.Padding = New System.Windows.Forms.Padding(2)
        cancelbtn.Size = New System.Drawing.Size(94, 40)
        cancelbtn.TabIndex = 13
        cancelbtn.Text = "C&ancel"
        cancelbtn.UseVisualStyleBackColor = True
        ' 
        ' ChangePassword
        ' 
        AcceptButton = savebtn
        AutoScaleDimensions = New System.Drawing.SizeF(8F, 20F)
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        CancelButton = cancelbtn
        ClientSize = New System.Drawing.Size(432, 473)
        Controls.Add(savebtn)
        Controls.Add(cancelbtn)
        Controls.Add(Message)
        Controls.Add(confirmpassword)
        Controls.Add(Label5)
        Controls.Add(newpassword)
        Controls.Add(Label3)
        Controls.Add(currentpassword)
        Controls.Add(Label4)
        Controls.Add(Panel1)
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Name = "ChangePassword"
        Text = "Change Password"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents currentpassword As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents newpassword As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents confirmpassword As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Message As System.Windows.Forms.Label
    Friend WithEvents savebtn As System.Windows.Forms.Button
    Friend WithEvents cancelbtn As System.Windows.Forms.Button
End Class
