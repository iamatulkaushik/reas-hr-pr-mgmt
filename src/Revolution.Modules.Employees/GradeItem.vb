''' <summary>A grade of the company, read only here (the import matches it by name or code).</summary>
Public NotInheritable Class GradeItem
    Public Property GradeId As Integer
    Public Property Code As String = String.Empty
    Public Property Name As String = String.Empty
    Public Property Level As Integer
    Public Property IsActive As Boolean = True
End Class
