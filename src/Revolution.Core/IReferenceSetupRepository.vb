Imports System.Data

''' <summary>Primary setup lists. Kind is State, District, Bank or Format.</summary>
Public Interface IReferenceSetupRepository
    Function List(kind As String, parentId As Integer?) As DataTable

    ''' <summary>Returns an empty string when saved, else the reason.</summary>
    Function Save(kind As String, id As Integer?, isNew As Boolean, parentId As Integer?, name As String, code As String,
                  isActive As Boolean, content As Byte()) As String

    Function GetFile(formatId As Integer) As Byte()
End Interface
