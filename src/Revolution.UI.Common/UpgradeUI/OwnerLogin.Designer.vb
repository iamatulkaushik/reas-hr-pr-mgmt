<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class OwnerLogin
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
        startDate = New System.Windows.Forms.Label()
        selectedCompanyName = New System.Windows.Forms.Label()
        txtboxpassword = New System.Windows.Forms.TextBox()
        txtboxusername = New System.Windows.Forms.TextBox()
        Label4 = New System.Windows.Forms.Label()
        Label3 = New System.Windows.Forms.Label()
        txtboxConfirmPassword = New System.Windows.Forms.TextBox()
        Label5 = New System.Windows.Forms.Label()
        submitbtn = New System.Windows.Forms.Button()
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
        Panel1.Size = New System.Drawing.Size(462, 84)
        Panel1.TabIndex = 2
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New System.Drawing.Font("Ubuntu", 10F)
        Label2.Location = New System.Drawing.Point(30, 48)
        Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Label2.Name = "Label2"
        Label2.Size = New System.Drawing.Size(145, 21)
        Label2.TabIndex = 2
        Label2.Text = "Revolution HRMS"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New System.Drawing.Font("Ubuntu", 17F)
        Label1.Location = New System.Drawing.Point(30, 8)
        Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Label1.Name = "Label1"
        Label1.Size = New System.Drawing.Size(225, 34)
        Label1.TabIndex = 1
        Label1.Text = "Select Company"
        ' 
        ' startDate
        ' 
        startDate.AutoSize = True
        startDate.Font = New System.Drawing.Font("Ubuntu", 10F)
        startDate.Location = New System.Drawing.Point(30, 172)
        startDate.Name = "startDate"
        startDate.Size = New System.Drawing.Size(159, 21)
        startDate.TabIndex = 11
        startDate.Text = "companyStartDate"
        ' 
        ' selectedCompanyName
        ' 
        selectedCompanyName.AutoSize = True
        selectedCompanyName.Font = New System.Drawing.Font("Ubuntu", 10F)
        selectedCompanyName.Location = New System.Drawing.Point(30, 122)
        selectedCompanyName.Name = "selectedCompanyName"
        selectedCompanyName.Size = New System.Drawing.Size(199, 21)
        selectedCompanyName.TabIndex = 10
        selectedCompanyName.Text = "selectedCompanyName"
        ' 
        ' txtboxpassword
        ' 
        txtboxpassword.Font = New System.Drawing.Font("Ubuntu", 12F)
        txtboxpassword.Location = New System.Drawing.Point(30, 340)
        txtboxpassword.Name = "txtboxpassword"
        txtboxpassword.PasswordChar = "*"c
        txtboxpassword.Size = New System.Drawing.Size(369, 30)
        txtboxpassword.TabIndex = 15
        ' 
        ' txtboxusername
        ' 
        txtboxusername.Font = New System.Drawing.Font("Ubuntu", 12F)
        txtboxusername.Location = New System.Drawing.Point(30, 252)
        txtboxusername.Name = "txtboxusername"
        txtboxusername.Size = New System.Drawing.Size(369, 30)
        txtboxusername.TabIndex = 14
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New System.Drawing.Font("Ubuntu", 10F)
        Label4.Location = New System.Drawing.Point(30, 312)
        Label4.Name = "Label4"
        Label4.Size = New System.Drawing.Size(173, 21)
        Label4.TabIndex = 13
        Label4.Text = "temporary password"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New System.Drawing.Font("Ubuntu", 10F)
        Label3.Location = New System.Drawing.Point(30, 224)
        Label3.Name = "Label3"
        Label3.Size = New System.Drawing.Size(91, 21)
        Label3.TabIndex = 12
        Label3.Text = "Username"
        ' 
        ' txtboxConfirmPassword
        ' 
        txtboxConfirmPassword.Font = New System.Drawing.Font("Ubuntu", 12F)
        txtboxConfirmPassword.Location = New System.Drawing.Point(30, 434)
        txtboxConfirmPassword.Name = "txtboxConfirmPassword"
        txtboxConfirmPassword.PasswordChar = "*"c
        txtboxConfirmPassword.Size = New System.Drawing.Size(369, 30)
        txtboxConfirmPassword.TabIndex = 17
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New System.Drawing.Font("Ubuntu", 10F)
        Label5.Location = New System.Drawing.Point(30, 406)
        Label5.Name = "Label5"
        Label5.Size = New System.Drawing.Size(197, 21)
        Label5.TabIndex = 16
        Label5.Text = "confirm temp password"
        ' 
        ' submitbtn
        ' 
        submitbtn.Location = New System.Drawing.Point(305, 510)
        submitbtn.Name = "submitbtn"
        submitbtn.Padding = New System.Windows.Forms.Padding(2)
        submitbtn.Size = New System.Drawing.Size(94, 40)
        submitbtn.TabIndex = 18
        submitbtn.Text = "&Create"
        submitbtn.UseVisualStyleBackColor = True
        ' 
        ' cancelbtn
        ' 
        cancelbtn.Location = New System.Drawing.Point(205, 510)
        cancelbtn.Name = "cancelbtn"
        cancelbtn.Padding = New System.Windows.Forms.Padding(2)
        cancelbtn.Size = New System.Drawing.Size(94, 40)
        cancelbtn.TabIndex = 19
        cancelbtn.Text = "E&xit"
        cancelbtn.UseVisualStyleBackColor = True
        ' 
        ' OwnerLogin
        ' 
        AcceptButton = submitbtn
        AutoScaleDimensions = New System.Drawing.SizeF(10F, 21F)
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        CancelButton = cancelbtn
        ClientSize = New System.Drawing.Size(462, 593)
        Controls.Add(submitbtn)
        Controls.Add(cancelbtn)
        Controls.Add(txtboxConfirmPassword)
        Controls.Add(Label5)
        Controls.Add(txtboxpassword)
        Controls.Add(txtboxusername)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(startDate)
        Controls.Add(selectedCompanyName)
        Controls.Add(Panel1)
        Font = New System.Drawing.Font("Ubuntu", 10F)
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        MaximizeBox = False
        MinimizeBox = False
        Name = "OwnerLogin"
        Text = "Owner Login"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents startDate As System.Windows.Forms.Label
    Friend WithEvents selectedCompanyName As System.Windows.Forms.Label
    Friend WithEvents txtboxpassword As System.Windows.Forms.TextBox
    Friend WithEvents txtboxusername As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtboxConfirmPassword As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents submitbtn As System.Windows.Forms.Button
    Friend WithEvents cancelbtn As System.Windows.Forms.Button
End Class
