Imports System.Data
Imports System.Text.Json
Imports Microsoft.Data.SqlClient
Imports Revolution.Data

''' <summary>Education storage through stored procedures. Tenant context comes from IConnectionFactory.</summary>
Public NotInheritable Class SqlEmployeeEducationRepository
    Implements IEmployeeEducationRepository

    Private ReadOnly _factory As IConnectionFactory

    Public Sub New(factory As IConnectionFactory)
        If factory Is Nothing Then Throw New ArgumentNullException(NameOf(factory))
        _factory = factory
    End Sub

    Public Function List(employeeId As Integer) As IReadOnlyList(Of EducationRow) Implements IEmployeeEducationRepository.List
        Dim rows As New List(Of EducationRow)()
        EmployeeSql.Run(Sub()
                            Using conn = _factory.Open()
                                Using cmd = StoredProcedure.CreateCommand(conn, "mst.usp_EmployeeEducation_List")
                                    cmd.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = employeeId
                                    Using reader = cmd.ExecuteReader()
                                        While reader.Read()
                                            rows.Add(ReadRow(reader))
                                        End While
                                    End Using
                                End Using
                            End Using
                        End Sub)
        Return rows
    End Function

    Public Sub Replace(employeeId As Integer, rows As IReadOnlyList(Of EducationRow)) Implements IEmployeeEducationRepository.Replace
        Dim items As New List(Of Object)()
        For index As Integer = 0 To rows.Count - 1
            Dim row As EducationRow = rows(index)
            items.Add(New With {.No = index + 1, .Qualification = row.Qualification, .Institute = NullIfEmpty(row.Institute),
                                .BoardOrUniversity = NullIfEmpty(row.BoardOrUniversity), .PassYear = row.PassYear, .Result = NullIfEmpty(row.Result)})
        Next
        Dim json As String = JsonSerializer.Serialize(items)
        EmployeeSql.Run(Sub()
                            Using conn = _factory.Open()
                                Using cmd = StoredProcedure.CreateCommand(conn, "mst.usp_EmployeeEducation_Replace")
                                    cmd.Parameters.Add("@EmployeeID", SqlDbType.Int).Value = employeeId
                                    cmd.Parameters.Add("@RowsJson", SqlDbType.NVarChar, -1).Value = json
                                    cmd.ExecuteNonQuery()
                                End Using
                            End Using
                        End Sub)
    End Sub

    Private Shared Function NullIfEmpty(text As String) As String
        Return If(String.IsNullOrWhiteSpace(text), Nothing, text.Trim())
    End Function

    Private Shared Function ReadRow(reader As SqlDataReader) As EducationRow
        Dim year As Integer = reader.GetOrdinal("PassYear")
        Return New EducationRow With {
            .Qualification = reader.GetString(reader.GetOrdinal("Qualification")),
            .Institute = If(reader.IsDBNull(reader.GetOrdinal("Institute")), String.Empty, reader.GetString(reader.GetOrdinal("Institute"))),
            .BoardOrUniversity = If(reader.IsDBNull(reader.GetOrdinal("BoardOrUniversity")), String.Empty, reader.GetString(reader.GetOrdinal("BoardOrUniversity"))),
            .PassYear = If(reader.IsDBNull(year), CType(Nothing, Integer?), CType(reader.GetInt16(year), Integer?)),
            .Result = If(reader.IsDBNull(reader.GetOrdinal("Result")), String.Empty, reader.GetString(reader.GetOrdinal("Result")))}
    End Function
End Class
