using Employee.Contracts.Dtos;
using Employee.Repository.Employee;
using Mapster;
using Shared.Contacts.CQRS;

namespace Employee.Features.GetDesignations;

public record GetDesignationsQuery() : IQuery<GetDesignationsResult>;
public record GetDesignationsResult(ICollection<DesignationDto> Designations);

public class GetDesignationsHandler(IEmployeeRepository repository) : IQueryHandler<GetDesignationsQuery, GetDesignationsResult>
{
    public async Task<GetDesignationsResult> Handle(GetDesignationsQuery request, CancellationToken cancellationToken)
    {
        var designations = await repository.GetDesignationsAsync(cancellationToken);
        return new GetDesignationsResult(designations.Adapt<ICollection<DesignationDto>>());
    }
}
