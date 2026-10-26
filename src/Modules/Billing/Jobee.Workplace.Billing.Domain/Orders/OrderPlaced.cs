using Jobee.Workplace.Billing.Domain.Common;
using Jobee.Workplace.Shared.Domain;

namespace Jobee.Workplace.Billing.Domain.Orders;

public record OrderPlaced(Guid OrderId, Guid CompanyId, Guid ProductId, PeriodType? PeriodType) : IDomainEvent;