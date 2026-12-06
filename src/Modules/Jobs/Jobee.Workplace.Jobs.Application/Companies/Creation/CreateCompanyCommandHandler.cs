using Jobee.Workplace.Jobs.Application.Offers;
using Jobee.Workplace.Jobs.Contracts.Companies.Creation;
using Jobee.Workplace.Jobs.Domain.Companies;
using Jobee.Workplace.Shared.Application.Pipeline;
using Paramore.Brighter;
using Microsoft.Extensions.Logging;

namespace Jobee.Workplace.Jobs.Application.Companies.Creation;

public class CreateCompanyCommandHandler : RequestHandlerAsync<CreateCompanyCommand>
{
    private readonly ICompanyRepository _companyRepository;
    private readonly ILogger<CreateCompanyCommandHandler> _logger;

    public CreateCompanyCommandHandler(ICompanyRepository companyRepository, ILogger<CreateCompanyCommandHandler> logger)
    {
        _companyRepository = companyRepository;
        _logger = logger;
    }

    [RequestTracing(1)]
    public override async Task<CreateCompanyCommand> HandleAsync(CreateCompanyCommand command, CancellationToken cancellationToken = default)
    {
        var company = Company.CreateNew(
            command.CompanyId,
            command.Name,
            command.Description,
            command.Address.ToEntity());

        await _companyRepository.AddAsync(company, cancellationToken);

        _logger.LogInformation("Company {CompanyId} created", company.Id);

        return await base.HandleAsync(command, cancellationToken);
    }
}

