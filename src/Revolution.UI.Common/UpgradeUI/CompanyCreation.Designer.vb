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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CompanyCreation))
        Panel1 = New System.Windows.Forms.Panel()
        Label2 = New System.Windows.Forms.Label()
        Label1 = New System.Windows.Forms.Label()
        Label3 = New System.Windows.Forms.Label()
        txtboxcompanyLegalName = New System.Windows.Forms.TextBox()
        companyProfile = New System.Windows.Forms.TabControl()
        profilePage = New System.Windows.Forms.TabPage()
        companyStartDate = New System.Windows.Forms.DateTimePicker()
        Label20 = New System.Windows.Forms.Label()
        Label15 = New System.Windows.Forms.Label()
        PictureBox1 = New System.Windows.Forms.PictureBox()
        companyCIN = New System.Windows.Forms.TextBox()
        Label7 = New System.Windows.Forms.Label()
        companyTAN = New System.Windows.Forms.TextBox()
        Label6 = New System.Windows.Forms.Label()
        companyPAN = New System.Windows.Forms.TextBox()
        companyPANlabel = New System.Windows.Forms.Label()
        companyPIN = New System.Windows.Forms.TextBox()
        addressDistrict = New System.Windows.Forms.ComboBox()
        addressState = New System.Windows.Forms.ComboBox()
        addressLine2 = New System.Windows.Forms.TextBox()
        addressLine1 = New System.Windows.Forms.TextBox()
        Label5 = New System.Windows.Forms.Label()
        txtboxTagline = New System.Windows.Forms.TextBox()
        Label4 = New System.Windows.Forms.Label()
        contactPage = New System.Windows.Forms.TabPage()
        companyWebsite = New System.Windows.Forms.TextBox()
        Label19 = New System.Windows.Forms.Label()
        companyEmail2 = New System.Windows.Forms.TextBox()
        companyEmail1 = New System.Windows.Forms.TextBox()
        Label18 = New System.Windows.Forms.Label()
        companyMobile2 = New System.Windows.Forms.TextBox()
        companyMobile1 = New System.Windows.Forms.TextBox()
        Label17 = New System.Windows.Forms.Label()
        companyPhone = New System.Windows.Forms.TextBox()
        Label16 = New System.Windows.Forms.Label()
        statuaryPage = New System.Windows.Forms.TabPage()
        DataGridView1 = New System.Windows.Forms.DataGridView()
        Column1 = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Statuary = New System.Windows.Forms.DataGridViewComboBoxColumn()
        licenseNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        licenseFrom = New System.Windows.Forms.DataGridViewTextBoxColumn()
        licenseTo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        licenseproof = New System.Windows.Forms.DataGridViewButtonColumn()
        bankPage = New System.Windows.Forms.TabPage()
        bankAdd = New System.Windows.Forms.Button()
        Label14 = New System.Windows.Forms.Label()
        RichTextBox1 = New System.Windows.Forms.RichTextBox()
        TextBox1 = New System.Windows.Forms.TextBox()
        Label13 = New System.Windows.Forms.Label()
        companyAccount = New System.Windows.Forms.TextBox()
        Label12 = New System.Windows.Forms.Label()
        DataGridView2 = New System.Windows.Forms.DataGridView()
        companyBank = New System.Windows.Forms.ComboBox()
        Label11 = New System.Windows.Forms.Label()
        formatPage = New System.Windows.Forms.TabPage()
        financialyearselection = New System.Windows.Forms.ComboBox()
        Label10 = New System.Windows.Forms.Label()
        empPrefix = New System.Windows.Forms.TextBox()
        Label9 = New System.Windows.Forms.Label()
        companyInitials = New System.Windows.Forms.TextBox()
        Label8 = New System.Windows.Forms.Label()
        savebtn = New System.Windows.Forms.Button()
        cancelbtn = New System.Windows.Forms.Button()
        Panel1.SuspendLayout()
        companyProfile.SuspendLayout()
        profilePage.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        contactPage.SuspendLayout()
        statuaryPage.SuspendLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        bankPage.SuspendLayout()
        CType(DataGridView2, ComponentModel.ISupportInitialize).BeginInit()
        formatPage.SuspendLayout()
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
        ' txtboxcompanyLegalName
        ' 
        txtboxcompanyLegalName.Location = New System.Drawing.Point(84, 102)
        txtboxcompanyLegalName.Name = "txtboxcompanyLegalName"
        txtboxcompanyLegalName.Size = New System.Drawing.Size(638, 27)
        txtboxcompanyLegalName.TabIndex = 4
        ' 
        ' companyProfile
        ' 
        companyProfile.Controls.Add(profilePage)
        companyProfile.Controls.Add(contactPage)
        companyProfile.Controls.Add(statuaryPage)
        companyProfile.Controls.Add(bankPage)
        companyProfile.Controls.Add(formatPage)
        companyProfile.Location = New System.Drawing.Point(13, 139)
        companyProfile.Multiline = True
        companyProfile.Name = "companyProfile"
        companyProfile.Padding = New System.Drawing.Point(9, 6)
        companyProfile.SelectedIndex = 0
        companyProfile.Size = New System.Drawing.Size(709, 504)
        companyProfile.TabIndex = 5
        ' 
        ' profilePage
        ' 
        profilePage.Controls.Add(companyStartDate)
        profilePage.Controls.Add(Label20)
        profilePage.Controls.Add(Label15)
        profilePage.Controls.Add(PictureBox1)
        profilePage.Controls.Add(companyCIN)
        profilePage.Controls.Add(Label7)
        profilePage.Controls.Add(companyTAN)
        profilePage.Controls.Add(Label6)
        profilePage.Controls.Add(companyPAN)
        profilePage.Controls.Add(companyPANlabel)
        profilePage.Controls.Add(companyPIN)
        profilePage.Controls.Add(addressDistrict)
        profilePage.Controls.Add(addressState)
        profilePage.Controls.Add(addressLine2)
        profilePage.Controls.Add(addressLine1)
        profilePage.Controls.Add(Label5)
        profilePage.Controls.Add(txtboxTagline)
        profilePage.Controls.Add(Label4)
        profilePage.Location = New System.Drawing.Point(4, 36)
        profilePage.Margin = New System.Windows.Forms.Padding(5)
        profilePage.Name = "profilePage"
        profilePage.Padding = New System.Windows.Forms.Padding(5)
        profilePage.Size = New System.Drawing.Size(701, 464)
        profilePage.TabIndex = 0
        profilePage.Text = "Profile"
        profilePage.UseVisualStyleBackColor = True
        ' 
        ' companyStartDate
        ' 
        companyStartDate.CustomFormat = "dd-MMM-yyyy"
        companyStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        companyStartDate.Location = New System.Drawing.Point(115, 258)
        companyStartDate.MinDate = New Date(2020, 1, 27, 0, 0, 0, 0)
        companyStartDate.Name = "companyStartDate"
        companyStartDate.Size = New System.Drawing.Size(162, 27)
        companyStartDate.TabIndex = 27
        ' 
        ' Label20
        ' 
        Label20.AutoSize = True
        Label20.Location = New System.Drawing.Point(18, 258)
        Label20.Name = "Label20"
        Label20.Size = New System.Drawing.Size(91, 21)
        Label20.TabIndex = 26
        Label20.Text = "Start Date"
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.Font = New System.Drawing.Font("Ubuntu", 8F)
        Label15.Location = New System.Drawing.Point(552, 310)
        Label15.Name = "Label15"
        Label15.Size = New System.Drawing.Size(107, 18)
        Label15.TabIndex = 25
        Label15.Text = "Logo (128x128)"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Drawing.Image)
        PictureBox1.InitialImage = CType(resources.GetObject("PictureBox1.InitialImage"), Drawing.Image)
        PictureBox1.Location = New System.Drawing.Point(541, 170)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New System.Drawing.Size(128, 128)
        PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 24
        PictureBox1.TabStop = False
        ' 
        ' companyCIN
        ' 
        companyCIN.Location = New System.Drawing.Point(94, 158)
        companyCIN.MaxLength = 21
        companyCIN.Name = "companyCIN"
        companyCIN.Size = New System.Drawing.Size(149, 27)
        companyCIN.TabIndex = 23
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New System.Drawing.Point(18, 163)
        Label7.Name = "Label7"
        Label7.Size = New System.Drawing.Size(47, 21)
        Label7.TabIndex = 22
        Label7.Text = "CIN :"
        ' 
        ' companyTAN
        ' 
        companyTAN.Location = New System.Drawing.Point(327, 125)
        companyTAN.MaxLength = 10
        companyTAN.Name = "companyTAN"
        companyTAN.Size = New System.Drawing.Size(149, 27)
        companyTAN.TabIndex = 21
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New System.Drawing.Point(251, 130)
        Label6.Name = "Label6"
        Label6.Size = New System.Drawing.Size(49, 21)
        Label6.TabIndex = 20
        Label6.Text = "TAN :"
        ' 
        ' companyPAN
        ' 
        companyPAN.Location = New System.Drawing.Point(94, 125)
        companyPAN.MaxLength = 10
        companyPAN.Name = "companyPAN"
        companyPAN.Size = New System.Drawing.Size(149, 27)
        companyPAN.TabIndex = 19
        ' 
        ' companyPANlabel
        ' 
        companyPANlabel.AutoSize = True
        companyPANlabel.Location = New System.Drawing.Point(18, 130)
        companyPANlabel.Name = "companyPANlabel"
        companyPANlabel.Size = New System.Drawing.Size(50, 21)
        companyPANlabel.TabIndex = 18
        companyPANlabel.Text = "PAN :"
        ' 
        ' companyPIN
        ' 
        companyPIN.Location = New System.Drawing.Point(477, 90)
        companyPIN.Name = "companyPIN"
        companyPIN.Size = New System.Drawing.Size(79, 27)
        companyPIN.TabIndex = 17
        ' 
        ' addressDistrict
        ' 
        addressDistrict.FormattingEnabled = True
        addressDistrict.Location = New System.Drawing.Point(283, 90)
        addressDistrict.Name = "addressDistrict"
        addressDistrict.Size = New System.Drawing.Size(188, 29)
        addressDistrict.TabIndex = 16
        ' 
        ' addressState
        ' 
        addressState.FormattingEnabled = True
        addressState.Location = New System.Drawing.Point(94, 90)
        addressState.Name = "addressState"
        addressState.Size = New System.Drawing.Size(183, 29)
        addressState.TabIndex = 15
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
        Label5.Location = New System.Drawing.Point(8, 62)
        Label5.Name = "Label5"
        Label5.Size = New System.Drawing.Size(82, 21)
        Label5.TabIndex = 11
        Label5.Text = "Address :"
        ' 
        ' txtboxTagline
        ' 
        txtboxTagline.Location = New System.Drawing.Point(94, 16)
        txtboxTagline.Name = "txtboxTagline"
        txtboxTagline.Size = New System.Drawing.Size(575, 27)
        txtboxTagline.TabIndex = 10
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New System.Drawing.Point(8, 21)
        Label4.Name = "Label4"
        Label4.Size = New System.Drawing.Size(72, 21)
        Label4.TabIndex = 9
        Label4.Text = "Tagline :"
        ' 
        ' contactPage
        ' 
        contactPage.Controls.Add(companyWebsite)
        contactPage.Controls.Add(Label19)
        contactPage.Controls.Add(companyEmail2)
        contactPage.Controls.Add(companyEmail1)
        contactPage.Controls.Add(Label18)
        contactPage.Controls.Add(companyMobile2)
        contactPage.Controls.Add(companyMobile1)
        contactPage.Controls.Add(Label17)
        contactPage.Controls.Add(companyPhone)
        contactPage.Controls.Add(Label16)
        contactPage.Location = New System.Drawing.Point(4, 36)
        contactPage.Name = "contactPage"
        contactPage.Padding = New System.Windows.Forms.Padding(3)
        contactPage.Size = New System.Drawing.Size(701, 464)
        contactPage.TabIndex = 4
        contactPage.Text = "Contact"
        contactPage.UseVisualStyleBackColor = True
        ' 
        ' companyWebsite
        ' 
        companyWebsite.Location = New System.Drawing.Point(95, 189)
        companyWebsite.MaxLength = 10
        companyWebsite.Name = "companyWebsite"
        companyWebsite.Size = New System.Drawing.Size(207, 27)
        companyWebsite.TabIndex = 9
        ' 
        ' Label19
        ' 
        Label19.AutoSize = True
        Label19.Location = New System.Drawing.Point(13, 192)
        Label19.Name = "Label19"
        Label19.Size = New System.Drawing.Size(73, 21)
        Label19.TabIndex = 8
        Label19.Text = "Website"
        ' 
        ' companyEmail2
        ' 
        companyEmail2.Location = New System.Drawing.Point(308, 133)
        companyEmail2.MaxLength = 350
        companyEmail2.Name = "companyEmail2"
        companyEmail2.Size = New System.Drawing.Size(207, 27)
        companyEmail2.TabIndex = 7
        ' 
        ' companyEmail1
        ' 
        companyEmail1.Location = New System.Drawing.Point(95, 133)
        companyEmail1.MaxLength = 350
        companyEmail1.Name = "companyEmail1"
        companyEmail1.Size = New System.Drawing.Size(207, 27)
        companyEmail1.TabIndex = 6
        ' 
        ' Label18
        ' 
        Label18.AutoSize = True
        Label18.Location = New System.Drawing.Point(13, 133)
        Label18.Name = "Label18"
        Label18.Size = New System.Drawing.Size(51, 21)
        Label18.TabIndex = 5
        Label18.Text = "Email"
        ' 
        ' companyMobile2
        ' 
        companyMobile2.Location = New System.Drawing.Point(241, 75)
        companyMobile2.MaxLength = 10
        companyMobile2.Name = "companyMobile2"
        companyMobile2.Size = New System.Drawing.Size(125, 27)
        companyMobile2.TabIndex = 4
        ' 
        ' companyMobile1
        ' 
        companyMobile1.Location = New System.Drawing.Point(95, 75)
        companyMobile1.MaxLength = 10
        companyMobile1.Name = "companyMobile1"
        companyMobile1.Size = New System.Drawing.Size(125, 27)
        companyMobile1.TabIndex = 3
        ' 
        ' Label17
        ' 
        Label17.AutoSize = True
        Label17.Location = New System.Drawing.Point(13, 75)
        Label17.Name = "Label17"
        Label17.Size = New System.Drawing.Size(62, 21)
        Label17.TabIndex = 2
        Label17.Text = "Mobile"
        ' 
        ' companyPhone
        ' 
        companyPhone.Location = New System.Drawing.Point(95, 20)
        companyPhone.MaxLength = 10
        companyPhone.Name = "companyPhone"
        companyPhone.Size = New System.Drawing.Size(125, 27)
        companyPhone.TabIndex = 1
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.Location = New System.Drawing.Point(13, 20)
        Label16.Name = "Label16"
        Label16.Size = New System.Drawing.Size(60, 21)
        Label16.TabIndex = 0
        Label16.Text = "Phone"
        ' 
        ' statuaryPage
        ' 
        statuaryPage.Controls.Add(DataGridView1)
        statuaryPage.Location = New System.Drawing.Point(4, 36)
        statuaryPage.Name = "statuaryPage"
        statuaryPage.Padding = New System.Windows.Forms.Padding(3)
        statuaryPage.Size = New System.Drawing.Size(701, 464)
        statuaryPage.TabIndex = 1
        statuaryPage.Text = "Statutory"
        statuaryPage.UseVisualStyleBackColor = True
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Column1, Statuary, licenseNumber, licenseFrom, licenseTo, licenseproof})
        DataGridView1.Dock = System.Windows.Forms.DockStyle.Fill
        DataGridView1.Location = New System.Drawing.Point(3, 3)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New System.Drawing.Size(695, 458)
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
        licenseNumber.Width = 200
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
        licenseproof.Width = 125
        ' 
        ' bankPage
        ' 
        bankPage.Controls.Add(bankAdd)
        bankPage.Controls.Add(Label14)
        bankPage.Controls.Add(RichTextBox1)
        bankPage.Controls.Add(TextBox1)
        bankPage.Controls.Add(Label13)
        bankPage.Controls.Add(companyAccount)
        bankPage.Controls.Add(Label12)
        bankPage.Controls.Add(DataGridView2)
        bankPage.Controls.Add(companyBank)
        bankPage.Controls.Add(Label11)
        bankPage.Location = New System.Drawing.Point(4, 36)
        bankPage.Name = "bankPage"
        bankPage.Padding = New System.Windows.Forms.Padding(3)
        bankPage.Size = New System.Drawing.Size(701, 464)
        bankPage.TabIndex = 2
        bankPage.Text = "Bank"
        bankPage.UseVisualStyleBackColor = True
        ' 
        ' bankAdd
        ' 
        bankAdd.Location = New System.Drawing.Point(568, 125)
        bankAdd.Name = "bankAdd"
        bankAdd.Padding = New System.Windows.Forms.Padding(2)
        bankAdd.Size = New System.Drawing.Size(94, 40)
        bankAdd.TabIndex = 20
        bankAdd.Text = "&Add"
        bankAdd.UseVisualStyleBackColor = True
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Location = New System.Drawing.Point(13, 69)
        Label14.Name = "Label14"
        Label14.Size = New System.Drawing.Size(74, 21)
        Label14.TabIndex = 8
        Label14.Text = "Address"
        ' 
        ' RichTextBox1
        ' 
        RichTextBox1.Location = New System.Drawing.Point(93, 69)
        RichTextBox1.Name = "RichTextBox1"
        RichTextBox1.Size = New System.Drawing.Size(236, 96)
        RichTextBox1.TabIndex = 7
        RichTextBox1.Text = ""
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New System.Drawing.Point(428, 69)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New System.Drawing.Size(234, 27)
        TextBox1.TabIndex = 6
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Location = New System.Drawing.Point(346, 69)
        Label13.Name = "Label13"
        Label13.Size = New System.Drawing.Size(53, 21)
        Label13.TabIndex = 5
        Label13.Text = "IFSC :"
        ' 
        ' companyAccount
        ' 
        companyAccount.Location = New System.Drawing.Point(428, 27)
        companyAccount.Name = "companyAccount"
        companyAccount.Size = New System.Drawing.Size(234, 27)
        companyAccount.TabIndex = 4
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Location = New System.Drawing.Point(346, 30)
        Label12.Name = "Label12"
        Label12.Size = New System.Drawing.Size(76, 21)
        Label12.TabIndex = 3
        Label12.Text = "Account"
        ' 
        ' DataGridView2
        ' 
        DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView2.Dock = System.Windows.Forms.DockStyle.Bottom
        DataGridView2.Location = New System.Drawing.Point(3, 183)
        DataGridView2.Name = "DataGridView2"
        DataGridView2.RowHeadersWidth = 51
        DataGridView2.Size = New System.Drawing.Size(695, 278)
        DataGridView2.TabIndex = 2
        ' 
        ' companyBank
        ' 
        companyBank.FormattingEnabled = True
        companyBank.Location = New System.Drawing.Point(69, 27)
        companyBank.Name = "companyBank"
        companyBank.Size = New System.Drawing.Size(260, 29)
        companyBank.TabIndex = 1
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Location = New System.Drawing.Point(13, 30)
        Label11.Name = "Label11"
        Label11.Size = New System.Drawing.Size(57, 21)
        Label11.TabIndex = 0
        Label11.Text = "Bank :"
        ' 
        ' formatPage
        ' 
        formatPage.Controls.Add(financialyearselection)
        formatPage.Controls.Add(Label10)
        formatPage.Controls.Add(empPrefix)
        formatPage.Controls.Add(Label9)
        formatPage.Controls.Add(companyInitials)
        formatPage.Controls.Add(Label8)
        formatPage.Location = New System.Drawing.Point(4, 36)
        formatPage.Name = "formatPage"
        formatPage.Padding = New System.Windows.Forms.Padding(3)
        formatPage.Size = New System.Drawing.Size(701, 464)
        formatPage.TabIndex = 3
        formatPage.Text = "Formats"
        formatPage.UseVisualStyleBackColor = True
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
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New System.Drawing.Point(13, 159)
        Label10.Name = "Label10"
        Label10.Size = New System.Drawing.Size(116, 21)
        Label10.TabIndex = 4
        Label10.Text = "Financial Year"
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
        ' companyInitials
        ' 
        companyInitials.Location = New System.Drawing.Point(95, 25)
        companyInitials.MaxLength = 4
        companyInitials.Name = "companyInitials"
        companyInitials.Size = New System.Drawing.Size(125, 27)
        companyInitials.TabIndex = 1
        companyInitials.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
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
        ' savebtn
        ' 
        savebtn.Location = New System.Drawing.Point(624, 649)
        savebtn.Name = "savebtn"
        savebtn.Padding = New System.Windows.Forms.Padding(2)
        savebtn.Size = New System.Drawing.Size(94, 40)
        savebtn.TabIndex = 26
        savebtn.Text = "Sa&ve"
        savebtn.UseVisualStyleBackColor = True
        ' 
        ' cancelbtn
        ' 
        cancelbtn.Location = New System.Drawing.Point(524, 649)
        cancelbtn.Name = "cancelbtn"
        cancelbtn.Padding = New System.Windows.Forms.Padding(2)
        cancelbtn.Size = New System.Drawing.Size(94, 40)
        cancelbtn.TabIndex = 27
        cancelbtn.Text = "C&ancel"
        cancelbtn.UseVisualStyleBackColor = True
        ' 
        ' CompanyCreation
        ' 
        AcceptButton = savebtn
        AutoScaleDimensions = New System.Drawing.SizeF(10F, 21F)
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        CancelButton = cancelbtn
        ClientSize = New System.Drawing.Size(738, 703)
        Controls.Add(savebtn)
        Controls.Add(cancelbtn)
        Controls.Add(companyProfile)
        Controls.Add(txtboxcompanyLegalName)
        Controls.Add(Label3)
        Controls.Add(Panel1)
        Font = New System.Drawing.Font("Ubuntu", 10F)
        Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Name = "CompanyCreation"
        Text = "CompanyCreation"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        companyProfile.ResumeLayout(False)
        profilePage.ResumeLayout(False)
        profilePage.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        contactPage.ResumeLayout(False)
        contactPage.PerformLayout()
        statuaryPage.ResumeLayout(False)
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        bankPage.ResumeLayout(False)
        bankPage.PerformLayout()
        CType(DataGridView2, ComponentModel.ISupportInitialize).EndInit()
        formatPage.ResumeLayout(False)
        formatPage.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtboxcompanyLegalName As System.Windows.Forms.TextBox
    Friend WithEvents companyProfile As System.Windows.Forms.TabControl
    Friend WithEvents profilePage As System.Windows.Forms.TabPage
    Friend WithEvents statuaryPage As System.Windows.Forms.TabPage
    Friend WithEvents bankPage As System.Windows.Forms.TabPage
    Friend WithEvents formatPage As System.Windows.Forms.TabPage
    Friend WithEvents companyPIN As System.Windows.Forms.TextBox
    Friend WithEvents addressDistrict As System.Windows.Forms.ComboBox
    Friend WithEvents addressState As System.Windows.Forms.ComboBox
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
    Friend WithEvents DataGridView2 As System.Windows.Forms.DataGridView
    Friend WithEvents companyBank As System.Windows.Forms.ComboBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents companyAccount As System.Windows.Forms.TextBox
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents RichTextBox1 As System.Windows.Forms.RichTextBox
    Friend WithEvents TextBox1 As System.Windows.Forms.TextBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents bankAdd As System.Windows.Forms.Button
    Friend WithEvents cancelbtn As System.Windows.Forms.Button
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents contactPage As System.Windows.Forms.TabPage
    Friend WithEvents companyEmail2 As System.Windows.Forms.TextBox
    Friend WithEvents companyEmail1 As System.Windows.Forms.TextBox
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents companyMobile2 As System.Windows.Forms.TextBox
    Friend WithEvents companyMobile1 As System.Windows.Forms.TextBox
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents companyPhone As System.Windows.Forms.TextBox
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents companyWebsite As System.Windows.Forms.TextBox
    Friend WithEvents Label19 As System.Windows.Forms.Label
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents savebtn As System.Windows.Forms.Button
    Friend WithEvents companyStartDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label20 As System.Windows.Forms.Label
    'Friend WithEvents cancelbtn As System.Windows.Forms.Button
End Class
