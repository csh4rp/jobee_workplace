using MediatR;

namespace Jobee.Workplace.Billing.Contracts.Invoicing.Creation;

public record CreateSubscriptionInvoiceCommand(Guid SubscriptionId) : IRequest<Guid>;
