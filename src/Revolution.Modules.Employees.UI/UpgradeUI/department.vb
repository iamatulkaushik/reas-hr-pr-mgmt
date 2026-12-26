Imports System.Windows.Forms
Imports Revolution.Modules.Employees

Public Class department
    Private ReadOnly _services As EmployeesServices
    Private ReadOnly _canEdit As Boolean
    Private _items As IReadOnlyList(Of DepartmentItem) = New List(Of DepartmentItem)()
    Private _current As DepartmentItem

    Public Sub New(services As EmployeesServices, canEdit As Boolean, companyName As String)
        InitializeComponent()
        _services = services
        _canEdit = canEdit
        Label4.Text = companyName
        TextBox1.MaxLength = OrgMasterValidator.MaxShortName
        ComboBox1.DropDownStyle = ComboBoxStyle.DropDownList
        savebtn.Enabled = canEdit
        DataGridView1.ReadOnly = True
        DataGridView1.AllowUserToAddRows = False
        DataGridView1.RowHeadersVisible = False
        DataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        For Each header In {"Department", "Branch", "Hazardous"}
            DataGridView1.Columns.Add(header, header)
        Next
    End Sub

    Private Sub department_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim branches = _services.Factories.List(True)
        If Not branches.Succeeded Then
            Warn(branches.Message)
            Return
        End If
        ComboBox1.DisplayMember = NameOf(FactoryItem.Name)
        ComboBox1.ValueMember = NameOf(FactoryItem.FactoryId)
        ComboBox1.DataSource = branches.Value.ToList()
        If branches.Value.Count = 0 Then Warn("Create a branch first.")
        Reload()
    End Sub

    Private Sub Reload()
        Dim result = _services.Departments.List(Nothing, False)
        If Not result.Succeeded Then
            Warn(result.Message)
            Return
        End If
        _items = result.Value
        DataGridView1.Rows.Clear()
        Dim branches = ComboBox1.Items.Cast(Of FactoryItem)().ToDictionary(Function(f) f.FactoryId, Function(f) f.Name)
        For Each item In _items.Where(Function(d) d.IsActive)
            Dim branchName As String = String.Empty
            branches.TryGetValue(item.FactoryId, branchName)
            Dim at = DataGridView1.Rows.Add(item.Name, branchName, If(item.IsHazardous, "Yes", "No"))
            DataGridView1.Rows(at).Tag = item
        Next
        StartNew()
    End Sub

    Private Sub StartNew()
        _current = Nothing
        DataGridView1.ClearSelection()
        TextBox1.Clear()
        CheckBox1.Checked = False
        ComboBox1.Enabled = True
        TextBox1.Focus()
    End Sub

    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex < 0 Then Return
        _current = DirectCast(DataGridView1.Rows(e.RowIndex).Tag, DepartmentItem)
        ComboBox1.SelectedValue = _current.FactoryId
        ComboBox1.Enabled = False
        TextBox1.Text = _current.Name
        CheckBox1.Checked = _current.IsHazardous
    End Sub

    Private Sub savebtn_Click(sender As Object, e As EventArgs) Handles savebtn.Click
        If Not _canEdit Then Return
        Dim item As New DepartmentItem With {
            .DepartmentId = If(_current Is Nothing, 0, _current.DepartmentId),
            .FactoryId = If(ComboBox1.SelectedValue Is Nothing, 0, Convert.ToInt32(ComboBox1.SelectedValue)),
            .Code = If(_current Is Nothing, NextCode("D", _items.Select(Function(d) d.Code)), _current.Code),
            .Name = TextBox1.Text,
            .IsHazardous = CheckBox1.Checked,
            .IsActive = True}
        Dim result = _services.Departments.Save(item)
        If result.Succeeded Then
            Reload()
        Else
            Warn(result.Message)
        End If
    End Sub

    Private Sub cancelbtn_Click(sender As Object, e As EventArgs) Handles cancelbtn.Click
        Close()
    End Sub

    Private Sub Warn(text As String)
        MessageBox.Show(Me, text, "Department", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
End Class
