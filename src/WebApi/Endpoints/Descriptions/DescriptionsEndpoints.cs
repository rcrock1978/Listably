using Listably.Application.Features.Descriptions.Generate;
using Listably.Application.Features.Descriptions.Revise;
using Listably.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Listably.WebApi.Endpoints.Descriptions;

public static class DescriptionsEndpoints
{
    public static void Map(WebApplication app)
    {
        app.MapPost("/api/v1/listings/{listingId:guid}/descriptions/generate", async (
            Guid listingId, GenerateDescriptionCommand command, ISender sender) =>
        {
            var cmd = command with { ListingId = listingId };
            var result = await sender.Send(cmd);
            return result.IsSuccess
                ? Results.Created($"/api/v1/listings/{listingId}/descriptions/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        })
        .RequireAuthorization();

        app.MapPost("/api/v1/listings/{listingId:guid}/descriptions/{descriptionId:guid}/revise", async (
            Guid listingId, Guid descriptionId, ReviseDescriptionCommand command, ISender sender) =>
        {
            var cmd = command with { ListingId = listingId, DescriptionId = descriptionId };
            var result = await sender.Send(cmd);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        })
        .RequireAuthorization();

        app.MapGet("/api/v1/listings/{listingId:guid}/descriptions", async (
            Guid listingId, AppDbContext db) =>
        {
            var descriptions = await db.Descriptions
                .Where(d => d.ListingId == listingId)
                .OrderByDescending(d => d.VersionNumber)
                .ToListAsync();
            return Results.Ok(descriptions);
        })
        .RequireAuthorization();
    }
}
