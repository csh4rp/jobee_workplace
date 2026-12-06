using Jobee.Workplace.Jobs.Application.Offers;
using Jobee.Workplace.Jobs.Contracts.Companies.Updating;
using Jobee.Workplace.Jobs.Domain.Companies;
using Jobee.Workplace.Shared.Application.Pipeline;
using Paramore.Brighter;
using Microsoft.Extensions.Logging;

namespace Jobee.Workplace.Jobs.Application.Companies.Updating;

public class UpdateCompanyCommandHandler : RequestHandlerAsync<UpdateCompanyCommand>
{
    private readonly ICompanyRepository _companyRepository;
    private readonly ILogger<UpdateCompanyCommandHandler> _logger;

    public UpdateCompanyCommandHandler(ICompanyRepository companyRepository, ILogger<UpdateCompanyCommandHandler> logger)
    {
        _companyRepository = companyRepository;
        _logger = logger;
    }

    [RequestTracing(1)]
    public override async Task<UpdateCompanyCommand> HandleAsync(UpdateCompanyCommand command, CancellationToken cancellationToken = default)
    {
        var company = await _companyRepository.GetByIdAsync(command.CompanyId, cancellationToken);

        company.Update(
            command.Name,
            command.Description,
            command.Address.ToEntity());

        await _companyRepository.UpdateAsync(company, cancellationToken);

        _logger.LogInformation("Company {CompanyId} updated", company.Id);

        return await base.HandleAsync(command, cancellationToken);
    }
}

