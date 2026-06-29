using Listably.Application.Features.Cma.GenerateDraft;
using Listably.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Listably.WebApi.Endpoints.Cma;

public static class CmaEndpoints
{
    public static void Map(WebApplication app)
    {
        app.MapPost("/api/v1/listings/{listingId:guid}/cma/generate", async (
            Guid listingId, GenerateCmaDraftCommand command, ISender sender) =>
        {
            var cmd = command with { ListingId = listingId };
            var result = await sender.Send(cmd);
            return result.IsSuccess
                ? Results.Created($"/api/v1/listings/{listingId}/cma/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        })
        .RequireAuthorization();

        app.MapGet("/api/v1/listings/{listingId:guid}/cma", async (
            Guid listingId, AppDbContext db) =>
        {
            var drafts = await db.CmaDrafts
                .Where(c => c.ListingId == listingId)
                .OrderByDescending(c => c.GeneratedAt)
                .ToListAsync();
            return Results.Ok(drafts);
        })
        .RequireAuthorization();
    }
}
