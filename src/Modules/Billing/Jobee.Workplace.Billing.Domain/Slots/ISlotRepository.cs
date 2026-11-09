namespace Jobee.Workplace.Billing.Domain.Slots;

public interface ISlotRepository
{
    Task<Slot> GetByIdAsync(Guid slotId, CancellationToken cancellationToken);

    Task AddAsync(Slot slot, CancellationToken cancellationToken);

    Task UpdateAsync(Slot slot, CancellationToken cancellationToken);
}
