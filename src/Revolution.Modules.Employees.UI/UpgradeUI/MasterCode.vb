''' <summary>The Designer forms have no Code box, so a new record gets the next free code: prefix plus three digits.</summary>
Friend Module MasterCode
    Friend Function NextCode(prefix As String, used As IEnumerable(Of String)) As String
        Dim taken As New HashSet(Of String)(used, StringComparer.OrdinalIgnoreCase)
        Dim number = 1
        While taken.Contains($"{prefix}{number:000}")
            number += 1
        End While
        Return $"{prefix}{number:000}"
    End Function
End Module
