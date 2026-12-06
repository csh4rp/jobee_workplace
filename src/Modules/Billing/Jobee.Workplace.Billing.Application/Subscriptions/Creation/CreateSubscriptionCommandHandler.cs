using Jobee.Workplace.Billing.Contracts.Subscriptions.Creation;
using Jobee.Workplace.Billing.Domain.Subscriptions;
using Jobee.Workplace.Shared.Application.Pipeline;
using Paramore.Brighter;
using Microsoft.Extensions.Logging;
using Subscription = Jobee.Workplace.Billing.Domain.Subscriptions.Subscription;

namespace Jobee.Workplace.Billing.Application.Subscriptions.Creation;

public class CreateSubscriptionCommandHandler : RequestHandlerAsync<CreateSubscriptionCommand>
{
    private readonly ISubscriptionRepository _subscriptionRepository;
    private readonly ILogger<CreateSubscriptionCommandHandler> _logger;

    public CreateSubscriptionCommandHandler(ISubscriptionRepository subscriptionRepository,
        ILogger<CreateSubscriptionCommandHandler> logger)
    {
        _subscriptionRepository = subscriptionRepository;
        _logger = logger;
    }

    [RequestTracing(1)]
    public override async Task<CreateSubscriptionCommand> HandleAsync(CreateSubscriptionCommand command, CancellationToken cancellationToken = default)
    {
        var subscription = new Subscription(
            id: command.SubscriptionId,
            productId: command.ProductId,
            companyId: command.CompanyId,
            price: command.Price,
            period: command.Period,
            startsAt: command.StartsAt);

        await _subscriptionRepository.AddAsync(subscription, cancellationToken);

        _logger.LogInformation("Subscription {SubscriptionId} created for Company {CompanyId} and Product {ProductId}",
            subscription.Id, subscription.CompanyId, subscription.ProductId);

        return await base.HandleAsync(command, cancellationToken);
    }
}
