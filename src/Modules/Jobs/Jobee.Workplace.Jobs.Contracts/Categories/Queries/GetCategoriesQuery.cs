using Jobee.Workplace.Jobs.Contracts.Categories.Shared;
using Jobee.Workplace.Shared.Contracts.Paging;
using Paramore.Darker;

namespace Jobee.Workplace.Jobs.Contracts.Categories.Queries;

public class GetCategoriesQuery : IQuery<ResultPage<CategoryModel>>
{
    public required int PageSize { get; set; }
    
    public required int PageNumber { get; set; }
    
    public Guid? ParentCategoryId { get; set; }
    
    public bool? IsActive { get; set; }
}