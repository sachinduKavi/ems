using Employee.Contracts.Dtos;
using Employee.Data;
using Employee.Models;
using Employee.Repository.Employee;
using Mapster;
using Shared.Contacts.CQRS;

namespace Employee.Features.CreateDesignation;

public record CreateDesignationCommand(DesignationDto Designation) : ICommand<CreateDesignationResult>;
public record CreateDesignationResult(bool IsSuccess, Guid DesignationId);

internal class CreateDesignationHandler(IEmployeeRepository repository) : ICommandHandler<CreateDesignationCommand, CreateDesignationResult>
{
    public async Task<CreateDesignationResult> Handle(CreateDesignationCommand command, CancellationToken cancellationToken)
    {
        var designation = command.Designation.Adapt<Designation>();
        repository.CreateDesignation(designation);
        await repository.SaveChangesAsync(cancellationToken);

        return new CreateDesignationResult(true, designation.Id);
    }
}