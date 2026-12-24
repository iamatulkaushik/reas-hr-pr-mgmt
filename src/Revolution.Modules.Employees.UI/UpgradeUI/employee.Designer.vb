<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class employee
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
        subtitle = New System.Windows.Forms.Label()
        formTitle = New System.Windows.Forms.Label()
        Label1 = New System.Windows.Forms.Label()
        employeeName = New System.Windows.Forms.TextBox()
        isActive = New System.Windows.Forms.CheckBox()
        Label2 = New System.Windows.Forms.Label()
        employeeFather = New System.Windows.Forms.TextBox()
        TextBox1 = New System.Windows.Forms.TextBox()
        Label3 = New System.Windows.Forms.Label()
        TabControl1 = New System.Windows.Forms.TabControl()
        employeePersonal = New System.Windows.Forms.TabPage()
        employeeOfficial = New System.Windows.Forms.TabPage()
        Label4 = New System.Windows.Forms.Label()
        birthDate = New System.Windows.Forms.DateTimePicker()
        Label5 = New System.Windows.Forms.Label()
        employeeGender = New System.Windows.Forms.ComboBox()
        employeemaritalstatus = New System.Windows.Forms.ComboBox()
        Label6 = New System.Windows.Forms.Label()
        Label7 = New System.Windows.Forms.Label()
        employeeAddress = New System.Windows.Forms.TextBox()
        employeeState = New System.Windows.Forms.ComboBox()
        employeeDistrict = New System.Windows.Forms.ComboBox()
        employeePIN = New System.Windows.Forms.TextBox()
        employeeKYC = New System.Windows.Forms.TabPage()
        employeeEduExperiance = New System.Windows.Forms.TabPage()
        Label8 = New System.Windows.Forms.Label()
        empCode = New System.Windows.Forms.TextBox()
        Label9 = New System.Windows.Forms.Label()
        DateTimePicker1 = New System.Windows.Forms.DateTimePicker()
        Label10 = New System.Windows.Forms.Label()
        employeeDesignation = New System.Windows.Forms.ComboBox()
        employeeDepartment = New System.Windows.Forms.ComboBox()
        Label11 = New System.Windows.Forms.Label()
        employeeBranch = New System.Windows.Forms.ComboBox()
        Label12 = New System.Windows.Forms.Label()
        Panel1.SuspendLayout()
        TabControl1.SuspendLayout()
        employeePersonal.SuspendLayout()
        employeeOfficial.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Drawing.Color.White
        Panel1.Controls.Add(subtitle)
        Panel1.Controls.Add(formTitle)
        Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Panel1.Font = New System.Drawing.Font("Ubuntu", 10F)
        Panel1.Location = New System.Drawing.Point(0, 0)
        Panel1.Margin = New System.Windows.Forms.Padding(0)
        Panel1.Name = "Panel1"
        Panel1.Size = New System.Drawing.Size(764, 93)
        Panel1.TabIndex = 5
        ' 
        ' subtitle
        ' 
        subtitle.AutoSize = True
        subtitle.Font = New System.Drawing.Font("Ubuntu", 10F)
        subtitle.Location = New System.Drawing.Point(48, 53)
        subtitle.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        subtitle.Name = "subtitle"
        subtitle.Size = New System.Drawing.Size(145, 21)
        subtitle.TabIndex = 2
        subtitle.Text = "Revolution HRMS"
        ' 
        ' formTitle
        ' 
        formTitle.AutoSize = True
        formTitle.Font = New System.Drawing.Font("Ubuntu", 17F)
        formTitle.Location = New System.Drawing.Point(48, 11)
        formTitle.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        formTitle.Name = "formTitle"
        formTitle.Size = New System.Drawing.Size(206, 34)
        formTitle.TabIndex = 1
        formTitle.Text = "Add Employee"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New System.Drawing.Point(48, 116)
        Label1.Name = "Label1"
        Label1.Size = New System.Drawing.Size(56, 21)
        Label1.TabIndex = 6
        Label1.Text = "Name"
        ' 
        ' employeeName
        ' 
        employeeName.Font = New System.Drawing.Font("Ubuntu", 10F)
        employeeName.Location = New System.Drawing.Point(110, 113)
        employeeName.Name = "employeeName"
        employeeName.Size = New System.Drawing.Size(493, 27)
        employeeName.TabIndex = 7
        ' 
        ' isActive
        ' 
        isActive.AutoSize = True
        isActive.Location = New System.Drawing.Point(609, 116)
        isActive.Name = "isActive"
        isActive.Size = New System.Drawing.Size(81, 25)
        isActive.TabIndex = 8
        isActive.Text = "Active"
        isActive.UseVisualStyleBackColor = True
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New System.Drawing.Point(6, 24)
        Label2.Name = "Label2"
        Label2.Size = New System.Drawing.Size(61, 21)
        Label2.TabIndex = 9
        Label2.Text = "Father"
        ' 
        ' employeeFather
        ' 
        employeeFather.Font = New System.Drawing.Font("Ubuntu", 10F)
        employeeFather.Location = New System.Drawing.Point(73, 21)
        employeeFather.Name = "employeeFather"
        employeeFather.Size = New System.Drawing.Size(225, 27)
        employeeFather.TabIndex = 10
        ' 
        ' TextBox1
        ' 
        TextBox1.Font = New System.Drawing.Font("Ubuntu", 10F)
        TextBox1.Location = New System.Drawing.Point(381, 21)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New System.Drawing.Size(221, 27)
        TextBox1.TabIndex = 12
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New System.Drawing.Point(304, 24)
        Label3.Name = "Label3"
        Label3.Size = New System.Drawing.Size(69, 21)
        Label3.TabIndex = 11
        Label3.Text = "Mother"
        ' 
        ' TabControl1
        ' 
        TabControl1.Controls.Add(employeePersonal)
        TabControl1.Controls.Add(employeeOfficial)
        TabControl1.Controls.Add(employeeKYC)
        TabControl1.Controls.Add(employeeEduExperiance)
        TabControl1.Location = New System.Drawing.Point(48, 147)
        TabControl1.Name = "TabControl1"
        TabControl1.SelectedIndex = 0
        TabControl1.Size = New System.Drawing.Size(642, 443)
        TabControl1.TabIndex = 13
        ' 
        ' employeePersonal
        ' 
        employeePersonal.Controls.Add(employeePIN)
        employeePersonal.Controls.Add(employeeDistrict)
        employeePersonal.Controls.Add(employeeState)
        employeePersonal.Controls.Add(employeeAddress)
        employeePersonal.Controls.Add(Label7)
        employeePersonal.Controls.Add(employeemaritalstatus)
        employeePersonal.Controls.Add(Label6)
        employeePersonal.Controls.Add(employeeGender)
        employeePersonal.Controls.Add(Label5)
        employeePersonal.Controls.Add(birthDate)
        employeePersonal.Controls.Add(Label4)
        employeePersonal.Controls.Add(employeeFather)
        employeePersonal.Controls.Add(TextBox1)
        employeePersonal.Controls.Add(Label2)
        employeePersonal.Controls.Add(Label3)
        employeePersonal.Location = New System.Drawing.Point(4, 30)
        employeePersonal.Name = "employeePersonal"
        employeePersonal.Padding = New System.Windows.Forms.Padding(3)
        employeePersonal.Size = New System.Drawing.Size(634, 409)
        employeePersonal.TabIndex = 0
        employeePersonal.Text = "Personal"
        employeePersonal.UseVisualStyleBackColor = True
        ' 
        ' employeeOfficial
        ' 
        employeeOfficial.Controls.Add(employeeBranch)
        employeeOfficial.Controls.Add(Label12)
        employeeOfficial.Controls.Add(employeeDepartment)
        employeeOfficial.Controls.Add(Label11)
        employeeOfficial.Controls.Add(employeeDesignation)
        employeeOfficial.Controls.Add(Label10)
        employeeOfficial.Controls.Add(DateTimePicker1)
        employeeOfficial.Controls.Add(Label9)
        employeeOfficial.Controls.Add(empCode)
        employeeOfficial.Controls.Add(Label8)
        employeeOfficial.Location = New System.Drawing.Point(4, 30)
        employeeOfficial.Name = "employeeOfficial"
        employeeOfficial.Padding = New System.Windows.Forms.Padding(3)
        employeeOfficial.Size = New System.Drawing.Size(634, 409)
        employeeOfficial.TabIndex = 1
        employeeOfficial.Text = "Official"
        employeeOfficial.UseVisualStyleBackColor = True
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New System.Drawing.Point(6, 71)
        Label4.Name = "Label4"
        Label4.Size = New System.Drawing.Size(111, 21)
        Label4.TabIndex = 13
        Label4.Text = "Date of Birth"
        ' 
        ' birthDate
        ' 
        birthDate.CustomFormat = "dd/MM/yyyy"
        birthDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        birthDate.Location = New System.Drawing.Point(123, 71)
        birthDate.Name = "birthDate"
        birthDate.Size = New System.Drawing.Size(175, 27)
        birthDate.TabIndex = 14
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New System.Drawing.Point(6, 118)
        Label5.Name = "Label5"
        Label5.Size = New System.Drawing.Size(68, 21)
        Label5.TabIndex = 15
        Label5.Text = "Gender"
        ' 
        ' employeeGender
        ' 
        employeeGender.FormattingEnabled = True
        employeeGender.Items.AddRange(New Object() {"Male", "Female", "Transgender"})
        employeeGender.Location = New System.Drawing.Point(123, 115)
        employeeGender.Name = "employeeGender"
        employeeGender.Size = New System.Drawing.Size(175, 29)
        employeeGender.TabIndex = 16
        ' 
        ' employeemaritalstatus
        ' 
        employeemaritalstatus.FormattingEnabled = True
        employeemaritalstatus.Items.AddRange(New Object() {"Single", "Married", "Divorced", "Widow", "Saprated"})
        employeemaritalstatus.Location = New System.Drawing.Point(438, 115)
        employeemaritalstatus.Name = "employeemaritalstatus"
        employeemaritalstatus.Size = New System.Drawing.Size(164, 29)
        employeemaritalstatus.TabIndex = 18
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New System.Drawing.Point(314, 118)
        Label6.Name = "Label6"
        Label6.Size = New System.Drawing.Size(118, 21)
        Label6.TabIndex = 17
        Label6.Text = "Marital Status"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New System.Drawing.Point(6, 163)
        Label7.Name = "Label7"
        Label7.Size = New System.Drawing.Size(74, 21)
        Label7.TabIndex = 19
        Label7.Text = "Address"
        ' 
        ' employeeAddress
        ' 
        employeeAddress.Location = New System.Drawing.Point(123, 160)
        employeeAddress.Name = "employeeAddress"
        employeeAddress.Size = New System.Drawing.Size(479, 27)
        employeeAddress.TabIndex = 20
        ' 
        ' employeeState
        ' 
        employeeState.FormattingEnabled = True
        employeeState.Location = New System.Drawing.Point(123, 197)
        employeeState.Name = "employeeState"
        employeeState.Size = New System.Drawing.Size(175, 29)
        employeeState.TabIndex = 21
        ' 
        ' employeeDistrict
        ' 
        employeeDistrict.FormattingEnabled = True
        employeeDistrict.Location = New System.Drawing.Point(304, 197)
        employeeDistrict.Name = "employeeDistrict"
        employeeDistrict.Size = New System.Drawing.Size(175, 29)
        employeeDistrict.TabIndex = 22
        ' 
        ' employeePIN
        ' 
        employeePIN.Location = New System.Drawing.Point(485, 198)
        employeePIN.Name = "employeePIN"
        employeePIN.Size = New System.Drawing.Size(117, 27)
        employeePIN.TabIndex = 23
        ' 
        ' employeeKYC
        ' 
        employeeKYC.Location = New System.Drawing.Point(4, 30)
        employeeKYC.Name = "employeeKYC"
        employeeKYC.Size = New System.Drawing.Size(634, 409)
        employeeKYC.TabIndex = 2
        employeeKYC.Text = "Know Your Employee"
        employeeKYC.UseVisualStyleBackColor = True
        ' 
        ' employeeEduExperiance
        ' 
        employeeEduExperiance.Location = New System.Drawing.Point(4, 30)
        employeeEduExperiance.Name = "employeeEduExperiance"
        employeeEduExperiance.Size = New System.Drawing.Size(634, 409)
        employeeEduExperiance.TabIndex = 3
        employeeEduExperiance.Text = "Education/Experiance"
        employeeEduExperiance.UseVisualStyleBackColor = True
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New System.Drawing.Point(7, 21)
        Label8.Name = "Label8"
        Label8.Size = New System.Drawing.Size(52, 21)
        Label8.TabIndex = 0
        Label8.Text = "Code"
        ' 
        ' empCode
        ' 
        empCode.Location = New System.Drawing.Point(65, 18)
        empCode.MaxLength = 7
        empCode.Name = "empCode"
        empCode.Size = New System.Drawing.Size(125, 27)
        empCode.TabIndex = 1
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New System.Drawing.Point(7, 60)
        Label9.Name = "Label9"
        Label9.Size = New System.Drawing.Size(128, 21)
        Label9.TabIndex = 2
        Label9.Text = "Date of Joining"
        ' 
        ' DateTimePicker1
        ' 
        DateTimePicker1.CustomFormat = "dd/MM/yyyy"
        DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        DateTimePicker1.Location = New System.Drawing.Point(141, 60)
        DateTimePicker1.Name = "DateTimePicker1"
        DateTimePicker1.Size = New System.Drawing.Size(121, 27)
        DateTimePicker1.TabIndex = 3
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New System.Drawing.Point(7, 108)
        Label10.Name = "Label10"
        Label10.Size = New System.Drawing.Size(102, 21)
        Label10.TabIndex = 4
        Label10.Text = "Designation"
        ' 
        ' employeeDesignation
        ' 
        employeeDesignation.FormattingEnabled = True
        employeeDesignation.Location = New System.Drawing.Point(115, 105)
        employeeDesignation.Name = "employeeDesignation"
        employeeDesignation.Size = New System.Drawing.Size(231, 29)
        employeeDesignation.TabIndex = 5
        ' 
        ' employeeDepartment
        ' 
        employeeDepartment.FormattingEnabled = True
        employeeDepartment.Location = New System.Drawing.Point(115, 140)
        employeeDepartment.Name = "employeeDepartment"
        employeeDepartment.Size = New System.Drawing.Size(231, 29)
        employeeDepartment.TabIndex = 7
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Location = New System.Drawing.Point(7, 143)
        Label11.Name = "Label11"
        Label11.Size = New System.Drawing.Size(107, 21)
        Label11.TabIndex = 6
        Label11.Text = "Department"
        ' 
        ' employeeBranch
        ' 
        employeeBranch.FormattingEnabled = True
        employeeBranch.Location = New System.Drawing.Point(115, 175)
        employeeBranch.Name = "employeeBranch"
        employeeBranch.Size = New System.Drawing.Size(231, 29)
        employeeBranch.TabIndex = 9
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Location = New System.Drawing.Point(7, 178)
        Label12.Name = "Label12"
        Label12.Size = New System.Drawing.Size(66, 21)
        Label12.TabIndex = 8
        Label12.Text = "Branch"
        ' 
        ' employee
        ' 
        AutoScaleDimensions = New System.Drawing.SizeF(10F, 21F)
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        ClientSize = New System.Drawing.Size(764, 668)
        Controls.Add(TabControl1)
        Controls.Add(isActive)
        Controls.Add(employeeName)
        Controls.Add(Label1)
        Controls.Add(Panel1)
        Font = New System.Drawing.Font("Ubuntu", 10F)
        Name = "employee"
        Text = "Add Employee"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        TabControl1.ResumeLayout(False)
        employeePersonal.ResumeLayout(False)
        employeePersonal.PerformLayout()
        employeeOfficial.ResumeLayout(False)
        employeeOfficial.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents subtitle As System.Windows.Forms.Label
    Friend WithEvents formTitle As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents employeeName As System.Windows.Forms.TextBox
    Friend WithEvents isActive As System.Windows.Forms.CheckBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents employeeFather As System.Windows.Forms.TextBox
    Friend WithEvents TextBox1 As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents TabControl1 As System.Windows.Forms.TabControl
    Friend WithEvents employeePersonal As System.Windows.Forms.TabPage
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents employeeOfficial As System.Windows.Forms.TabPage
    Friend WithEvents employeeAddress As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents employeemaritalstatus As System.Windows.Forms.ComboBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents employeeGender As System.Windows.Forms.ComboBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents birthDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents employeePIN As System.Windows.Forms.TextBox
    Friend WithEvents employeeDistrict As System.Windows.Forms.ComboBox
    Friend WithEvents employeeState As System.Windows.Forms.ComboBox
    Friend WithEvents employeeKYC As System.Windows.Forms.TabPage
    Friend WithEvents employeeEduExperiance As System.Windows.Forms.TabPage
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents empCode As System.Windows.Forms.TextBox
    Friend WithEvents DateTimePicker1 As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents employeeDesignation As System.Windows.Forms.ComboBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents employeeBranch As System.Windows.Forms.ComboBox
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents employeeDepartment As System.Windows.Forms.ComboBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
End Class
