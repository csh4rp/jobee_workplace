namespace Jobee.Workplace.Billing.Domain.Subscriptions;

public interface ISubscriptionRepository
{
    Task<Subscription> GetByIdAsync(Guid subscriptionId, CancellationToken cancellationToken);
    
    Task AddAsync(Subscription subscription, CancellationToken cancellationToken);
    
    Task UpdateAsync(Subscription subscription, CancellationToken cancellationToken);
}