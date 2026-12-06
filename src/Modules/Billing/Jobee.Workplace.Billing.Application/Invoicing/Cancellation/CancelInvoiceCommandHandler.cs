using Jobee.Workplace.Billing.Contracts.Invoicing.Cancellation;
using Jobee.Workplace.Billing.Domain.Invoicing;
using Jobee.Workplace.Shared.Application.Pipeline;
using Paramore.Brighter;
using Microsoft.Extensions.Logging;

namespace Jobee.Workplace.Billing.Application.Invoicing.Cancellation;

public class CancelInvoiceCommandHandler : RequestHandlerAsync<CancelInvoiceCommand>
{
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly ILogger<CancelInvoiceCommandHandler> _logger;

    public CancelInvoiceCommandHandler(IInvoiceRepository invoiceRepository, ILogger<CancelInvoiceCommandHandler> logger)
    {
        _invoiceRepository = invoiceRepository;
        _logger = logger;
    }

    [RequestTracing(1)]
    public override async Task<CancelInvoiceCommand> HandleAsync(CancelInvoiceCommand command, CancellationToken cancellationToken = default)
    {
        var invoice = await _invoiceRepository.GetByIdAsync(command.InvoiceId, cancellationToken);

        invoice.MarkAsCanceled();

        await _invoiceRepository.UpdateAsync(invoice, cancellationToken);

        _logger.LogInformation("Invoice {InvoiceId} canceled", invoice.Id);

        return await base.HandleAsync(command, cancellationToken);
    }
}
