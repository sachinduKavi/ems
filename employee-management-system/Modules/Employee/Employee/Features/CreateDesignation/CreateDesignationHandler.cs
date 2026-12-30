using Employee.Contracts.Dtos;
using Employee.Data;
using Employee.Models;
using Employee.Repository.Employee;
using Mapster;
using Microsoft.Extensions.Logging;
using Shared.Contacts.CQRS;

namespace Employee.Features.CreateDesignation;

public record CreateDesignationCommand(DesignationDto Designation) : ICommand<CreateDesignationResult>;
public record CreateDesignationResult(bool IsSuccess, Guid DesignationId);

internal class CreateDesignationHandler(IEmployeeRepository repository, ILogger<CreateDesignationHandler> logger) : ICommandHandler<CreateDesignationCommand, CreateDesignationResult>
{
    public async Task<CreateDesignationResult> Handle(CreateDesignationCommand command, CancellationToken cancellationToken)
    {
        var designation = command.Designation.Adapt<Designation>();
        repository.CreateDesignation(designation);
        await repository.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Designation {DesignationId} created", designation.Id);

        return new CreateDesignationResult(true, designation.Id);
    }
}