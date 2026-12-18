''' <summary>A state of the shared reference list (mst.State) for a drop-down. The id is the GST state code.</summary>
Public NotInheritable Class StateOption
    Public Sub New(stateId As Integer, name As String)
        Me.StateId = stateId
        Me.Name = name
    End Sub

    Public ReadOnly Property StateId As Integer
    Public ReadOnly Property Name As String

    Public Overrides Function ToString() As String
        Return Name
    End Function
End Class
