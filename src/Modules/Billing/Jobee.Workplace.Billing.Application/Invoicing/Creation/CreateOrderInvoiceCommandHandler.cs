using Jobee.Workplace.Billing.Contracts.Invoicing.Creation;
using Jobee.Workplace.Billing.Domain.Invoicing;
using Jobee.Workplace.Billing.Domain.Orders;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Jobee.Workplace.Billing.Application.Invoicing.Creation;

public class CreateOrderInvoiceCommandHandler : IRequestHandler<CreateOrderInvoiceCommand, Guid>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<CreateOrderInvoiceCommandHandler> _logger;

    public CreateOrderInvoiceCommandHandler(IOrderRepository orderRepository,
        IInvoiceRepository invoiceRepository,
        TimeProvider timeProvider,
        ILogger<CreateOrderInvoiceCommandHandler> logger)
    {
        _orderRepository = orderRepository;
        _invoiceRepository = invoiceRepository;
        _timeProvider = timeProvider;
        _logger = logger;
    }

    public async Task<Guid> Handle(CreateOrderInvoiceCommand request, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken);

        var invoice = Invoice.FromOrder(order.Id, _timeProvider.GetUtcNow(), order.Price);

        await _invoiceRepository.AddAsync(invoice, cancellationToken);

        _logger.LogInformation("Invoice {InvoiceId} created for Order {OrderId}", invoice.Id, order.Id);

        return invoice.Id;
    }
}
