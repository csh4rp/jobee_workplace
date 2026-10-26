using Jobee.Workplace.Shared.Domain;

namespace Jobee.Workplace.Billing.Domain.Slots;

public sealed class Slot : Entity<Guid>
{
    public Guid OrderId { get; private set; }
    
    public Guid CompanyId { get; private set; }
    
    public Guid ProductId { get; private set; }
    
    public DateTimeOffset ExpiresAt { get; private set; }
    
    public Guid? AcquiredByOfferId { get; private set; }
    
    public DateTimeOffset? AcquiredAt { get; private set; }

    public Slot(Guid orderId, Guid companyId, Guid productId, DateTimeOffset expiresAt)
    {
        Id = Guid.CreateVersion7();
        OrderId = orderId;
        CompanyId = companyId;
        ProductId = productId;
        ExpiresAt = expiresAt;
    }

    public void Acquire(Guid offerId, DateTimeOffset timestamp)
    {
        if (AcquiredAt is not null)
        {
            throw new InvalidOperationException("Slot has already been acquired.");
        }
        
        if (timestamp > ExpiresAt)
        {
            throw new InvalidOperationException("Slot has expired.");
        }

        AcquiredByOfferId = offerId;
        AcquiredAt = timestamp;
        EnqueueEvent(new SlotAcquired(Id, CompanyId, ProductId));
    }
}