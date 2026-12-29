<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class StatuaryRules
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
        Dim DataGridViewCellStyle11 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle12 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle13 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle14 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle15 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle16 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle17 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle18 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle19 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle20 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Panel1 = New System.Windows.Forms.Panel()
        Label2 = New System.Windows.Forms.Label()
        Label1 = New System.Windows.Forms.Label()
        DataGridView1 = New System.Windows.Forms.DataGridView()
        colCode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        colState = New System.Windows.Forms.DataGridViewComboBoxColumn()
        colFrom = New System.Windows.Forms.DataGridViewTextBoxColumn()
        colTo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        colWageCeiling = New System.Windows.Forms.DataGridViewTextBoxColumn()
        colPwdCeiling = New System.Windows.Forms.DataGridViewTextBoxColumn()
        colMinHeadcount = New System.Windows.Forms.DataGridViewTextBoxColumn()
        colEmpPct = New System.Windows.Forms.DataGridViewTextBoxColumn()
        colErPct = New System.Windows.Forms.DataGridViewTextBoxColumn()
        colEmpMax = New System.Windows.Forms.DataGridViewTextBoxColumn()
        colErMax = New System.Windows.Forms.DataGridViewTextBoxColumn()
        colRounding = New System.Windows.Forms.DataGridViewComboBoxColumn()
        colFrequency = New System.Windows.Forms.DataGridViewComboBoxColumn()
        colDueDay = New System.Windows.Forms.DataGridViewTextBoxColumn()
        colForm = New System.Windows.Forms.DataGridViewTextBoxColumn()
        colNotification = New System.Windows.Forms.DataGridViewTextBoxColumn()
        colVerified = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        submitbtn = New System.Windows.Forms.Button()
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
        Panel1.Location = New System.Drawing.Point(0, 0)
        Panel1.Margin = New System.Windows.Forms.Padding(0)
        Panel1.Name = "Panel1"
        Panel1.Size = New System.Drawing.Size(1183, 88)
        Panel1.TabIndex = 3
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
        Label1.Location = New System.Drawing.Point(38, 12)
        Label1.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Label1.Name = "Label1"
        Label1.Size = New System.Drawing.Size(221, 34)
        Label1.TabIndex = 1
        Label1.Text = "Statutory Rules"
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {colCode, colState, colFrom, colTo, colWageCeiling, colPwdCeiling, colMinHeadcount, colEmpPct, colErPct, colEmpMax, colErMax, colRounding, colFrequency, colDueDay, colForm, colNotification, colVerified})
        DataGridView1.Location = New System.Drawing.Point(0, 91)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New System.Drawing.Size(1183, 600)
        DataGridView1.TabIndex = 4
        ' 
        ' colCode
        ' 
        colCode.Frozen = True
        colCode.HeaderText = "Code"
        colCode.MinimumWidth = 6
        colCode.Name = "colCode"
        colCode.Width = 125
        ' 
        ' colState
        ' 
        colState.Frozen = True
        colState.HeaderText = "State"
        colState.MinimumWidth = 6
        colState.Name = "colState"
        colState.Width = 125
        ' 
        ' colFrom
        ' 
        DataGridViewCellStyle11.Format = "d"
        DataGridViewCellStyle11.NullValue = "dd-MM-yyyy"
        colFrom.DefaultCellStyle = DataGridViewCellStyle11
        colFrom.HeaderText = "From"
        colFrom.MinimumWidth = 6
        colFrom.Name = "colFrom"
        colFrom.Width = 125
        ' 
        ' colTo
        ' 
        DataGridViewCellStyle12.Format = "d"
        DataGridViewCellStyle12.NullValue = "dd-MM-yyyy"
        colTo.DefaultCellStyle = DataGridViewCellStyle12
        colTo.HeaderText = "To"
        colTo.MinimumWidth = 6
        colTo.Name = "colTo"
        colTo.Width = 125
        ' 
        ' colWageCeiling
        ' 
        DataGridViewCellStyle13.Format = "C2"
        DataGridViewCellStyle13.NullValue = "0"
        colWageCeiling.DefaultCellStyle = DataGridViewCellStyle13
        colWageCeiling.HeaderText = "WageCeiling"
        colWageCeiling.MinimumWidth = 6
        colWageCeiling.Name = "colWageCeiling"
        colWageCeiling.Width = 125
        ' 
        ' colPwdCeiling
        ' 
        DataGridViewCellStyle14.Format = "C2"
        colPwdCeiling.DefaultCellStyle = DataGridViewCellStyle14
        colPwdCeiling.HeaderText = "PwdCeiling"
        colPwdCeiling.MinimumWidth = 6
        colPwdCeiling.Name = "colPwdCeiling"
        colPwdCeiling.Width = 125
        ' 
        ' colMinHeadcount
        ' 
        DataGridViewCellStyle15.Format = "N0"
        DataGridViewCellStyle15.NullValue = Nothing
        colMinHeadcount.DefaultCellStyle = DataGridViewCellStyle15
        colMinHeadcount.HeaderText = "MinHeadcount"
        colMinHeadcount.MinimumWidth = 6
        colMinHeadcount.Name = "colMinHeadcount"
        colMinHeadcount.Width = 125
        ' 
        ' colEmpPct
        ' 
        DataGridViewCellStyle16.Format = "#.##%"
        DataGridViewCellStyle16.NullValue = "0.00"
        colEmpPct.DefaultCellStyle = DataGridViewCellStyle16
        colEmpPct.HeaderText = "EmpPct"
        colEmpPct.MinimumWidth = 6
        colEmpPct.Name = "colEmpPct"
        colEmpPct.Width = 125
        ' 
        ' colErPct
        ' 
        DataGridViewCellStyle17.Format = "#.##%"
        DataGridViewCellStyle17.NullValue = "0.00"
        colErPct.DefaultCellStyle = DataGridViewCellStyle17
        colErPct.HeaderText = "EmployerPct"
        colErPct.MinimumWidth = 6
        colErPct.Name = "colErPct"
        colErPct.Width = 125
        ' 
        ' colEmpMax
        ' 
        DataGridViewCellStyle18.Format = "C2"
        DataGridViewCellStyle18.NullValue = Nothing
        colEmpMax.DefaultCellStyle = DataGridViewCellStyle18
        colEmpMax.HeaderText = "EmpMax"
        colEmpMax.MinimumWidth = 6
        colEmpMax.Name = "colEmpMax"
        colEmpMax.Width = 125
        ' 
        ' colErMax
        ' 
        DataGridViewCellStyle19.Format = "C2"
        colErMax.DefaultCellStyle = DataGridViewCellStyle19
        colErMax.HeaderText = "ErMax"
        colErMax.MinimumWidth = 6
        colErMax.Name = "colErMax"
        colErMax.Width = 125
        ' 
        ' colRounding
        ' 
        colRounding.HeaderText = "Rounding"
        colRounding.MinimumWidth = 6
        colRounding.Name = "colRounding"
        colRounding.Resizable = System.Windows.Forms.DataGridViewTriState.True
        colRounding.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        colRounding.Width = 125
        ' 
        ' colFrequency
        ' 
        colFrequency.HeaderText = "Frequency"
        colFrequency.MinimumWidth = 6
        colFrequency.Name = "colFrequency"
        colFrequency.Resizable = System.Windows.Forms.DataGridViewTriState.True
        colFrequency.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        colFrequency.Width = 125
        ' 
        ' colDueDay
        ' 
        DataGridViewCellStyle20.Format = "d"
        DataGridViewCellStyle20.NullValue = "dd-MM-YYYY"
        colDueDay.DefaultCellStyle = DataGridViewCellStyle20
        colDueDay.HeaderText = "DueDay"
        colDueDay.MinimumWidth = 6
        colDueDay.Name = "colDueDay"
        colDueDay.Width = 125
        ' 
        ' colForm
        ' 
        colForm.HeaderText = "Form"
        colForm.MinimumWidth = 6
        colForm.Name = "colForm"
        colForm.Width = 125
        ' 
        ' colNotification
        ' 
        colNotification.HeaderText = "Notification"
        colNotification.MinimumWidth = 6
        colNotification.Name = "colNotification"
        colNotification.Width = 125
        ' 
        ' colVerified
        ' 
        colVerified.HeaderText = "Verified"
        colVerified.MinimumWidth = 6
        colVerified.Name = "colVerified"
        colVerified.Width = 125
        ' 
        ' submitbtn
        ' 
        submitbtn.Location = New System.Drawing.Point(1023, 708)
        submitbtn.Name = "submitbtn"
        submitbtn.Padding = New System.Windows.Forms.Padding(2)
        submitbtn.Size = New System.Drawing.Size(94, 40)
        submitbtn.TabIndex = 30
        submitbtn.Text = "Submit"
        submitbtn.UseVisualStyleBackColor = True
        ' 
        ' cancelbtn
        ' 
        cancelbtn.Location = New System.Drawing.Point(923, 708)
        cancelbtn.Name = "cancelbtn"
        cancelbtn.Padding = New System.Windows.Forms.Padding(2)
        cancelbtn.Size = New System.Drawing.Size(94, 40)
        cancelbtn.TabIndex = 31
        cancelbtn.Text = "C&ancel"
        cancelbtn.UseVisualStyleBackColor = True
        ' 
        ' StatuaryRules
        ' 
        AutoScaleDimensions = New System.Drawing.SizeF(10F, 21F)
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        ClientSize = New System.Drawing.Size(1183, 771)
        Controls.Add(submitbtn)
        Controls.Add(cancelbtn)
        Controls.Add(DataGridView1)
        Controls.Add(Panel1)
        Font = New System.Drawing.Font("Ubuntu", 10F)
        Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Name = "StatuaryRules"
        Text = "StatuaryRules"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents DataGridView1 As System.Windows.Forms.DataGridView
    Friend WithEvents colCode As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colState As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents colFrom As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colTo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colWageCeiling As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colPwdCeiling As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colMinHeadcount As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colEmpPct As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colErPct As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colEmpMax As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colErMax As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colRounding As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents colFrequency As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents colDueDay As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colForm As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colNotification As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colVerified As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents submitbtn As System.Windows.Forms.Button
    Friend WithEvents cancelbtn As System.Windows.Forms.Button
End Class
