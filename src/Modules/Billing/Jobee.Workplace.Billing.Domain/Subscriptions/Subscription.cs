using Jobee.Workplace.Billing.Common.Enums;
using Jobee.Workplace.Shared.Common.Models;
using Jobee.Workplace.Shared.Domain;

namespace Jobee.Workplace.Billing.Domain.Subscriptions;

public class Subscription : AggregateRoot<Guid>
{
    public Guid ProductId { get; private set; }
    
    public Guid CompanyId { get; private set; }
    
    public Money Price { get; private set; }
    
    public Period Period { get; private set; }
    
    public DateTimeOffset StartsAt { get; private set; }
    
    public DateTimeOffset? EndsAt { get; private set; }

    public DateTimeOffset? LastRenewedAt { get; private set; }

    public Subscription(Guid productId, Guid companyId, Money price, Period period, DateTimeOffset startsAt)
    {
        Id = Guid.CreateVersion7();
        ProductId = productId;
        CompanyId = companyId;
        Price = price;
        Period = period;
        StartsAt = startsAt;
    }

    public bool IsRenewalDue(DateTimeOffset timestamp)
    {
        if (EndsAt.HasValue && timestamp >= EndsAt.Value)
        {
            return false;
        }

        var latestRenewalDate = LastRenewedAt ?? StartsAt;
        var nextRenewalDate = latestRenewalDate.Add(GetRenewalInterval());
        
        return nextRenewalDate.Date <= timestamp.Date;
    }
    
    public void MarkAsRenewed(DateTimeOffset timestamp)
    {
        if (!IsRenewalDue(timestamp))
        {
            throw new InvalidOperationException("Renewal is not due yet.");
        }

        LastRenewedAt = timestamp;
        EnqueueEvent(new SubscriptionRenewed(Id));
    }
    
    private TimeSpan GetRenewalInterval()
    {
        return Period switch
        {
            Period.Weekly => TimeSpan.FromDays(7),
            Period.Monthly => TimeSpan.FromDays(30),
            Period.Quarterly => TimeSpan.FromDays(90),
            Period.Yearly => TimeSpan.FromDays(365),
            Period.None => TimeSpan.Zero,
            Period.Daily => TimeSpan.FromDays(1),
            _ => throw new InvalidOperationException("Invalid period type.")
        };
    }
    
    
}