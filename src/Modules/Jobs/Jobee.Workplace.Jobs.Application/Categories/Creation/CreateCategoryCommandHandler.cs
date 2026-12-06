using Jobee.Workplace.Jobs.Contracts.Categories.Creation;
using Jobee.Workplace.Jobs.Domain.Categories;
using Jobee.Workplace.Shared.Application.Pipeline;
using Paramore.Brighter;
using Microsoft.Extensions.Logging;

namespace Jobee.Workplace.Jobs.Application.Categories.Creation;

internal sealed class CreateCategoryCommandHandler : RequestHandlerAsync<CreateCategoryCommand>
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly ILogger<CreateCategoryCommandHandler> _logger;

    public CreateCategoryCommandHandler(ICategoryRepository categoryRepository, ILogger<CreateCategoryCommandHandler> logger)
    {
        _categoryRepository = categoryRepository;
        _logger = logger;
    }

    [RequestTracing(1)]
    public override async Task<CreateCategoryCommand> HandleAsync(CreateCategoryCommand command, CancellationToken cancellationToken = default)
    {
        var category = new Category(
            command.CategoryId,
            command.ParentId,
            command.Name,
            command.IsActive);

        await _categoryRepository.AddAsync(category, cancellationToken);

        _logger.LogInformation("Category {CategoryId} created", category.Id);
        
        return await base.HandleAsync(command, cancellationToken);
    }
}

