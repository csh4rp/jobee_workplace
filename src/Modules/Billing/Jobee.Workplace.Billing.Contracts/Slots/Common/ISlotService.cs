namespace Jobee.Workplace.Billing.Contracts.Slots.Common;

public interface ISlotService
{
    Task<bool> TryAcquireSlotAsync(Guid companyId, Guid offerId, CancellationToken cancellationToken);
}