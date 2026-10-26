using Jobee.Workplace.Billing.Domain.Common;
using Jobee.Workplace.Shared.Domain;

namespace Jobee.Workplace.Billing.Domain.Subscriptions;

public class Subscription : Entity<Guid>
{
    public Guid OrderId { get; private set; }
    
    public Guid ProductId { get; private set; }
    
    public Guid CompanyId { get; private set; }
    
    public PeriodType PeriodType { get; private set; }
    
    public DateTimeOffset StartsAt { get; private set; }
    
    public DateTimeOffset? EndsAt { get; private set; }

    public Subscription(Guid orderId, Guid productId, Guid companyId, PeriodType periodType, DateTimeOffset startsAt)
    {
        Id = Guid.CreateVersion7();
        OrderId = orderId;
        ProductId = productId;
        CompanyId = companyId;
        PeriodType = periodType;
        StartsAt = startsAt;
    }
}