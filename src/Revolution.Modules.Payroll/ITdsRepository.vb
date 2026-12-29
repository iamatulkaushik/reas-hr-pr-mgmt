Imports Revolution.Core

''' <summary>Storage for TDS declarations (pay.usp_TdsDeclaration_*, usp_TdsDeclarationItem_*, usp_TdsHraRent_*, usp_TdsPrevEmployer_*). Rule errors come as PayrollRuleException.</summary>
Public Interface ITdsRepository
    ''' <summary>Nothing when the employee has no declaration for the year.</summary>
    Function GetDeclaration(employeeId As Integer, financialYear As Integer) As TdsDeclarationHeader
    ''' <summary>
    ''' Saves the whole declaration in ONE database transaction: the header (added or regime changed; refused when Locked), the items (numbered from 1 in the order given), the rent rows
    ''' (numbered from 1; the landlord PAN is not stored) and the previous employer (Nothing clears it). Any failure undoes all of it. Returns the declaration id.
    ''' </summary>
    Function SaveAll(employeeId As Integer, financialYear As Integer, regime As TdsRegime, items As IReadOnlyList(Of TdsItem),
                     rents As IReadOnlyList(Of TdsRentInput), prev As TdsPrevEmployer) As Integer
    Sub SetStatus(declarationId As Integer, status As TdsDeclarationStatus)
    Function ListItems(declarationId As Integer) As IReadOnlyList(Of TdsItem)
    Function ListRents(declarationId As Integer) As IReadOnlyList(Of TdsRentView)
    ''' <summary>Nothing when there is no previous employer.</summary>
    Function GetPrevEmployer(declarationId As Integer) As TdsPrevEmployer
End Interface
