using FluentValidation;
using Jobee.Workplace.Billing.Common.Enums;
using Jobee.Workplace.Billing.Contracts.Subscriptions.Creation;

namespace Jobee.Workplace.Billing.Application.Subscriptions.Creation;

internal sealed class CreateSubscriptionCommandValidator : AbstractValidator<CreateSubscriptionCommand>
{
    public CreateSubscriptionCommandValidator()
    {
        RuleFor(x => x.CompanyId).NotEmpty();
        RuleFor(x => x.ProductId).NotEmpty();
        RuleFor(x => x.Price).NotNull();
        RuleFor(x => x.Price.Amount).GreaterThan(0).When(x => x.Price is not null);
        RuleFor(x => x.Price.Currency).IsInEnum().When(x => x.Price is not null);
        RuleFor(x => x.Period).IsInEnum().NotEqual(Period.None);
        RuleFor(x => x.StartsAt).NotEmpty();
    }
}
