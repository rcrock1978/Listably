using Listably.Application.Features.Compliance.RunCheck;
using Listably.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Listably.WebApi.Endpoints.Compliance;

public static class ComplianceEndpoints
{
    public static void Map(WebApplication app)
    {
        app.MapPost("/api/v1/listings/{listingId:guid}/compliance/check", async (
            Guid listingId, RunComplianceCheckCommand command, ISender sender) =>
        {
            var cmd = command with { ListingId = listingId };
            var result = await sender.Send(cmd);
            return result.IsSuccess
                ? Results.Created($"/api/v1/listings/{listingId}/compliance/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        })
        .RequireAuthorization();

        app.MapGet("/api/v1/listings/{listingId:guid}/compliance", async (
            Guid listingId, AppDbContext db) =>
        {
            var checks = await db.ComplianceChecks
                .Where(c => c.ListingId == listingId)
                .OrderByDescending(c => c.CheckedAt)
                .ToListAsync();
            return Results.Ok(checks);
        })
        .RequireAuthorization();
    }
}
