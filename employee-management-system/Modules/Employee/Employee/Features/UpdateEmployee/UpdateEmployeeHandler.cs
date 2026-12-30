using Employee.Contracts.Dtos;
using Employee.Models;
using Employee.Repository.Employee;
using Mapster;
using Shared.Contacts.CQRS;

namespace Employee.Features.UpdateEmployee;

public record UpdateEmployeeCommand(EmployeeDto Employee) : ICommand<UpdateEmployeeResult>;
public record UpdateEmployeeResult(bool IsSuccess);

public class UpdateEmployeeHandler(IEmployeeRepository repository) : ICommandHandler<UpdateEmployeeCommand, UpdateEmployeeResult>
{
    public async Task<UpdateEmployeeResult> Handle(UpdateEmployeeCommand command, CancellationToken cancellationToken)
    {
        var employee = command.Employee.Adapt<EmployeeEntity>();
        
        // Fetch the employee entity from the database 
        var dbEmployee = await repository
            .GetEmployeeByIdAsync(command.Employee.Id 
                                  ?? throw new Exception("Employee id is required"), cancellationToken);
        dbEmployee.Update(employee);

        await repository.SaveChangesAsync(cancellationToken);
        return new UpdateEmployeeResult(true);
    }
}