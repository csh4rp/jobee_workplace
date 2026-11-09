using Jobee.Workplace.Billing.Contracts.Invoicing.Cancellation;
using Jobee.Workplace.Billing.Domain.Invoicing;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Jobee.Workplace.Billing.Application.Invoicing.Cancellation;

public class CancelInvoiceCommandHandler : IRequestHandler<CancelInvoiceCommand>
{
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly ILogger<CancelInvoiceCommandHandler> _logger;

    public CancelInvoiceCommandHandler(IInvoiceRepository invoiceRepository, ILogger<CancelInvoiceCommandHandler> logger)
    {
        _invoiceRepository = invoiceRepository;
        _logger = logger;
    }

    public async Task Handle(CancelInvoiceCommand request, CancellationToken cancellationToken)
    {
        var invoice = await _invoiceRepository.GetByIdAsync(request.InvoiceId, cancellationToken);

        invoice.MarkAsCanceled();

        await _invoiceRepository.UpdateAsync(invoice, cancellationToken);

        _logger.LogInformation("Invoice {InvoiceId} canceled", invoice.Id);
    }
}
