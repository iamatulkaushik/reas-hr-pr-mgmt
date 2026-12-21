''' <summary>One kind of record that stops an employee being deleted, with how many there are. Never a value.</summary>
Public NotInheritable Class DeleteBlocker
    Public Sub New(kind As String, count As Integer)
        Me.Kind = kind
        Me.Count = count
    End Sub

    Public ReadOnly Property Kind As String
    Public ReadOnly Property Count As Integer
End Class
