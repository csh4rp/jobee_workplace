using Jobee.Workplace.Billing.Contracts.Slots.Common;
using Jobee.Workplace.Billing.Domain.Slots;
using Microsoft.Extensions.Logging;

namespace Jobee.Workplace.Billing.Application.Slots.Common;

internal sealed class SlotService : ISlotService
{
    private readonly ISlotRepository _slotRepository;
    private readonly ILogger<SlotService> _logger;
    private readonly TimeProvider _timeProvider;

    public SlotService(ISlotRepository slotRepository, ILogger<SlotService> logger, TimeProvider timeProvider)
    {
        _slotRepository = slotRepository;
        _logger = logger;
        _timeProvider = timeProvider;
    }

    public async Task<bool> TryAcquireSlotAsync(Guid companyId, Guid offerId, CancellationToken cancellationToken)
    {
        var slot = await _slotRepository.FindFirstAvailableSlotAsync(companyId, cancellationToken);

        if (slot is null)
        {
            _logger.LogInformation("No available slots for company {CompanyId} and offer {OfferId}", companyId, offerId);
            return false;
        }

        slot.Acquire(offerId, _timeProvider.GetUtcNow());

        await _slotRepository.UpdateAsync(slot, cancellationToken);

        _logger.LogInformation("Slot {SlotId} acquired for company {CompanyId} and offer {OfferId}", slot.Id, companyId, offerId);

        return true;
   }
}