Imports System.Data
Imports Microsoft.Data.SqlClient
Imports Revolution.Core

''' <summary>Calls mst.usp_Ref_List, mst.usp_Ref_Save and mst.usp_BankFileFormat_Get.</summary>
Public NotInheritable Class SqlReferenceSetupRepository
    Implements IReferenceSetupRepository

    Private ReadOnly _factory As IConnectionFactory

    Public Sub New(factory As IConnectionFactory)
        If factory Is Nothing Then Throw New ArgumentNullException(NameOf(factory))
        _factory = factory
    End Sub

    Public Function List(kind As String, parentId As Integer?) As DataTable Implements IReferenceSetupRepository.List
        Using conn = _factory.Open()
            Using cmd = StoredProcedure.CreateCommand(conn, "mst.usp_Ref_List")
                cmd.Parameters.Add("@Kind", SqlDbType.NVarChar, 10).Value = kind
                cmd.Parameters.Add("@ParentID", SqlDbType.Int).Value = If(parentId.HasValue, CObj(parentId.Value), DBNull.Value)
                Using reader = cmd.ExecuteReader()
                    Dim table As New DataTable()
                    table.Load(reader)
                    Return table
                End Using
            End Using
        End Using
    End Function

    Public Function Save(kind As String, id As Integer?, isNew As Boolean, parentId As Integer?, name As String, code As String,
                         isActive As Boolean, content As Byte()) As String Implements IReferenceSetupRepository.Save
        Try
            Using conn = _factory.Open()
                Using cmd = StoredProcedure.CreateCommand(conn, "mst.usp_Ref_Save")
                    cmd.Parameters.Add("@Kind", SqlDbType.NVarChar, 10).Value = kind
                    cmd.Parameters.Add("@ID", SqlDbType.Int).Value = If(id.HasValue, CObj(id.Value), DBNull.Value)
                    cmd.Parameters.Add("@IsNew", SqlDbType.Bit).Value = isNew
                    cmd.Parameters.Add("@ParentID", SqlDbType.Int).Value = If(parentId.HasValue, CObj(parentId.Value), DBNull.Value)
                    cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 150).Value = name
                    cmd.Parameters.Add("@Code", SqlDbType.NVarChar, 200).Value = If(String.IsNullOrEmpty(code), CObj(DBNull.Value), code)
                    cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = isActive
                    cmd.Parameters.Add("@Content", SqlDbType.VarBinary, -1).Value = If(content Is Nothing, CObj(DBNull.Value), content)
                    cmd.ExecuteNonQuery()
                    Return String.Empty
                End Using
            End Using
        Catch ex As SqlException When ex.Number >= 51070 AndAlso ex.Number <= 51073
            Return ex.Message
        Catch ex As SqlException When ex.Number = 2627 OrElse ex.Number = 2601
            Return "That name or code already exists."
        End Try
    End Function

    Public Function GetFile(formatId As Integer) As Byte() Implements IReferenceSetupRepository.GetFile
        Using conn = _factory.Open()
            Using cmd = StoredProcedure.CreateCommand(conn, "mst.usp_BankFileFormat_Get")
                cmd.Parameters.Add("@FormatID", SqlDbType.Int).Value = formatId
                Return TryCast(cmd.ExecuteScalar(), Byte())
            End Using
        End Using
    End Function
End Class
