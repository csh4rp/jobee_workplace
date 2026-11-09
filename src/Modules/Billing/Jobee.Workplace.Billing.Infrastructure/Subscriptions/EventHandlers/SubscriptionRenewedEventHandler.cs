using Jobee.Workplace.Billing.Contracts.Invoicing.Creation;
using Jobee.Workplace.Billing.Domain.Subscriptions;
using MassTransit;
using MediatR;

namespace Jobee.Workplace.Billing.Infrastructure.Subscriptions.EventHandlers;

/// <summary>Issues an invoice for every subscription renewal.</summary>
internal sealed class SubscriptionRenewedEventHandler : IConsumer<SubscriptionRenewed>
{
    private readonly ISender _sender;

    public SubscriptionRenewedEventHandler(ISender sender) => _sender = sender;

    public async Task Consume(ConsumeContext<SubscriptionRenewed> context)
    {
        await _sender.Send(new CreateSubscriptionInvoiceCommand(context.Message.SubscriptionId),
            context.CancellationToken);
    }
}
