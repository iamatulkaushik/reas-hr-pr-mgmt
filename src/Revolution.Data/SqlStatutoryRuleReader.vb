Imports System.Data
Imports Microsoft.Data.SqlClient

''' <summary>Calls stat.usp_RuleTable_List (read only).</summary>
Public NotInheritable Class SqlStatutoryRuleReader
    Private ReadOnly _factory As IConnectionFactory

    Public Sub New(factory As IConnectionFactory)
        If factory Is Nothing Then Throw New ArgumentNullException(NameOf(factory))
        _factory = factory
    End Sub

    Public Function Load(tableName As String) As DataTable
        Using conn = _factory.Open()
            Using cmd = StoredProcedure.CreateCommand(conn, "stat.usp_RuleTable_List")
                cmd.Parameters.Add("@TableName", SqlDbType.NVarChar, 40).Value = tableName
                Using reader = cmd.ExecuteReader()
                    Dim table As New DataTable()
                    table.Load(reader)
                    Return table
                End Using
            End Using
        End Using
    End Function
End Class
