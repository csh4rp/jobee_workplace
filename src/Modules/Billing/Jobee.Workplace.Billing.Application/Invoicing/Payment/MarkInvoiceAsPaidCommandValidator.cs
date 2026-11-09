using FluentValidation;
using Jobee.Workplace.Billing.Contracts.Invoicing.Payment;

namespace Jobee.Workplace.Billing.Application.Invoicing.Payment;

internal sealed class MarkInvoiceAsPaidCommandValidator : AbstractValidator<MarkInvoiceAsPaidCommand>
{
    public MarkInvoiceAsPaidCommandValidator()
    {
        RuleFor(x => x.InvoiceId).NotEmpty();
    }
}
