using MediatR;

namespace Jobee.Workplace.Billing.Contracts.Orders.Creation;

public record CreateOrderCommand(Guid ProductId) : IRequest
{
    public Guid CompanyId { get; private set; }
    
    public void SetCompanyId(Guid companyId) => CompanyId = companyId;
}