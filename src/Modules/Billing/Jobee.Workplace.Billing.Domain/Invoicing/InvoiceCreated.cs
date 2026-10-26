using Jobee.Workplace.Shared.Domain;

namespace Jobee.Workplace.Billing.Domain.Invoicing;

public record InvoiceCreated(Guid InvoiceId, Guid CompanyId) : IDomainEvent;