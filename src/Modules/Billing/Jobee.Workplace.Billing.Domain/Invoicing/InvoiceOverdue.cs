using Jobee.Workplace.Shared.Domain;

namespace Jobee.Workplace.Billing.Domain.Invoicing;

public record InvoiceOverdue(Guid InvoiceId, Guid CompanyId) : IDomainEvent;