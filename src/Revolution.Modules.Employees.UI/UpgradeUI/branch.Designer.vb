<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class branch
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
        branchName = New System.Windows.Forms.TextBox()
        branchCode = New System.Windows.Forms.TextBox()
        Label6 = New System.Windows.Forms.Label()
        branchAddress = New System.Windows.Forms.TextBox()
        Label7 = New System.Windows.Forms.Label()
        branchEmail = New System.Windows.Forms.TextBox()
        Label8 = New System.Windows.Forms.Label()
        branchContactMobile = New System.Windows.Forms.TextBox()
        Label9 = New System.Windows.Forms.Label()
        branchContact = New System.Windows.Forms.TextBox()
        Label10 = New System.Windows.Forms.Label()
        DataGridView1 = New System.Windows.Forms.DataGridView()
        savebtn = New System.Windows.Forms.Button()
        cancelbtn = New System.Windows.Forms.Button()
        Panel1.SuspendLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Drawing.Color.White
        Panel1.Controls.Add(Label2)
        Panel1.Controls.Add(Label1)
        Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Panel1.Font = New System.Drawing.Font("Ubuntu", 10F)
        Panel1.Location = New System.Drawing.Point(0, 0)
        Panel1.Margin = New System.Windows.Forms.Padding(0)
        Panel1.Name = "Panel1"
        Panel1.Size = New System.Drawing.Size(566, 88)
        Panel1.TabIndex = 4
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New System.Drawing.Font("Ubuntu", 10F)
        Label2.Location = New System.Drawing.Point(38, 50)
        Label2.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Label2.Name = "Label2"
        Label2.Size = New System.Drawing.Size(145, 21)
        Label2.TabIndex = 2
        Label2.Text = "Revolution HRMS"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New System.Drawing.Font("Ubuntu", 17F)
        Label1.Location = New System.Drawing.Point(38, 10)
        Label1.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Label1.Name = "Label1"
        Label1.Size = New System.Drawing.Size(167, 34)
        Label1.TabIndex = 1
        Label1.Text = "Add Branch"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New System.Drawing.Point(38, 109)
        Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Label3.Name = "Label3"
        Label3.Size = New System.Drawing.Size(158, 21)
        Label3.TabIndex = 5
        Label3.Text = "Selected Company"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Label4.Location = New System.Drawing.Point(38, 140)
        Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Label4.Name = "Label4"
        Label4.Padding = New System.Windows.Forms.Padding(8)
        Label4.Size = New System.Drawing.Size(176, 39)
        Label4.TabIndex = 6
        Label4.Text = "Selected Company"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New System.Drawing.Point(38, 200)
        Label5.Name = "Label5"
        Label5.Size = New System.Drawing.Size(116, 21)
        Label5.TabIndex = 7
        Label5.Text = "Branch Name"
        ' 
        ' branchName
        ' 
        branchName.Location = New System.Drawing.Point(38, 224)
        branchName.MaxLength = 550
        branchName.Name = "branchName"
        branchName.Size = New System.Drawing.Size(301, 27)
        branchName.TabIndex = 8
        ' 
        ' branchCode
        ' 
        branchCode.Location = New System.Drawing.Point(363, 224)
        branchCode.MaxLength = 4
        branchCode.Name = "branchCode"
        branchCode.Size = New System.Drawing.Size(162, 27)
        branchCode.TabIndex = 10
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New System.Drawing.Point(363, 200)
        Label6.Name = "Label6"
        Label6.Size = New System.Drawing.Size(52, 21)
        Label6.TabIndex = 9
        Label6.Text = "Code"
        ' 
        ' branchAddress
        ' 
        branchAddress.Location = New System.Drawing.Point(38, 293)
        branchAddress.MaxLength = 4
        branchAddress.Name = "branchAddress"
        branchAddress.Size = New System.Drawing.Size(487, 27)
        branchAddress.TabIndex = 12
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New System.Drawing.Point(38, 269)
        Label7.Name = "Label7"
        Label7.Size = New System.Drawing.Size(74, 21)
        Label7.TabIndex = 11
        Label7.Text = "Address"
        ' 
        ' branchEmail
        ' 
        branchEmail.Location = New System.Drawing.Point(40, 355)
        branchEmail.MaxLength = 4
        branchEmail.Name = "branchEmail"
        branchEmail.Size = New System.Drawing.Size(487, 27)
        branchEmail.TabIndex = 14
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New System.Drawing.Point(40, 331)
        Label8.Name = "Label8"
        Label8.Size = New System.Drawing.Size(51, 21)
        Label8.TabIndex = 13
        Label8.Text = "Email"
        ' 
        ' branchContactMobile
        ' 
        branchContactMobile.Location = New System.Drawing.Point(363, 416)
        branchContactMobile.MaxLength = 4
        branchContactMobile.Name = "branchContactMobile"
        branchContactMobile.Size = New System.Drawing.Size(162, 27)
        branchContactMobile.TabIndex = 18
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New System.Drawing.Point(363, 392)
        Label9.Name = "Label9"
        Label9.Size = New System.Drawing.Size(62, 21)
        Label9.TabIndex = 17
        Label9.Text = "Mobile"
        ' 
        ' branchContact
        ' 
        branchContact.Location = New System.Drawing.Point(38, 416)
        branchContact.MaxLength = 550
        branchContact.Name = "branchContact"
        branchContact.Size = New System.Drawing.Size(301, 27)
        branchContact.TabIndex = 16
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New System.Drawing.Point(38, 392)
        Label10.Name = "Label10"
        Label10.Size = New System.Drawing.Size(124, 21)
        Label10.TabIndex = 15
        Label10.Text = "Contact Name"
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Dock = System.Windows.Forms.DockStyle.Bottom
        DataGridView1.Location = New System.Drawing.Point(0, 530)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New System.Drawing.Size(566, 299)
        DataGridView1.TabIndex = 19
        ' 
        ' savebtn
        ' 
        savebtn.Location = New System.Drawing.Point(421, 463)
        savebtn.Name = "savebtn"
        savebtn.Padding = New System.Windows.Forms.Padding(2)
        savebtn.Size = New System.Drawing.Size(104, 40)
        savebtn.TabIndex = 28
        savebtn.Text = "Sa&ve"
        savebtn.UseVisualStyleBackColor = True
        ' 
        ' cancelbtn
        ' 
        cancelbtn.Location = New System.Drawing.Point(306, 463)
        cancelbtn.Name = "cancelbtn"
        cancelbtn.Padding = New System.Windows.Forms.Padding(2)
        cancelbtn.Size = New System.Drawing.Size(104, 40)
        cancelbtn.TabIndex = 29
        cancelbtn.Text = "C&ancel"
        cancelbtn.UseVisualStyleBackColor = True
        ' 
        ' branch
        ' 
        AcceptButton = savebtn
        AutoScaleDimensions = New System.Drawing.SizeF(10F, 21F)
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        CancelButton = cancelbtn
        ClientSize = New System.Drawing.Size(566, 829)
        Controls.Add(savebtn)
        Controls.Add(cancelbtn)
        Controls.Add(DataGridView1)
        Controls.Add(branchContactMobile)
        Controls.Add(Label9)
        Controls.Add(branchContact)
        Controls.Add(Label10)
        Controls.Add(branchEmail)
        Controls.Add(Label8)
        Controls.Add(branchAddress)
        Controls.Add(Label7)
        Controls.Add(branchCode)
        Controls.Add(Label6)
        Controls.Add(branchName)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Panel1)
        Font = New System.Drawing.Font("Ubuntu", 10F)
        Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Name = "branch"
        Text = "Add Branch"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents branchName As System.Windows.Forms.TextBox
    Friend WithEvents branchCode As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents branchAddress As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents branchEmail As System.Windows.Forms.TextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents branchContactMobile As System.Windows.Forms.TextBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents branchContact As System.Windows.Forms.TextBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents DataGridView1 As System.Windows.Forms.DataGridView
    Friend WithEvents savebtn As System.Windows.Forms.Button
    Friend WithEvents cancelbtn As System.Windows.Forms.Button
End Class
