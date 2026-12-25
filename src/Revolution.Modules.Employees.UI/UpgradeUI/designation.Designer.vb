<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class designation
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
        designationName = New System.Windows.Forms.TextBox()
        isActive = New System.Windows.Forms.CheckBox()
        isDailyWage = New System.Windows.Forms.CheckBox()
        dailyWageBox = New System.Windows.Forms.GroupBox()
        ComboBox1 = New System.Windows.Forms.ComboBox()
        Label9 = New System.Windows.Forms.Label()
        labelMinimumDA = New System.Windows.Forms.Label()
        lblBasicMinimum = New System.Windows.Forms.Label()
        minimumDA = New System.Windows.Forms.NumericUpDown()
        minimumBasic = New System.Windows.Forms.NumericUpDown()
        GroupBox1 = New System.Windows.Forms.GroupBox()
        Label4 = New System.Windows.Forms.Label()
        NumericUpDown3 = New System.Windows.Forms.NumericUpDown()
        Label2 = New System.Windows.Forms.Label()
        Label3 = New System.Windows.Forms.Label()
        NumericUpDown1 = New System.Windows.Forms.NumericUpDown()
        NumericUpDown2 = New System.Windows.Forms.NumericUpDown()
        GroupBox2 = New System.Windows.Forms.GroupBox()
        allowanceaddbtn = New System.Windows.Forms.Button()
        allowancesgrid = New System.Windows.Forms.DataGridView()
        TextBox1 = New System.Windows.Forms.TextBox()
        Label5 = New System.Windows.Forms.Label()
        Label7 = New System.Windows.Forms.Label()
        NumericUpDown6 = New System.Windows.Forms.NumericUpDown()
        GroupBox3 = New System.Windows.Forms.GroupBox()
        deductionaddbtn = New System.Windows.Forms.Button()
        deductiongrid = New System.Windows.Forms.DataGridView()
        TextBox2 = New System.Windows.Forms.TextBox()
        Label6 = New System.Windows.Forms.Label()
        Label8 = New System.Windows.Forms.Label()
        NumericUpDown4 = New System.Windows.Forms.NumericUpDown()
        savebtn = New System.Windows.Forms.Button()
        cancelbtn = New System.Windows.Forms.Button()
        Panel1.SuspendLayout()
        dailyWageBox.SuspendLayout()
        CType(minimumDA, ComponentModel.ISupportInitialize).BeginInit()
        CType(minimumBasic, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox1.SuspendLayout()
        CType(NumericUpDown3, ComponentModel.ISupportInitialize).BeginInit()
        CType(NumericUpDown1, ComponentModel.ISupportInitialize).BeginInit()
        CType(NumericUpDown2, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox2.SuspendLayout()
        CType(allowancesgrid, ComponentModel.ISupportInitialize).BeginInit()
        CType(NumericUpDown6, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox3.SuspendLayout()
        CType(deductiongrid, ComponentModel.ISupportInitialize).BeginInit()
        CType(NumericUpDown4, ComponentModel.ISupportInitialize).BeginInit()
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
        Panel1.Size = New System.Drawing.Size(1124, 88)
        Panel1.TabIndex = 4
        ' 
        ' subtitle
        ' 
        subtitle.AutoSize = True
        subtitle.Font = New System.Drawing.Font("Ubuntu", 10F)
        subtitle.Location = New System.Drawing.Point(38, 50)
        subtitle.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        subtitle.Name = "subtitle"
        subtitle.Size = New System.Drawing.Size(145, 21)
        subtitle.TabIndex = 2
        subtitle.Text = "Revolution HRMS"
        ' 
        ' formTitle
        ' 
        formTitle.AutoSize = True
        formTitle.Font = New System.Drawing.Font("Ubuntu", 17F)
        formTitle.Location = New System.Drawing.Point(38, 10)
        formTitle.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        formTitle.Name = "formTitle"
        formTitle.Size = New System.Drawing.Size(234, 34)
        formTitle.TabIndex = 1
        formTitle.Text = "Add Designation"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New System.Drawing.Point(38, 111)
        Label1.Name = "Label1"
        Label1.Size = New System.Drawing.Size(102, 21)
        Label1.TabIndex = 5
        Label1.Text = "Designation"
        ' 
        ' designationName
        ' 
        designationName.Location = New System.Drawing.Point(38, 135)
        designationName.Name = "designationName"
        designationName.Size = New System.Drawing.Size(314, 27)
        designationName.TabIndex = 6
        ' 
        ' isActive
        ' 
        isActive.AutoSize = True
        isActive.Location = New System.Drawing.Point(358, 137)
        isActive.Name = "isActive"
        isActive.Size = New System.Drawing.Size(81, 25)
        isActive.TabIndex = 7
        isActive.Text = "Active"
        isActive.UseVisualStyleBackColor = True
        ' 
        ' isDailyWage
        ' 
        isDailyWage.AutoSize = True
        isDailyWage.Location = New System.Drawing.Point(445, 137)
        isDailyWage.Name = "isDailyWage"
        isDailyWage.Size = New System.Drawing.Size(117, 25)
        isDailyWage.TabIndex = 8
        isDailyWage.Text = "Daily Wage"
        isDailyWage.UseVisualStyleBackColor = True
        ' 
        ' dailyWageBox
        ' 
        dailyWageBox.Controls.Add(ComboBox1)
        dailyWageBox.Controls.Add(Label9)
        dailyWageBox.Controls.Add(labelMinimumDA)
        dailyWageBox.Controls.Add(lblBasicMinimum)
        dailyWageBox.Controls.Add(minimumDA)
        dailyWageBox.Controls.Add(minimumBasic)
        dailyWageBox.Location = New System.Drawing.Point(38, 186)
        dailyWageBox.Name = "dailyWageBox"
        dailyWageBox.Size = New System.Drawing.Size(524, 111)
        dailyWageBox.TabIndex = 9
        dailyWageBox.TabStop = False
        dailyWageBox.Text = "Daily Wages"
        ' 
        ' ComboBox1
        ' 
        ComboBox1.FormattingEnabled = True
        ComboBox1.Items.AddRange(New Object() {"Unskilled", "Semi-Skilled", "Skilled", "Highly Skilled"})
        ComboBox1.Location = New System.Drawing.Point(139, 66)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New System.Drawing.Size(151, 29)
        ComboBox1.TabIndex = 13
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New System.Drawing.Point(16, 69)
        Label9.Name = "Label9"
        Label9.Size = New System.Drawing.Size(117, 21)
        Label9.TabIndex = 12
        Label9.Text = "Skill Category"
        ' 
        ' labelMinimumDA
        ' 
        labelMinimumDA.AutoSize = True
        labelMinimumDA.Location = New System.Drawing.Point(250, 32)
        labelMinimumDA.Name = "labelMinimumDA"
        labelMinimumDA.Size = New System.Drawing.Size(33, 21)
        labelMinimumDA.TabIndex = 11
        labelMinimumDA.Text = "DA"
        ' 
        ' lblBasicMinimum
        ' 
        lblBasicMinimum.AutoSize = True
        lblBasicMinimum.Location = New System.Drawing.Point(16, 32)
        lblBasicMinimum.Name = "lblBasicMinimum"
        lblBasicMinimum.Size = New System.Drawing.Size(50, 21)
        lblBasicMinimum.TabIndex = 10
        lblBasicMinimum.Text = "Basic"
        ' 
        ' minimumDA
        ' 
        minimumDA.Location = New System.Drawing.Point(340, 30)
        minimumDA.Name = "minimumDA"
        minimumDA.Size = New System.Drawing.Size(120, 27)
        minimumDA.TabIndex = 1
        minimumDA.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        ' 
        ' minimumBasic
        ' 
        minimumBasic.Increment = New Decimal(New Integer() {10, 0, 0, 0})
        minimumBasic.Location = New System.Drawing.Point(105, 30)
        minimumBasic.Maximum = New Decimal(New Integer() {99999, 0, 0, 0})
        minimumBasic.Minimum = New Decimal(New Integer() {15000, 0, 0, 0})
        minimumBasic.Name = "minimumBasic"
        minimumBasic.Size = New System.Drawing.Size(120, 27)
        minimumBasic.TabIndex = 0
        minimumBasic.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        minimumBasic.Value = New Decimal(New Integer() {15000, 0, 0, 0})
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Controls.Add(NumericUpDown3)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(NumericUpDown1)
        GroupBox1.Controls.Add(NumericUpDown2)
        GroupBox1.Location = New System.Drawing.Point(568, 186)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New System.Drawing.Size(524, 111)
        GroupBox1.TabIndex = 12
        GroupBox1.TabStop = False
        GroupBox1.Text = "Monthly Pay"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New System.Drawing.Point(15, 65)
        Label4.Name = "Label4"
        Label4.Size = New System.Drawing.Size(44, 21)
        Label4.TabIndex = 13
        Label4.Text = "HRA"
        ' 
        ' NumericUpDown3
        ' 
        NumericUpDown3.Location = New System.Drawing.Point(105, 63)
        NumericUpDown3.Name = "NumericUpDown3"
        NumericUpDown3.Size = New System.Drawing.Size(120, 27)
        NumericUpDown3.TabIndex = 12
        NumericUpDown3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New System.Drawing.Point(250, 32)
        Label2.Name = "Label2"
        Label2.Size = New System.Drawing.Size(33, 21)
        Label2.TabIndex = 11
        Label2.Text = "DA"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New System.Drawing.Point(16, 32)
        Label3.Name = "Label3"
        Label3.Size = New System.Drawing.Size(50, 21)
        Label3.TabIndex = 10
        Label3.Text = "Basic"
        ' 
        ' NumericUpDown1
        ' 
        NumericUpDown1.Location = New System.Drawing.Point(340, 30)
        NumericUpDown1.Name = "NumericUpDown1"
        NumericUpDown1.Size = New System.Drawing.Size(120, 27)
        NumericUpDown1.TabIndex = 1
        NumericUpDown1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        ' 
        ' NumericUpDown2
        ' 
        NumericUpDown2.Increment = New Decimal(New Integer() {10, 0, 0, 0})
        NumericUpDown2.Location = New System.Drawing.Point(105, 30)
        NumericUpDown2.Maximum = New Decimal(New Integer() {15000, 0, 0, 0})
        NumericUpDown2.Name = "NumericUpDown2"
        NumericUpDown2.Size = New System.Drawing.Size(120, 27)
        NumericUpDown2.TabIndex = 0
        NumericUpDown2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        NumericUpDown2.Value = New Decimal(New Integer() {15000, 0, 0, 0})
        ' 
        ' GroupBox2
        ' 
        GroupBox2.BackColor = Drawing.SystemColors.Control
        GroupBox2.Controls.Add(allowanceaddbtn)
        GroupBox2.Controls.Add(allowancesgrid)
        GroupBox2.Controls.Add(TextBox1)
        GroupBox2.Controls.Add(Label5)
        GroupBox2.Controls.Add(Label7)
        GroupBox2.Controls.Add(NumericUpDown6)
        GroupBox2.ForeColor = Drawing.Color.Black
        GroupBox2.Location = New System.Drawing.Point(38, 311)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New System.Drawing.Size(524, 223)
        GroupBox2.TabIndex = 14
        GroupBox2.TabStop = False
        GroupBox2.Text = "Allowances"
        ' 
        ' allowanceaddbtn
        ' 
        allowanceaddbtn.Font = New System.Drawing.Font("Infinitude", 18F)
        allowanceaddbtn.Location = New System.Drawing.Point(456, 27)
        allowanceaddbtn.Name = "allowanceaddbtn"
        allowanceaddbtn.Size = New System.Drawing.Size(62, 36)
        allowanceaddbtn.TabIndex = 14
        allowanceaddbtn.Text = "Ƙ"
        allowanceaddbtn.UseVisualStyleBackColor = True
        ' 
        ' allowancesgrid
        ' 
        allowancesgrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        allowancesgrid.Dock = System.Windows.Forms.DockStyle.Bottom
        allowancesgrid.Location = New System.Drawing.Point(3, 70)
        allowancesgrid.Name = "allowancesgrid"
        allowancesgrid.RowHeadersWidth = 51
        allowancesgrid.Size = New System.Drawing.Size(518, 150)
        allowancesgrid.TabIndex = 13
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New System.Drawing.Point(95, 37)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New System.Drawing.Size(120, 27)
        TextBox1.TabIndex = 12
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New System.Drawing.Point(6, 35)
        Label5.Name = "Label5"
        Label5.Size = New System.Drawing.Size(48, 21)
        Label5.TabIndex = 11
        Label5.Text = "Type"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New System.Drawing.Point(241, 37)
        Label7.Name = "Label7"
        Label7.Size = New System.Drawing.Size(73, 21)
        Label7.TabIndex = 10
        Label7.Text = "Amount"
        ' 
        ' NumericUpDown6
        ' 
        NumericUpDown6.Increment = New Decimal(New Integer() {10, 0, 0, 0})
        NumericUpDown6.Location = New System.Drawing.Point(330, 35)
        NumericUpDown6.Maximum = New Decimal(New Integer() {99999, 0, 0, 0})
        NumericUpDown6.Name = "NumericUpDown6"
        NumericUpDown6.Size = New System.Drawing.Size(120, 27)
        NumericUpDown6.TabIndex = 0
        NumericUpDown6.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        ' 
        ' GroupBox3
        ' 
        GroupBox3.BackColor = Drawing.SystemColors.Control
        GroupBox3.Controls.Add(deductionaddbtn)
        GroupBox3.Controls.Add(deductiongrid)
        GroupBox3.Controls.Add(TextBox2)
        GroupBox3.Controls.Add(Label6)
        GroupBox3.Controls.Add(Label8)
        GroupBox3.Controls.Add(NumericUpDown4)
        GroupBox3.ForeColor = Drawing.Color.Black
        GroupBox3.Location = New System.Drawing.Point(568, 311)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Size = New System.Drawing.Size(524, 223)
        GroupBox3.TabIndex = 15
        GroupBox3.TabStop = False
        GroupBox3.Text = "Deductions"
        ' 
        ' deductionaddbtn
        ' 
        deductionaddbtn.Font = New System.Drawing.Font("Infinitude", 18F)
        deductionaddbtn.Location = New System.Drawing.Point(456, 28)
        deductionaddbtn.Name = "deductionaddbtn"
        deductionaddbtn.Size = New System.Drawing.Size(62, 36)
        deductionaddbtn.TabIndex = 15
        deductionaddbtn.Text = "Ƙ"
        deductionaddbtn.UseVisualStyleBackColor = True
        ' 
        ' deductiongrid
        ' 
        deductiongrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        deductiongrid.Dock = System.Windows.Forms.DockStyle.Bottom
        deductiongrid.Location = New System.Drawing.Point(3, 70)
        deductiongrid.Name = "deductiongrid"
        deductiongrid.RowHeadersWidth = 51
        deductiongrid.Size = New System.Drawing.Size(518, 150)
        deductiongrid.TabIndex = 13
        ' 
        ' TextBox2
        ' 
        TextBox2.Location = New System.Drawing.Point(95, 37)
        TextBox2.Name = "TextBox2"
        TextBox2.Size = New System.Drawing.Size(120, 27)
        TextBox2.TabIndex = 12
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New System.Drawing.Point(6, 35)
        Label6.Name = "Label6"
        Label6.Size = New System.Drawing.Size(48, 21)
        Label6.TabIndex = 11
        Label6.Text = "Type"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New System.Drawing.Point(241, 37)
        Label8.Name = "Label8"
        Label8.Size = New System.Drawing.Size(73, 21)
        Label8.TabIndex = 10
        Label8.Text = "Amount"
        ' 
        ' NumericUpDown4
        ' 
        NumericUpDown4.Increment = New Decimal(New Integer() {10, 0, 0, 0})
        NumericUpDown4.Location = New System.Drawing.Point(330, 35)
        NumericUpDown4.Maximum = New Decimal(New Integer() {99999, 0, 0, 0})
        NumericUpDown4.Name = "NumericUpDown4"
        NumericUpDown4.Size = New System.Drawing.Size(120, 27)
        NumericUpDown4.TabIndex = 0
        NumericUpDown4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        ' 
        ' savebtn
        ' 
        savebtn.Location = New System.Drawing.Point(985, 540)
        savebtn.Name = "savebtn"
        savebtn.Padding = New System.Windows.Forms.Padding(2)
        savebtn.Size = New System.Drawing.Size(104, 40)
        savebtn.TabIndex = 32
        savebtn.Text = "Sa&ve"
        savebtn.UseVisualStyleBackColor = True
        ' 
        ' cancelbtn
        ' 
        cancelbtn.Location = New System.Drawing.Point(870, 540)
        cancelbtn.Name = "cancelbtn"
        cancelbtn.Padding = New System.Windows.Forms.Padding(2)
        cancelbtn.Size = New System.Drawing.Size(104, 40)
        cancelbtn.TabIndex = 33
        cancelbtn.Text = "C&ancel"
        cancelbtn.UseVisualStyleBackColor = True
        ' 
        ' designation
        ' 
        AcceptButton = savebtn
        AutoScaleDimensions = New System.Drawing.SizeF(10F, 21F)
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        CancelButton = cancelbtn
        ClientSize = New System.Drawing.Size(1124, 593)
        Controls.Add(savebtn)
        Controls.Add(cancelbtn)
        Controls.Add(GroupBox3)
        Controls.Add(GroupBox2)
        Controls.Add(GroupBox1)
        Controls.Add(dailyWageBox)
        Controls.Add(isDailyWage)
        Controls.Add(isActive)
        Controls.Add(designationName)
        Controls.Add(Label1)
        Controls.Add(Panel1)
        Font = New System.Drawing.Font("Ubuntu", 10F)
        Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Name = "designation"
        Text = "Add Designation"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        dailyWageBox.ResumeLayout(False)
        dailyWageBox.PerformLayout()
        CType(minimumDA, ComponentModel.ISupportInitialize).EndInit()
        CType(minimumBasic, ComponentModel.ISupportInitialize).EndInit()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        CType(NumericUpDown3, ComponentModel.ISupportInitialize).EndInit()
        CType(NumericUpDown1, ComponentModel.ISupportInitialize).EndInit()
        CType(NumericUpDown2, ComponentModel.ISupportInitialize).EndInit()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        CType(allowancesgrid, ComponentModel.ISupportInitialize).EndInit()
        CType(NumericUpDown6, ComponentModel.ISupportInitialize).EndInit()
        GroupBox3.ResumeLayout(False)
        GroupBox3.PerformLayout()
        CType(deductiongrid, ComponentModel.ISupportInitialize).EndInit()
        CType(NumericUpDown4, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents subtitle As System.Windows.Forms.Label
    Friend WithEvents formTitle As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents designationName As System.Windows.Forms.TextBox
    Friend WithEvents isActive As System.Windows.Forms.CheckBox
    Friend WithEvents isDailyWage As System.Windows.Forms.CheckBox
    Friend WithEvents dailyWageBox As System.Windows.Forms.GroupBox
    Friend WithEvents labelMinimumDA As System.Windows.Forms.Label
    Friend WithEvents lblBasicMinimum As System.Windows.Forms.Label
    Friend WithEvents minimumDA As System.Windows.Forms.NumericUpDown
    Friend WithEvents minimumBasic As System.Windows.Forms.NumericUpDown
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents NumericUpDown3 As System.Windows.Forms.NumericUpDown
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents NumericUpDown1 As System.Windows.Forms.NumericUpDown
    Friend WithEvents NumericUpDown2 As System.Windows.Forms.NumericUpDown
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents NumericUpDown6 As System.Windows.Forms.NumericUpDown
    Friend WithEvents allowancesgrid As System.Windows.Forms.DataGridView
    Friend WithEvents TextBox1 As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents deductiongrid As System.Windows.Forms.DataGridView
    Friend WithEvents TextBox2 As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents NumericUpDown4 As System.Windows.Forms.NumericUpDown
    Friend WithEvents savebtn As System.Windows.Forms.Button
    Friend WithEvents cancelbtn As System.Windows.Forms.Button
    Friend WithEvents allowanceaddbtn As System.Windows.Forms.Button
    Friend WithEvents deductionaddbtn As System.Windows.Forms.Button
    Friend WithEvents ComboBox1 As System.Windows.Forms.ComboBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
End Class
