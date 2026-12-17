Imports System.Windows.Forms
Imports Revolution.Modules.Assets

''' <summary>The Assets module's menu items for the shell (ADR 0016): assets, asset types and asset recoveries. Sigma places them in the menu layout (CR 0033).</summary>
Public NotInheritable Class AssetsShellModule
    Implements IShellModule

    Private Const ProcessGroup As String = "Process"
    Private Const AssetsSort As Integer = 620
    Private Const TypesSort As Integer = 630
    Private Const RecoveriesSort As Integer = 640

    Private ReadOnly _items As IReadOnlyList(Of ShellItem)

    Public Sub New(services As AssetsServices)
        If services Is Nothing Then Throw New ArgumentNullException(NameOf(services))
        _items = New List(Of ShellItem) From {
            New ShellItem(New MenuEntry("assets.list", ProcessGroup, "Assets", ModuleKey.Assets, PlanFeature.AssetsAndExpenses, AssetsSort),
                          Function() CType(New AssetsForm(services), Form)),
            New ShellItem(New MenuEntry("assets.types", ProcessGroup, "Asset types", ModuleKey.Assets, PlanFeature.AssetsAndExpenses, TypesSort),
                          Function() CType(New AssetTypesForm(services), Form)),
            New ShellItem(New MenuEntry("assets.recoveries", ProcessGroup, "Asset recoveries", ModuleKey.Assets, PlanFeature.AssetsAndExpenses, RecoveriesSort),
                          Function() CType(New AssetRecoveriesForm(services), Form))}
    End Sub

    Public ReadOnly Property Items As IReadOnlyList(Of ShellItem) Implements IShellModule.Items
        Get
            Return _items
        End Get
    End Property
End Class
