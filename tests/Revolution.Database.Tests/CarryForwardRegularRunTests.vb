Imports Microsoft.Data.SqlClient
Imports Xunit

''' <summary>
''' Carry-forward in a real database (Sigma fix list 2026-12-19 item 5): pay.usp_RunInput_List takes the previous month's carry-forward from the REGULAR run (RunNo 1) only. A later arrears or bonus run
''' of the same month (RunNo 2 and up) has lines that carry nothing forward and must not replace it. Needs HRMS_TEST_CONNECTION (see Db). Uses a month far from the other tests (January 2031).
''' </summary>
Public Class CarryForwardRegularRunTests
    Implements IClassFixture(Of SeedFixture)

    Private Const LastMonth As String = "2031-01-01"
    Private Const LastMonthEnd As String = "2031-01-31"
    Private ReadOnly _seed As SeedFixture

    Public Sub New(seed As SeedFixture)
        _seed = seed
    End Sub

    Private Shared Function InsertRun(conn As SqlConnection, companyId As Integer, runNo As Integer) As Integer
        Return Convert.ToInt32(Db.Scalar(conn, $"INSERT pay.PayrollRun (CompanyID, PeriodFrom, PeriodTo, RunNo, StatusID) OUTPUT INSERTED.RunID VALUES ({companyId}, '{LastMonth}', '{LastMonthEnd}', {runNo}, 5)"))
    End Function

    Private Shared Sub InsertLine(conn As SqlConnection, companyId As Integer, runId As Integer, employeeId As Integer, factoryId As Integer, carryForwardOut As Decimal)
        Db.Execute(conn, $"INSERT pay.PayrollRunLine (CompanyID, RunID, EmployeeID, FactoryID, PaidDays, OvertimeHours, OvertimeAmount, GrossEarnings, EpfWage, EsiWage, EpfEmployee, EpfEmployerEpf, " &
                         $"EpfEmployerEps, Edli, EpfAdmin, EsiEmployee, EsiEmployer, ProfessionalTax, LoanEmi, LoanEmiDeferred, OtherDeductions, CarryForwardIn, CarryForwardOut, TotalDeductions, NetPay) " &
                         $"VALUES ({companyId}, {runId}, {employeeId}, {factoryId}, 26, 0, 0, 10000, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, {carryForwardOut.ToString(System.Globalization.CultureInfo.InvariantCulture)}, 0, 10000)")
    End Sub

    Private Shared Function CarryForwardIn(conn As SqlConnection, employeeId As Integer) As Decimal
        Using cmd = conn.CreateCommand()
            cmd.CommandText = "EXEC pay.usp_RunInput_List @PeriodFrom = '2031-02-01', @PeriodTo = '2031-02-28'"
            Using reader = cmd.ExecuteReader()
                While reader.Read()
                    If reader.GetInt32(reader.GetOrdinal("EmployeeID")) = employeeId Then Return reader.GetDecimal(reader.GetOrdinal("CarryForwardIn"))
                End While
            End Using
        End Using
        Throw New InvalidOperationException("The employee is not in the run input list.")
    End Function

    Private Sub CleanUp(conn As SqlConnection, employeeId As Integer)
        Db.Execute(conn, $"DELETE FROM pay.PayrollRunLine WHERE CompanyID = {_seed.CompanyA} AND EmployeeID = {employeeId}")
        Db.Execute(conn, $"DELETE FROM pay.PayrollRun WHERE CompanyID = {_seed.CompanyA} AND PeriodFrom = '{LastMonth}'")
    End Sub

    <Fact>
    Public Sub LaterArrearsRunWithNothingToCarry_DoesNotReplaceTheRegularRunsCarryForward()
        If Not Db.Available Then Return
        Dim employeeId As Integer = _seed.MakeEmployee(_seed.CompanyA, _seed.FactoryA, "Carry Forward Test", Nothing)
        Using conn = Db.Open(_seed.CompanyA)
            Try
                Dim regular As Integer = InsertRun(conn, _seed.CompanyA, 1)
                Dim arrears As Integer = InsertRun(conn, _seed.CompanyA, 2)
                InsertLine(conn, _seed.CompanyA, regular, employeeId, _seed.FactoryA, 500D)
                InsertLine(conn, _seed.CompanyA, arrears, employeeId, _seed.FactoryA, 0D)
                Assert.Equal(500D, CarryForwardIn(conn, employeeId))
            Finally
                CleanUp(conn, employeeId)
            End Try
        End Using
    End Sub

    <Fact>
    Public Sub OnlyAnOffCycleRunBefore_MeansNoCarryForward()
        If Not Db.Available Then Return
        Dim employeeId As Integer = _seed.MakeEmployee(_seed.CompanyA, _seed.FactoryA, "Carry Forward Test Two", Nothing)
        Using conn = Db.Open(_seed.CompanyA)
            Try
                Dim bonus As Integer = InsertRun(conn, _seed.CompanyA, 2)
                InsertLine(conn, _seed.CompanyA, bonus, employeeId, _seed.FactoryA, 300D)
                Assert.Equal(0D, CarryForwardIn(conn, employeeId))
            Finally
                CleanUp(conn, employeeId)
            End Try
        End Using
    End Sub
End Class
