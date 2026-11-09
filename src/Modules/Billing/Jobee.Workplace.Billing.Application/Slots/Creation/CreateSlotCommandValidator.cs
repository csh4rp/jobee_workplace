using FluentValidation;
using Jobee.Workplace.Billing.Contracts.Slots.Creation;

namespace Jobee.Workplace.Billing.Application.Slots.Creation;

internal sealed class CreateSlotCommandValidator : AbstractValidator<CreateSlotCommand>
{
    public CreateSlotCommandValidator()
    {
        RuleFor(x => x.InvoiceId).NotEmpty();
        RuleFor(x => x.OrderId).NotEmpty();
    }
}
