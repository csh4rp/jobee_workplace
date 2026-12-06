using Jobee.Workplace.Shared.Contracts.Commands;

namespace Jobee.Workplace.Billing.Contracts.Invoicing.Cancellation;

public record CancelInvoiceCommand(Guid InvoiceId) : CommandBase;
