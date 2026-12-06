using Jobee.Workplace.Jobs.Contracts.Companies.Shared;
using Paramore.Darker;

namespace Jobee.Workplace.Jobs.Contracts.Companies.Queries;

public record GetCompanyQuery : IQuery<CompanyModel>
{
    public Guid CompanyId { get; private set; }
    
    public void SetCompanyId(Guid companyId) => CompanyId = companyId;
}