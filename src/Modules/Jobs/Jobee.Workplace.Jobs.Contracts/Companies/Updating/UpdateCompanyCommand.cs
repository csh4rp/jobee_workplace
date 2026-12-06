using Jobee.Workplace.Shared.Contracts.Commands;
using Jobee.Workplace.Jobs.Contracts.Shared;

namespace Jobee.Workplace.Jobs.Contracts.Companies.Updating;

public record UpdateCompanyCommand : CommandBase
{
    public Guid CompanyId { get; private set; }

    public required string Name { get; init; }

    public required string Description { get; init; }

    public required AddressModel Address { get; init; }

    public void SetCompanyId(Guid companyId) => CompanyId = companyId;
}

