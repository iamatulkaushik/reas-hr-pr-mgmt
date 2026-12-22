Imports Revolution.Core
Imports Revolution.UI.Common

''' <summary>Administration > Primary Setup. Uses the Licence permission, which only the Developer holds; the database also refuses a save by anyone else.</summary>
Public NotInheritable Class ReferenceSetupShellModule
    Implements IShellModule

    Private ReadOnly _items As IReadOnlyList(Of ShellItem)

    Public Sub New(repository As IReferenceSetupRepository)
        If repository Is Nothing Then Throw New ArgumentNullException(NameOf(repository))
        _items = New List(Of ShellItem) From {
            New ShellItem(New MenuEntry("setup.reference", "Administration", "Primary Setup...", ModuleKey.Licence, sortOrder:=890),
                          Function() New ReferenceSetupForm(repository))
        }
    End Sub

    Public ReadOnly Property Items As IReadOnlyList(Of ShellItem) Implements IShellModule.Items
        Get
            Return _items
        End Get
    End Property
End Class
