Imports System.Windows.Forms
Imports Revolution.Modules.Employees

''' <summary>Adds a designation. Not in the menu yet: the design has no list, so existing ones could not be edited.</summary>
Public Class designation
    Private ReadOnly _services As EmployeesServices

    Public Sub New(services As EmployeesServices, canEdit As Boolean)
        InitializeComponent()
        _services = services
        designationName.MaxLength = OrgMasterValidator.MaxShortName
        ComboBox1.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox1.DisplayMember = "Value"
        ComboBox1.ValueMember = "Key"
        ' Replaces the four items typed in the Designer with the categories the database accepts.
        ComboBox1.Items.Clear()
        ComboBox1.DataSource = DesignationCategories.All.ToList()
        savebtn.Enabled = canEdit
        ' There is nowhere to store pay on a designation yet, so these cannot be typed in and lost.
        For Each unused In New Control() {isDailyWage, minimumBasic, minimumDA, GroupBox1, GroupBox2, GroupBox3}
            unused.Enabled = False
        Next
        ClearInput()
    End Sub

    Private Sub ClearInput()
        designationName.Clear()
        ComboBox1.SelectedIndex = -1
        isActive.Checked = True
    End Sub

    Private Sub savebtn_Click(sender As Object, e As EventArgs) Handles savebtn.Click
        Dim existing = _services.Designations.List(False)
        If Not existing.Succeeded Then
            Warn(existing.Message)
            Return
        End If
        Dim item As New DesignationItem With {
            .Code = NextCode("G", existing.Value.Select(Function(d) d.Code)),
            .Name = designationName.Text,
            .CategoryId = If(ComboBox1.SelectedValue Is Nothing, 0, Convert.ToInt32(ComboBox1.SelectedValue)),
            .IsActive = isActive.Checked}
        Dim result = _services.Designations.Save(item)
        If result.Succeeded Then
            Warn("Designation saved.")
            ClearInput()
        Else
            Warn(result.Message)
        End If
    End Sub

    Private Sub cancelbtn_Click(sender As Object, e As EventArgs) Handles cancelbtn.Click
        Close()
    End Sub

    Private Sub Warn(text As String)
        MessageBox.Show(Me, text, "Designation", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
End Class
