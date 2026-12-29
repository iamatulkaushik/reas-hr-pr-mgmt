<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ShutCompany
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
        contactMobile = New System.Windows.Forms.Label()
        contactPerson = New System.Windows.Forms.Label()
        companyAddress = New System.Windows.Forms.Label()
        DateTimePicker1 = New System.Windows.Forms.DateTimePicker()
        DateTimePicker2 = New System.Windows.Forms.DateTimePicker()
        startDate = New System.Windows.Forms.Label()
        Label3 = New System.Windows.Forms.Label()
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
        Panel1.Size = New System.Drawing.Size(489, 84)
        Panel1.TabIndex = 2
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New System.Drawing.Font("Ubuntu", 10F)
        Label2.Location = New System.Drawing.Point(30, 48)
        Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Label2.Name = "Label2"
        Label2.Size = New System.Drawing.Size(298, 21)
        Label2.TabIndex = 2
        Label2.Text = "Revolution HRMS - {Company_name}"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New System.Drawing.Font("Ubuntu", 17F)
        Label1.Location = New System.Drawing.Point(30, 8)
        Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Label1.Name = "Label1"
        Label1.Size = New System.Drawing.Size(206, 34)
        Label1.TabIndex = 1
        Label1.Text = "Shut Company"
        ' 
        ' contactMobile
        ' 
        contactMobile.AutoSize = True
        contactMobile.Font = New System.Drawing.Font("Ubuntu", 10F)
        contactMobile.Location = New System.Drawing.Point(30, 286)
        contactMobile.Name = "contactMobile"
        contactMobile.Size = New System.Drawing.Size(123, 21)
        contactMobile.TabIndex = 15
        contactMobile.Text = "contactMobile"
        ' 
        ' contactPerson
        ' 
        contactPerson.AutoSize = True
        contactPerson.Font = New System.Drawing.Font("Ubuntu", 10F)
        contactPerson.Location = New System.Drawing.Point(30, 231)
        contactPerson.Name = "contactPerson"
        contactPerson.Size = New System.Drawing.Size(125, 21)
        contactPerson.TabIndex = 14
        contactPerson.Text = "contactPerson"
        ' 
        ' companyAddress
        ' 
        companyAddress.AutoSize = True
        companyAddress.Font = New System.Drawing.Font("Ubuntu", 10F)
        companyAddress.Location = New System.Drawing.Point(30, 176)
        companyAddress.Name = "companyAddress"
        companyAddress.Size = New System.Drawing.Size(146, 21)
        companyAddress.TabIndex = 13
        companyAddress.Text = "companyAddress"
        ' 
        ' DateTimePicker1
        ' 
        DateTimePicker1.CustomFormat = "dd-MM-yyyy"
        DateTimePicker1.Enabled = False
        DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        DateTimePicker1.Location = New System.Drawing.Point(250, 116)
        DateTimePicker1.Name = "DateTimePicker1"
        DateTimePicker1.Size = New System.Drawing.Size(169, 27)
        DateTimePicker1.TabIndex = 16
        ' 
        ' DateTimePicker2
        ' 
        DateTimePicker2.CustomFormat = "dd-MM-yyyy"
        DateTimePicker2.Enabled = False
        DateTimePicker2.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        DateTimePicker2.Location = New System.Drawing.Point(250, 334)
        DateTimePicker2.Name = "DateTimePicker2"
        DateTimePicker2.Size = New System.Drawing.Size(169, 27)
        DateTimePicker2.TabIndex = 17
        ' 
        ' startDate
        ' 
        startDate.AutoSize = True
        startDate.Font = New System.Drawing.Font("Ubuntu", 10F)
        startDate.Location = New System.Drawing.Point(30, 121)
        startDate.Name = "startDate"
        startDate.Size = New System.Drawing.Size(86, 21)
        startDate.TabIndex = 12
        startDate.Text = "startDate"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New System.Drawing.Font("Ubuntu", 10F)
        Label3.Location = New System.Drawing.Point(30, 338)
        Label3.Name = "Label3"
        Label3.Size = New System.Drawing.Size(84, 21)
        Label3.TabIndex = 18
        Label3.Text = "ShutDate"
        ' 
        ' submitbtn
        ' 
        submitbtn.Location = New System.Drawing.Point(325, 423)
        submitbtn.Name = "submitbtn"
        submitbtn.Padding = New System.Windows.Forms.Padding(2)
        submitbtn.Size = New System.Drawing.Size(94, 40)
        submitbtn.TabIndex = 28
        submitbtn.Text = "Submit"
        submitbtn.UseVisualStyleBackColor = True
        ' 
        ' cancelbtn
        ' 
        cancelbtn.Location = New System.Drawing.Point(225, 423)
        cancelbtn.Name = "cancelbtn"
        cancelbtn.Padding = New System.Windows.Forms.Padding(2)
        cancelbtn.Size = New System.Drawing.Size(94, 40)
        cancelbtn.TabIndex = 29
        cancelbtn.Text = "C&ancel"
        cancelbtn.UseVisualStyleBackColor = True
        ' 
        ' ShutCompany
        ' 
        AcceptButton = submitbtn
        AutoScaleDimensions = New System.Drawing.SizeF(10F, 21F)
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        CancelButton = cancelbtn
        ClientSize = New System.Drawing.Size(489, 499)
        Controls.Add(submitbtn)
        Controls.Add(cancelbtn)
        Controls.Add(Label3)
        Controls.Add(DateTimePicker2)
        Controls.Add(DateTimePicker1)
        Controls.Add(contactMobile)
        Controls.Add(contactPerson)
        Controls.Add(companyAddress)
        Controls.Add(startDate)
        Controls.Add(Panel1)
        Font = New System.Drawing.Font("Ubuntu", 10F)
        Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Name = "ShutCompany"
        Text = "ShutCompany"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents contactMobile As System.Windows.Forms.Label
    Friend WithEvents contactPerson As System.Windows.Forms.Label
    Friend WithEvents companyAddress As System.Windows.Forms.Label
    Friend WithEvents DateTimePicker1 As System.Windows.Forms.DateTimePicker
    Friend WithEvents DateTimePicker2 As System.Windows.Forms.DateTimePicker
    Friend WithEvents startDate As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents submitbtn As System.Windows.Forms.Button
    Friend WithEvents cancelbtn As System.Windows.Forms.Button
End Class
