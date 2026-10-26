using Jobee.Workplace.Shared.Domain;

namespace Jobee.Workplace.Billing.Domain.Invoicing;

public record InvoiceCanceled(Guid InvoiceId, Guid CompanyId) : IDomainEvent;