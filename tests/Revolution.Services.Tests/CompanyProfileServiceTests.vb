Imports Revolution.Core
Imports Revolution.Services
Imports Xunit

Public Class CompanyProfileServiceTests
    Private Shared Function Build(view As Boolean, edit As Boolean, ByRef repo As FakeCompanyProfileRepository, ByRef audit As FakeAuditRepository) As CompanyProfileService
        repo = New FakeCompanyProfileRepository()
        audit = New FakeAuditRepository()
        Dim session As New SessionContext()
        session.SignIn(New UserSession(5, "assoc", UserRole.Associate, 9, PlanTier.Platinum))
        Dim grants As New FakePermissionRepository()
        If view Then grants.Grant(UserRole.Associate, ModuleKey.Masters, PermissionAction.View)
        If edit Then grants.Grant(UserRole.Associate, ModuleKey.Masters, PermissionAction.Edit)
        Dim permissions As New PermissionService(session, grants)
        Return New CompanyProfileService(repo, permissions, New AuditService(audit, session, New EntitlementService(session)), session)
    End Function

    <Fact>
    Public Sub Load_NeedsView()
        Dim repo As FakeCompanyProfileRepository = Nothing
        Dim audit As FakeAuditRepository = Nothing
        Assert.False(Build(False, False, repo, audit).Load().Succeeded)
        Assert.Equal("Gamma Foods", Build(True, False, repo, audit).Load().Value.CompanyName)
    End Sub

    <Fact>
    Public Sub Save_NeedsEdit()
        Dim repo As FakeCompanyProfileRepository = Nothing
        Dim audit As FakeAuditRepository = Nothing
        Dim r = Build(True, False, repo, audit).Save(New NewCompanyDetails With {.CompanyName = "Gamma Foods"})
        Assert.False(r.Succeeded)
        Assert.Equal(0, repo.Saves.Count)
    End Sub

    <Fact>
    Public Sub Save_CleansChecksAndAudits_WithoutRegistrationNumbersInTheAudit()
        Dim repo As FakeCompanyProfileRepository = Nothing
        Dim audit As FakeAuditRepository = Nothing
        Dim r = Build(True, True, repo, audit).Save(New NewCompanyDetails With {.CompanyName = " Gamma Foods ", .Pan = "aaacr1234f"})
        Assert.True(r.Succeeded)
        Assert.Equal("AAACR1234F", repo.Saves(0).Pan)
        Dim entry = audit.Entries.Single(Function(e) e.Action = "CompanyProfileSaved")
        Assert.DoesNotContain("AAACR", If(entry.Details, String.Empty))
    End Sub

    <Fact>
    Public Sub Save_WithBadGstin_FailsBeforeTheDatabase()
        Dim repo As FakeCompanyProfileRepository = Nothing
        Dim audit As FakeAuditRepository = Nothing
        Dim r = Build(True, True, repo, audit).Save(New NewCompanyDetails With {.CompanyName = "Gamma Foods", .Gstin = "123"})
        Assert.False(r.Succeeded)
        Assert.Equal(0, repo.Saves.Count)
    End Sub
End Class
