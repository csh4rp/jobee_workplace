using Jobee.Workplace.Billing.Contracts.Subscriptions.Renewal;
using Jobee.Workplace.Billing.Domain.Subscriptions;
using Jobee.Workplace.Shared.Application.Pipeline;
using Paramore.Brighter;
using Microsoft.Extensions.Logging;

namespace Jobee.Workplace.Billing.Application.Subscriptions.Renewal;

public class RenewSubscriptionCommandHandler : RequestHandlerAsync<RenewSubscriptionCommand>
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

    [RequestTracing(1)]
    public override async Task<RenewSubscriptionCommand> HandleAsync(RenewSubscriptionCommand command, CancellationToken cancellationToken = default)
    {
        var subscription = await _subscriptionRepository.GetByIdAsync(command.SubscriptionId, cancellationToken);

        subscription.Renew(_timeProvider.GetUtcNow());

        await _subscriptionRepository.UpdateAsync(subscription, cancellationToken);

        _logger.LogInformation("Subscription {SubscriptionId} renewed", subscription.Id);

        return await base.HandleAsync(command, cancellationToken);
    }
}
