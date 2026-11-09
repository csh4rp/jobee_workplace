using Jobee.Workplace.Billing.Contracts.Subscriptions.Renewal;
using Jobee.Workplace.Billing.Domain.Subscriptions;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Jobee.Workplace.Billing.Application.Subscriptions.Renewal;

public class RenewSubscriptionCommandHandler : IRequestHandler<RenewSubscriptionCommand>
{
    private readonly ISubscriptionRepository _subscriptionRepository;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<RenewSubscriptionCommandHandler> _logger;

    public RenewSubscriptionCommandHandler(ISubscriptionRepository subscriptionRepository,
        TimeProvider timeProvider,
        ILogger<RenewSubscriptionCommandHandler> logger)
    {
        _subscriptionRepository = subscriptionRepository;
        _timeProvider = timeProvider;
        _logger = logger;
    }

    public async Task Handle(RenewSubscriptionCommand request, CancellationToken cancellationToken)
    {
        var subscription = await _subscriptionRepository.GetByIdAsync(request.SubscriptionId, cancellationToken);

        subscription.MarkAsRenewed(_timeProvider.GetUtcNow());

        await _subscriptionRepository.UpdateAsync(subscription, cancellationToken);

        _logger.LogInformation("Subscription {SubscriptionId} renewed", subscription.Id);
    }
}
