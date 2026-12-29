<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class passwordControl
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
        Label3 = New System.Windows.Forms.Label()
        userslist = New System.Windows.Forms.ComboBox()
        Label4 = New System.Windows.Forms.Label()
        tempPassword = New System.Windows.Forms.TextBox()
        confirmTempPassword = New System.Windows.Forms.TextBox()
        Label5 = New System.Windows.Forms.Label()
        btnReset = New System.Windows.Forms.Button()
        Label6 = New System.Windows.Forms.Label()
        btnClose = New System.Windows.Forms.Button()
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
        Panel1.Size = New System.Drawing.Size(486, 92)
        Panel1.TabIndex = 4
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New System.Drawing.Font("Ubuntu", 10F)
        Label2.Location = New System.Drawing.Point(48, 52)
        Label2.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Label2.Name = "Label2"
        Label2.Size = New System.Drawing.Size(145, 21)
        Label2.TabIndex = 2
        Label2.Text = "Revolution HRMS"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New System.Drawing.Font("Ubuntu", 17F)
        Label1.Location = New System.Drawing.Point(48, 13)
        Label1.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Label1.Name = "Label1"
        Label1.Size = New System.Drawing.Size(225, 34)
        Label1.TabIndex = 1
        Label1.Text = "Reset Password"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New System.Drawing.Point(50, 161)
        Label3.Name = "Label3"
        Label3.Size = New System.Drawing.Size(47, 21)
        Label3.TabIndex = 5
        Label3.Text = "User"
        ' 
        ' userslist
        ' 
        userslist.FormattingEnabled = True
        userslist.Location = New System.Drawing.Point(161, 158)
        userslist.Name = "userslist"
        userslist.Size = New System.Drawing.Size(268, 29)
        userslist.TabIndex = 6
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New System.Drawing.Point(50, 217)
        Label4.Name = "Label4"
        Label4.Size = New System.Drawing.Size(124, 21)
        Label4.TabIndex = 7
        Label4.Text = "New Password"
        ' 
        ' tempPassword
        ' 
        tempPassword.Location = New System.Drawing.Point(221, 214)
        tempPassword.Name = "tempPassword"
        tempPassword.PasswordChar = "*"c
        tempPassword.Size = New System.Drawing.Size(208, 27)
        tempPassword.TabIndex = 8
        ' 
        ' confirmTempPassword
        ' 
        confirmTempPassword.Location = New System.Drawing.Point(221, 269)
        confirmTempPassword.Name = "confirmTempPassword"
        confirmTempPassword.PasswordChar = "*"c
        confirmTempPassword.Size = New System.Drawing.Size(208, 27)
        confirmTempPassword.TabIndex = 10
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New System.Drawing.Point(50, 272)
        Label5.Name = "Label5"
        Label5.Size = New System.Drawing.Size(154, 21)
        Label5.TabIndex = 9
        Label5.Text = "Confirm Password"
        ' 
        ' btnReset
        ' 
        btnReset.Location = New System.Drawing.Point(309, 317)
        btnReset.Name = "btnReset"
        btnReset.Size = New System.Drawing.Size(120, 42)
        btnReset.TabIndex = 11
        btnReset.Text = "Reset"
        btnReset.UseVisualStyleBackColor = True
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.ForeColor = Drawing.Color.Red
        Label6.Location = New System.Drawing.Point(50, 110)
        Label6.Name = "Label6"
        Label6.Padding = New System.Windows.Forms.Padding(5)
        Label6.Size = New System.Drawing.Size(134, 31)
        Label6.TabIndex = 12
        Label6.Text = "Error Massage"
        ' 
        ' btnClose
        ' 
        btnClose.Location = New System.Drawing.Point(183, 317)
        btnClose.Name = "btnClose"
        btnClose.Size = New System.Drawing.Size(120, 42)
        btnClose.TabIndex = 13
        btnClose.Text = "Close"
        btnClose.UseVisualStyleBackColor = True
        ' 
        ' passwordControl
        ' 
        AutoScaleDimensions = New System.Drawing.SizeF(10F, 21F)
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        ClientSize = New System.Drawing.Size(486, 382)
        Controls.Add(btnClose)
        Controls.Add(Label6)
        Controls.Add(btnReset)
        Controls.Add(confirmTempPassword)
        Controls.Add(Label5)
        Controls.Add(tempPassword)
        Controls.Add(Label4)
        Controls.Add(userslist)
        Controls.Add(Label3)
        Controls.Add(Panel1)
        Font = New System.Drawing.Font("Ubuntu", 10F)
        Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Name = "passwordControl"
        Text = "Password Reset"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents userslist As System.Windows.Forms.ComboBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents tempPassword As System.Windows.Forms.TextBox
    Friend WithEvents confirmTempPassword As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents btnReset As System.Windows.Forms.Button
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents btnClose As System.Windows.Forms.Button
End Class
