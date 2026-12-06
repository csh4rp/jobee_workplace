using Jobee.Workplace.Jobs.Contracts.Categories.Queries;
using Jobee.Workplace.Jobs.Contracts.Categories.Shared;
using Jobee.Workplace.Jobs.Domain.Categories;
using Jobee.Workplace.Shared.Application.Pipeline;
using Paramore.Darker;

namespace Jobee.Workplace.Jobs.Application.Categories.Queries;

public class GetCategoryQueryHandler : QueryHandlerAsync<GetCategoryQuery, CategoryModel>
{
    private readonly ICategoryRepository _categoryRepository;

    public GetCategoryQueryHandler(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    [QueryTracing(1)]
    public override async Task<CategoryModel> ExecuteAsync(GetCategoryQuery request, CancellationToken cancellationToken = default)
    {
        var category = await _categoryRepository.GetByIdAsync(request.CategoryId, cancellationToken);
        
        return new CategoryModel
        {
            Id = category.Id,
            ParentId = category.ParentId,
            Name = category.Name
        };
    }
}

