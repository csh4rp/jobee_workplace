using Jobee.Workplace.Billing.Contracts.Slots.Acquisition;
using Jobee.Workplace.Billing.Domain.Slots;
using Jobee.Workplace.Shared.Application.Exceptions;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Jobee.Workplace.Billing.Application.Slots.Acquisition;

public class AcquireSlotCommandHandler : IRequestHandler<AcquireSlotCommand>
{
    private readonly ISlotRepository _slotRepository;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<AcquireSlotCommandHandler> _logger;

    public AcquireSlotCommandHandler(ISlotRepository slotRepository,
        TimeProvider timeProvider,
        ILogger<AcquireSlotCommandHandler> logger)
    {
        _slotRepository = slotRepository;
        _timeProvider = timeProvider;
        _logger = logger;
    }

    public async Task Handle(AcquireSlotCommand request, CancellationToken cancellationToken)
    {
        var slot = await _slotRepository.GetByIdAsync(request.SlotId, cancellationToken);

        if (slot.CompanyId != request.CompanyId)
        {
            throw new ForbiddenException();
        }

        slot.Acquire(request.OfferId, _timeProvider.GetUtcNow());

        await _slotRepository.UpdateAsync(slot, cancellationToken);

        _logger.LogInformation("Slot {SlotId} acquired by Offer {OfferId}", slot.Id, request.OfferId);
    }
}
