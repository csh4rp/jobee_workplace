using Jobee.Workplace.Shared.Common.Models;
using MediatR;

namespace Jobee.Workplace.Billing.Contracts.Orders.Placement;

public record PlaceOrderCommand(Guid ProductId, Money Price) : IRequest<Guid>
{
    public Guid CompanyId { get; private set; }
    
    public void SetCompanyId(Guid companyId) => CompanyId = companyId;
}