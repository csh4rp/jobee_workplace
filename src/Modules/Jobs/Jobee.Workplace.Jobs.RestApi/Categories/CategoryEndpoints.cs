using Jobee.Workplace.Jobs.Contracts.Categories.Creation;
using Jobee.Workplace.Jobs.Contracts.Categories.Queries;
using Jobee.Workplace.Jobs.Contracts.Categories.Shared;
using Jobee.Workplace.Jobs.Contracts.Categories.Updating;
using Jobee.Workplace.Shared.Contracts.Paging;
using Paramore.Brighter;
using Paramore.Darker;
using Microsoft.AspNetCore.Mvc;

namespace Jobee.Workplace.Jobs.RestApi.Categories;

public static class CategoryEndpoints
{
    public static void MapCategoryEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/categories")
            .WithTags("Categories");

        group.MapGet("/", GetCategories)
            .Produces<ResultPage<CategoryModel>>();
        group.MapGet("/{categoryId:guid}", GetCategory)
            .Produces<CategoryModel>();
        group.MapPost("/", CreateCategory)
            .Produces<Guid>(StatusCodes.Status201Created);
        group.MapPut("/{categoryId:guid}", UpdateCategory);
    }

    private static async Task<IResult> GetCategories([FromServices] IQueryProcessor queryProcessor,
        [AsParameters] GetCategoriesQuery query,
        CancellationToken cancellationToken)
    {
        var categories = await queryProcessor.ExecuteAsync(query, cancellationToken);
        return Results.Ok(categories);
    }

    private static async Task<IResult> GetCategory([FromServices] IQueryProcessor queryProcessor,
        [FromRoute] Guid categoryId,
        CancellationToken cancellationToken)
    {
        var category = await queryProcessor.ExecuteAsync(new GetCategoryQuery { CategoryId = categoryId }, cancellationToken);
        return Results.Ok(category);
    }

    private static async Task<IResult> CreateCategory([FromServices] IAmACommandProcessor commandProcessor,
        [FromBody] CreateCategoryCommand command,
        CancellationToken cancellationToken)
    {
        var categoryId = Guid.CreateVersion7();
        command.SetCategoryId(categoryId);
        await commandProcessor.SendAsync(command, cancellationToken: cancellationToken);
        return Results.Created($"/categories/{categoryId}", categoryId);
    }

    private static async Task<IResult> UpdateCategory([FromServices] IAmACommandProcessor commandProcessor,
        [FromRoute] Guid categoryId,
        [FromBody] UpdateCategoryCommand command,
        CancellationToken cancellationToken)
    {
        command.SetCategoryId(categoryId);
        await commandProcessor.SendAsync(command, cancellationToken: cancellationToken);
        return Results.NoContent();
    }
}
