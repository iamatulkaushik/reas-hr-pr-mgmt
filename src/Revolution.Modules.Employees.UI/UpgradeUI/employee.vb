Imports System.Windows.Forms
Imports Revolution.Modules.Employees

''' <summary>Adds one employee. Only what the database stores can be typed. Changes to an existing employee stay on the Employee screen.</summary>
Public Class employee
    Private ReadOnly _services As EmployeesServices
    Private ReadOnly _canEdit As Boolean
    Private ReadOnly _education As New List(Of EducationRow)()
    Private ReadOnly _family As New List(Of FamilyMember)()
    Private _departments As IReadOnlyList(Of DepartmentItem) = New List(Of DepartmentItem)()

    Public Sub New(services As EmployeesServices, canEdit As Boolean)
        InitializeComponent()
        _services = services
        _canEdit = canEdit
        savebtn.Enabled = canEdit
        For Each unused In New Control() {employeeMother, isActive, empCode, employeeAddress, employeeState, employeeDistrict, employeePIN,
                employeeTempaddress, employeeTempState, employeeTempDistrict, employeeTempPIN, employeeTempNationality, employeeEmergencyContact,
                leaveReason, retirementDate, exitDate, employmentStart, employmentEnd, paymentType, employeeESIDOJ, employeeLabour, employeeLWFDate,
                employeeBank, TabPage4, TabPage2}
            unused.Enabled = False
        Next
        For Each box In {employeeAadhar, employeePAN, employeeUAN, employeeESIIP, employeeBankAc, employeeIFSC, employeeMemberID}
            box.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals
        Next
        ' A date counts only when its box is ticked.
        For Each picker In {employeeEPFDOJ, familyDOB, educationPassYear}
            picker.ShowCheckBox = True
            picker.Checked = False
        Next
        educationPassYear.Format = DateTimePickerFormat.Custom
        educationPassYear.CustomFormat = "yyyy"
        educationResult.DropDownStyle = ComboBoxStyle.DropDownList
        familyRelation.Items.Clear()
        familyRelation.Items.AddRange(New Object() {"Father", "Mother", "Son", "Daughter", "Husband", "Wife", "Grand-Son", "Grand-Daughter",
                                                    "Son-in-law", "Daughter-in-law", "Legal Guardian"})
        familyResiding.Checked = True
        SetUpGrid(educationGrid, "Qualification", "Institute", "Board / University", "Year", "Result")
        SetUpGrid(FamilyGrid, "Name", "Relation", "Date of birth", "Dependent", "Residing")
    End Sub

    Private Shared Sub SetUpGrid(grid As DataGridView, ParamArray headers As String())
        grid.ReadOnly = True
        grid.AllowUserToAddRows = False
        grid.RowHeadersVisible = False
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        For Each header In headers
            grid.Columns.Add(header, header)
        Next
    End Sub

    Private Sub employee_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FieldLayout.Bind(employeeGender, EmployeeLookups.Genders)
        FieldLayout.Bind(employeemaritalstatus, FieldLayout.WithBlank(EmployeeLookups.MaritalStatuses))
        FieldLayout.Bind(employmentType, EmployeeLookups.EmploymentTypes)
        Dim branches = _services.Factories.List(True)
        Dim departments = _services.Departments.List(Nothing, True)
        Dim designations = _services.Designations.List(True)
        If Not branches.Succeeded OrElse Not departments.Succeeded OrElse Not designations.Succeeded Then
            Warn("Could not load the branch, department and designation lists.")
            savebtn.Enabled = False
            Return
        End If
        _departments = departments.Value
        FieldLayout.Bind(employeeDesignation, FieldLayout.WithBlank(
            designations.Value.Select(Function(d) New KeyValuePair(Of Integer, String)(d.DesignationId, d.Name))))
        FieldLayout.Bind(employeeBranch, branches.Value.Select(Function(f) New KeyValuePair(Of Integer, String)(f.FactoryId, f.Name)))
        FillDepartments()
    End Sub

    Private Sub FillDepartments() Handles employeeBranch.SelectionChangeCommitted
        Dim branchId = FieldLayout.IntValue(employeeBranch)
        FieldLayout.Bind(employeeDepartment, FieldLayout.WithBlank(
            _departments.Where(Function(d) d.FactoryId = branchId).Select(Function(d) New KeyValuePair(Of Integer, String)(d.DepartmentId, d.Name))))
    End Sub

    Private Sub educationAdd_Click(sender As Object, e As EventArgs) Handles educationAdd.Click
        If String.IsNullOrWhiteSpace(employeeQualification.Text) Then
            Warn("Enter the qualification.")
            Return
        End If
        Dim row As New EducationRow With {
            .Qualification = employeeQualification.Text.Trim(),
            .Institute = educationInstitute.Text.Trim(),
            .BoardOrUniversity = educationBoardUniver.Text.Trim(),
            .PassYear = If(educationPassYear.Checked, CType(educationPassYear.Value.Year, Integer?), Nothing),
            .Result = educationResult.Text}
        _education.Add(row)
        educationGrid.Rows.Add(row.Qualification, row.Institute, row.BoardOrUniversity, row.PassYear, row.Result)
        employeeQualification.Clear()
        educationInstitute.Clear()
        educationBoardUniver.Clear()
    End Sub

    Private Sub familyadd_Click(sender As Object, e As EventArgs) Handles familyadd.Click
        If String.IsNullOrWhiteSpace(familyName.Text) OrElse String.IsNullOrWhiteSpace(familyRelation.Text) Then
            Warn("Enter the family member's name and relation.")
            Return
        End If
        Dim member As New FamilyMember With {
            .Name = familyName.Text.Trim(),
            .Relation = familyRelation.Text.Trim(),
            .DateOfBirth = If(familyDOB.Checked, CType(familyDOB.Value.Date, Date?), Nothing),
            .IsDependent = famlyDependent.Checked,
            .IsResiding = familyResiding.Checked}
        _family.Add(member)
        FamilyGrid.Rows.Add(member.Name, member.Relation, member.DateOfBirth?.ToString("dd-MM-yyyy"),
                            If(member.IsDependent, "Yes", "No"), If(member.IsResiding, "Yes", "No"))
        familyName.Clear()
    End Sub

    Private Sub savebtn_Click(sender As Object, e As EventArgs) Handles savebtn.Click
        If Not _canEdit Then Return
        Dim draft As New EmployeeDraft With {
            .FullName = employeeName.Text.Trim(),
            .DateOfBirth = birthDate.Value.Date,
            .JoinDate = employeeDOJ.Value.Date,
            .Mobile = employeeMobile.Text.Trim(),
            .Pan = employeePAN.Text.Trim(),
            .Aadhaar = employeeAadhar.Text.Trim(),
            .Uan = employeeUAN.Text.Trim(),
            .EsiIp = employeeESIIP.Text.Trim(),
            .BankAccount = employeeBankAc.Text.Trim(),
            .Ifsc = employeeIFSC.Text.Trim()}
        Dim placement As New EmployeePlacement With {
            .Gender = Convert.ToString(employeeGender.SelectedValue),
            .FatherOrSpouseName = employeeFather.Text.Trim(),
            .EmploymentTypeId = FieldLayout.IntValue(employmentType),
            .FactoryId = FieldLayout.IntValue(employeeBranch),
            .DepartmentId = FieldLayout.OptionalValue(employeeDepartment),
            .DesignationId = FieldLayout.OptionalValue(employeeDesignation),
            .MaritalStatusId = FieldLayout.OptionalValue(employeemaritalstatus),
            .Nationality = employeeNationality.Text.Trim(),
            .Email = employeeEmail.Text.Trim()}
        Dim result = _services.Employees.Create(draft, placement)
        If Not result.Succeeded Then
            Warn(result.Message)
            Return
        End If
        ' The employee now exists, so the form closes whatever the later parts report: saving again would add a second one.
        savebtn.Enabled = False
        Dim notes As New List(Of String) From {$"Employee {result.Value.EmpCode} saved."}
        If result.Value.IdWarning.Length > 0 Then notes.Add(result.Value.IdWarning)
        Try
            SaveDetails(result.Value.EmployeeId, notes)
        Catch ex As Exception
            notes.Add("Some details could not be saved. Check them on the Employee screen.")
        End Try
        Warn(String.Join(Environment.NewLine, notes))
        Close()
    End Sub

    Private Sub SaveDetails(employeeId As Integer, notes As List(Of String))
        Dim current = _services.Statutory.GetFlags(employeeId)
        If current.Succeeded Then
            Dim flags = current.Value
            flags.PtApplicable = EmployeePT.Checked
            flags.HigherWageOption = employeeEPFHigher.Checked
            flags.IsInternationalWorker = employeeInterWorker.Checked
            flags.PfNumber = employeeMemberID.Text.Trim()
            flags.IsEpfMember = flags.IsEpfMember OrElse flags.PfNumber.Length > 0 OrElse employeeUAN.Text.Trim().Length > 0
            flags.IsEsiMember = flags.IsEsiMember OrElse employeeESIIP.Text.Trim().Length > 0
            If employeeEPFDOJ.Checked Then flags.EpfJoinDate = employeeEPFDOJ.Value.Date
            Dim saved = _services.Statutory.SaveFlags(employeeId, flags)
            If Not saved.Succeeded Then notes.Add("Statutory: " & saved.Message)
        Else
            notes.Add("Statutory: " & current.Message)
        End If
        If _education.Count > 0 Then
            Dim saved = _services.Education.Save(employeeId, _education)
            If Not saved.Succeeded Then notes.Add("Education: " & saved.Message)
        End If
        For Each member In _family
            Dim saved = _services.Family.SaveFamily(employeeId, member)
            If Not saved.Succeeded Then notes.Add($"Family ({member.Name}): {saved.Message}")
        Next
    End Sub

    Private Sub cancelbtn_Click(sender As Object, e As EventArgs) Handles cancelbtn.Click
        Close()
    End Sub

    Private Sub Warn(text As String)
        MessageBox.Show(Me, text, "Employee", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
End Class
