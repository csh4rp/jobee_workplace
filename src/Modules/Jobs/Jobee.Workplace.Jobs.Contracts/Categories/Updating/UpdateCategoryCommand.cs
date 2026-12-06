using Jobee.Workplace.Shared.Contracts.Commands;

namespace Jobee.Workplace.Jobs.Contracts.Categories.Updating;

public record UpdateCategoryCommand : CommandBase
{
    public Guid CategoryId { get; private set; }
    
    public Guid? ParentId { get; init; }
    
    public bool IsActive { get; init; }
    
    public required string Name { get; init; }
    
    public void SetCategoryId(Guid categoryId) => CategoryId = categoryId;
}

