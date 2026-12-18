Imports Revolution.Core

''' <summary>
''' The columns of the Multiple Employee and Bulk Import Employee list (ADR 0025, work order phase3b-plan-sigma.md section 2). The required columns are what the single screen refuses to save without.
''' Section and Grade are matched by name or code against the existing masters (there are no screens for them yet): blank is allowed, an unknown name is a row error. Salary is not part of the import.
''' </summary>
Public NotInheritable Class EmployeeBulkTemplate
    Private Sub New()
    End Sub

    Public Const TemplateName As String = "Employees"
    Public Const ColName As String = "Full Name"
    Public Const ColDob As String = "Date of Birth"
    Public Const ColJoin As String = "Date of Joining"
    Public Const ColGender As String = "Gender"
    Public Const ColEmployment As String = "Employment Type"
    Public Const ColWorker As String = "Worker Type"
    Public Const ColPay As String = "Pay Type"
    Public Const ColUnit As String = "Unit"
    Public Const ColFather As String = "Father or Spouse Name"
    Public Const ColDepartment As String = "Department"
    Public Const ColSection As String = "Section"
    Public Const ColDesignation As String = "Designation"
    Public Const ColGrade As String = "Grade"
    Public Const ColMarital As String = "Marital Status"
    Public Const ColNationality As String = "Nationality"
    Public Const ColMobile As String = "Mobile"
    Public Const ColEmail As String = "Email"
    Public Const ColPan As String = "PAN"
    Public Const ColAadhaar As String = "Aadhaar"
    Public Const ColUan As String = "UAN"
    Public Const ColEsiIp As String = "ESI IP No"
    Public Const ColAccount As String = "Bank Account"
    Public Const ColIfsc As String = "IFSC"

    Public Shared Function Build() As ImportTemplate
        Return New ImportTemplate(TemplateName, New List(Of ImportColumn) From {
            New ImportColumn(ColName, True, "Up to 100 characters.", "Ravi Kumar", {"Name", "Employee Name"}),
            New ImportColumn(ColDob, True, "dd/mm/yyyy, in the past, at least 14 years before joining.", "15/08/1995", {"DOB"}),
            New ImportColumn(ColJoin, True, "dd/mm/yyyy.", "01/04/2026", {"Joining Date", "DOJ"}),
            New ImportColumn(ColGender, True, "Male, Female or Other (or M, F, O).", "Male", {"Sex"}),
            New ImportColumn(ColEmployment, True, "Permanent, Contract, Fixed term, Casual, Apprentice or Trainee.", "Permanent"),
            New ImportColumn(ColWorker, True, "Worker, Staff or Manager.", "Worker"),
            New ImportColumn(ColPay, True, "Daily wage or Monthly salary.", "Monthly salary"),
            New ImportColumn(ColUnit, True, "A unit code or name of this company.", "Unit 1", {"Factory", "Branch"}),
            New ImportColumn(ColFather, False, "Father or spouse name.", "Mohan Kumar"),
            New ImportColumn(ColDepartment, False, "Name or code from the unit's departments.", "Stitching"),
            New ImportColumn(ColSection, False, "Name or code from the department's sections. Needs a Department.", "Line A"),
            New ImportColumn(ColDesignation, False, "Name or code from the designations.", "Operator"),
            New ImportColumn(ColGrade, False, "Name or code from the grades.", "G1"),
            New ImportColumn(ColMarital, False, "Single, Married, Widowed or Divorced.", "Single"),
            New ImportColumn(ColNationality, False, "Leave empty for Indian.", "Indian"),
            New ImportColumn(ColMobile, False, "10 digits starting 6 to 9.", "9876543210", {"Mobile No"}),
            New ImportColumn(ColEmail, False, "Email address.", "ravi@example.com"),
            New ImportColumn(ColPan, False, "As the single screen checks it; spaces and hyphens are allowed.", ""),
            New ImportColumn(ColAadhaar, False, "As the single screen checks it; spaces and hyphens are allowed.", ""),
            New ImportColumn(ColUan, False, "As the single screen checks it; spaces and hyphens are allowed.", ""),
            New ImportColumn(ColEsiIp, False, "As the single screen checks it; spaces and hyphens are allowed.", ""),
            New ImportColumn(ColAccount, False, "Fill with IFSC, or leave both empty.", ""),
            New ImportColumn(ColIfsc, False, "Fill with Bank Account, or leave both empty.", "")})
    End Function
End Class
