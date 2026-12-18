''' <summary>A section of a department, read only here (the import matches it by name or code).</summary>
Public NotInheritable Class SectionItem
    Public Property SectionId As Integer
    Public Property DepartmentId As Integer
    Public Property Code As String = String.Empty
    Public Property Name As String = String.Empty
    Public Property IsActive As Boolean = True
End Class
