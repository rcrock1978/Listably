using Listably.Application.Common.Interfaces;
using Listably.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Listably.Infrastructure.Persistence.Repositories;

public class ListingRepository : IListingRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<ListingRepository> _logger;

    public ListingRepository(AppDbContext context, ILogger<ListingRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Listing?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        _logger.LogTrace("Querying listing by ID {ListingId}", id);
        var listing = await _context.Listings.FirstOrDefaultAsync(x => x.Id == id, ct);
        _logger.LogDebug("Listing lookup by ID {ListingId}: {Found}", id, listing is not null ? "found" : "not found");
        return listing;
    }

    public async Task<List<Listing>> GetByAgentAsync(Guid agentId, int page, int limit, CancellationToken ct = default)
    {
        _logger.LogTrace("Querying listings for agent {AgentId}, page={Page}, limit={Limit}", agentId, page, limit);
        var listings = await _context.Listings
            .Where(x => x.AgentAccountId == agentId)
            .OrderByDescending(x => x.CreatedOn)
            .Skip((page - 1) * limit)
            .Take(limit)
            .ToListAsync(ct);
        _logger.LogDebug("Found {Count} listings for agent {AgentId}", listings.Count, agentId);
        return listings;
    }

    public async Task AddAsync(Listing listing, CancellationToken ct = default)
    {
        _logger.LogDebug("[CRUD] [CREATE] Persisting listing {ListingId} to database", listing.Id);
        await _context.Listings.AddAsync(listing, ct);
        await _context.SaveChangesAsync(ct);
        _logger.LogDebug("Listing {ListingId} persisted successfully", listing.Id);
    }

    public async Task<bool> ExistsByMlsIdAsync(Guid tenantId, string externalMlsId, CancellationToken ct = default)
    {
        _logger.LogTrace("Checking MLS ID uniqueness: tenant={TenantId}, mls={ExternalMlsId}", tenantId, externalMlsId);
        var exists = await _context.Listings.AnyAsync(
            x => x.TenantId == tenantId && x.ExternalMlsId == externalMlsId, ct);
        if (exists) _logger.LogDebug("Duplicate MLS ID detected: tenant={TenantId}, mls={ExternalMlsId}", tenantId, externalMlsId);
        return exists;
    }
}
