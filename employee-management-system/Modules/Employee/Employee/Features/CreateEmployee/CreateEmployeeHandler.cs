using Employee.Contracts.Dtos;
using Employee.Models;
using Employee.Repository.Employee;
using Mapster;
using Microsoft.Extensions.Logging;
using Shared.Contacts.CQRS;

namespace Employee.Features.CreateEmployee;

public record CreateEmployeeCommand(EmployeeDto Employee) : ICommand<CreateEmployeeResult>;
public record CreateEmployeeResult(bool IsSuccess, Guid employeeId);


public class CreateEmployeeHandler(IEmployeeRepository repository, ILogger<CreateEmployeeHandler> logger) : ICommandHandler<CreateEmployeeCommand, CreateEmployeeResult>
{
    public async Task<CreateEmployeeResult> Handle(CreateEmployeeCommand command, CancellationToken cancellationToken)
    {
        var employee = EmployeeEntity.Create(command.Employee.Adapt<EmployeeEntity>());
        repository.CreateEmployee(employee);
        await repository.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Employee {EmployeeId} created", employee.Id);

        return new CreateEmployeeResult(true, employee.Id);
    }
}