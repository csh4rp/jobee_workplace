using Jobee.Workplace.Billing.Contracts.Invoicing.Overdue;
using Jobee.Workplace.Billing.Domain.Invoicing;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Jobee.Workplace.Billing.Application.Invoicing.Overdue;

public class MarkInvoiceAsOverdueCommandHandler : IRequestHandler<MarkInvoiceAsOverdueCommand>
{
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly ILogger<MarkInvoiceAsOverdueCommandHandler> _logger;

    public MarkInvoiceAsOverdueCommandHandler(IInvoiceRepository invoiceRepository, ILogger<MarkInvoiceAsOverdueCommandHandler> logger)
    {
        _invoiceRepository = invoiceRepository;
        _logger = logger;
    }

    public async Task Handle(MarkInvoiceAsOverdueCommand request, CancellationToken cancellationToken)
    {
        var invoice = await _invoiceRepository.GetByIdAsync(request.InvoiceId, cancellationToken);

        invoice.MarkAsOverdue();

        await _invoiceRepository.UpdateAsync(invoice, cancellationToken);

        _logger.LogInformation("Invoice {InvoiceId} marked as overdue", invoice.Id);
    }
}
