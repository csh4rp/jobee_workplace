using Jobee.Workplace.Billing.Common.Enums;
using Jobee.Workplace.Shared.Common.Models;
using Jobee.Workplace.Shared.Contracts.Commands;

namespace Jobee.Workplace.Billing.Contracts.Subscriptions.Creation;

public record CreateSubscriptionCommand(Guid ProductId, Money Price, Period Period, DateTimeOffset StartsAt) : CommandBase
{
    public Guid SubscriptionId { get; private set; }

    public Guid CompanyId { get; private set; }

    public void SetSubscriptionId(Guid subscriptionId) => SubscriptionId = subscriptionId;

    public void SetCompanyId(Guid companyId) => CompanyId = companyId;
}
