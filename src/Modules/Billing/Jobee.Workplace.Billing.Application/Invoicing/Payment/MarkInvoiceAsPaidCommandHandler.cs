using Jobee.Workplace.Billing.Contracts.Invoicing.Payment;
using Jobee.Workplace.Billing.Domain.Invoicing;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Jobee.Workplace.Billing.Application.Invoicing.Payment;

public class MarkInvoiceAsPaidCommandHandler : IRequestHandler<MarkInvoiceAsPaidCommand>
{
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly ILogger<MarkInvoiceAsPaidCommandHandler> _logger;

    public MarkInvoiceAsPaidCommandHandler(IInvoiceRepository invoiceRepository, ILogger<MarkInvoiceAsPaidCommandHandler> logger)
    {
        _invoiceRepository = invoiceRepository;
        _logger = logger;
    }

    public async Task Handle(MarkInvoiceAsPaidCommand request, CancellationToken cancellationToken)
    {
        var invoice = await _invoiceRepository.GetByIdAsync(request.InvoiceId, cancellationToken);

        invoice.MarkAsPaid();

        await _invoiceRepository.UpdateAsync(invoice, cancellationToken);

        _logger.LogInformation("Invoice {InvoiceId} marked as paid", invoice.Id);
    }
}
