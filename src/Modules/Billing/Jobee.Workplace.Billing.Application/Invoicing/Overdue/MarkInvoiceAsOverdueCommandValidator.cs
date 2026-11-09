using FluentValidation;
using Jobee.Workplace.Billing.Contracts.Invoicing.Overdue;

namespace Jobee.Workplace.Billing.Application.Invoicing.Overdue;

internal sealed class MarkInvoiceAsOverdueCommandValidator : AbstractValidator<MarkInvoiceAsOverdueCommand>
{
    public MarkInvoiceAsOverdueCommandValidator()
    {
        RuleFor(x => x.InvoiceId).NotEmpty();
    }
}
