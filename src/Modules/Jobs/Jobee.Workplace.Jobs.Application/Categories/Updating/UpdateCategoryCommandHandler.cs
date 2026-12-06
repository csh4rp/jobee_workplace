using Jobee.Workplace.Jobs.Contracts.Categories.Updating;
using Jobee.Workplace.Jobs.Domain.Categories;
using Jobee.Workplace.Shared.Application.Pipeline;
using Paramore.Brighter;
using Microsoft.Extensions.Logging;

namespace Jobee.Workplace.Jobs.Application.Categories.Updating;

public class UpdateCategoryCommandHandler : RequestHandlerAsync<UpdateCategoryCommand>
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly ILogger<UpdateCategoryCommandHandler> _logger;

    public UpdateCategoryCommandHandler(ICategoryRepository categoryRepository, ILogger<UpdateCategoryCommandHandler> logger)
    {
        _categoryRepository = categoryRepository;
        _logger = logger;
    }

    [RequestTracing(1)]
    public override async Task<UpdateCategoryCommand> HandleAsync(UpdateCategoryCommand command, CancellationToken cancellationToken = default)
    {
        var category = await _categoryRepository.GetByIdAsync(command.CategoryId, cancellationToken);

        category.Update(
            command.ParentId,
            command.Name,
            command.IsActive);

        await _categoryRepository.UpdateAsync(category, cancellationToken);

        _logger.LogInformation("Category {CategoryId} updated", category.Id);

        return await base.HandleAsync(command, cancellationToken);
    }
}

