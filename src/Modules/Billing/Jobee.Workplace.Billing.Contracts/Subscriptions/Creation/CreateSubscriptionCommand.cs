using Jobee.Workplace.Billing.Common.Enums;
using Jobee.Workplace.Shared.Common.Models;
using MediatR;

namespace Jobee.Workplace.Billing.Contracts.Subscriptions.Creation;

public record CreateSubscriptionCommand(Guid ProductId, Money Price, Period Period, DateTimeOffset StartsAt) : IRequest<Guid>
{
    public Guid CompanyId { get; private set; }

    public void SetCompanyId(Guid companyId) => CompanyId = companyId;
}
