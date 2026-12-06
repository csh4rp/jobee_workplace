using Jobee.Workplace.Shared.Contracts.Commands;

namespace Jobee.Workplace.Billing.Contracts.Subscriptions.Renewal;

public record RenewSubscriptionCommand(Guid SubscriptionId) : CommandBase;
