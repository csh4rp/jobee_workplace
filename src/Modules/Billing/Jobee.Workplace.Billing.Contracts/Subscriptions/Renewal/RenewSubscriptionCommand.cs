using MediatR;

namespace Jobee.Workplace.Billing.Contracts.Subscriptions.Renewal;

public record RenewSubscriptionCommand(Guid SubscriptionId) : IRequest;
