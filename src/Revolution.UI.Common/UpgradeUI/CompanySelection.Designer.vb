<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CompanySelection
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
        ListBox1 = New System.Windows.Forms.ListBox()
        CompanyNameLabel = New System.Windows.Forms.Label()
        selectedCompanyName = New System.Windows.Forms.Label()
        startDate = New System.Windows.Forms.Label()
        companyAddress = New System.Windows.Forms.Label()
        contactPerson = New System.Windows.Forms.Label()
        contactMobile = New System.Windows.Forms.Label()
        newCompany = New System.Windows.Forms.Button()
        openSelected = New System.Windows.Forms.Button()
        exitbtn = New System.Windows.Forms.Button()
        assignOwner = New System.Windows.Forms.Button()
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
        Panel1.Size = New System.Drawing.Size(556, 80)
        Panel1.TabIndex = 1
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New System.Drawing.Font("Ubuntu", 10F)
        Label2.Location = New System.Drawing.Point(24, 46)
        Label2.Name = "Label2"
        Label2.Size = New System.Drawing.Size(145, 21)
        Label2.TabIndex = 2
        Label2.Text = "Revolution HRMS"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New System.Drawing.Font("Ubuntu", 17F)
        Label1.Location = New System.Drawing.Point(24, 8)
        Label1.Name = "Label1"
        Label1.Size = New System.Drawing.Size(225, 34)
        Label1.TabIndex = 1
        Label1.Text = "Select Company"
        ' 
        ' ListBox1
        ' 
        ListBox1.Dock = System.Windows.Forms.DockStyle.Left
        ListBox1.Font = New System.Drawing.Font("Ubuntu", 10F)
        ListBox1.FormattingEnabled = True
        ListBox1.Location = New System.Drawing.Point(0, 80)
        ListBox1.Name = "ListBox1"
        ListBox1.Size = New System.Drawing.Size(225, 444)
        ListBox1.TabIndex = 4
        ' 
        ' CompanyNameLabel
        ' 
        CompanyNameLabel.AutoSize = True
        CompanyNameLabel.Font = New System.Drawing.Font("Ubuntu", 10F)
        CompanyNameLabel.Location = New System.Drawing.Point(246, 96)
        CompanyNameLabel.Name = "CompanyNameLabel"
        CompanyNameLabel.Size = New System.Drawing.Size(158, 21)
        CompanyNameLabel.TabIndex = 5
        CompanyNameLabel.Text = "Selected Company"
        ' 
        ' selectedCompanyName
        ' 
        selectedCompanyName.AutoSize = True
        selectedCompanyName.Font = New System.Drawing.Font("Ubuntu", 10F)
        selectedCompanyName.Location = New System.Drawing.Point(246, 130)
        selectedCompanyName.Name = "selectedCompanyName"
        selectedCompanyName.Size = New System.Drawing.Size(79, 21)
        selectedCompanyName.TabIndex = 6
        selectedCompanyName.Text = "Selected"
        ' 
        ' startDate
        ' 
        startDate.AutoSize = True
        startDate.Font = New System.Drawing.Font("Ubuntu", 10F)
        startDate.Location = New System.Drawing.Point(246, 180)
        startDate.Name = "startDate"
        startDate.Size = New System.Drawing.Size(86, 21)
        startDate.TabIndex = 7
        startDate.Text = "startDate"
        ' 
        ' companyAddress
        ' 
        companyAddress.AutoSize = True
        companyAddress.Font = New System.Drawing.Font("Ubuntu", 10F)
        companyAddress.Location = New System.Drawing.Point(246, 230)
        companyAddress.Name = "companyAddress"
        companyAddress.Size = New System.Drawing.Size(146, 21)
        companyAddress.TabIndex = 8
        companyAddress.Text = "companyAddress"
        ' 
        ' contactPerson
        ' 
        contactPerson.AutoSize = True
        contactPerson.Font = New System.Drawing.Font("Ubuntu", 10F)
        contactPerson.Location = New System.Drawing.Point(246, 301)
        contactPerson.Name = "contactPerson"
        contactPerson.Size = New System.Drawing.Size(125, 21)
        contactPerson.TabIndex = 9
        contactPerson.Text = "contactPerson"
        ' 
        ' contactMobile
        ' 
        contactMobile.AutoSize = True
        contactMobile.Font = New System.Drawing.Font("Ubuntu", 10F)
        contactMobile.Location = New System.Drawing.Point(246, 351)
        contactMobile.Name = "contactMobile"
        contactMobile.Size = New System.Drawing.Size(123, 21)
        contactMobile.TabIndex = 10
        contactMobile.Text = "contactMobile"
        ' 
        ' newCompany
        ' 
        newCompany.Location = New System.Drawing.Point(346, 473)
        newCompany.Name = "newCompany"
        newCompany.Padding = New System.Windows.Forms.Padding(2)
        newCompany.Size = New System.Drawing.Size(94, 40)
        newCompany.TabIndex = 11
        newCompany.Text = "&New"
        newCompany.UseVisualStyleBackColor = True
        ' 
        ' openSelected
        ' 
        openSelected.Location = New System.Drawing.Point(246, 473)
        openSelected.Name = "openSelected"
        openSelected.Padding = New System.Windows.Forms.Padding(2)
        openSelected.Size = New System.Drawing.Size(94, 40)
        openSelected.TabIndex = 12
        openSelected.Text = "Op&en"
        openSelected.UseVisualStyleBackColor = True
        ' 
        ' exitbtn
        ' 
        exitbtn.Location = New System.Drawing.Point(446, 473)
        exitbtn.Name = "exitbtn"
        exitbtn.Padding = New System.Windows.Forms.Padding(2)
        exitbtn.Size = New System.Drawing.Size(94, 40)
        exitbtn.TabIndex = 13
        exitbtn.Text = "E&xit"
        exitbtn.UseVisualStyleBackColor = True
        ' 
        ' assignOwner
        ' 
        assignOwner.Location = New System.Drawing.Point(246, 427)
        assignOwner.Name = "assignOwner"
        assignOwner.Padding = New System.Windows.Forms.Padding(2)
        assignOwner.Size = New System.Drawing.Size(194, 40)
        assignOwner.TabIndex = 14
        assignOwner.Text = "Assign &Owner"
        assignOwner.UseVisualStyleBackColor = True
        ' 
        ' CompanySelection
        ' 
        AcceptButton = openSelected
        AutoScaleDimensions = New System.Drawing.SizeF(8F, 20F)
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        CancelButton = exitbtn
        ClientSize = New System.Drawing.Size(556, 524)
        Controls.Add(exitbtn)
        Controls.Add(assignOwner)
        Controls.Add(newCompany)
        Controls.Add(openSelected)
        Controls.Add(contactMobile)
        Controls.Add(contactPerson)
        Controls.Add(companyAddress)
        Controls.Add(startDate)
        Controls.Add(selectedCompanyName)
        Controls.Add(CompanyNameLabel)
        Controls.Add(ListBox1)
        Controls.Add(Panel1)
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        Name = "CompanySelection"
        Text = "Company Selection"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents ListBox1 As System.Windows.Forms.ListBox
    Friend WithEvents CompanyNameLabel As System.Windows.Forms.Label
    Friend WithEvents selectedCompanyName As System.Windows.Forms.Label
    Friend WithEvents startDate As System.Windows.Forms.Label
    Friend WithEvents companyAddress As System.Windows.Forms.Label
    Friend WithEvents contactPerson As System.Windows.Forms.Label
    Friend WithEvents contactMobile As System.Windows.Forms.Label
    Friend WithEvents newCompany As System.Windows.Forms.Button
    Friend WithEvents openSelected As System.Windows.Forms.Button
    Friend WithEvents exitbtn As System.Windows.Forms.Button
    Friend WithEvents assignOwner As System.Windows.Forms.Button
End Class
