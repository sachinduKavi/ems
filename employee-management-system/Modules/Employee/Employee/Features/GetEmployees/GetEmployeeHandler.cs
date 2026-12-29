using Employee.Contracts.Dtos;
using Employee.Repository.Employee;
using Mapster;
using Shared.Contacts.CQRS;
using Shared.Contacts.Pagination;

namespace Employee.Features.GetEmployees;

public record GetEmployeeQuery(PaginationRequest paginationRequest) : IQuery<GetEmployeeResult>;
public record GetEmployeeResult(ICollection<EmployeeDto> Employees, int TotalCount);

public class GetEmployeeHandler(IEmployeeRepository repository) : IQueryHandler<GetEmployeeQuery, GetEmployeeResult>
{
    public async Task<GetEmployeeResult> Handle(GetEmployeeQuery request, CancellationToken cancellationToken)
    {
        var employees = await repository.GetEmployeeAsync(request.paginationRequest, cancellationToken);
        var totalCount = await repository.CountEmployeesAsync(cancellationToken);
        var employeesDto = employees.Select(employee =>
        {
            var dto = employee.Adapt<EmployeeDto>();
            dto.DesignationName = employee.EmployeeDesignation?.Name;
            return dto;
        }).ToList();
        
        return new GetEmployeeResult(employeesDto, totalCount);
    }
}