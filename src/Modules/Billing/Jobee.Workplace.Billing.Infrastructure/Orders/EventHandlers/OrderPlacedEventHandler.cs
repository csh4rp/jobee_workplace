using Jobee.Workplace.Billing.Contracts.Invoicing.Creation;
using Jobee.Workplace.Billing.Domain.Orders;
using MassTransit;
using MediatR;

namespace Jobee.Workplace.Billing.Infrastructure.Orders.EventHandlers;

/// <summary>Issues an invoice for every placed order.</summary>
internal sealed class OrderPlacedEventHandler : IConsumer<OrderPlaced>
{
    private readonly ISender _sender;

    public OrderPlacedEventHandler(ISender sender) => _sender = sender;

    public async Task Consume(ConsumeContext<OrderPlaced> context)
    {
        await _sender.Send(new CreateOrderInvoiceCommand(context.Message.OrderId), context.CancellationToken);
    }
}
