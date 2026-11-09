using Jobee.Workplace.Billing.Contracts.Orders.Placement;
using Jobee.Workplace.Billing.Domain.Orders;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Jobee.Workplace.Billing.Application.Orders.Placement;

public class PlaceOrderCommandHandler : IRequestHandler<PlaceOrderCommand, Guid>
{
    private readonly IOrderRepository _orderRepository;
    private readonly ILogger<PlaceOrderCommandHandler> _logger;
    
    public PlaceOrderCommandHandler(IOrderRepository orderRepository, ILogger<PlaceOrderCommandHandler> logger)
    {
        _orderRepository = orderRepository;
        _logger = logger;
    }

    public async Task<Guid> Handle(PlaceOrderCommand request, CancellationToken cancellationToken)
    {
        var order = request.ToOrder();
        await _orderRepository.AddAsync(order, cancellationToken);
        
        _logger.LogInformation("Order with ID {OrderId} has been placed for Company ID {CompanyId} and Product ID {ProductId}.",
            order.Id, order.CompanyId, order.ProductId);
        
        return order.Id;
    }
}