using FluentValidation;
using Jobee.Workplace.Billing.Contracts.Invoicing.Cancellation;

namespace Jobee.Workplace.Billing.Application.Invoicing.Cancellation;

internal sealed class CancelInvoiceCommandValidator : AbstractValidator<CancelInvoiceCommand>
{
    public CancelInvoiceCommandValidator()
    {
        RuleFor(x => x.InvoiceId).NotEmpty();
    }
}
