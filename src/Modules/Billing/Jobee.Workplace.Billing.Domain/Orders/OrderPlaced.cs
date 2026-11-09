using Jobee.Workplace.Shared.Domain;

namespace Jobee.Workplace.Billing.Domain.Orders;

public record OrderPlaced(Guid OrderId, Guid CompanyId, Guid ProductId) : IDomainEvent;