using Jobee.Workplace.Jobs.Contracts.Offers.Creation;
using Jobee.Workplace.Jobs.Contracts.Offers.Publication;
using Jobee.Workplace.Jobs.Contracts.Offers.Queries;
using Jobee.Workplace.Jobs.Contracts.Offers.Shared;
using Jobee.Workplace.Jobs.Contracts.Offers.Updating;
using Jobee.Workplace.Shared.Contracts.Paging;
using Paramore.Brighter;
using Paramore.Darker;
using Microsoft.AspNetCore.Mvc;

namespace Jobee.Workplace.Jobs.RestApi.Offers;

public static class OfferEndpoints
{
    public static void MapOfferEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/offers")
            .WithTags("Offers");

        group.MapGet("/", GetOffers)
            .Produces<ResultPage<OfferModel>>();
        group.MapGet("/{offerId:guid}", GetOffer)
            .Produces<OfferModel>();
        group.MapPut("/{offerId:guid}", UpdateOffer)
            .Produces(StatusCodes.Status204NoContent);
        group.MapPost("/{offerId:guid}/publish", PublishOffer)
            .Produces(StatusCodes.Status204NoContent);
        group.MapPost("/{offerId:guid}/unpublish", UnpublishOffer)
            .Produces(StatusCodes.Status204NoContent);

        app.MapPost("/companies/{companyId:guid}/offers", CreateOffer)
            .WithTags("Offers")
            .Produces<Guid>(StatusCodes.Status201Created);
    }

    private static async Task<IResult> GetOffers([FromServices] IQueryProcessor queryProcessor,
        [AsParameters] GetOffersQuery query,
        [FromQuery] Guid? companyId,
        CancellationToken cancellationToken)
    {
        if (companyId.HasValue)
        {
            query.SetCompanyId(companyId.Value);
        }

        var offers = await queryProcessor.ExecuteAsync(query, cancellationToken);
        return Results.Ok(offers);
    }

    private static async Task<IResult> GetOffer([FromServices] IQueryProcessor queryProcessor,
        [FromRoute] Guid offerId,
        CancellationToken cancellationToken)
    {
        var offer = await queryProcessor.ExecuteAsync(new GetOfferQuery(offerId), cancellationToken);
        return Results.Ok(offer);
    }

    private static async Task<IResult> CreateOffer([FromServices] IAmACommandProcessor commandProcessor,
        [FromRoute] Guid companyId,
        [FromBody] CreateOfferCommand command,
        CancellationToken cancellationToken)
    {
        command.SetCompanyId(companyId);
        var offerId = Guid.CreateVersion7();
        command.SetOfferId(offerId);
        await commandProcessor.SendAsync(command, cancellationToken: cancellationToken);
        return Results.Created($"/offers/{offerId}", offerId);
    }

    private static async Task<IResult> UpdateOffer([FromServices] IAmACommandProcessor commandProcessor,
        [FromRoute] Guid offerId,
        [FromBody] UpdateOfferCommand command,
        CancellationToken cancellationToken)
    {
        command.SetOfferId(offerId);
        await commandProcessor.SendAsync(command, cancellationToken: cancellationToken);
        return Results.NoContent();
    }

    private static async Task<IResult> PublishOffer([FromServices] IAmACommandProcessor commandProcessor,
        [FromRoute] Guid offerId,
        CancellationToken cancellationToken)
    {
        var command = new PublishOfferCommand();
        command.SetOfferId(offerId);
        await commandProcessor.SendAsync(command, cancellationToken: cancellationToken);
        return Results.NoContent();
    }

    private static async Task<IResult> UnpublishOffer([FromServices] IAmACommandProcessor commandProcessor,
        [FromRoute] Guid offerId,
        CancellationToken cancellationToken)
    {
        var command = new UnpublishOfferCommand();
        command.SetOfferId(offerId);
        await commandProcessor.SendAsync(command, cancellationToken: cancellationToken);
        return Results.NoContent();
    }
}
