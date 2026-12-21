''' <summary>What Process returns: how many employees were calculated, and the notes the screen shows afterwards. Nothing is kept on the service between calls.</summary>
Public NotInheritable Class ProcessOutcome
    Public Sub New(lineCount As Integer, tdsWarnings As IReadOnlyList(Of String), recoveryNotes As IReadOnlyList(Of String))
        Me.LineCount = lineCount
        Me.TdsWarnings = If(tdsWarnings, New List(Of String)())
        Me.RecoveryNotes = If(recoveryNotes, New List(Of String)())
    End Sub

    Public ReadOnly Property LineCount As Integer

    ''' <summary>Employees whose tax pay could not cover, by code.</summary>
    Public ReadOnly Property TdsWarnings As IReadOnlyList(Of String)

    ''' <summary>Employees with an overpaid arrears claim who have no pay in the period, by code. Their claims stay Open.</summary>
    Public ReadOnly Property RecoveryNotes As IReadOnlyList(Of String)
End Class
