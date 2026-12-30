<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class IssueLicense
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
        Label8 = New System.Windows.Forms.Label()
        Label9 = New System.Windows.Forms.Label()
        associateUsername = New System.Windows.Forms.TextBox()
        appPlan = New System.Windows.Forms.ComboBox()
        associateUsers = New System.Windows.Forms.NumericUpDown()
        associateCompanies = New System.Windows.Forms.NumericUpDown()
        DateTimePicker1 = New System.Windows.Forms.DateTimePicker()
        DateTimePicker2 = New System.Windows.Forms.DateTimePicker()
        RichTextBox1 = New System.Windows.Forms.RichTextBox()
        submitbtn = New System.Windows.Forms.Button()
        cancelbtn = New System.Windows.Forms.Button()
        SigningKey = New System.Windows.Forms.TextBox()
        Label10 = New System.Windows.Forms.Label()
        Button1 = New System.Windows.Forms.Button()
        TextBox1 = New System.Windows.Forms.TextBox()
        Label11 = New System.Windows.Forms.Label()
        Panel1.SuspendLayout()
        CType(associateUsers, ComponentModel.ISupportInitialize).BeginInit()
        CType(associateCompanies, ComponentModel.ISupportInitialize).BeginInit()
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
        Panel1.Size = New System.Drawing.Size(565, 102)
        Panel1.TabIndex = 6
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New System.Drawing.Font("Ubuntu", 10F)
        Label2.Location = New System.Drawing.Point(21, 62)
        Label2.Margin = New System.Windows.Forms.Padding(10, 0, 10, 0)
        Label2.Name = "Label2"
        Label2.Size = New System.Drawing.Size(145, 21)
        Label2.TabIndex = 2
        Label2.Text = "Revolution HRMS"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New System.Drawing.Font("Ubuntu", 17F)
        Label1.Location = New System.Drawing.Point(21, 19)
        Label1.Margin = New System.Windows.Forms.Padding(10, 0, 10, 0)
        Label1.Name = "Label1"
        Label1.Size = New System.Drawing.Size(181, 34)
        Label1.TabIndex = 1
        Label1.Text = "New Licence"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New System.Drawing.Point(21, 127)
        Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Label3.Name = "Label3"
        Label3.Size = New System.Drawing.Size(91, 21)
        Label3.TabIndex = 7
        Label3.Text = "Username"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New System.Drawing.Point(21, 162)
        Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Label4.Name = "Label4"
        Label4.Size = New System.Drawing.Size(43, 21)
        Label4.TabIndex = 8
        Label4.Text = "Plan"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New System.Drawing.Point(21, 197)
        Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Label5.Name = "Label5"
        Label5.Size = New System.Drawing.Size(108, 21)
        Label5.TabIndex = 9
        Label5.Text = "Active Users"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New System.Drawing.Point(21, 232)
        Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Label6.Name = "Label6"
        Label6.Size = New System.Drawing.Size(97, 21)
        Label6.TabIndex = 10
        Label6.Text = "Companies"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New System.Drawing.Point(21, 267)
        Label7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Label7.Name = "Label7"
        Label7.Size = New System.Drawing.Size(78, 21)
        Label7.TabIndex = 11
        Label7.Text = "First Day"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New System.Drawing.Point(303, 267)
        Label8.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Label8.Name = "Label8"
        Label8.Size = New System.Drawing.Size(77, 21)
        Label8.TabIndex = 12
        Label8.Text = "Last Day"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New System.Drawing.Point(21, 302)
        Label9.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Label9.Name = "Label9"
        Label9.Size = New System.Drawing.Size(53, 21)
        Label9.TabIndex = 13
        Label9.Text = "Note:"
        ' 
        ' associateUsername
        ' 
        associateUsername.Location = New System.Drawing.Point(149, 124)
        associateUsername.Name = "associateUsername"
        associateUsername.Size = New System.Drawing.Size(324, 27)
        associateUsername.TabIndex = 14
        ' 
        ' appPlan
        ' 
        appPlan.FormattingEnabled = True
        appPlan.Location = New System.Drawing.Point(149, 159)
        appPlan.Name = "appPlan"
        appPlan.Size = New System.Drawing.Size(324, 29)
        appPlan.TabIndex = 15
        ' 
        ' associateUsers
        ' 
        associateUsers.Location = New System.Drawing.Point(149, 194)
        associateUsers.Name = "associateUsers"
        associateUsers.Size = New System.Drawing.Size(119, 27)
        associateUsers.TabIndex = 16
        ' 
        ' associateCompanies
        ' 
        associateCompanies.Location = New System.Drawing.Point(149, 230)
        associateCompanies.Name = "associateCompanies"
        associateCompanies.Size = New System.Drawing.Size(119, 27)
        associateCompanies.TabIndex = 17
        ' 
        ' DateTimePicker1
        ' 
        DateTimePicker1.CustomFormat = "dd/MM/yyyy"
        DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        DateTimePicker1.Location = New System.Drawing.Point(149, 267)
        DateTimePicker1.Name = "DateTimePicker1"
        DateTimePicker1.Size = New System.Drawing.Size(147, 27)
        DateTimePicker1.TabIndex = 18
        ' 
        ' DateTimePicker2
        ' 
        DateTimePicker2.CustomFormat = "dd/MM/yyyy"
        DateTimePicker2.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        DateTimePicker2.Location = New System.Drawing.Point(387, 267)
        DateTimePicker2.Name = "DateTimePicker2"
        DateTimePicker2.Size = New System.Drawing.Size(147, 27)
        DateTimePicker2.TabIndex = 19
        ' 
        ' RichTextBox1
        ' 
        RichTextBox1.Location = New System.Drawing.Point(149, 302)
        RichTextBox1.Name = "RichTextBox1"
        RichTextBox1.Size = New System.Drawing.Size(385, 80)
        RichTextBox1.TabIndex = 20
        RichTextBox1.Text = ""
        ' 
        ' submitbtn
        ' 
        submitbtn.Location = New System.Drawing.Point(440, 502)
        submitbtn.Name = "submitbtn"
        submitbtn.Padding = New System.Windows.Forms.Padding(2)
        submitbtn.Size = New System.Drawing.Size(94, 40)
        submitbtn.TabIndex = 21
        submitbtn.Text = "Issue"
        submitbtn.UseVisualStyleBackColor = True
        ' 
        ' cancelbtn
        ' 
        cancelbtn.Location = New System.Drawing.Point(340, 502)
        cancelbtn.Name = "cancelbtn"
        cancelbtn.Padding = New System.Windows.Forms.Padding(2)
        cancelbtn.Size = New System.Drawing.Size(94, 40)
        cancelbtn.TabIndex = 22
        cancelbtn.Text = "Can&cel"
        cancelbtn.UseVisualStyleBackColor = True
        ' 
        ' SigningKey
        ' 
        SigningKey.Location = New System.Drawing.Point(149, 420)
        SigningKey.Name = "SigningKey"
        SigningKey.Size = New System.Drawing.Size(324, 27)
        SigningKey.TabIndex = 23
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New System.Drawing.Point(21, 423)
        Label10.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Label10.Name = "Label10"
        Label10.Size = New System.Drawing.Size(99, 21)
        Label10.TabIndex = 24
        Label10.Text = "Signing Key"
        ' 
        ' Button1
        ' 
        Button1.Location = New System.Drawing.Point(494, 418)
        Button1.Name = "Button1"
        Button1.Size = New System.Drawing.Size(40, 30)
        Button1.TabIndex = 25
        Button1.Text = "..."
        Button1.UseVisualStyleBackColor = True
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New System.Drawing.Point(149, 453)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New System.Drawing.Size(324, 27)
        TextBox1.TabIndex = 26
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Location = New System.Drawing.Point(21, 456)
        Label11.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Label11.Name = "Label11"
        Label11.Size = New System.Drawing.Size(85, 21)
        Label11.TabIndex = 27
        Label11.Text = "Password"
        ' 
        ' IssueLicense
        ' 
        AutoScaleDimensions = New System.Drawing.SizeF(10F, 21F)
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        ClientSize = New System.Drawing.Size(565, 558)
        Controls.Add(Label11)
        Controls.Add(TextBox1)
        Controls.Add(Button1)
        Controls.Add(Label10)
        Controls.Add(SigningKey)
        Controls.Add(submitbtn)
        Controls.Add(cancelbtn)
        Controls.Add(RichTextBox1)
        Controls.Add(DateTimePicker2)
        Controls.Add(DateTimePicker1)
        Controls.Add(associateCompanies)
        Controls.Add(associateUsers)
        Controls.Add(appPlan)
        Controls.Add(associateUsername)
        Controls.Add(Label9)
        Controls.Add(Label8)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Panel1)
        Font = New System.Drawing.Font("Ubuntu", 10F)
        Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Name = "IssueLicense"
        Text = "Issue Licence"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(associateUsers, ComponentModel.ISupportInitialize).EndInit()
        CType(associateCompanies, ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents associateUsername As System.Windows.Forms.TextBox
    Friend WithEvents appPlan As System.Windows.Forms.ComboBox
    Friend WithEvents associateUsers As System.Windows.Forms.NumericUpDown
    Friend WithEvents associateCompanies As System.Windows.Forms.NumericUpDown
    Friend WithEvents DateTimePicker1 As System.Windows.Forms.DateTimePicker
    Friend WithEvents DateTimePicker2 As System.Windows.Forms.DateTimePicker
    Friend WithEvents RichTextBox1 As System.Windows.Forms.RichTextBox
    Friend WithEvents submitbtn As System.Windows.Forms.Button
    Friend WithEvents cancelbtn As System.Windows.Forms.Button
    Friend WithEvents SigningKey As System.Windows.Forms.TextBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents TextBox1 As System.Windows.Forms.TextBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
End Class
