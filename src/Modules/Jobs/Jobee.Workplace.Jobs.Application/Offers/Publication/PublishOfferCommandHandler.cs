using Jobee.Workplace.Billing.Contracts.Slots;
using Jobee.Workplace.Billing.Contracts.Slots.Common;
using Jobee.Workplace.Jobs.Contracts.Offers.Publication;
using Jobee.Workplace.Jobs.Domain.Offers;
using Jobee.Workplace.Shared.Application.Exceptions;
using Jobee.Workplace.Shared.Application.Pipeline;
using Paramore.Brighter;
using Microsoft.Extensions.Logging;

namespace Jobee.Workplace.Jobs.Application.Offers.Publication;

public class PublishOfferCommandHandler : RequestHandlerAsync<PublishOfferCommand>
{
    private readonly IOfferRepository _offerRepository;
    private readonly ISlotService _slotService;
    private readonly ILogger<PublishOfferCommandHandler> _logger;
    private readonly TimeProvider _timeProvider;

    public PublishOfferCommandHandler(IOfferRepository offerRepository,
        ISlotService slotService, 
        ILogger<PublishOfferCommandHandler> logger, TimeProvider timeProvider)
    {
        _offerRepository = offerRepository;
        _slotService = slotService;
        _logger = logger;
        _timeProvider = timeProvider;
    }

    [RequestTracing(1)]
    public override async Task<PublishOfferCommand> HandleAsync(PublishOfferCommand command, CancellationToken cancellationToken = default)
    {
        var offer = await _offerRepository.GetByIdAsync(command.OfferId, cancellationToken);

        if (!await _slotService.TryAcquireSlotAsync(offer.CompanyId, offer.Id, cancellationToken))
        {
            _logger.LogWarning("No available slots for company {CompanyId} and offer {OfferId}", offer.CompanyId, offer.Id);
            throw new ConflictException("No available slots for this company");
        }

        offer.MarkAsPublished(_timeProvider.GetUtcNow());

        await _offerRepository.UpdateAsync(offer, cancellationToken);

        _logger.LogInformation("Offer {OfferId} published", offer.Id);

        return await base.HandleAsync(command, cancellationToken);
    }
}

