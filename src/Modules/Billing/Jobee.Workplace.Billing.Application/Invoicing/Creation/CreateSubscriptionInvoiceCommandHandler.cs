using Jobee.Workplace.Billing.Contracts.Invoicing.Creation;
using Jobee.Workplace.Billing.Domain.Invoicing;
using Jobee.Workplace.Billing.Domain.Subscriptions;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Jobee.Workplace.Billing.Application.Invoicing.Creation;

public class CreateSubscriptionInvoiceCommandHandler : IRequestHandler<CreateSubscriptionInvoiceCommand, Guid>
{
    private readonly ISubscriptionRepository _subscriptionRepository;
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<CreateSubscriptionInvoiceCommandHandler> _logger;

    public CreateSubscriptionInvoiceCommandHandler(ISubscriptionRepository subscriptionRepository,
        IInvoiceRepository invoiceRepository,
        TimeProvider timeProvider,
        ILogger<CreateSubscriptionInvoiceCommandHandler> logger)
    {
        _subscriptionRepository = subscriptionRepository;
        _invoiceRepository = invoiceRepository;
        _timeProvider = timeProvider;
        _logger = logger;
    }

    public async Task<Guid> Handle(CreateSubscriptionInvoiceCommand request, CancellationToken cancellationToken)
    {
        var subscription = await _subscriptionRepository.GetByIdAsync(request.SubscriptionId, cancellationToken);

        var invoice = Invoice.FromSubscription(subscription.Id, _timeProvider.GetUtcNow(), subscription.Price);

        await _invoiceRepository.AddAsync(invoice, cancellationToken);

        _logger.LogInformation("Invoice {InvoiceId} created for Subscription {SubscriptionId}",
            invoice.Id, subscription.Id);

        return invoice.Id;
    }
}
