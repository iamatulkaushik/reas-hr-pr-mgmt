<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Licence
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
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Panel1 = New System.Windows.Forms.Panel()
        Label2 = New System.Windows.Forms.Label()
        Label1 = New System.Windows.Forms.Label()
        DataGridView1 = New System.Windows.Forms.DataGridView()
        TextBox1 = New System.Windows.Forms.TextBox()
        Label3 = New System.Windows.Forms.Label()
        Associate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Plan = New System.Windows.Forms.DataGridViewComboBoxColumn()
        LastDay = New System.Windows.Forms.DataGridViewTextBoxColumn()
        maxCompanies = New System.Windows.Forms.DataGridViewTextBoxColumn()
        maxUsers = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Status = New System.Windows.Forms.DataGridViewComboBoxColumn()
        revokeReason = New System.Windows.Forms.DataGridViewTextBoxColumn()
        InstallationID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        installationIDCopy = New System.Windows.Forms.Button()
        exitbtn = New System.Windows.Forms.Button()
        signingKey = New System.Windows.Forms.Button()
        issueBtn = New System.Windows.Forms.Button()
        refreshbtn = New System.Windows.Forms.Button()
        reinstatebtn = New System.Windows.Forms.Button()
        revokebtn = New System.Windows.Forms.Button()
        importbtn = New System.Windows.Forms.Button()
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
        Panel1.Size = New System.Drawing.Size(1079, 97)
        Panel1.TabIndex = 5
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New System.Drawing.Font("Ubuntu", 10F)
        Label2.Location = New System.Drawing.Point(60, 55)
        Label2.Margin = New System.Windows.Forms.Padding(8, 0, 8, 0)
        Label2.Name = "Label2"
        Label2.Size = New System.Drawing.Size(145, 21)
        Label2.TabIndex = 2
        Label2.Text = "Revolution HRMS"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New System.Drawing.Font("Ubuntu", 17F)
        Label1.Location = New System.Drawing.Point(60, 14)
        Label1.Margin = New System.Windows.Forms.Padding(8, 0, 8, 0)
        Label1.Name = "Label1"
        Label1.Size = New System.Drawing.Size(211, 34)
        Label1.TabIndex = 1
        Label1.Text = "License Details"
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Associate, Plan, LastDay, maxCompanies, maxUsers, Status, revokeReason, InstallationID})
        DataGridView1.Dock = System.Windows.Forms.DockStyle.Top
        DataGridView1.Location = New System.Drawing.Point(0, 97)
        DataGridView1.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New System.Drawing.Size(1079, 251)
        DataGridView1.TabIndex = 6
        ' 
        ' TextBox1
        ' 
        TextBox1.Font = New System.Drawing.Font("Ubuntu", 10F)
        TextBox1.Location = New System.Drawing.Point(185, 370)
        TextBox1.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New System.Drawing.Size(590, 27)
        TextBox1.TabIndex = 7
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New System.Drawing.Font("Ubuntu", 10F)
        Label3.Location = New System.Drawing.Point(60, 373)
        Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Label3.Name = "Label3"
        Label3.Size = New System.Drawing.Size(117, 21)
        Label3.TabIndex = 8
        Label3.Text = "Installation ID"
        ' 
        ' Associate
        ' 
        Associate.HeaderText = "Associate"
        Associate.MinimumWidth = 6
        Associate.Name = "Associate"
        Associate.Width = 125
        ' 
        ' Plan
        ' 
        Plan.HeaderText = "Plan"
        Plan.MinimumWidth = 6
        Plan.Name = "Plan"
        Plan.Width = 125
        ' 
        ' LastDay
        ' 
        DataGridViewCellStyle3.Format = "dd-MM-YYYY"
        LastDay.DefaultCellStyle = DataGridViewCellStyle3
        LastDay.HeaderText = "lastDay"
        LastDay.MinimumWidth = 6
        LastDay.Name = "LastDay"
        LastDay.Width = 125
        ' 
        ' maxCompanies
        ' 
        DataGridViewCellStyle4.Format = "N0"
        DataGridViewCellStyle4.NullValue = "1"
        maxCompanies.DefaultCellStyle = DataGridViewCellStyle4
        maxCompanies.HeaderText = "maxCompanies"
        maxCompanies.MinimumWidth = 6
        maxCompanies.Name = "maxCompanies"
        maxCompanies.Width = 125
        ' 
        ' maxUsers
        ' 
        maxUsers.HeaderText = "maxUsers"
        maxUsers.MinimumWidth = 6
        maxUsers.Name = "maxUsers"
        maxUsers.Width = 125
        ' 
        ' Status
        ' 
        Status.HeaderText = "Status"
        Status.Items.AddRange(New Object() {"Active", "Suspended", "Terminated"})
        Status.MinimumWidth = 6
        Status.Name = "Status"
        Status.Width = 125
        ' 
        ' revokeReason
        ' 
        revokeReason.HeaderText = "Revoke Reason"
        revokeReason.MinimumWidth = 6
        revokeReason.Name = "revokeReason"
        revokeReason.Width = 125
        ' 
        ' InstallationID
        ' 
        InstallationID.HeaderText = "Installation Id"
        InstallationID.MinimumWidth = 6
        InstallationID.Name = "InstallationID"
        InstallationID.Width = 150
        ' 
        ' installationIDCopy
        ' 
        installationIDCopy.Location = New System.Drawing.Point(782, 368)
        installationIDCopy.Name = "installationIDCopy"
        installationIDCopy.Size = New System.Drawing.Size(42, 31)
        installationIDCopy.TabIndex = 9
        installationIDCopy.UseVisualStyleBackColor = True
        ' 
        ' exitbtn
        ' 
        exitbtn.Location = New System.Drawing.Point(960, 433)
        exitbtn.Name = "exitbtn"
        exitbtn.Padding = New System.Windows.Forms.Padding(2)
        exitbtn.Size = New System.Drawing.Size(94, 40)
        exitbtn.TabIndex = 14
        exitbtn.Text = "E&xit"
        exitbtn.UseVisualStyleBackColor = True
        ' 
        ' signingKey
        ' 
        signingKey.Location = New System.Drawing.Point(830, 433)
        signingKey.Name = "signingKey"
        signingKey.Padding = New System.Windows.Forms.Padding(2)
        signingKey.Size = New System.Drawing.Size(124, 40)
        signingKey.TabIndex = 15
        signingKey.Text = "Signing Key"
        signingKey.UseVisualStyleBackColor = True
        ' 
        ' issueBtn
        ' 
        issueBtn.Location = New System.Drawing.Point(730, 433)
        issueBtn.Name = "issueBtn"
        issueBtn.Padding = New System.Windows.Forms.Padding(2)
        issueBtn.Size = New System.Drawing.Size(94, 40)
        issueBtn.TabIndex = 16
        issueBtn.Text = "Issue"
        issueBtn.UseVisualStyleBackColor = True
        ' 
        ' refreshbtn
        ' 
        refreshbtn.Location = New System.Drawing.Point(620, 433)
        refreshbtn.Name = "refreshbtn"
        refreshbtn.Padding = New System.Windows.Forms.Padding(2)
        refreshbtn.Size = New System.Drawing.Size(104, 40)
        refreshbtn.TabIndex = 17
        refreshbtn.Text = "Refresh"
        refreshbtn.UseVisualStyleBackColor = True
        ' 
        ' reinstatebtn
        ' 
        reinstatebtn.Location = New System.Drawing.Point(490, 433)
        reinstatebtn.Name = "reinstatebtn"
        reinstatebtn.Padding = New System.Windows.Forms.Padding(2)
        reinstatebtn.Size = New System.Drawing.Size(124, 40)
        reinstatebtn.TabIndex = 18
        reinstatebtn.Text = "Re-Instate"
        reinstatebtn.UseVisualStyleBackColor = True
        ' 
        ' revokebtn
        ' 
        revokebtn.Location = New System.Drawing.Point(390, 433)
        revokebtn.Name = "revokebtn"
        revokebtn.Padding = New System.Windows.Forms.Padding(2)
        revokebtn.Size = New System.Drawing.Size(94, 40)
        revokebtn.TabIndex = 19
        revokebtn.Text = "Revoke"
        revokebtn.UseVisualStyleBackColor = True
        ' 
        ' importbtn
        ' 
        importbtn.Location = New System.Drawing.Point(290, 433)
        importbtn.Name = "importbtn"
        importbtn.Padding = New System.Windows.Forms.Padding(2)
        importbtn.Size = New System.Drawing.Size(94, 40)
        importbtn.TabIndex = 20
        importbtn.Text = "Import"
        importbtn.UseVisualStyleBackColor = True
        ' 
        ' Licence
        ' 
        AcceptButton = refreshbtn
        AutoScaleDimensions = New System.Drawing.SizeF(10F, 21F)
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        CancelButton = exitbtn
        ClientSize = New System.Drawing.Size(1079, 498)
        Controls.Add(importbtn)
        Controls.Add(revokebtn)
        Controls.Add(reinstatebtn)
        Controls.Add(refreshbtn)
        Controls.Add(issueBtn)
        Controls.Add(signingKey)
        Controls.Add(exitbtn)
        Controls.Add(installationIDCopy)
        Controls.Add(Label3)
        Controls.Add(TextBox1)
        Controls.Add(DataGridView1)
        Controls.Add(Panel1)
        Font = New System.Drawing.Font("Ubuntu", 10F)
        Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Name = "Licence"
        Text = "Licence"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents DataGridView1 As System.Windows.Forms.DataGridView
    Friend WithEvents Associate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Plan As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents LastDay As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents maxCompanies As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents maxUsers As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Status As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents revokeReason As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents InstallationID As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents TextBox1 As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents installationIDCopy As System.Windows.Forms.Button
    Friend WithEvents exitbtn As System.Windows.Forms.Button
    Friend WithEvents signingKey As System.Windows.Forms.Button
    Friend WithEvents issueBtn As System.Windows.Forms.Button
    Friend WithEvents refreshbtn As System.Windows.Forms.Button
    Friend WithEvents reinstatebtn As System.Windows.Forms.Button
    Friend WithEvents revokebtn As System.Windows.Forms.Button
    Friend WithEvents importbtn As System.Windows.Forms.Button
End Class
