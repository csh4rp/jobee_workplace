using MediatR;

namespace Jobee.Workplace.Billing.Contracts.Invoicing.Cancellation;

public record CancelInvoiceCommand(Guid InvoiceId) : IRequest;
