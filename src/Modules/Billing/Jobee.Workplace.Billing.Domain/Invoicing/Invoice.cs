using Jobee.Workplace.Shared.Common.Models;
using Jobee.Workplace.Shared.Domain;

namespace Jobee.Workplace.Billing.Domain.Invoicing;

public sealed class Invoice : Entity<Guid>
{
    public Guid? OrderId { get; private set; }

    public Guid? SubscriptionId { get; private set; }
    
    public Guid CompanyId { get; private set; }
    
    public DateTimeOffset CreatedAt { get; private set; }
    
    public DateTimeOffset? PaidAt { get; private set; }
    
    public InvoiceStatus Status { get; private set; }
    
    public Money Price { get; private set; }

    private Invoice(Guid? orderId, Guid? subscriptionId, Guid companyId, DateTimeOffset createdAt, Money price)
    {
        Id = Guid.CreateVersion7();
        OrderId = orderId;
        SubscriptionId = subscriptionId;
        CompanyId = companyId;
        CreatedAt = createdAt;
        Status = InvoiceStatus.Pending;
        Price = price;
        EnqueueEvent(new InvoiceCreated(Id));
    }
    
    public void MarkAsPaid(DateTimeOffset timestamp)
    {
        if (Status != InvoiceStatus.Pending)
        {
            throw new InvalidOperationException("Only pending invoices can be marked as paid.");
        }

        Status = InvoiceStatus.Paid;
        PaidAt = timestamp;
        EnqueueEvent(new InvoicePaid(Id, OrderId, SubscriptionId));
    }
    
    public void MarkAsOverdue()
    {
        if (Status != InvoiceStatus.Pending)
        {
            throw new InvalidOperationException("Only pending invoices can be marked as overdue.");
        }

        Status = InvoiceStatus.Overdue;
    }
    
    public void MarkAsCanceled()
    {
        if (Status != InvoiceStatus.Pending)
        {
            throw new InvalidOperationException("Only pending invoices can be marked as canceled.");
        }

        Status = InvoiceStatus.Canceled;
    }

    public static Invoice FromOrder(Guid orderId, Guid companyId, DateTimeOffset createdAt, Money price) => 
        new(orderId, null, companyId, createdAt, price);
    
    public static Invoice FromSubscription(Guid subscriptionId, Guid companyId, DateTimeOffset createdAt, Money price) => 
        new(null, subscriptionId, companyId, createdAt, price);
    
}