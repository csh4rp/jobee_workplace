using Jobee.Workplace.Jobs.Contracts.Offers.Creation;
using Jobee.Workplace.Jobs.Domain.Offers;
using Jobee.Workplace.Shared.Application.Pipeline;
using Paramore.Brighter;
using Microsoft.Extensions.Logging;

namespace Jobee.Workplace.Jobs.Application.Offers.Creation;

public class CreateOfferCommandHandler : RequestHandlerAsync<CreateOfferCommand>
{
    private readonly IOfferRepository _offerRepository;
    private readonly ILogger<CreateOfferCommandHandler> _logger;

    public CreateOfferCommandHandler(IOfferRepository offerRepository, ILogger<CreateOfferCommandHandler> logger)
    {
        _offerRepository = offerRepository;
        _logger = logger;
    }

    [RequestTracing(1)]
    public override async Task<CreateOfferCommand> HandleAsync(CreateOfferCommand command, CancellationToken cancellationToken = default)
    {
        var offerId = command.OfferId;

        var requirements = command.Requirements.Select(r => r.ToRequirement(offerId));
        var locations = command.Locations.Select(l => l.ToLocation(offerId));

        var offer = new Offer(
            offerId,
            command.CompanyId,
            command.CategoryId,
            DateTimeOffset.UtcNow,
            command.Title,
            command.Description,
            command.WorkType.ToWorkType(),
            command.ContractType.ToContractType(),
            requirements,
            locations);

        await _offerRepository.AddAsync(offer, cancellationToken);

        _logger.LogInformation("Offer {OfferId} created", offer.Id);

        return await base.HandleAsync(command, cancellationToken);
    }
}


