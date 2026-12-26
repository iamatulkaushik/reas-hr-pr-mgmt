<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class LoginForm1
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
        txtboxusername = New System.Windows.Forms.TextBox()
        txtboxpassword = New System.Windows.Forms.TextBox()
        submitbtn = New System.Windows.Forms.Button()
        cancelbtn = New System.Windows.Forms.Button()
        Message = New System.Windows.Forms.Label()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Drawing.Color.FromArgb(CByte(245), CByte(247), CByte(250))
        Panel1.Controls.Add(Label2)
        Panel1.Controls.Add(Label1)
        Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Panel1.Location = New System.Drawing.Point(0, 0)
        Panel1.Margin = New System.Windows.Forms.Padding(0)
        Panel1.Name = "Panel1"
        Panel1.Size = New System.Drawing.Size(432, 80)
        Panel1.TabIndex = 0
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New System.Drawing.Font("Ubuntu", 10F)
        Label2.Location = New System.Drawing.Point(24, 46)
        Label2.Name = "Label2"
        Label2.Size = New System.Drawing.Size(145, 21)
        Label2.TabIndex = 2
        Label2.Text = "Revolution HRMS"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New System.Drawing.Font("Ubuntu", 17F)
        Label1.Location = New System.Drawing.Point(24, 8)
        Label1.Name = "Label1"
        Label1.Size = New System.Drawing.Size(104, 34)
        Label1.TabIndex = 1
        Label1.Text = "Sign In"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New System.Drawing.Font("Ubuntu", 10F)
        Label3.Location = New System.Drawing.Point(24, 118)
        Label3.Name = "Label3"
        Label3.Size = New System.Drawing.Size(91, 21)
        Label3.TabIndex = 1
        Label3.Text = "Username"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New System.Drawing.Font("Ubuntu", 10F)
        Label4.Location = New System.Drawing.Point(24, 206)
        Label4.Name = "Label4"
        Label4.Size = New System.Drawing.Size(85, 21)
        Label4.TabIndex = 2
        Label4.Text = "Password"
        ' 
        ' txtboxusername
        ' 
        txtboxusername.Font = New System.Drawing.Font("Ubuntu", 12F)
        txtboxusername.Location = New System.Drawing.Point(24, 146)
        txtboxusername.Name = "txtboxusername"
        txtboxusername.Size = New System.Drawing.Size(369, 30)
        txtboxusername.TabIndex = 3
        ' 
        ' txtboxpassword
        ' 
        txtboxpassword.Font = New System.Drawing.Font("Ubuntu", 12F)
        txtboxpassword.Location = New System.Drawing.Point(24, 234)
        txtboxpassword.Name = "txtboxpassword"
        txtboxpassword.PasswordChar = "*"c
        txtboxpassword.Size = New System.Drawing.Size(369, 30)
        txtboxpassword.TabIndex = 4
        ' 
        ' submitbtn
        ' 
        submitbtn.Location = New System.Drawing.Point(326, 358)
        submitbtn.Name = "submitbtn"
        submitbtn.Padding = New System.Windows.Forms.Padding(2)
        submitbtn.Size = New System.Drawing.Size(94, 40)
        submitbtn.TabIndex = 0
        submitbtn.Text = "Si&gn In"
        submitbtn.UseVisualStyleBackColor = True
        ' 
        ' cancelbtn
        ' 
        cancelbtn.Location = New System.Drawing.Point(226, 358)
        cancelbtn.Name = "cancelbtn"
        cancelbtn.Padding = New System.Windows.Forms.Padding(2)
        cancelbtn.Size = New System.Drawing.Size(94, 40)
        cancelbtn.TabIndex = 1
        cancelbtn.Text = "E&xit"
        cancelbtn.UseVisualStyleBackColor = True
        ' 
        ' Message
        ' 
        Message.AutoSize = True
        Message.Font = New System.Drawing.Font("Ubuntu", 10F)
        Message.Location = New System.Drawing.Point(24, 280)
        Message.Name = "Message"
        Message.Size = New System.Drawing.Size(80, 21)
        Message.TabIndex = 6
        Message.Text = "Message"
        ' 
        ' LoginForm1
        ' 
        AcceptButton = submitbtn
        AutoScaleDimensions = New System.Drawing.SizeF(8F, 20F)
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        CancelButton = cancelbtn
        ClientSize = New System.Drawing.Size(432, 410)
        Controls.Add(submitbtn)
        Controls.Add(cancelbtn)
        Controls.Add(Message)
        Controls.Add(txtboxpassword)
        Controls.Add(txtboxusername)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Panel1)
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        Name = "LoginForm1"
        Text = "Sign In"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtboxusername As System.Windows.Forms.TextBox
    Friend WithEvents txtboxpassword As System.Windows.Forms.TextBox
    Friend WithEvents submitbtn As System.Windows.Forms.Button
    Friend WithEvents cancelbtn As System.Windows.Forms.Button
    Friend WithEvents Message As System.Windows.Forms.Label
End Class
