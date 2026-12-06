using Jobee.Workplace.Shared.Common.Models;
using Jobee.Workplace.Shared.Contracts.Commands;

namespace Jobee.Workplace.Billing.Contracts.Orders.Placement;

public record PlaceOrderCommand(Guid ProductId, Money Price) : CommandBase
{
    public Guid OrderId { get; private set; }

    public Guid CompanyId { get; private set; }
    
    public void SetOrderId(Guid orderId) => OrderId = orderId;

    public void SetCompanyId(Guid companyId) => CompanyId = companyId;
}