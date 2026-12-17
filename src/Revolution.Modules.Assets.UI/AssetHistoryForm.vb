Imports System.Drawing
Imports System.Globalization
Imports System.Windows.Forms
Imports Revolution.Modules.Assets

''' <summary>Issue and return history of one asset, plain version for testing (Brave; Sigma restyles it).</summary>
Friend NotInheritable Class AssetHistoryForm
    Inherits BaseForm

    Private Const FormWidth As Integer = 1000
    Private Const FormHeight As Integer = 500
    Private Const DateFormat As String = "dd-MM-yyyy"

    Private ReadOnly _grid As New DataGridView()
    Private ReadOnly _exit As New Button()

    Public Sub New(services As AssetsServices, assetId As Integer, tagNo As String)
        MyBase.New("Asset history", "Who held the asset " & tagNo & ", and when.")
        If services Is Nothing Then Throw New ArgumentNullException(NameOf(services))
        ClientSize = New Size(FormWidth, FormHeight)
        _grid.Dock = DockStyle.Fill
        _grid.ReadOnly = True
        _grid.AllowUserToAddRows = False
        _grid.RowHeadersVisible = False
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        Content.Controls.Add(_grid)
        Dim bar As FlowLayoutPanel = CreateButtonBar()
        _exit.Text = "Exit"
        _exit.DialogResult = DialogResult.Cancel
        CancelButton = _exit
        bar.Controls.Add(_exit)
        Dim result As OperationResult(Of IReadOnlyList(Of AssetIssueItem)) = services.Assets.History(assetId)
        If Not result.Succeeded Then
            ShowError(result.Message)
            Return
        End If
        _grid.DataSource = result.Value.Select(Function(i) New Line(i)).ToList()
        ShowStatus($"{result.Value.Count.ToString(CultureInfo.InvariantCulture)} issues.")
    End Sub

    Private Shared Function Day(value As Date?) As String
        Return If(value.HasValue, value.Value.ToString(DateFormat, CultureInfo.InvariantCulture), String.Empty)
    End Function

    Private NotInheritable Class Line
        Public Sub New(item As AssetIssueItem)
            Code = item.EmpCode
            Name = item.EmployeeName
            Issued = Day(item.IssueDate)
            IssueCondition = item.IssueCondition
            ExpectedBack = Day(item.ExpectedReturnDate)
            Returned = Day(item.ReturnDate)
            ReturnCondition = item.ReturnCondition
        End Sub

        Public ReadOnly Property Code As String
        Public ReadOnly Property Name As String
        Public ReadOnly Property Issued As String
        Public ReadOnly Property IssueCondition As String
        Public ReadOnly Property ExpectedBack As String
        Public ReadOnly Property Returned As String
        Public ReadOnly Property ReturnCondition As String
    End Class
End Class
