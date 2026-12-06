using Jobee.Workplace.Jobs.Contracts.Offers.Updating;
using Jobee.Workplace.Jobs.Domain.Offers;
using Jobee.Workplace.Shared.Application.Pipeline;
using Paramore.Brighter;
using Microsoft.Extensions.Logging;

namespace Jobee.Workplace.Jobs.Application.Offers.Updating;

public class UpdateOfferCommandHandler : RequestHandlerAsync<UpdateOfferCommand>
{
    private readonly IOfferRepository _offerRepository;
    private readonly ILogger<UpdateOfferCommandHandler> _logger;

    public UpdateOfferCommandHandler(IOfferRepository offerRepository, ILogger<UpdateOfferCommandHandler> logger)
    {
        _offerRepository = offerRepository;
        _logger = logger;
    }

    [RequestTracing(1)]
    public override async Task<UpdateOfferCommand> HandleAsync(UpdateOfferCommand command, CancellationToken cancellationToken = default)
    {
        var offer = await _offerRepository.GetByIdAsync(command.OfferId, cancellationToken);

        var requirements = command.Requirements.Select(r => r.ToRequirement(offer.Id));

        var locations = command.Locations.Select(l => l.ToLocation(offer.Id));

        offer.Update(
            command.CategoryId,
            command.Title,
            command.Description, 
            command.WorkType.ToWorkType(),
            command.ContractType.ToContractType(),
            requirements,
            locations);

        await _offerRepository.UpdateAsync(offer, cancellationToken);

        _logger.LogInformation("Offer {OfferId} updated", offer.Id);

        return await base.HandleAsync(command, cancellationToken);
    }
}

