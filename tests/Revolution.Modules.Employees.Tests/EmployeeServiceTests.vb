Imports Revolution.Core
Imports Revolution.Modules.Employees
Imports Xunit

Public Class EmployeeServiceTests
    Private ReadOnly _repo As New FakeEmployeeRepository()
    Private ReadOnly _crypto As New FakeFieldCrypto()
    Private ReadOnly _perms As New FakePermissions()
    Private ReadOnly _audit As New FakeAudit()
    Private ReadOnly _service As EmployeeService

    Public Sub New()
        _perms.Allowed.Add(PermissionAction.View)
        _perms.Allowed.Add(PermissionAction.Create)
        _perms.Allowed.Add(PermissionAction.Edit)
        Dim ids As New EmployeeIdentifierService(_repo, _crypto, _perms, _audit, New FakeSession())
        _service = New EmployeeService(_repo, ids, _perms, _audit, New FakeSession(), Function() New Date(2026, 10, 12))
    End Sub

    <Fact>
    Public Sub Create_Allowed_SavesEmployeeAndEncryptedIdsAndAudits()
        Dim r = _service.Create(EmployeeTestData.Draft(), EmployeeTestData.Placement())
        Assert.True(r.Succeeded)
        Assert.Equal("EMP-00101", r.Value.EmpCode)
        Assert.Equal(String.Empty, r.Value.IdWarning)
        Assert.Equal(IdChangeKind.Replaced, _repo.Writes.Single().Pan.Kind)
        Assert.Equal(2, _audit.Entries.Count)
    End Sub

    <Fact>
    Public Sub Create_AuditNeverHoldsAnId()
        _service.Create(EmployeeTestData.Draft(), EmployeeTestData.Placement())
        For Each e In _audit.Entries
            Assert.DoesNotContain(EmployeeTestData.Pan, e.Details)
            Assert.DoesNotContain(EmployeeTestData.Aadhaar, e.Details)
            Assert.DoesNotContain(EmployeeTestData.Uan, e.Details)
        Next
    End Sub

    <Fact>
    Public Sub Create_WithoutCreatePermission_IsRefused()
        _perms.Allowed.Remove(PermissionAction.Create)
        Assert.False(_service.Create(EmployeeTestData.Draft(), EmployeeTestData.Placement()).Succeeded)
        Assert.Empty(_repo.Employees)
    End Sub

    <Fact>
    Public Sub Create_CreateWithoutEdit_StillSavesIds()
        _perms.Allowed.Remove(PermissionAction.Edit)
        Dim r = _service.Create(EmployeeTestData.Draft(), EmployeeTestData.Placement())
        Assert.True(r.Succeeded)
        Assert.Equal(String.Empty, r.Value.IdWarning)
        Assert.Single(_repo.Writes)
    End Sub

    <Fact>
    Public Sub Create_InvalidInput_ListsEveryProblemAndSavesNothing()
        Dim d = EmployeeTestData.Draft()
        d.FullName = ""
        Dim p = EmployeeTestData.Placement()
        p.Gender = ""
        Dim r = _service.Create(d, p)
        Assert.False(r.Succeeded)
        Assert.Contains("name", r.Message)
        Assert.Contains("gender", r.Message)
        Assert.Empty(_repo.Employees)
    End Sub

    <Fact>
    Public Sub Create_NoIdsTyped_SkipsTheIdStep()
        Dim d = EmployeeTestData.Draft()
        d.Pan = ""
        d.Aadhaar = ""
        d.Uan = ""
        d.EsiIp = ""
        Assert.True(_service.Create(d, EmployeeTestData.Placement()).Succeeded)
        Assert.Empty(_repo.Writes)
    End Sub

    <Fact>
    Public Sub Create_DuplicateId_KeepsEmployeeAndReturnsWarning()
        _repo.Hashes(Convert.ToHexString(_crypto.BlindIndex(3, FieldContext.Pan, EmployeeTestData.Pan))) = 555
        Dim r = _service.Create(EmployeeTestData.Draft(), EmployeeTestData.Placement())
        Assert.True(r.Succeeded)
        Assert.Single(_repo.Employees)
        Assert.Contains("another employee", r.Value.IdWarning)
    End Sub

    <Fact>
    Public Sub Create_AuditFails_SaysTheEmployeeWasStillCreated()
        _audit.FailWith = "disk full"
        Dim r = _service.Create(EmployeeTestData.Draft(), EmployeeTestData.Placement())
        Assert.False(r.Succeeded)
        Assert.Contains("EMP-00101", r.Message)
        Assert.Single(_repo.Employees)
    End Sub

    <Fact>
    Public Sub Update_StaleRowVersion_IsRefused()
        Dim id = _service.Create(EmployeeTestData.Draft(), EmployeeTestData.Placement()).Value.EmployeeId
        Assert.True(_service.Update(id, New Byte() {1}, EmployeeTestData.Draft(), EmployeeTestData.Placement()).Succeeded)
        Dim r = _service.Update(id, New Byte() {1}, EmployeeTestData.Draft(), EmployeeTestData.Placement())
        Assert.False(r.Succeeded)
        Assert.Contains("changed by someone else", r.Message)
    End Sub

    <Fact>
    Public Sub Update_DoesNotTouchIds()
        Dim id = _service.Create(EmployeeTestData.Draft(), EmployeeTestData.Placement()).Value.EmployeeId
        _service.Update(id, Nothing, EmployeeTestData.Draft(), EmployeeTestData.Placement())
        Assert.Single(_repo.Writes)
    End Sub

    <Fact>
    Public Sub Update_WithoutEditPermission_IsRefused()
        _perms.Allowed.Remove(PermissionAction.Edit)
        Assert.False(_service.Update(101, Nothing, EmployeeTestData.Draft(), EmployeeTestData.Placement()).Succeeded)
    End Sub

    <Fact>
    Public Sub RecordExit_Valid_MarksLeftAndAudits()
        Dim id = _service.Create(EmployeeTestData.Draft(), EmployeeTestData.Placement()).Value.EmployeeId
        Assert.True(_service.RecordExit(id, New Date(2026, 10, 1), EmployeeStatus.Left).Succeeded)
        Assert.False(_repo.Employees(id).IsActive)
        Assert.Equal("Exit", _audit.Entries.Last().Action)
        Assert.Equal("Left on 01-10-2026", _audit.Entries.Last().Details)
    End Sub

    Private Function ActiveEmployeeId() As Integer
        Dim id As Integer = _service.Create(EmployeeTestData.Draft(), EmployeeTestData.Placement()).Value.EmployeeId
        Return id
    End Function

    <Fact>
    Public Sub CheckExit_LockedRunWithTheEmployee_IsBlocked()
        Dim id = ActiveEmployeeId()
        _repo.ExitRuns.Add(New ExitPayrollRun(1, 5, New Date(2026, 10, 1), New Date(2026, 10, 31), True))
        Dim advice = _service.CheckExit(id, New Date(2026, 10, 15)).Value
        Assert.True(advice.IsBlocked)
        Assert.Contains("01-10-2026 to 31-10-2026", advice.Blocked)
    End Sub

    <Fact>
    Public Sub CheckExit_LockedRunWithoutTheEmployee_IsNotBlocked()
        Dim id = ActiveEmployeeId()
        _repo.ExitRuns.Add(New ExitPayrollRun(1, 6, New Date(2026, 10, 1), New Date(2026, 10, 31), False))
        Assert.False(_service.CheckExit(id, New Date(2026, 10, 15)).Value.IsBlocked)
    End Sub

    <Fact>
    Public Sub CheckExit_OpenRun_WarnsToReprocess()
        Dim id = ActiveEmployeeId()
        _repo.ExitRuns.Add(New ExitPayrollRun(1, 2, New Date(2026, 10, 1), New Date(2026, 10, 31), True))
        Dim advice = _service.CheckExit(id, New Date(2026, 10, 15)).Value
        Assert.False(advice.IsBlocked)
        Assert.Contains("Reprocess", advice.Warning)
    End Sub

    <Fact>
    Public Sub CheckExit_DateOutsideEveryRun_HasNothingToSay()
        Dim id = ActiveEmployeeId()
        _repo.ExitRuns.Add(New ExitPayrollRun(1, 5, New Date(2026, 9, 1), New Date(2026, 9, 30), True))
        Dim advice = _service.CheckExit(id, New Date(2026, 10, 15)).Value
        Assert.False(advice.IsBlocked)
        Assert.Equal(String.Empty, advice.Warning)
    End Sub

    <Fact>
    Public Sub RecordExit_InsideALockedPayroll_IsRefusedAndNothingChanges()
        Dim id = ActiveEmployeeId()
        _repo.ExitRuns.Add(New ExitPayrollRun(1, 6, New Date(2026, 10, 1), New Date(2026, 10, 31), True))
        Dim r = _service.RecordExit(id, New Date(2026, 10, 15), EmployeeStatus.Left)
        Assert.False(r.Succeeded)
        Assert.True(_repo.Employees(id).IsActive)
    End Sub

    <Fact>
    Public Sub RecordExit_LockedPayroll_OwnerCanOverrule_AndItIsAudited()
        Dim id = ActiveEmployeeId()
        _perms.Allowed.Add(PermissionAction.Approve)
        _repo.ExitRuns.Add(New ExitPayrollRun(1, 6, New Date(2026, 10, 1), New Date(2026, 10, 31), True))
        Assert.True(_service.RecordExit(id, New Date(2026, 10, 15), EmployeeStatus.Left, True).Succeeded)
        Assert.False(_repo.Employees(id).IsActive)
        Assert.Contains("overruled", _audit.Entries.Last().Details)
    End Sub

    <Fact>
    Public Sub RecordExit_LockedPayroll_OverruleWithoutApprove_IsRefused()
        Dim id = ActiveEmployeeId()
        _perms.Allowed.Remove(PermissionAction.Approve)
        _repo.ExitRuns.Add(New ExitPayrollRun(1, 6, New Date(2026, 10, 1), New Date(2026, 10, 31), True))
        Dim r = _service.RecordExit(id, New Date(2026, 10, 15), EmployeeStatus.Left, True)
        Assert.False(r.Succeeded)
        Assert.Contains("Owner", r.Message)
        Assert.True(_repo.Employees(id).IsActive)
    End Sub

    <Fact>
    Public Sub Delete_NoHistory_RemovesTheEmployee_AndAuditsTheCodeOnly()
        Dim id = ActiveEmployeeId()
        _perms.Allowed.Add(PermissionAction.Delete)
        Dim code As String = _repo.Employees(id).EmpCode
        Dim r = _service.Delete(id, code.ToLowerInvariant())
        Assert.True(r.Succeeded)
        Assert.False(_repo.Employees.ContainsKey(id))
        Dim entry = _audit.Entries.Last()
        Assert.Equal("Delete", entry.Action)
        Assert.Equal("Code " & code, entry.Details)
    End Sub

    <Fact>
    Public Sub Delete_WrongCode_IsRefused_AndNothingIsRemoved()
        Dim id = ActiveEmployeeId()
        _perms.Allowed.Add(PermissionAction.Delete)
        Dim r = _service.Delete(id, "EMP-99999")
        Assert.False(r.Succeeded)
        Assert.Contains("employee code", r.Message)
        Assert.True(_repo.Employees.ContainsKey(id))
    End Sub

    <Fact>
    Public Sub Delete_WithHistory_GivesCountsPerKindAndNoValues()
        Dim id = ActiveEmployeeId()
        _perms.Allowed.Add(PermissionAction.Delete)
        _repo.Blockers.Add(New DeleteBlocker("daily attendance", 12))
        _repo.Blockers.Add(New DeleteBlocker("payroll lines", 3))
        Dim r = _service.Delete(id, _repo.Employees(id).EmpCode)
        Assert.False(r.Succeeded)
        Assert.Contains("daily attendance 12, payroll lines 3", r.Message)
        Assert.Contains("Use Disable / Retire instead.", r.Message)
        Assert.True(_repo.Employees.ContainsKey(id))
    End Sub

    <Fact>
    Public Sub Delete_WithoutTheDeletePermission_IsRefused()
        Dim id = ActiveEmployeeId()
        _perms.Allowed.Remove(PermissionAction.Delete)
        Assert.False(_service.Delete(id, _repo.Employees(id).EmpCode).Succeeded)
        Assert.False(_service.CheckDelete(id).Succeeded)
        Assert.True(_repo.Employees.ContainsKey(id))
    End Sub

    <Fact>
    Public Sub Delete_UnknownEmployee_IsRefused()
        _perms.Allowed.Add(PermissionAction.Delete)
        Assert.False(_service.Delete(999, "EMP-00001").Succeeded)
    End Sub

    <Fact>
    Public Sub Delete_DatabaseRefuses_ReturnsItsMessage_NoAudit()
        Dim id = ActiveEmployeeId()
        _perms.Allowed.Add(PermissionAction.Delete)
        _repo.DeleteRefusal = "The employee was changed by someone else. Reload and try again."
        Dim before As Integer = _audit.Entries.Count
        Dim r = _service.Delete(id, _repo.Employees(id).EmpCode)
        Assert.False(r.Succeeded)
        Assert.Contains("changed by someone else", r.Message)
        Assert.Equal(before, _audit.Entries.Count)
    End Sub

    <Fact>
    Public Sub CheckDelete_ListsTheBlockers()
        Dim id = ActiveEmployeeId()
        _perms.Allowed.Add(PermissionAction.Delete)
        _repo.Blockers.Add(New DeleteBlocker("loans", 1))
        Dim found = _service.CheckDelete(id).Value
        Assert.Equal("loans", found.Single().Kind)
        Assert.Equal(1, found.Single().Count)
    End Sub

    <Fact>
    Public Sub RecordExit_WithSeparation_SavesBothTogether_AndAuditsTheReason()
        Dim id = ActiveEmployeeId()
        Dim r = _service.RecordExit(id, New Date(2026, 10, 15), EmployeeStatus.Left, False, New SeparationInfo(SeparationReason.Termination, 30, 10))
        Assert.True(r.Succeeded)
        Assert.False(_repo.Employees(id).IsActive)
        Assert.Equal(SeparationReason.Termination, _repo.Separations(id).Reason)
        Assert.Equal(10, _repo.Separations(id).NoticeServedDays)
        Assert.Contains("Termination", _audit.Entries.Last().Details)
    End Sub

    <Theory>
    <InlineData(EmployeeStatus.Retired, SeparationReason.Resignation)>
    <InlineData(EmployeeStatus.Deceased, SeparationReason.Retirement)>
    <InlineData(EmployeeStatus.Absconded, SeparationReason.Death)>
    <InlineData(EmployeeStatus.Left, SeparationReason.Retirement)>
    Public Sub RecordExit_ReasonThatDoesNotFitTheStatus_IsRefused_AndNothingChanges(status As EmployeeStatus, reason As SeparationReason)
        Dim id = ActiveEmployeeId()
        Dim r = _service.RecordExit(id, New Date(2026, 10, 15), status, False, New SeparationInfo(reason, 30, 0))
        Assert.False(r.Succeeded)
        Assert.Contains("does not fit", r.Message)
        Assert.True(_repo.Employees(id).IsActive)
        Assert.Empty(_repo.Separations)
    End Sub

    <Theory>
    <InlineData(-1, 0)>
    <InlineData(30, -5)>
    <InlineData(400, 0)>
    Public Sub RecordExit_NoticeDaysOutOfRange_IsRefused(period As Integer, served As Integer)
        Dim id = ActiveEmployeeId()
        Dim r = _service.RecordExit(id, New Date(2026, 10, 15), EmployeeStatus.Left, False, New SeparationInfo(SeparationReason.Resignation, period, served))
        Assert.False(r.Succeeded)
        Assert.True(_repo.Employees(id).IsActive)
    End Sub

    <Theory>
    <InlineData(EmployeeStatus.Left, SeparationReason.Resignation)>
    <InlineData(EmployeeStatus.Retired, SeparationReason.Retirement)>
    <InlineData(EmployeeStatus.Deceased, SeparationReason.Death)>
    <InlineData(EmployeeStatus.Absconded, SeparationReason.Absconding)>
    Public Sub SeparationInfo_DefaultFor_MatchesTheStatus(status As EmployeeStatus, reason As SeparationReason)
        Dim info = SeparationInfo.DefaultFor(status)
        Assert.Equal(reason, info.Reason)
        Assert.Equal(String.Empty, info.Check(status))
    End Sub

    <Fact>
    Public Sub RecordExit_BeforeJoinDate_IsRefused()
        Dim id = _service.Create(EmployeeTestData.Draft(), EmployeeTestData.Placement()).Value.EmployeeId
        Assert.False(_service.RecordExit(id, New Date(2026, 3, 31), EmployeeStatus.Left).Succeeded)
        Assert.True(_repo.Employees(id).IsActive)
    End Sub

    <Theory>
    <InlineData(EmployeeStatus.Active)>
    <InlineData(EmployeeStatus.Notice)>
    Public Sub RecordExit_WithAnActiveStatus_IsRefused(status As EmployeeStatus)
        Dim id = _service.Create(EmployeeTestData.Draft(), EmployeeTestData.Placement()).Value.EmployeeId
        Assert.False(_service.RecordExit(id, New Date(2026, 10, 1), status).Succeeded)
    End Sub

    <Fact>
    Public Sub RecordExit_AlreadyLeft_IsRefused()
        Dim id = _service.Create(EmployeeTestData.Draft(), EmployeeTestData.Placement()).Value.EmployeeId
        _service.RecordExit(id, New Date(2026, 10, 1), EmployeeStatus.Left)
        Assert.False(_service.RecordExit(id, New Date(2026, 10, 2), EmployeeStatus.Retired).Succeeded)
    End Sub

    <Fact>
    Public Sub RecordExit_UnknownEmployee_IsRefused()
        Assert.False(_service.RecordExit(9999, New Date(2026, 10, 1), EmployeeStatus.Left).Succeeded)
    End Sub

    <Fact>
    Public Sub Reactivate_ActiveEmployee_IsRefused_AndLeftEmployee_Works()
        Dim id = _service.Create(EmployeeTestData.Draft(), EmployeeTestData.Placement()).Value.EmployeeId
        Assert.False(_service.Reactivate(id).Succeeded)
        _service.RecordExit(id, New Date(2026, 10, 1), EmployeeStatus.Left)
        Assert.True(_service.Reactivate(id).Succeeded)
        Assert.True(_repo.Employees(id).IsActive)
    End Sub

    <Fact>
    Public Sub Get_Unknown_ReturnsNotFound()
        Dim r = _service.Get(9999)
        Assert.False(r.Succeeded)
        Assert.Equal("Employee not found.", r.Message)
    End Sub

    <Fact>
    Public Sub Get_WithoutViewPermission_IsRefused()
        _perms.Allowed.Remove(PermissionAction.View)
        Assert.False(_service.Get(101).Succeeded)
    End Sub

    <Fact>
    Public Sub List_TooLongSearch_IsRefused()
        Assert.False(_service.List(New String("a"c, 101), Nothing, True).Succeeded)
        Assert.True(_service.List("  ravi  ", Nothing, True).Succeeded)
    End Sub
End Class
