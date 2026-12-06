using Jobee.Workplace.Shared.Contracts.Commands;

namespace Jobee.Workplace.Billing.Contracts.Invoicing.Overdue;

public record MarkInvoiceAsOverdueCommand(Guid InvoiceId) : CommandBase;
