Imports Revolution.Core

''' <summary>What the employee list handler needs from the Employees services, so it can be tested without a database.</summary>
Public Interface IEmployeeBulkGateway
    Function Factories() As OperationResult(Of IReadOnlyList(Of FactoryItem))
    Function Departments() As OperationResult(Of IReadOnlyList(Of DepartmentItem))
    Function Designations() As OperationResult(Of IReadOnlyList(Of DesignationItem))
    Function Sections() As OperationResult(Of IReadOnlyList(Of SectionItem))
    Function Grades() As OperationResult(Of IReadOnlyList(Of GradeItem))
    Function Create(draft As EmployeeDraft, placement As EmployeePlacement) As OperationResult(Of NewEmployee)
    Function SaveBank(employeeId As Integer, details As BankDetails) As OperationResult
End Interface
