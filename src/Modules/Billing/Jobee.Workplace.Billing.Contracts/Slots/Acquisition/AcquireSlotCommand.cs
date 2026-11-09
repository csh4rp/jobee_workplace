using MediatR;

namespace Jobee.Workplace.Billing.Contracts.Slots.Acquisition;

public record AcquireSlotCommand(Guid OfferId) : IRequest
{
    public Guid SlotId { get; private set; }

    public Guid CompanyId { get; private set; }

    public void SetSlotId(Guid slotId) => SlotId = slotId;

    public void SetCompanyId(Guid companyId) => CompanyId = companyId;
}
