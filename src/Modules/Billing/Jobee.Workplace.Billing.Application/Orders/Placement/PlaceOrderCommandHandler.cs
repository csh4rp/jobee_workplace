using Jobee.Workplace.Billing.Contracts.Orders.Placement;
using Jobee.Workplace.Billing.Domain.Orders;
using Jobee.Workplace.Shared.Application.Pipeline;
using Paramore.Brighter;
using Microsoft.Extensions.Logging;

namespace Jobee.Workplace.Billing.Application.Orders.Placement;

public class PlaceOrderCommandHandler : RequestHandlerAsync<PlaceOrderCommand>
{
    private readonly IOrderRepository _orderRepository;
    private readonly ILogger<PlaceOrderCommandHandler> _logger;
    
    public PlaceOrderCommandHandler(IOrderRepository orderRepository, ILogger<PlaceOrderCommandHandler> logger)
    {
        _orderRepository = orderRepository;
        _logger = logger;
    }

    [RequestTracing(1)]
    public override async Task<PlaceOrderCommand> HandleAsync(PlaceOrderCommand command, CancellationToken cancellationToken = default)
    {
        var order = command.ToOrder();
        await _orderRepository.AddAsync(order, cancellationToken);
        
        _logger.LogInformation("Order with ID {OrderId} has been placed for Company ID {CompanyId} and Product ID {ProductId}.",
            order.Id, order.CompanyId, order.ProductId);
        
        return await base.HandleAsync(command, cancellationToken);
    }
}