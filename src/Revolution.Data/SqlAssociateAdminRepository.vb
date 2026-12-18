Imports System.Data
Imports Microsoft.Data.SqlClient

''' <summary>Calls the Associate-only procedures. The database raises 50030 to 50034 for an Associate check that fails; 2627 or 2601 means the user name exists.</summary>
Public NotInheritable Class SqlAssociateAdminRepository
    Implements IAssociateAdminRepository

    Private ReadOnly _factory As IConnectionFactory

    Public Sub New(factory As IConnectionFactory)
        _factory = factory
    End Sub

    Public Function CreateCompany(companyName As String) As OperationResult(Of Integer) Implements IAssociateAdminRepository.CreateCompany
        Try
            Using conn = _factory.Open()
                Using cmd = StoredProcedure.CreateCommand(conn, "sec.usp_Associate_CreateCompany")
                    cmd.Parameters.Add("@CompanyName", SqlDbType.NVarChar, 200).Value = companyName
                    Return OperationResult(Of Integer).Ok(Convert.ToInt32(cmd.ExecuteScalar()))
                End Using
            End Using
        Catch ex As SqlException When IsRuleError(ex)
            Return OperationResult(Of Integer).Fail(ex.Message)
        End Try
    End Function

    Public Function CreateCompany(details As NewCompanyDetails) As OperationResult(Of Integer) Implements IAssociateAdminRepository.CreateCompany
        Try
            Using conn = _factory.Open()
                Using cmd = StoredProcedure.CreateCommand(conn, "sec.usp_Associate_CreateCompanyWithProfile")
                    cmd.Parameters.Add("@CompanyName", SqlDbType.NVarChar, 200).Value = details.CompanyName
                    AddText(cmd, "@LegalName", SqlDbType.NVarChar, 200, details.LegalName)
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
                    Return OperationResult(Of Integer).Ok(Convert.ToInt32(cmd.ExecuteScalar()))
                End Using
            End Using
        Catch ex As SqlException When IsRuleError(ex)
            Return OperationResult(Of Integer).Fail(ex.Message)
        End Try
    End Function

    Public Function ListStates() As IReadOnlyList(Of StateOption) Implements IAssociateAdminRepository.ListStates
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

    Public Function CloseCompany(companyId As Integer, reason As String) As OperationResult Implements IAssociateAdminRepository.CloseCompany
        Try
            Using conn = _factory.Open()
                Using cmd = StoredProcedure.CreateCommand(conn, "sec.usp_Associate_CloseCompany")
                    cmd.Parameters.Add("@CompanyID", SqlDbType.Int).Value = companyId
                    cmd.Parameters.Add("@Reason", SqlDbType.NVarChar, 200).Value = reason
                    cmd.ExecuteNonQuery()
                    Return OperationResult.Ok()
                End Using
            End Using
        Catch ex As SqlException When IsRuleError(ex)
            Return OperationResult.Fail(ex.Message)
        End Try
    End Function

    Private Shared Sub AddText(cmd As SqlCommand, name As String, type As SqlDbType, size As Integer, value As String)
        cmd.Parameters.Add(name, type, size).Value = If(String.IsNullOrEmpty(value), CObj(DBNull.Value), value)
    End Sub

    Public Function CreateOwner(companyId As Integer, userName As String, passwordHash As Byte(), passwordSalt As Byte(),
                                iterations As Integer) As OperationResult(Of Integer) Implements IAssociateAdminRepository.CreateOwner
        Try
            Using conn = _factory.Open()
                Using cmd = StoredProcedure.CreateCommand(conn, "sec.usp_Associate_CreateOwner")
                    cmd.Parameters.Add("@CompanyID", SqlDbType.Int).Value = companyId
                    cmd.Parameters.Add("@UserName", SqlDbType.NVarChar, 100).Value = userName
                    cmd.Parameters.Add("@PasswordHash", SqlDbType.VarBinary, 32).Value = passwordHash
                    cmd.Parameters.Add("@PasswordSalt", SqlDbType.VarBinary, 16).Value = passwordSalt
                    cmd.Parameters.Add("@Iterations", SqlDbType.Int).Value = iterations
                    Return OperationResult(Of Integer).Ok(Convert.ToInt32(cmd.ExecuteScalar()))
                End Using
            End Using
        Catch ex As SqlException When ex.Number = 2627 OrElse ex.Number = 2601
            Return OperationResult(Of Integer).Fail("That user name is already taken.")
        Catch ex As SqlException When IsRuleError(ex)
            Return OperationResult(Of Integer).Fail(ex.Message)
        End Try
    End Function

    Private Shared Function IsRuleError(ex As SqlException) As Boolean
        Return (ex.Number >= 50030 AndAlso ex.Number <= 50034) OrElse (ex.Number >= 50057 AndAlso ex.Number <= 50059) OrElse ex.Number = 50063 OrElse ex.Number = 50064
    End Function
End Class
