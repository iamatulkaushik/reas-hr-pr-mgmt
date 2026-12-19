''' <summary>What payroll says about a proposed exit date: Blocked when a Locked or Paid run the employee is in holds the date, and a Warning when a run that is still open holds it.</summary>
Public NotInheritable Class ExitAdvice
    Public Sub New(blocked As String, warning As String)
        Me.Blocked = If(blocked, String.Empty)
        Me.Warning = If(warning, String.Empty)
    End Sub

    Public ReadOnly Property Blocked As String
    Public ReadOnly Property Warning As String
    Public ReadOnly Property IsBlocked As Boolean
        Get
            Return Blocked.Length > 0
        End Get
    End Property
End Class
