using Jobee.Workplace.Shared.Domain;

namespace Jobee.Workplace.Billing.Domain.Invoicing;

public record InvoicePaid(Guid InvoiceId, Guid? OrderId, Guid? SubscriptionId) : IDomainEvent;
