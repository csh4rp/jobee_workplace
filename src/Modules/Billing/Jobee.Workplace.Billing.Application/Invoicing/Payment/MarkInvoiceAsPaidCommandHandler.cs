using Jobee.Workplace.Billing.Contracts.Invoicing.Payment;
using Jobee.Workplace.Billing.Domain.Invoicing;
using Jobee.Workplace.Billing.Domain.Slots;
using Jobee.Workplace.Shared.Application.Pipeline;
using Jobee.Workplace.Shared.Common.Products;
using Paramore.Brighter;
using Microsoft.Extensions.Logging;
using Paramore.Brighter.Observability;

namespace Jobee.Workplace.Billing.Application.Invoicing.Payment;

public class MarkInvoiceAsPaidCommandHandler : RequestHandlerAsync<MarkInvoiceAsPaidCommand>
{
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly ISlotRepository _slotRepository;
    private readonly IProductService _productService;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<MarkInvoiceAsPaidCommandHandler> _logger;

    public MarkInvoiceAsPaidCommandHandler(IInvoiceRepository invoiceRepository,
        ISlotRepository slotRepository,
        IProductService productService,
        TimeProvider timeProvider,
        ILogger<MarkInvoiceAsPaidCommandHandler> logger)
    {
        _invoiceRepository = invoiceRepository;
        _slotRepository = slotRepository;
        _productService = productService;
        _timeProvider = timeProvider;
        _logger = logger;
    }

    [RequestTracing(1)]
    public override async Task<MarkInvoiceAsPaidCommand> HandleAsync(MarkInvoiceAsPaidCommand command,
        CancellationToken cancellationToken = default)
    {
        var now = _timeProvider.GetUtcNow();
        var invoice = await _invoiceRepository.GetByIdAsync(command.InvoiceId, cancellationToken);

        invoice.MarkAsPaid(now);

        await _invoiceRepository.UpdateAsync(invoice, cancellationToken);

        _logger.LogInformation("Invoice {InvoiceId} marked as paid", invoice.Id);

        var timespan = await _productService.GetOfferDurationAsync(invoice.Id, cancellationToken);

        var slot = new Slot(invoice.Id, invoice.CompanyId, now.Add(timespan));

        await _slotRepository.AddAsync(slot, cancellationToken);

        _logger.LogInformation("Slot {SlotId} created for invoice {InvoiceId} and company {CompanyId}",
            slot.Id,
            invoice.Id,
            invoice.CompanyId);

        return await base.HandleAsync(command, cancellationToken);
    }
}