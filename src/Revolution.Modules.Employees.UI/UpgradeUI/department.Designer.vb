<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class department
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
        Label4 = New System.Windows.Forms.Label()
        Label3 = New System.Windows.Forms.Label()
        Label5 = New System.Windows.Forms.Label()
        ComboBox1 = New System.Windows.Forms.ComboBox()
        Label6 = New System.Windows.Forms.Label()
        TextBox1 = New System.Windows.Forms.TextBox()
        savebtn = New System.Windows.Forms.Button()
        cancelbtn = New System.Windows.Forms.Button()
        DataGridView1 = New System.Windows.Forms.DataGridView()
        CheckBox1 = New System.Windows.Forms.CheckBox()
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
        Panel1.Size = New System.Drawing.Size(531, 84)
        Panel1.TabIndex = 3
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
        Label1.Location = New System.Drawing.Point(30, 10)
        Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Label1.Name = "Label1"
        Label1.Size = New System.Drawing.Size(237, 34)
        Label1.TabIndex = 1
        Label1.Text = "Add Department"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Label4.Location = New System.Drawing.Point(24, 128)
        Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Label4.Name = "Label4"
        Label4.Padding = New System.Windows.Forms.Padding(8)
        Label4.Size = New System.Drawing.Size(151, 38)
        Label4.TabIndex = 8
        Label4.Text = "Selected Company"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New System.Drawing.Point(24, 97)
        Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Label3.Name = "Label3"
        Label3.Size = New System.Drawing.Size(133, 20)
        Label3.TabIndex = 7
        Label3.Text = "Selected Company"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New System.Drawing.Point(24, 189)
        Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Label5.Name = "Label5"
        Label5.Size = New System.Drawing.Size(54, 20)
        Label5.TabIndex = 9
        Label5.Text = "Branch"
        ' 
        ' ComboBox1
        ' 
        ComboBox1.FormattingEnabled = True
        ComboBox1.Location = New System.Drawing.Point(85, 186)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New System.Drawing.Size(415, 28)
        ComboBox1.TabIndex = 10
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New System.Drawing.Point(24, 242)
        Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Label6.Name = "Label6"
        Label6.Size = New System.Drawing.Size(89, 20)
        Label6.TabIndex = 11
        Label6.Text = "Department"
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New System.Drawing.Point(120, 239)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New System.Drawing.Size(380, 27)
        TextBox1.TabIndex = 12
        ' 
        ' savebtn
        ' 
        savebtn.Location = New System.Drawing.Point(396, 289)
        savebtn.Name = "savebtn"
        savebtn.Padding = New System.Windows.Forms.Padding(2)
        savebtn.Size = New System.Drawing.Size(104, 40)
        savebtn.TabIndex = 30
        savebtn.Text = "Sa&ve"
        savebtn.UseVisualStyleBackColor = True
        ' 
        ' cancelbtn
        ' 
        cancelbtn.Location = New System.Drawing.Point(281, 289)
        cancelbtn.Name = "cancelbtn"
        cancelbtn.Padding = New System.Windows.Forms.Padding(2)
        cancelbtn.Size = New System.Drawing.Size(104, 40)
        cancelbtn.TabIndex = 31
        cancelbtn.Text = "C&ancel"
        cancelbtn.UseVisualStyleBackColor = True
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Dock = System.Windows.Forms.DockStyle.Bottom
        DataGridView1.Location = New System.Drawing.Point(0, 352)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New System.Drawing.Size(531, 380)
        DataGridView1.TabIndex = 32
        ' 
        ' CheckBox1
        ' 
        CheckBox1.AutoSize = True
        CheckBox1.Location = New System.Drawing.Point(30, 289)
        CheckBox1.Name = "CheckBox1"
        CheckBox1.Size = New System.Drawing.Size(102, 24)
        CheckBox1.TabIndex = 33
        CheckBox1.Text = "Hazardous"
        CheckBox1.UseVisualStyleBackColor = True
        ' 
        ' department
        ' 
        AcceptButton = savebtn
        AutoScaleDimensions = New System.Drawing.SizeF(8F, 20F)
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        CancelButton = cancelbtn
        ClientSize = New System.Drawing.Size(531, 732)
        Controls.Add(CheckBox1)
        Controls.Add(DataGridView1)
        Controls.Add(savebtn)
        Controls.Add(cancelbtn)
        Controls.Add(TextBox1)
        Controls.Add(Label6)
        Controls.Add(ComboBox1)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Panel1)
        Name = "department"
        Text = "Add Department"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents ComboBox1 As System.Windows.Forms.ComboBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents TextBox1 As System.Windows.Forms.TextBox
    Friend WithEvents savebtn As System.Windows.Forms.Button
    Friend WithEvents cancelbtn As System.Windows.Forms.Button
    Friend WithEvents DataGridView1 As System.Windows.Forms.DataGridView
    Friend WithEvents CheckBox1 As System.Windows.Forms.CheckBox
End Class
