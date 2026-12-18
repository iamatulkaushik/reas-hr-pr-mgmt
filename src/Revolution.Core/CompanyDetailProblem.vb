''' <summary>One problem found in the company details: the field key (the property name of NewCompanyDetails, "State" for the state) and the message.</summary>
Public NotInheritable Class CompanyDetailProblem
    Public Sub New(field As String, message As String)
        Me.Field = field
        Me.Message = message
    End Sub

    Public ReadOnly Property Field As String
    Public ReadOnly Property Message As String
End Class
