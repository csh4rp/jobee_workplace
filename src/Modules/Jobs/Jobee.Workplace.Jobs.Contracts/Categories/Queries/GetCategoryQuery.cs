using Jobee.Workplace.Jobs.Contracts.Categories.Shared;
using Paramore.Darker;

namespace Jobee.Workplace.Jobs.Contracts.Categories.Queries;

public record GetCategoryQuery : IQuery<CategoryModel>
{
    public required Guid CategoryId { get; init; }
}