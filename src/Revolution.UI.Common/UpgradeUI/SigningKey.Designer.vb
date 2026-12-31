<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SigningKey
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
        Label4 = New System.Windows.Forms.Label()
        Label5 = New System.Windows.Forms.Label()
        Label6 = New System.Windows.Forms.Label()
        Label7 = New System.Windows.Forms.Label()
        keyID = New System.Windows.Forms.TextBox()
        keyFilePath = New System.Windows.Forms.TextBox()
        Password = New System.Windows.Forms.TextBox()
        confirmPassword = New System.Windows.Forms.TextBox()
        publicKey = New System.Windows.Forms.TextBox()
        closebtn = New System.Windows.Forms.Button()
        copybtn = New System.Windows.Forms.Button()
        issuebtn = New System.Windows.Forms.Button()
        browsebtn = New System.Windows.Forms.Button()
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
        Panel1.Size = New System.Drawing.Size(542, 102)
        Panel1.TabIndex = 7
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New System.Drawing.Font("Ubuntu", 10F)
        Label2.Location = New System.Drawing.Point(19, 62)
        Label2.Margin = New System.Windows.Forms.Padding(10, 0, 10, 0)
        Label2.Name = "Label2"
        Label2.Size = New System.Drawing.Size(208, 21)
        Label2.TabIndex = 2
        Label2.Text = "Admin - Revolution HRMS"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New System.Drawing.Font("Ubuntu", 17F)
        Label1.Location = New System.Drawing.Point(19, 19)
        Label1.Margin = New System.Windows.Forms.Padding(10, 0, 10, 0)
        Label1.Name = "Label1"
        Label1.Size = New System.Drawing.Size(167, 34)
        Label1.TabIndex = 1
        Label1.Text = "Signing Key"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New System.Drawing.Point(33, 141)
        Label3.Name = "Label3"
        Label3.Size = New System.Drawing.Size(65, 21)
        Label3.TabIndex = 8
        Label3.Text = "Key ID:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New System.Drawing.Point(33, 188)
        Label4.Name = "Label4"
        Label4.Size = New System.Drawing.Size(118, 21)
        Label4.TabIndex = 9
        Label4.Text = "Key File Path :"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New System.Drawing.Point(33, 239)
        Label5.Name = "Label5"
        Label5.Size = New System.Drawing.Size(93, 21)
        Label5.TabIndex = 10
        Label5.Text = "Password :"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New System.Drawing.Point(282, 239)
        Label6.Name = "Label6"
        Label6.Size = New System.Drawing.Size(162, 21)
        Label6.TabIndex = 11
        Label6.Text = "Confirm Password :"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New System.Drawing.Point(33, 323)
        Label7.Name = "Label7"
        Label7.Size = New System.Drawing.Size(98, 21)
        Label7.TabIndex = 12
        Label7.Text = "Public Key :"
        ' 
        ' keyID
        ' 
        keyID.Location = New System.Drawing.Point(167, 138)
        keyID.Name = "keyID"
        keyID.Size = New System.Drawing.Size(345, 27)
        keyID.TabIndex = 13
        ' 
        ' keyFilePath
        ' 
        keyFilePath.Location = New System.Drawing.Point(167, 185)
        keyFilePath.Name = "keyFilePath"
        keyFilePath.Size = New System.Drawing.Size(345, 27)
        keyFilePath.TabIndex = 14
        ' 
        ' Password
        ' 
        Password.Location = New System.Drawing.Point(33, 277)
        Password.Name = "Password"
        Password.Size = New System.Drawing.Size(230, 27)
        Password.TabIndex = 15
        ' 
        ' confirmPassword
        ' 
        confirmPassword.Location = New System.Drawing.Point(282, 277)
        confirmPassword.Name = "confirmPassword"
        confirmPassword.Size = New System.Drawing.Size(230, 27)
        confirmPassword.TabIndex = 16
        ' 
        ' publicKey
        ' 
        publicKey.Location = New System.Drawing.Point(33, 362)
        publicKey.Name = "publicKey"
        publicKey.Size = New System.Drawing.Size(479, 27)
        publicKey.TabIndex = 17
        ' 
        ' closebtn
        ' 
        closebtn.Location = New System.Drawing.Point(418, 426)
        closebtn.Name = "closebtn"
        closebtn.Padding = New System.Windows.Forms.Padding(2)
        closebtn.Size = New System.Drawing.Size(94, 40)
        closebtn.TabIndex = 23
        closebtn.Text = "Clos&e"
        closebtn.UseVisualStyleBackColor = True
        ' 
        ' copybtn
        ' 
        copybtn.Location = New System.Drawing.Point(318, 426)
        copybtn.Name = "copybtn"
        copybtn.Padding = New System.Windows.Forms.Padding(2)
        copybtn.Size = New System.Drawing.Size(94, 40)
        copybtn.TabIndex = 24
        copybtn.Text = "Copy"
        copybtn.UseVisualStyleBackColor = True
        ' 
        ' issuebtn
        ' 
        issuebtn.Location = New System.Drawing.Point(218, 426)
        issuebtn.Name = "issuebtn"
        issuebtn.Padding = New System.Windows.Forms.Padding(2)
        issuebtn.Size = New System.Drawing.Size(94, 40)
        issuebtn.TabIndex = 25
        issuebtn.Text = "I&ssue"
        issuebtn.UseVisualStyleBackColor = True
        ' 
        ' browsebtn
        ' 
        browsebtn.Location = New System.Drawing.Point(118, 426)
        browsebtn.Name = "browsebtn"
        browsebtn.Padding = New System.Windows.Forms.Padding(2)
        browsebtn.Size = New System.Drawing.Size(94, 40)
        browsebtn.TabIndex = 26
        browsebtn.Text = "&Browse"
        browsebtn.UseVisualStyleBackColor = True
        ' 
        ' SigningKey
        ' 
        AutoScaleDimensions = New System.Drawing.SizeF(10F, 21F)
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        ClientSize = New System.Drawing.Size(542, 508)
        Controls.Add(issuebtn)
        Controls.Add(browsebtn)
        Controls.Add(closebtn)
        Controls.Add(copybtn)
        Controls.Add(publicKey)
        Controls.Add(confirmPassword)
        Controls.Add(Password)
        Controls.Add(keyFilePath)
        Controls.Add(keyID)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Panel1)
        Font = New System.Drawing.Font("Ubuntu", 10F)
        Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Name = "SigningKey"
        Text = "SigningKey"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents keyID As System.Windows.Forms.TextBox
    Friend WithEvents keyFilePath As System.Windows.Forms.TextBox
    Friend WithEvents Password As System.Windows.Forms.TextBox
    Friend WithEvents confirmPassword As System.Windows.Forms.TextBox
    Friend WithEvents publicKey As System.Windows.Forms.TextBox
    Friend WithEvents closebtn As System.Windows.Forms.Button
    Friend WithEvents copybtn As System.Windows.Forms.Button
    Friend WithEvents issuebtn As System.Windows.Forms.Button
    Friend WithEvents browsebtn As System.Windows.Forms.Button
End Class
