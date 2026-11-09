using Jobee.Workplace.Billing.Contracts.Subscriptions.Creation;
using Jobee.Workplace.Billing.Domain.Subscriptions;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Jobee.Workplace.Billing.Application.Subscriptions.Creation;

public class CreateSubscriptionCommandHandler : IRequestHandler<CreateSubscriptionCommand, Guid>
{
    private readonly ISubscriptionRepository _subscriptionRepository;
    private readonly ILogger<CreateSubscriptionCommandHandler> _logger;

    public CreateSubscriptionCommandHandler(ISubscriptionRepository subscriptionRepository,
        ILogger<CreateSubscriptionCommandHandler> logger)
    {
        _subscriptionRepository = subscriptionRepository;
        _logger = logger;
    }

    public async Task<Guid> Handle(CreateSubscriptionCommand request, CancellationToken cancellationToken)
    {
        var subscription = new Subscription(
            productId: request.ProductId,
            companyId: request.CompanyId,
            price: request.Price,
            period: request.Period,
            startsAt: request.StartsAt);

        await _subscriptionRepository.AddAsync(subscription, cancellationToken);

        _logger.LogInformation("Subscription {SubscriptionId} created for Company {CompanyId} and Product {ProductId}",
            subscription.Id, subscription.CompanyId, subscription.ProductId);

        return subscription.Id;
    }
}
