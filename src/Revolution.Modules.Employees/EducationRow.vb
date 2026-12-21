''' <summary>One qualification of an employee (mst.EmployeeEducation). Year and result are optional.</summary>
Public NotInheritable Class EducationRow
    Public Property Qualification As String = String.Empty
    Public Property Institute As String = String.Empty
    Public Property BoardOrUniversity As String = String.Empty
    Public Property PassYear As Integer?
    Public Property Result As String = String.Empty
End Class
