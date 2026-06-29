using Listably.Application.Features.Marketing.BuildKit;
using Listably.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Listably.WebApi.Endpoints.Marketing;

public static class MarketingEndpoints
{
    public static void Map(WebApplication app)
    {
        app.MapPost("/api/v1/listings/{listingId:guid}/marketing/build", async (
            Guid listingId, BuildMarketingKitCommand command, ISender sender) =>
        {
            var cmd = command with { ListingId = listingId };
            var result = await sender.Send(cmd);
            return result.IsSuccess
                ? Results.Created($"/api/v1/listings/{listingId}/marketing/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        })
        .RequireAuthorization("AgentOrMarketing");

        app.MapGet("/api/v1/listings/{listingId:guid}/marketing", async (
            Guid listingId, AppDbContext db) =>
        {
            var kits = await db.MarketingKits
                .Where(k => k.ListingId == listingId)
                .OrderByDescending(k => k.GeneratedAt)
                .ToListAsync();
            return Results.Ok(kits);
        })
        .RequireAuthorization("AllRoles");
    }
}
