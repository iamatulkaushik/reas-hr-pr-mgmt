''' <summary>Education rows through mst.usp_EmployeeEducation_* (Phase 3b). Saved as a whole for the employee.</summary>
Public Interface IEmployeeEducationRepository
    Function List(employeeId As Integer) As IReadOnlyList(Of EducationRow)

    ''' <summary>Replaces all the employee's rows in one transaction, in the order given.</summary>
    Sub Replace(employeeId As Integer, rows As IReadOnlyList(Of EducationRow))
End Interface
