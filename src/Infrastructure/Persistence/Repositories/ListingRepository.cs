using Listably.Application.Common.Interfaces;
using Listably.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Listably.Infrastructure.Persistence.Repositories;

public class ListingRepository : IListingRepository
{
    private readonly AppDbContext _context;

    public ListingRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Listing?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _context.Listings.FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task<List<Listing>> GetByAgentAsync(Guid agentId, int page, int limit, CancellationToken ct = default)
        => await _context.Listings
            .Where(x => x.AgentAccountId == agentId)
            .OrderByDescending(x => x.CreatedOn)
            .Skip((page - 1) * limit)
            .Take(limit)
            .ToListAsync(ct);

    public async Task AddAsync(Listing listing, CancellationToken ct = default)
    {
        await _context.Listings.AddAsync(listing, ct);
        await _context.SaveChangesAsync(ct);
    }

    public async Task<bool> ExistsByMlsIdAsync(Guid tenantId, string externalMlsId, CancellationToken ct = default)
        => await _context.Listings.AnyAsync(
            x => x.TenantId == tenantId && x.ExternalMlsId == externalMlsId, ct);
}
