using Jobee.Workplace.Shared.Contracts.Commands;

namespace Jobee.Workplace.Jobs.Contracts.Categories.Creation;

public record CreateCategoryCommand : CommandBase
{
    public Guid CategoryId { get; private set; }

    public Guid? ParentId { get; init; }
    
    public bool IsActive { get; init; }
    
    public required string Name { get; init; }

    public void SetCategoryId(Guid categoryId) => CategoryId = categoryId;
}