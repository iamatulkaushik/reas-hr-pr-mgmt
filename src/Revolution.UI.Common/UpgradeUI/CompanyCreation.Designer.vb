<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CompanyCreation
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
        companyName = New System.Windows.Forms.TextBox()
        companyProfile = New System.Windows.Forms.TabControl()
        TabPage1 = New System.Windows.Forms.TabPage()
        TabPage2 = New System.Windows.Forms.TabPage()
        TabPage3 = New System.Windows.Forms.TabPage()
        TabPage4 = New System.Windows.Forms.TabPage()
        companyPIN = New System.Windows.Forms.TextBox()
        addressDistrict = New System.Windows.Forms.ComboBox()
        addressState = New System.Windows.Forms.ComboBox()
        addressCity = New System.Windows.Forms.TextBox()
        addressLine2 = New System.Windows.Forms.TextBox()
        addressLine1 = New System.Windows.Forms.TextBox()
        Label5 = New System.Windows.Forms.Label()
        txtboxTagline = New System.Windows.Forms.TextBox()
        Label4 = New System.Windows.Forms.Label()
        companyPAN = New System.Windows.Forms.TextBox()
        companyPANlabel = New System.Windows.Forms.Label()
        companyTAN = New System.Windows.Forms.TextBox()
        Label6 = New System.Windows.Forms.Label()
        companyCIN = New System.Windows.Forms.TextBox()
        Label7 = New System.Windows.Forms.Label()
        Label8 = New System.Windows.Forms.Label()
        companyInitials = New System.Windows.Forms.TextBox()
        empPrefix = New System.Windows.Forms.TextBox()
        Label9 = New System.Windows.Forms.Label()
        Label10 = New System.Windows.Forms.Label()
        financialyearselection = New System.Windows.Forms.ComboBox()
        DataGridView1 = New System.Windows.Forms.DataGridView()
        Column1 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Statuary = New System.Windows.Forms.DataGridViewComboBoxColumn()
        licenseNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        licenseFrom = New System.Windows.Forms.DataGridViewTextBoxColumn()
        licenseTo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        licenseproof = New System.Windows.Forms.DataGridViewButtonColumn()
        Panel1.SuspendLayout()
        companyProfile.SuspendLayout()
        TabPage1.SuspendLayout()
        TabPage2.SuspendLayout()
        TabPage4.SuspendLayout()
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
        Panel1.Size = New System.Drawing.Size(738, 84)
        Panel1.TabIndex = 2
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
        Label1.Location = New System.Drawing.Point(30, 8)
        Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Label1.Name = "Label1"
        Label1.Size = New System.Drawing.Size(207, 34)
        Label1.TabIndex = 1
        Label1.Text = "New Company"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New System.Drawing.Point(13, 102)
        Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Label3.Name = "Label3"
        Label3.Size = New System.Drawing.Size(64, 21)
        Label3.TabIndex = 3
        Label3.Text = "Name :"
        ' 
        ' companyName
        ' 
        companyName.Location = New System.Drawing.Point(84, 102)
        companyName.Name = "companyName"
        companyName.Size = New System.Drawing.Size(638, 27)
        companyName.TabIndex = 4
        ' 
        ' companyProfile
        ' 
        companyProfile.Controls.Add(TabPage1)
        companyProfile.Controls.Add(TabPage2)
        companyProfile.Controls.Add(TabPage3)
        companyProfile.Controls.Add(TabPage4)
        companyProfile.Location = New System.Drawing.Point(13, 139)
        companyProfile.Multiline = True
        companyProfile.Name = "companyProfile"
        companyProfile.SelectedIndex = 0
        companyProfile.Size = New System.Drawing.Size(709, 504)
        companyProfile.TabIndex = 5
        ' 
        ' TabPage1
        ' 
        TabPage1.Controls.Add(companyCIN)
        TabPage1.Controls.Add(Label7)
        TabPage1.Controls.Add(companyTAN)
        TabPage1.Controls.Add(Label6)
        TabPage1.Controls.Add(companyPAN)
        TabPage1.Controls.Add(companyPANlabel)
        TabPage1.Controls.Add(companyPIN)
        TabPage1.Controls.Add(addressDistrict)
        TabPage1.Controls.Add(addressState)
        TabPage1.Controls.Add(addressCity)
        TabPage1.Controls.Add(addressLine2)
        TabPage1.Controls.Add(addressLine1)
        TabPage1.Controls.Add(Label5)
        TabPage1.Controls.Add(txtboxTagline)
        TabPage1.Controls.Add(Label4)
        TabPage1.Location = New System.Drawing.Point(4, 30)
        TabPage1.Name = "TabPage1"
        TabPage1.Padding = New System.Windows.Forms.Padding(3)
        TabPage1.Size = New System.Drawing.Size(701, 470)
        TabPage1.TabIndex = 0
        TabPage1.Text = "Profile"
        TabPage1.UseVisualStyleBackColor = True
        ' 
        ' TabPage2
        ' 
        TabPage2.Controls.Add(DataGridView1)
        TabPage2.Location = New System.Drawing.Point(4, 30)
        TabPage2.Name = "TabPage2"
        TabPage2.Padding = New System.Windows.Forms.Padding(3)
        TabPage2.Size = New System.Drawing.Size(701, 470)
        TabPage2.TabIndex = 1
        TabPage2.Text = "Statuary"
        TabPage2.UseVisualStyleBackColor = True
        ' 
        ' TabPage3
        ' 
        TabPage3.Location = New System.Drawing.Point(4, 30)
        TabPage3.Name = "TabPage3"
        TabPage3.Padding = New System.Windows.Forms.Padding(3)
        TabPage3.Size = New System.Drawing.Size(701, 470)
        TabPage3.TabIndex = 2
        TabPage3.Text = "Bank"
        TabPage3.UseVisualStyleBackColor = True
        ' 
        ' TabPage4
        ' 
        TabPage4.Controls.Add(financialyearselection)
        TabPage4.Controls.Add(Label10)
        TabPage4.Controls.Add(empPrefix)
        TabPage4.Controls.Add(Label9)
        TabPage4.Controls.Add(companyInitials)
        TabPage4.Controls.Add(Label8)
        TabPage4.Location = New System.Drawing.Point(4, 30)
        TabPage4.Name = "TabPage4"
        TabPage4.Padding = New System.Windows.Forms.Padding(3)
        TabPage4.Size = New System.Drawing.Size(701, 470)
        TabPage4.TabIndex = 3
        TabPage4.Text = "Formats"
        TabPage4.UseVisualStyleBackColor = True
        ' 
        ' companyPIN
        ' 
        companyPIN.Location = New System.Drawing.Point(590, 90)
        companyPIN.Name = "companyPIN"
        companyPIN.Size = New System.Drawing.Size(79, 27)
        companyPIN.TabIndex = 17
        ' 
        ' addressDistrict
        ' 
        addressDistrict.FormattingEnabled = True
        addressDistrict.Location = New System.Drawing.Point(396, 90)
        addressDistrict.Name = "addressDistrict"
        addressDistrict.Size = New System.Drawing.Size(188, 29)
        addressDistrict.TabIndex = 16
        ' 
        ' addressState
        ' 
        addressState.FormattingEnabled = True
        addressState.Location = New System.Drawing.Point(207, 90)
        addressState.Name = "addressState"
        addressState.Size = New System.Drawing.Size(183, 29)
        addressState.TabIndex = 15
        ' 
        ' addressCity
        ' 
        addressCity.Location = New System.Drawing.Point(94, 90)
        addressCity.Name = "addressCity"
        addressCity.Size = New System.Drawing.Size(107, 27)
        addressCity.TabIndex = 14
        ' 
        ' addressLine2
        ' 
        addressLine2.Location = New System.Drawing.Point(380, 57)
        addressLine2.Name = "addressLine2"
        addressLine2.Size = New System.Drawing.Size(289, 27)
        addressLine2.TabIndex = 13
        ' 
        ' addressLine1
        ' 
        addressLine1.Location = New System.Drawing.Point(94, 57)
        addressLine1.Name = "addressLine1"
        addressLine1.Size = New System.Drawing.Size(280, 27)
        addressLine1.TabIndex = 12
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New System.Drawing.Point(6, 60)
        Label5.Name = "Label5"
        Label5.Size = New System.Drawing.Size(82, 21)
        Label5.TabIndex = 11
        Label5.Text = "Address :"
        ' 
        ' txtboxTagline
        ' 
        txtboxTagline.Location = New System.Drawing.Point(84, 16)
        txtboxTagline.Name = "txtboxTagline"
        txtboxTagline.Size = New System.Drawing.Size(604, 27)
        txtboxTagline.TabIndex = 10
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New System.Drawing.Point(6, 19)
        Label4.Name = "Label4"
        Label4.Size = New System.Drawing.Size(72, 21)
        Label4.TabIndex = 9
        Label4.Text = "Tagline :"
        ' 
        ' companyPAN
        ' 
        companyPAN.Location = New System.Drawing.Point(87, 222)
        companyPAN.MaxLength = 10
        companyPAN.Name = "companyPAN"
        companyPAN.Size = New System.Drawing.Size(149, 27)
        companyPAN.TabIndex = 19
        ' 
        ' companyPANlabel
        ' 
        companyPANlabel.AutoSize = True
        companyPANlabel.Location = New System.Drawing.Point(9, 225)
        companyPANlabel.Name = "companyPANlabel"
        companyPANlabel.Size = New System.Drawing.Size(50, 21)
        companyPANlabel.TabIndex = 18
        companyPANlabel.Text = "PAN :"
        ' 
        ' companyTAN
        ' 
        companyTAN.Location = New System.Drawing.Point(320, 222)
        companyTAN.MaxLength = 10
        companyTAN.Name = "companyTAN"
        companyTAN.Size = New System.Drawing.Size(149, 27)
        companyTAN.TabIndex = 21
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New System.Drawing.Point(242, 225)
        Label6.Name = "Label6"
        Label6.Size = New System.Drawing.Size(49, 21)
        Label6.TabIndex = 20
        Label6.Text = "TAN :"
        ' 
        ' companyCIN
        ' 
        companyCIN.Location = New System.Drawing.Point(87, 266)
        companyCIN.MaxLength = 18
        companyCIN.Name = "companyCIN"
        companyCIN.Size = New System.Drawing.Size(149, 27)
        companyCIN.TabIndex = 23
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New System.Drawing.Point(9, 269)
        Label7.Name = "Label7"
        Label7.Size = New System.Drawing.Size(47, 21)
        Label7.TabIndex = 22
        Label7.Text = "CIN :"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New System.Drawing.Point(13, 25)
        Label8.Name = "Label8"
        Label8.Size = New System.Drawing.Size(59, 21)
        Label8.TabIndex = 0
        Label8.Text = "Initials"
        ' 
        ' companyInitials
        ' 
        companyInitials.Location = New System.Drawing.Point(95, 25)
        companyInitials.MaxLength = 4
        companyInitials.Name = "companyInitials"
        companyInitials.Size = New System.Drawing.Size(125, 27)
        companyInitials.TabIndex = 1
        companyInitials.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        ' 
        ' empPrefix
        ' 
        empPrefix.Location = New System.Drawing.Point(139, 77)
        empPrefix.MaxLength = 4
        empPrefix.Name = "empPrefix"
        empPrefix.Size = New System.Drawing.Size(81, 27)
        empPrefix.TabIndex = 3
        empPrefix.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New System.Drawing.Point(13, 77)
        Label9.Name = "Label9"
        Label9.Size = New System.Drawing.Size(124, 42)
        Label9.TabIndex = 2
        Label9.Text = "Default prefix" & vbCrLf & "for Employees"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New System.Drawing.Point(13, 159)
        Label10.Name = "Label10"
        Label10.Size = New System.Drawing.Size(116, 21)
        Label10.TabIndex = 4
        Label10.Text = "Financial Year"
        ' 
        ' financialyearselection
        ' 
        financialyearselection.FormattingEnabled = True
        financialyearselection.Items.AddRange(New Object() {"2025-2026", "2026-2027", "2027-2028", "2028-2029", "2029-2030"})
        financialyearselection.Location = New System.Drawing.Point(135, 156)
        financialyearselection.Name = "financialyearselection"
        financialyearselection.Size = New System.Drawing.Size(151, 29)
        financialyearselection.TabIndex = 5
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Column1, Statuary, licenseNumber, licenseFrom, licenseTo, licenseproof})
        DataGridView1.Dock = System.Windows.Forms.DockStyle.Fill
        DataGridView1.Location = New System.Drawing.Point(3, 3)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New System.Drawing.Size(695, 464)
        DataGridView1.TabIndex = 0
        ' 
        ' Column1
        ' 
        Column1.HeaderText = ""
        Column1.MinimumWidth = 6
        Column1.Name = "Column1"
        Column1.Width = 50
        ' 
        ' Statuary
        ' 
        Statuary.HeaderText = "Statuary"
        Statuary.Items.AddRange(New Object() {"Shop Act", "GSTIN", "EPF", "ESI", "Labour", "Professional Tax", "PSARA", "Factory"})
        Statuary.MinimumWidth = 6
        Statuary.Name = "Statuary"
        Statuary.Width = 125
        ' 
        ' licenseNumber
        ' 
        licenseNumber.HeaderText = "License Number"
        licenseNumber.MinimumWidth = 6
        licenseNumber.Name = "licenseNumber"
        licenseNumber.Width = 125
        ' 
        ' licenseFrom
        ' 
        licenseFrom.HeaderText = "License From"
        licenseFrom.MinimumWidth = 6
        licenseFrom.Name = "licenseFrom"
        licenseFrom.Width = 125
        ' 
        ' licenseTo
        ' 
        licenseTo.HeaderText = "License to"
        licenseTo.MinimumWidth = 6
        licenseTo.Name = "licenseTo"
        licenseTo.Width = 125
        ' 
        ' licenseproof
        ' 
        licenseproof.HeaderText = "Upload"
        licenseproof.MinimumWidth = 6
        licenseproof.Name = "licenseproof"
        licenseproof.Width = 50
        ' 
        ' CompanyCreation
        ' 
        AutoScaleDimensions = New System.Drawing.SizeF(10F, 21F)
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        ClientSize = New System.Drawing.Size(738, 750)
        Controls.Add(companyProfile)
        Controls.Add(companyName)
        Controls.Add(Label3)
        Controls.Add(Panel1)
        Font = New System.Drawing.Font("Ubuntu", 10F)
        Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Name = "CompanyCreation"
        Text = "CompanyCreation"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        companyProfile.ResumeLayout(False)
        TabPage1.ResumeLayout(False)
        TabPage1.PerformLayout()
        TabPage2.ResumeLayout(False)
        TabPage4.ResumeLayout(False)
        TabPage4.PerformLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents companyName As System.Windows.Forms.TextBox
    Friend WithEvents companyProfile As System.Windows.Forms.TabControl
    Friend WithEvents TabPage1 As System.Windows.Forms.TabPage
    Friend WithEvents TabPage2 As System.Windows.Forms.TabPage
    Friend WithEvents TabPage3 As System.Windows.Forms.TabPage
    Friend WithEvents TabPage4 As System.Windows.Forms.TabPage
    Friend WithEvents companyPIN As System.Windows.Forms.TextBox
    Friend WithEvents addressDistrict As System.Windows.Forms.ComboBox
    Friend WithEvents addressState As System.Windows.Forms.ComboBox
    Friend WithEvents addressCity As System.Windows.Forms.TextBox
    Friend WithEvents addressLine2 As System.Windows.Forms.TextBox
    Friend WithEvents addressLine1 As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtboxTagline As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents companyTAN As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents companyPAN As System.Windows.Forms.TextBox
    Friend WithEvents companyPANlabel As System.Windows.Forms.Label
    Friend WithEvents companyCIN As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents empPrefix As System.Windows.Forms.TextBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents companyInitials As System.Windows.Forms.TextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents financialyearselection As System.Windows.Forms.ComboBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents DataGridView1 As System.Windows.Forms.DataGridView
    Friend WithEvents Column1 As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents Statuary As System.Windows.Forms.DataGridViewComboBoxColumn
    Friend WithEvents licenseNumber As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents licenseFrom As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents licenseTo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents licenseproof As System.Windows.Forms.DataGridViewButtonColumn
End Class
