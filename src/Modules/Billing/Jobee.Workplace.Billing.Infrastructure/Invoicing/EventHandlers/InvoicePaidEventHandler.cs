using Jobee.Workplace.Billing.Contracts.Slots.Creation;
using Jobee.Workplace.Billing.Domain.Invoicing;
using MassTransit;
using MediatR;

namespace Jobee.Workplace.Billing.Infrastructure.Invoicing.EventHandlers;

/// <summary>Grants a slot once an order invoice has been paid.</summary>
internal sealed class InvoicePaidEventHandler : IConsumer<InvoicePaid>
{
    private readonly ISender _sender;

    public InvoicePaidEventHandler(ISender sender) => _sender = sender;

    public async Task Consume(ConsumeContext<InvoicePaid> context)
    {
        if (context.Message.OrderId is not { } orderId)
        {
            return;
        }

        await _sender.Send(new CreateSlotCommand(context.Message.InvoiceId, orderId), context.CancellationToken);
    }
}
