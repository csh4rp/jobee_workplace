using Jobee.Workplace.Jobs.Contracts.Companies.Creation;
using Jobee.Workplace.Jobs.Contracts.Companies.Queries;
using Jobee.Workplace.Jobs.Contracts.Companies.Shared;
using Jobee.Workplace.Jobs.Contracts.Companies.Updating;
using Jobee.Workplace.Shared.Contracts.Paging;
using Paramore.Brighter;
using Paramore.Darker;
using Microsoft.AspNetCore.Mvc;

namespace Jobee.Workplace.Jobs.RestApi.Companies;

public static class CompanyEndpoints
{
    public static void MapCompanyEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/companies")
            .WithTags("Companies");

        group.MapGet("/", GetAllCompanies)
            .Produces<ResultPage<CompanyModel>>();
        group.MapGet("/{companyId:guid}", GetCompany)
            .WithName("GetCompany")
            .Produces<CompanyModel>();
        group.MapPost("/", CreateCompany)
            .Produces<Guid>(StatusCodes.Status201Created);
        group.MapPut("/{companyId:guid}", UpdateCompany)
            .Produces(StatusCodes.Status204NoContent);
    }

    private static async Task<IResult> GetAllCompanies([FromServices] IQueryProcessor queryProcessor,
        [AsParameters] GetCompaniesQuery query,
        CancellationToken cancellationToken)
    {
        var resultPage = await queryProcessor.ExecuteAsync(query, cancellationToken);
        return Results.Ok(resultPage);
    }

    private static async Task<IResult> GetCompany([FromServices] IQueryProcessor queryProcessor,
        [FromRoute] Guid companyId,
        CancellationToken cancellationToken)
    {
        var query = new GetCompanyQuery();
        query.SetCompanyId(companyId);

        var company = await queryProcessor.ExecuteAsync(query, cancellationToken);
        return Results.Ok(company);
    }

    private static async Task<IResult> CreateCompany([FromServices] IAmACommandProcessor commandProcessor,
        [FromBody] CreateCompanyCommand command,
        CancellationToken cancellationToken)
    {
        var companyId = Guid.CreateVersion7();
        command.SetCompanyId(companyId);
        await commandProcessor.SendAsync(command, cancellationToken: cancellationToken);
        return Results.Created($"/companies/{companyId}", companyId);
    }

    private static async Task<IResult> UpdateCompany([FromServices] IAmACommandProcessor commandProcessor,
        [FromRoute] Guid companyId,
        [FromBody] UpdateCompanyCommand command,
        CancellationToken cancellationToken)
    {
        command.SetCompanyId(companyId);
        await commandProcessor.SendAsync(command, cancellationToken: cancellationToken);
        return Results.NoContent();
    }
}