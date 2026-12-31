<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DailyAttendance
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
        Panel2 = New System.Windows.Forms.Panel()
        dailyDate = New System.Windows.Forms.DateTimePicker()
        Label3 = New System.Windows.Forms.Label()
        DataGridView1 = New System.Windows.Forms.DataGridView()
        loadbtn = New System.Windows.Forms.Button()
        submitbtn = New System.Windows.Forms.Button()
        cancelbtn = New System.Windows.Forms.Button()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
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
        Panel1.Size = New System.Drawing.Size(1157, 102)
        Panel1.TabIndex = 8
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New System.Drawing.Font("Ubuntu", 10F)
        Label2.Location = New System.Drawing.Point(19, 62)
        Label2.Margin = New System.Windows.Forms.Padding(10, 0, 10, 0)
        Label2.Name = "Label2"
        Label2.Size = New System.Drawing.Size(296, 21)
        Label2.TabIndex = 2
        Label2.Text = "Revolution HRMS - {Company Name}"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New System.Drawing.Font("Ubuntu", 17F)
        Label1.Location = New System.Drawing.Point(19, 19)
        Label1.Margin = New System.Windows.Forms.Padding(10, 0, 10, 0)
        Label1.Name = "Label1"
        Label1.Size = New System.Drawing.Size(242, 34)
        Label1.TabIndex = 1
        Label1.Text = "Daily Attendance"
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Drawing.Color.White
        Panel2.Controls.Add(loadbtn)
        Panel2.Controls.Add(submitbtn)
        Panel2.Controls.Add(cancelbtn)
        Panel2.Controls.Add(Label3)
        Panel2.Controls.Add(dailyDate)
        Panel2.Dock = System.Windows.Forms.DockStyle.Bottom
        Panel2.Location = New System.Drawing.Point(0, 603)
        Panel2.Margin = New System.Windows.Forms.Padding(0)
        Panel2.Name = "Panel2"
        Panel2.Size = New System.Drawing.Size(1157, 64)
        Panel2.TabIndex = 9
        ' 
        ' dailyDate
        ' 
        dailyDate.CustomFormat = "dd-MM-yyyy"
        dailyDate.Font = New System.Drawing.Font("Ubuntu", 15F)
        dailyDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        dailyDate.Location = New System.Drawing.Point(101, 16)
        dailyDate.Name = "dailyDate"
        dailyDate.Size = New System.Drawing.Size(161, 36)
        dailyDate.TabIndex = 10
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Drawing.Color.DarkSalmon
        Label3.Font = New System.Drawing.Font("Ubuntu", 14F)
        Label3.Location = New System.Drawing.Point(19, 14)
        Label3.Name = "Label3"
        Label3.Padding = New System.Windows.Forms.Padding(5)
        Label3.Size = New System.Drawing.Size(76, 39)
        Label3.TabIndex = 11
        Label3.Text = "Date"
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Dock = System.Windows.Forms.DockStyle.Fill
        DataGridView1.Location = New System.Drawing.Point(0, 102)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New System.Drawing.Size(1157, 501)
        DataGridView1.TabIndex = 10
        ' 
        ' loadbtn
        ' 
        loadbtn.Location = New System.Drawing.Point(829, 13)
        loadbtn.Name = "loadbtn"
        loadbtn.Padding = New System.Windows.Forms.Padding(2)
        loadbtn.Size = New System.Drawing.Size(94, 40)
        loadbtn.TabIndex = 28
        loadbtn.Text = "Lo&ad"
        loadbtn.UseVisualStyleBackColor = True
        ' 
        ' submitbtn
        ' 
        submitbtn.Location = New System.Drawing.Point(1029, 13)
        submitbtn.Name = "submitbtn"
        submitbtn.Padding = New System.Windows.Forms.Padding(2)
        submitbtn.Size = New System.Drawing.Size(94, 40)
        submitbtn.TabIndex = 26
        submitbtn.Text = "Clos&e"
        submitbtn.UseVisualStyleBackColor = True
        ' 
        ' cancelbtn
        ' 
        cancelbtn.Location = New System.Drawing.Point(929, 13)
        cancelbtn.Name = "cancelbtn"
        cancelbtn.Padding = New System.Windows.Forms.Padding(2)
        cancelbtn.Size = New System.Drawing.Size(94, 40)
        cancelbtn.TabIndex = 27
        cancelbtn.Text = "Sa&ve"
        cancelbtn.UseVisualStyleBackColor = True
        ' 
        ' DailyAttendance
        ' 
        AcceptButton = submitbtn
        AutoScaleDimensions = New System.Drawing.SizeF(10F, 21F)
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        CancelButton = cancelbtn
        ClientSize = New System.Drawing.Size(1157, 667)
        Controls.Add(DataGridView1)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        Font = New System.Drawing.Font("Ubuntu", 10F)
        Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Name = "DailyAttendance"
        Text = "DailyAttendance"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents dailyDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents DataGridView1 As System.Windows.Forms.DataGridView
    Friend WithEvents loadbtn As System.Windows.Forms.Button
    Friend WithEvents submitbtn As System.Windows.Forms.Button
    Friend WithEvents cancelbtn As System.Windows.Forms.Button
End Class
