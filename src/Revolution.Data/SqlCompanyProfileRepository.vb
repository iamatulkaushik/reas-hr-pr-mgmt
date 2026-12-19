Imports System.Data
Imports Microsoft.Data.SqlClient

''' <summary>Calls mst.usp_CompanyBasic_Get and mst.usp_CompanyBasic_Save on the open company's connection. The database raises 50065 and 50066 when the change is refused.</summary>
Public NotInheritable Class SqlCompanyProfileRepository
    Implements ICompanyProfileRepository

    Private ReadOnly _factory As IConnectionFactory

    Public Sub New(factory As IConnectionFactory)
        If factory Is Nothing Then Throw New ArgumentNullException(NameOf(factory))
        _factory = factory
    End Sub

    Public Function [Get]() As NewCompanyDetails Implements ICompanyProfileRepository.[Get]
        Using conn = _factory.Open()
            Using cmd = StoredProcedure.CreateCommand(conn, "mst.usp_CompanyBasic_Get")
                Using reader = cmd.ExecuteReader()
                    If Not reader.Read() Then
                        Return Nothing
                    End If
                    Return New NewCompanyDetails With {
                        .CompanyName = Text(reader, 0),
                        .LegalName = Text(reader, 1),
                        .AddressLine1 = Text(reader, 2),
                        .AddressLine2 = Text(reader, 3),
                        .City = Text(reader, 4),
                        .StateId = If(reader.IsDBNull(5), New Integer?(), New Integer?(Convert.ToInt32(reader.GetValue(5), Globalization.CultureInfo.InvariantCulture))),
                        .Pincode = Text(reader, 6),
                        .Pan = Text(reader, 7),
                        .Tan = Text(reader, 8),
                        .Gstin = Text(reader, 9),
                        .EpfEstablishmentCode = Text(reader, 10),
                        .EsiEmployerCode = Text(reader, 11),
                        .PtRegistrationNo = Text(reader, 12),
                        .EmployeeCodePrefix = Text(reader, 13)
                    }
                End Using
            End Using
        End Using
    End Function

    Public Function Save(details As NewCompanyDetails) As OperationResult Implements ICompanyProfileRepository.Save
        Try
            Using conn = _factory.Open()
                Using cmd = StoredProcedure.CreateCommand(conn, "mst.usp_CompanyBasic_Save")
                    cmd.Parameters.Add("@CompanyName", SqlDbType.NVarChar, 200).Value = details.CompanyName
                    cmd.Parameters.Add("@LegalName", SqlDbType.NVarChar, 200).Value = details.LegalName
                    AddText(cmd, "@AddressLine1", SqlDbType.NVarChar, 150, details.AddressLine1)
                    AddText(cmd, "@AddressLine2", SqlDbType.NVarChar, 150, details.AddressLine2)
                    AddText(cmd, "@City", SqlDbType.NVarChar, 100, details.City)
                    cmd.Parameters.Add("@StateID", SqlDbType.TinyInt).Value = If(details.StateId.HasValue, CObj(CByte(details.StateId.Value)), DBNull.Value)
                    AddText(cmd, "@Pincode", SqlDbType.Char, 6, details.Pincode)
                    AddText(cmd, "@Pan", SqlDbType.Char, 10, details.Pan)
                    AddText(cmd, "@Tan", SqlDbType.Char, 10, details.Tan)
                    AddText(cmd, "@Gstin", SqlDbType.Char, 15, details.Gstin)
                    AddText(cmd, "@EpfEstablishmentCode", SqlDbType.NVarChar, 30, details.EpfEstablishmentCode)
                    AddText(cmd, "@EsiEmployerCode", SqlDbType.Char, 17, details.EsiEmployerCode)
                    AddText(cmd, "@PtRegistrationNo", SqlDbType.NVarChar, 30, details.PtRegistrationNo)
                    AddText(cmd, "@EmployeeCodePrefix", SqlDbType.NVarChar, 10, details.EmployeeCodePrefix)
                    cmd.ExecuteNonQuery()
                    Return OperationResult.Ok()
                End Using
            End Using
        Catch ex As SqlException When ex.Number = 50065 OrElse ex.Number = 50066
            Return OperationResult.Fail(ex.Message)
        End Try
    End Function

    Public Function ListStates() As IReadOnlyList(Of StateOption) Implements ICompanyProfileRepository.ListStates
        Dim states As New List(Of StateOption)()
        Using conn = _factory.Open()
            Using cmd = StoredProcedure.CreateCommand(conn, "mst.usp_State_List")
                Using reader = cmd.ExecuteReader()
                    While reader.Read()
                        states.Add(New StateOption(Convert.ToInt32(reader.GetValue(0), Globalization.CultureInfo.InvariantCulture), reader.GetString(1)))
                    End While
                End Using
            End Using
        End Using
        Return states
    End Function

    Private Shared Function Text(reader As SqlDataReader, ordinal As Integer) As String
        Return If(reader.IsDBNull(ordinal), String.Empty, reader.GetString(ordinal).Trim())
    End Function

    Private Shared Sub AddText(cmd As SqlCommand, name As String, type As SqlDbType, size As Integer, value As String)
        cmd.Parameters.Add(name, type, size).Value = If(String.IsNullOrEmpty(value), CObj(DBNull.Value), value)
    End Sub
End Class
