using Employee.Contracts.Dtos;
using Employee.Data;
using Employee.Models;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Shared.Contacts.Pagination;

namespace Employee.Repository.Employee;

public class EmployeeRepository(EmployeeDbContext context) : IEmployeeRepository
{
    public void CreateEmployee(EmployeeEntity employee) => context.Employees.Add(employee);
    public void CreateDesignation(Designation designation) => context.Designations.Add(designation);

    public async Task<ICollection<EmployeeEntity>> GetEmployeeAsync(PaginationRequest pagination, CancellationToken cancellationToken)
        => await context.Employees
            .Include(emp => emp.EmployeeDesignation)
            .Where(emp => pagination.LastPageKey < emp.PaginationKey)
            .OrderBy(emp => emp.PaginationKey)
            .Skip((Math.Max(pagination.Page, 1) - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync(cancellationToken);
    public async Task<int> CountEmployeesAsync(CancellationToken cancellationToken) => await context.Employees.CountAsync(cancellationToken);
    public async Task<ICollection<Designation>> GetDesignationsAsync(CancellationToken cancellationToken)
        => await context.Designations
            .OrderBy(designation => designation.Name)
            .ToListAsync(cancellationToken);
    public async Task SaveChangesAsync(CancellationToken cancellationToken) => await context.SaveChangesAsync(cancellationToken);
}