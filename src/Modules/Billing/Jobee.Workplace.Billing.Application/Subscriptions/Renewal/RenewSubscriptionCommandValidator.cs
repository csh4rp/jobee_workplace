using FluentValidation;
using Jobee.Workplace.Billing.Contracts.Subscriptions.Renewal;

namespace Jobee.Workplace.Billing.Application.Subscriptions.Renewal;

internal sealed class RenewSubscriptionCommandValidator : AbstractValidator<RenewSubscriptionCommand>
{
    public RenewSubscriptionCommandValidator()
    {
        RuleFor(x => x.SubscriptionId).NotEmpty();
    }
}
