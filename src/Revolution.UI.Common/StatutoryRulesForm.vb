Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>Master > Company > Statutory Rates: view every statutory rule table, including its Verified flag and source. Read only.</summary>
Public NotInheritable Class StatutoryRulesForm
    Inherits BaseForm

    Private ReadOnly _load As Func(Of String, DataTable)
    Private ReadOnly _table As New ComboBox() With {.DropDownStyle = ComboBoxStyle.DropDownList}
    Private ReadOnly _grid As New DataGridView() With {.ReadOnly = True, .AllowUserToAddRows = False, .AllowUserToDeleteRows = False,
                                                      .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells}
    Private ReadOnly _close As New Button() With {.Text = "Close", .DialogResult = DialogResult.Cancel}

    Public Sub New(load As Func(Of String, DataTable))
        MyBase.New("Statutory Rates", "Rates and rules used by payroll and returns. View only.")
        If load Is Nothing Then Throw New ArgumentNullException(NameOf(load))
        _load = load
        ClientSize = New Size(960, 560)
        Dim fields As New FieldGrid() With {.MaxColumns = 3, .Dock = DockStyle.Top}
        fields.AddField("Rule table", _table)
        _table.Items.AddRange(New Object() {"EpfRate", "EsiRate", "PtRule", "PtSlab", "PtDueMonth", "LabourWelfareRule", "MinimumWage", "BonusRule", "GratuityRule", "WageRule", "OvertimeLimit", "DueDateRule", "TdsParam", "TdsSlab", "TdsSurcharge", "TdsDeductionLimit", "TdsEmployerNps", "TdsRuleValue", "HraMetroCity", "TaxForm", "TaxSectionRef", "RuleChangeLog"})
        AddHandler _table.SelectedIndexChanged, AddressOf OnTableChanged
        CancelButton = _close
        BuildStandardLayout(fields, New List(Of Button) From {_close}, _grid)
    End Sub

    Protected Overrides Sub OnLoad(e As EventArgs)
        MyBase.OnLoad(e)
        _table.SelectedIndex = 0
    End Sub

    Private Async Sub OnTableChanged(sender As Object, e As EventArgs)
        ClearValidation()
        Dim name = CStr(_table.SelectedItem)
        Dim rows As DataTable = Nothing
        Try
            Await RunBusyAsync(Function()
                                   Return Task.Run(Sub() rows = _load(name))
                               End Function)
        Catch
            ShowError("The table could not be loaded. Check the database connection and that migration 0418 has run.")
            Return
        End Try
        _grid.DataSource = rows
        ShowStatus($"{rows.Rows.Count} rows.")
    End Sub
End Class
