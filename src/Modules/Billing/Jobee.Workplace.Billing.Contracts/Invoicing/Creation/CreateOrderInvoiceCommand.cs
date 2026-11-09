using MediatR;

namespace Jobee.Workplace.Billing.Contracts.Invoicing.Creation;

public record CreateOrderInvoiceCommand(Guid OrderId) : IRequest<Guid>;
