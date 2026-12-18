Imports Revolution.Core

''' <summary>Reads the active masters and creates employees through the same services as the single screen.</summary>
Friend NotInheritable Class EmployeeBulkGateway
    Implements IEmployeeBulkGateway

    Private ReadOnly _services As EmployeesServices

    Public Sub New(services As EmployeesServices)
        If services Is Nothing Then Throw New ArgumentNullException(NameOf(services))
        _services = services
    End Sub

    Public Function Factories() As OperationResult(Of IReadOnlyList(Of FactoryItem)) Implements IEmployeeBulkGateway.Factories
        Return _services.Factories.List(True)
    End Function

    Public Function Departments() As OperationResult(Of IReadOnlyList(Of DepartmentItem)) Implements IEmployeeBulkGateway.Departments
        Return _services.Departments.List(Nothing, True)
    End Function

    Public Function Designations() As OperationResult(Of IReadOnlyList(Of DesignationItem)) Implements IEmployeeBulkGateway.Designations
        Return _services.Designations.List(True)
    End Function

    Public Function Sections() As OperationResult(Of IReadOnlyList(Of SectionItem)) Implements IEmployeeBulkGateway.Sections
        Return _services.Reference.ListSections(True)
    End Function

    Public Function Grades() As OperationResult(Of IReadOnlyList(Of GradeItem)) Implements IEmployeeBulkGateway.Grades
        Return _services.Reference.ListGrades(True)
    End Function

    Public Function Create(draft As EmployeeDraft, placement As EmployeePlacement) As OperationResult(Of NewEmployee) Implements IEmployeeBulkGateway.Create
        Return _services.Employees.Create(draft, placement)
    End Function

    Public Function SaveBank(employeeId As Integer, details As BankDetails) As OperationResult Implements IEmployeeBulkGateway.SaveBank
        Return _services.Bank.Save(employeeId, details)
    End Function
End Class
