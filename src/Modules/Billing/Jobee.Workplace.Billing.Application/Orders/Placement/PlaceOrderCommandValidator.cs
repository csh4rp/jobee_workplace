using FluentValidation;
using Jobee.Workplace.Billing.Contracts.Orders.Placement;

namespace Jobee.Workplace.Billing.Application.Orders.Placement;

internal sealed class PlaceOrderCommandValidator : AbstractValidator<PlaceOrderCommand>
{
    public PlaceOrderCommandValidator()
    {
        RuleFor(x => x.CompanyId).NotEmpty();
        RuleFor(x => x.ProductId).NotEmpty();
        RuleFor(x => x.Price).NotEmpty();
    }
}