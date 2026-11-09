using FluentValidation;
using Jobee.Workplace.Billing.Contracts.Slots.Acquisition;

namespace Jobee.Workplace.Billing.Application.Slots.Acquisition;

internal sealed class AcquireSlotCommandValidator : AbstractValidator<AcquireSlotCommand>
{
    public AcquireSlotCommandValidator()
    {
        RuleFor(x => x.SlotId).NotEmpty();
        RuleFor(x => x.CompanyId).NotEmpty();
        RuleFor(x => x.OfferId).NotEmpty();
    }
}
