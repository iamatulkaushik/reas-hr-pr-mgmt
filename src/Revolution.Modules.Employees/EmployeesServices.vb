Imports Revolution.Core
''' <summary>The services of the Employees module, built once by EmployeesModule.Compose and handed to its forms.</summary>
Public NotInheritable Class EmployeesServices
    Public Sub New(factories As FactoryService, departments As DepartmentService, designations As DesignationService,
                   employees As EmployeeService, identifiers As EmployeeIdentifierService, bank As EmployeeBankService,
                   reference As ReferenceService, family As EmployeeFamilyService, export As EmployeeExportService,
                   statutory As EmployeeStatutoryService, education As EmployeeEducationService)
        If factories Is Nothing Then Throw New ArgumentNullException(NameOf(factories))
        If departments Is Nothing Then Throw New ArgumentNullException(NameOf(departments))
        If designations Is Nothing Then Throw New ArgumentNullException(NameOf(designations))
        If employees Is Nothing Then Throw New ArgumentNullException(NameOf(employees))
        If identifiers Is Nothing Then Throw New ArgumentNullException(NameOf(identifiers))
        If bank Is Nothing Then Throw New ArgumentNullException(NameOf(bank))
        If reference Is Nothing Then Throw New ArgumentNullException(NameOf(reference))
        If family Is Nothing Then Throw New ArgumentNullException(NameOf(family))
        If export Is Nothing Then Throw New ArgumentNullException(NameOf(export))
        If statutory Is Nothing Then Throw New ArgumentNullException(NameOf(statutory))
        If education Is Nothing Then Throw New ArgumentNullException(NameOf(education))
        Me.Factories = factories
        Me.Departments = departments
        Me.Designations = designations
        Me.Employees = employees
        Me.Identifiers = identifiers
        Me.Bank = bank
        Me.Reference = reference
        Me.Family = family
        Me.Export = export
        Me.Statutory = statutory
        Me.Education = education
    End Sub

    Public ReadOnly Property Factories As FactoryService
    Public ReadOnly Property Departments As DepartmentService
    Public ReadOnly Property Designations As DesignationService
    Public ReadOnly Property Employees As EmployeeService
    Public ReadOnly Property Identifiers As EmployeeIdentifierService
    Public ReadOnly Property Bank As EmployeeBankService
    Public ReadOnly Property Reference As ReferenceService
    Public ReadOnly Property Family As EmployeeFamilyService
    Public ReadOnly Property Export As EmployeeExportService
    Public ReadOnly Property Statutory As EmployeeStatutoryService
    Public ReadOnly Property Education As EmployeeEducationService

    ''' <summary>The row handler for the Multiple Employee and Bulk Import Employee list (ADR 0025).</summary>
    Public Function CreateBulkHandler() As IBulkRowHandler
        Return New EmployeeBulkHandler(New EmployeeBulkGateway(Me), Function() Date.Today)
    End Function
End Class
