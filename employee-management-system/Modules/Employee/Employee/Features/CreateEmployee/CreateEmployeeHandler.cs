using Employee.Contracts.Dtos;
using Employee.Models;
using Employee.Repository.Employee;
using Mapster;
using Shared.Contacts.CQRS;

namespace Employee.Features.CreateEmployee;

public record CreateEmployeeCommand(EmployeeDto Employee) : ICommand<CreateEmployeeResult>;
public record CreateEmployeeResult(bool IsSuccess, Guid employeeId);


public class CreateEmployeeHandler(IEmployeeRepository repository) : ICommandHandler<CreateEmployeeCommand, CreateEmployeeResult>
{
    public async Task<CreateEmployeeResult> Handle(CreateEmployeeCommand command, CancellationToken cancellationToken)
    {
        var employee = command.Employee.Adapt<EmployeeEntity>();
        repository.CreateEmployee(employee);
        await repository.SaveChangesAsync(cancellationToken);

        return new CreateEmployeeResult(true, employee.Id);
    }
}