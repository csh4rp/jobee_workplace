using Jobee.Workplace.Jobs.Contracts.Offers.Publication;
using Jobee.Workplace.Jobs.Domain.Offers;
using Jobee.Workplace.Shared.Application.Pipeline;
using Paramore.Brighter;
using Microsoft.Extensions.Logging;

namespace Jobee.Workplace.Jobs.Application.Offers.Publication;

public class UnpublishOfferCommandHandler : RequestHandlerAsync<UnpublishOfferCommand>
{
    private readonly IOfferRepository _offerRepository;
    private readonly ILogger<UnpublishOfferCommandHandler> _logger;

    public UnpublishOfferCommandHandler(IOfferRepository offerRepository, ILogger<UnpublishOfferCommandHandler> logger)
    {
        _offerRepository = offerRepository;
        _logger = logger;
    }

    [RequestTracing(1)]
    public override async Task<UnpublishOfferCommand> HandleAsync(UnpublishOfferCommand command, CancellationToken cancellationToken = default)
    {
        var offer = await _offerRepository.GetByIdAsync(command.OfferId, cancellationToken);

        offer.MarkAsUnpublished();

        await _offerRepository.UpdateAsync(offer, cancellationToken);

        _logger.LogInformation("Offer {OfferId} unpublished", offer.Id);

        return await base.HandleAsync(command, cancellationToken);
    }
}

