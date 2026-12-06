using Jobee.Workplace.Shared.Contracts.Commands;

namespace Jobee.Workplace.Billing.Contracts.Invoicing.Payment;

public record MarkInvoiceAsPaidCommand(Guid InvoiceId) : CommandBase;
