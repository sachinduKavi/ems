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
    public void UpdateEmployee(EmployeeEntity employee) => context.Employees.Update(employee);

    public async Task<EmployeeEntity> GetEmployeeByIdAsync(Guid id, CancellationToken cancellationToken)
        => await context.Employees
            .FirstAsync(emp => emp.Id == id, cancellationToken);

    public async Task<ICollection<EmployeeDto>> GetEmployeeAsync(PaginationRequest pagination, CancellationToken cancellationToken)
    {
        var employees = await context.Employees
            .AsNoTracking()
            .Include(emp => emp.EmployeeDesignation)
            .Where(emp => pagination.LastPageKey < emp.PaginationKey)
            .OrderBy(emp => emp.PaginationKey)
            .Skip((Math.Max(pagination.Page, 1) - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync(cancellationToken);

        return employees.Select(employee =>
        {
            var dto = employee.Adapt<EmployeeDto>();
            dto.DesignationName = employee.EmployeeDesignation?.Name;
            return dto;
        }).ToList();
    }
    public async Task<int> CountEmployeesAsync(CancellationToken cancellationToken) => await context.Employees.CountAsync(cancellationToken);
    public async Task<ICollection<Designation>> GetDesignationsAsync(CancellationToken cancellationToken)
        => await context.Designations
            .OrderBy(designation => designation.Name)
            .ToListAsync(cancellationToken);
    public async Task SaveChangesAsync(CancellationToken cancellationToken) => await context.SaveChangesAsync(cancellationToken);
}