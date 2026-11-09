using MediatR;

namespace Jobee.Workplace.Billing.Contracts.Invoicing.Payment;

public record MarkInvoiceAsPaidCommand(Guid InvoiceId) : IRequest;
