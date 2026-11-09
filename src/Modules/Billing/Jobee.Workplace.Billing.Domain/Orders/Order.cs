using Jobee.Workplace.Shared.Common.Models;
using Jobee.Workplace.Shared.Domain;

namespace Jobee.Workplace.Billing.Domain.Orders;

public sealed class Order : Entity<Guid>
{
    public Guid CompanyId { get; private set; }
    
    public DateTimeOffset CreatedAt { get; private set; }
    
    public Guid ProductId { get; private set; }
    
    public Money Price { get; private set; }

    public Order(Guid companyId, DateTimeOffset createdAt, Guid productId, Money price)
    {
        Id = Guid.CreateVersion7();
        CompanyId = companyId;
        CreatedAt = createdAt;
        ProductId = productId;
        Price = price;
        EnqueueEvent(new OrderPlaced(Id, CompanyId, ProductId));
    }
}