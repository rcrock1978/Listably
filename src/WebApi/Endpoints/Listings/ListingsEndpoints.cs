using Listably.Application.Features.Listings.GetById;
using Listably.Application.Features.Listings.Import;
using Listably.Application.Features.Listings.ListByAgent;
using MediatR;

namespace Listably.WebApi.Endpoints.Listings;

public static class ListingsEndpoints
{
    public static void Map(WebApplication app)
    {
        app.MapPost("/api/v1/listings/import", async (
            ImportListingCommand command, ISender sender) =>
        {
            var result = await sender.Send(command);
            return result.IsSuccess
                ? Results.Created($"/api/v1/listings/{result.Value!.Id}", result.Value)
                : Results.Conflict(new { error = result.Error });
        })
        .RequireAuthorization();

        app.MapGet("/api/v1/listings/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetListingByIdQuery(id));
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound();
        })
        .RequireAuthorization();

        app.MapGet("/api/v1/listings", async (Guid agentId, int page, int limit, ISender sender) =>
        {
            var result = await sender.Send(new ListListingsByAgentQuery(agentId, page, limit));
            return Results.Ok(result.Value);
        })
        .RequireAuthorization();
    }
}
