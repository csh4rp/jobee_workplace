using Jobee.Workplace.Shared.Domain;

namespace Jobee.Workplace.Billing.Domain.Slots;

public record SlotAcquired(Guid SlotId, Guid CompanyId, Guid ProductId) : IDomainEvent;