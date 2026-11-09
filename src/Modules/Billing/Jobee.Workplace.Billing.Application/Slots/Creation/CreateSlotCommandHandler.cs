using Jobee.Workplace.Billing.Contracts.Slots.Creation;
using Jobee.Workplace.Billing.Domain.Orders;
using Jobee.Workplace.Billing.Domain.Slots;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Jobee.Workplace.Billing.Application.Slots.Creation;

public class CreateSlotCommandHandler : IRequestHandler<CreateSlotCommand, Guid>
{
    // TODO: move to product configuration once products carry their own slot validity.
    private static readonly TimeSpan SlotValidity = TimeSpan.FromDays(30);

    private readonly IOrderRepository _orderRepository;
    private readonly ISlotRepository _slotRepository;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<CreateSlotCommandHandler> _logger;

    public CreateSlotCommandHandler(IOrderRepository orderRepository,
        ISlotRepository slotRepository,
        TimeProvider timeProvider,
        ILogger<CreateSlotCommandHandler> logger)
    {
        _orderRepository = orderRepository;
        _slotRepository = slotRepository;
        _timeProvider = timeProvider;
        _logger = logger;
    }

    public async Task<Guid> Handle(CreateSlotCommand request, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken);

        var slot = new Slot(
            invoiceId: request.InvoiceId,
            companyId: order.CompanyId,
            productId: order.ProductId,
            expiresAt: _timeProvider.GetUtcNow().Add(SlotValidity));

        await _slotRepository.AddAsync(slot, cancellationToken);

        _logger.LogInformation("Slot {SlotId} created for Company {CompanyId} from Invoice {InvoiceId}",
            slot.Id, slot.CompanyId, slot.InvoiceId);

        return slot.Id;
    }
}
