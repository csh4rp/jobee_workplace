using Jobee.Workplace.Billing.Contracts.Orders.Placement;
using Jobee.Workplace.Billing.Domain.Orders;

namespace Jobee.Workplace.Billing.Application.Orders;

public static class MappingExtensions
{
    public static Order ToOrder(this PlaceOrderCommand command)
    {
        return new Order(
            id: command.OrderId,
            companyId: command.CompanyId,
            createdAt: DateTimeOffset.UtcNow,
            productId: command.ProductId,
            price: command.Price);
    }
}