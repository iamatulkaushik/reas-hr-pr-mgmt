Imports System.Globalization

''' <summary>
''' The separation saved with an exit (Phase 3b, CR 0035): why the employee left and the notice, so Full and Final has a record to settle. The last working day is the exit date.
''' Retired takes Retirement, Deceased takes Death, Absconded takes Absconding; Left takes Resignation, Disablement, Termination, Contract end or Retrenchment.
''' </summary>
Public NotInheritable Class SeparationInfo
    Public Const MaxNoticeDays As Integer = 365
    Public Const DefaultNoticeDays As Integer = 30

    Public Sub New(reason As SeparationReason, noticePeriodDays As Integer, noticeServedDays As Integer)
        Me.Reason = reason
        Me.NoticePeriodDays = noticePeriodDays
        Me.NoticeServedDays = noticeServedDays
    End Sub

    Public ReadOnly Property Reason As SeparationReason
    Public ReadOnly Property NoticePeriodDays As Integer
    Public ReadOnly Property NoticeServedDays As Integer

    ''' <summary>The reason that goes with an exit status when there is only one choice, or Resignation for Left.</summary>
    Public Shared Function DefaultFor(status As EmployeeStatus) As SeparationInfo
        Return New SeparationInfo(DefaultReason(status), DefaultNoticeDays, 0)
    End Function

    Public Shared Function DefaultReason(status As EmployeeStatus) As SeparationReason
        Select Case status
            Case EmployeeStatus.Retired : Return SeparationReason.Retirement
            Case EmployeeStatus.Deceased : Return SeparationReason.Death
            Case EmployeeStatus.Absconded : Return SeparationReason.Absconding
            Case Else : Return SeparationReason.Resignation
        End Select
    End Function

    Public Shared Function Allows(status As EmployeeStatus, reason As SeparationReason) As Boolean
        Select Case status
            Case EmployeeStatus.Left
                Return reason = SeparationReason.Resignation OrElse reason = SeparationReason.Disablement OrElse reason = SeparationReason.Termination OrElse
                       reason = SeparationReason.ContractEnd OrElse reason = SeparationReason.Retrenchment
            Case EmployeeStatus.Retired : Return reason = SeparationReason.Retirement
            Case EmployeeStatus.Deceased : Return reason = SeparationReason.Death
            Case EmployeeStatus.Absconded : Return reason = SeparationReason.Absconding
            Case Else : Return False
        End Select
    End Function

    ''' <summary>Empty when the separation fits the status; otherwise what is wrong.</summary>
    Public Function Check(status As EmployeeStatus) As String
        If Not Allows(status, Reason) Then Return "The reason for leaving does not fit " & status.ToString() & "."
        If NoticePeriodDays < 0 OrElse NoticePeriodDays > MaxNoticeDays Then Return "The notice period must be between 0 and " & MaxNoticeDays.ToString(CultureInfo.InvariantCulture) & " days."
        If NoticeServedDays < 0 OrElse NoticeServedDays > MaxNoticeDays Then Return "The notice served must be between 0 and " & MaxNoticeDays.ToString(CultureInfo.InvariantCulture) & " days."
        Return String.Empty
    End Function
End Class
