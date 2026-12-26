Imports System.ComponentModel
Imports System.Windows.Forms

Public Class CompanySelection
    Private ReadOnly _auth As IAuthService
    Private ReadOnly _admin As IAssociateAdminService

    Public Sub New(auth As IAuthService, admin As IAssociateAdminService)
        InitializeComponent()
        _auth = auth
        _admin = admin
        ListBox1.DisplayMember = NameOf(CompanySummary.CompanyName)
        ' The company list returns only id, name and plan, so these stay hidden.
        For Each item In {startDate, companyAddress, contactPerson, contactMobile}
            item.Visible = False
        Next
        ShowSelected()
    End Sub

    Private Function Selected() As CompanySummary
        Return TryCast(ListBox1.SelectedItem, CompanySummary)
    End Function

    Private Sub ShowSelected() Handles ListBox1.SelectedIndexChanged
        Dim chosen = Selected()
        selectedCompanyName.Text = If(chosen Is Nothing, String.Empty, chosen.CompanyName)
        openSelected.Enabled = chosen IsNot Nothing
        assignOwner.Enabled = chosen IsNot Nothing
    End Sub

    Private Async Sub CompanySelection_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Await LoadCompaniesAsync(0)
    End Sub

    Private Async Function LoadCompaniesAsync(selectCompanyId As Integer) As Task
        Dim result = Await TryRunAsync(Me, Nothing, "Could not load your companies. Check the database connection and try again.",
                                       Function() _auth.ListCompanies())
        If result Is Nothing Then Return
        If Not result.Succeeded Then
            Notify(Me, Nothing, result.Message)
            Return
        End If
        Dim companies = result.Value.ToList()
        ListBox1.DataSource = companies
        ListBox1.DisplayMember = NameOf(CompanySummary.CompanyName)
        Dim index = companies.FindIndex(Function(c) c.CompanyId = selectCompanyId)
        If index >= 0 Then ListBox1.SelectedIndex = index
        ShowSelected()
    End Function

    Private Async Sub OpenCompany(sender As Object, e As EventArgs) Handles openSelected.Click, ListBox1.DoubleClick
        Dim chosen = Selected()
        If chosen Is Nothing Then Return
        Dim result = Await TryRunAsync(Me, Nothing, "Could not open the company. Check the database connection and try again.",
                                       Function() _auth.SelectCompany(chosen.CompanyId))
        If result Is Nothing Then Return
        If result.Succeeded Then
            DialogResult = DialogResult.OK
        Else
            Notify(Me, Nothing, result.Message)
        End If
    End Sub

    Private Async Sub newCompany_Click(sender As Object, e As EventArgs) Handles newCompany.Click
        Dim createdId As Integer
        Using dialog As New CompanyCreation(_admin)
            If dialog.ShowDialog(Me) <> DialogResult.OK Then Return
            createdId = dialog.CreatedCompanyId
        End Using
        Await LoadCompaniesAsync(createdId)
    End Sub

    Private Sub assignOwner_Click(sender As Object, e As EventArgs) Handles assignOwner.Click
        Dim chosen = Selected()
        If chosen Is Nothing Then Return
        Using dialog As New OwnerLogin(_admin, chosen.CompanyId, chosen.CompanyName)
            If dialog.ShowDialog(Me) = DialogResult.OK Then Notify(Me, Nothing, "Owner login created.")
        End Using
    End Sub
End Class
