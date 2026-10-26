using Jobee.Workplace.Shared.Domain;

namespace Jobee.Workplace.Billing.Domain.Invoicing;

public sealed class Invoice : Entity<Guid>
{
     public Guid OrderId { get; private set; }
     
     public Guid CompanyId { get; private set; }
     
     public DateTimeOffset CreatedAt { get; private set; }
     
     public InvoiceStatus Status { get; private set; }

     public Invoice(Guid orderId, Guid companyId, DateTimeOffset createdAt, InvoiceStatus status)
     {
          Id = Guid.CreateVersion7();
          OrderId = orderId;
          CompanyId = companyId;
          CreatedAt = createdAt;
          Status = status;
          EnqueueEvent(new InvoiceCreated(Id, companyId));
     }
     
     public void MarkAsPaid()
     {
          if (Status != InvoiceStatus.New)
          {
               throw new InvalidInvoiceStatusException($"Cannot mark invoice {Id} as paid because its status is {Status}");
          }
          
          Status = InvoiceStatus.Paid;
          EnqueueEvent(new InvoicePaid(Id, CompanyId));
     }
     
     public void MarkAsOverdue()
     {
          if (Status != InvoiceStatus.New)
          {
               throw new InvalidInvoiceStatusException($"Cannot mark invoice {Id} as overdue because its status is {Status}");
          }
          
          Status = InvoiceStatus.Overdue;
          EnqueueEvent(new InvoiceOverdue(Id, CompanyId));
     }
     
     public void MarkAsCanceled()
     {
          if (Status != InvoiceStatus.New)
          {
               throw new InvalidInvoiceStatusException($"Cannot mark invoice {Id} as canceled because its status is {Status}");
          }
          
          Status = InvoiceStatus.Canceled;
          EnqueueEvent(new InvoiceCanceled(Id, CompanyId));
     }
}