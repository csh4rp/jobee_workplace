using MediatR;

namespace Jobee.Workplace.Billing.Contracts.Invoicing.Overdue;

public record MarkInvoiceAsOverdueCommand(Guid InvoiceId) : IRequest;
