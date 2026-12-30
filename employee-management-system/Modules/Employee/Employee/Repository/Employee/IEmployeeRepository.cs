using Employee.Contracts.Dtos;
using Employee.Models;
using Shared.Contacts.Pagination;

namespace Employee.Repository.Employee;

public interface IEmployeeRepository
{ 
    void CreateEmployee(EmployeeEntity employee);
    void CreateDesignation(Designation designation);
    void UpdateEmployee(EmployeeEntity employee);
    Task<EmployeeEntity> GetEmployeeByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<ICollection<EmployeeDto>> GetEmployeeAsync(PaginationRequest pagination, CancellationToken cancellationToken);
    Task<int> CountEmployeesAsync(CancellationToken cancellationToken);
    Task<ICollection<Designation>> GetDesignationsAsync(CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}