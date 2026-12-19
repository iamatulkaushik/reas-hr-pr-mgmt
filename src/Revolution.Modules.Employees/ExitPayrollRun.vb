''' <summary>A payroll run whose period holds a proposed exit date (pay.usp_Run_ForExitDate). Status is the pay.PayrollRun status id: 5 is Locked and 6 is Paid, lower is still open.</summary>
Public NotInheritable Class ExitPayrollRun
    Public Const LockedStatus As Integer = 5

    Public Sub New(runNo As Integer, statusId As Integer, periodFrom As Date, periodTo As Date, hasLine As Boolean)
        Me.RunNo = runNo
        Me.StatusId = statusId
        Me.PeriodFrom = periodFrom
        Me.PeriodTo = periodTo
        Me.HasLine = hasLine
    End Sub

    Public ReadOnly Property RunNo As Integer
    Public ReadOnly Property StatusId As Integer
    Public ReadOnly Property PeriodFrom As Date
    Public ReadOnly Property PeriodTo As Date
    Public ReadOnly Property HasLine As Boolean
    Public ReadOnly Property IsClosed As Boolean
        Get
            Return StatusId >= LockedStatus
        End Get
    End Property
End Class
