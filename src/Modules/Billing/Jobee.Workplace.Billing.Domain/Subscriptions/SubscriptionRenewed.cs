using Jobee.Workplace.Shared.Domain;

namespace Jobee.Workplace.Billing.Domain.Subscriptions;

public record SubscriptionRenewed(Guid SubscriptionId) : IDomainEvent;