using Listably.Domain.Entities;

namespace Listably.Application.Common.Interfaces;

public interface IListingRepository
{
    Task<Listing?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<List<Listing>> GetByAgentAsync(Guid agentId, int page, int limit, CancellationToken ct = default);
    Task AddAsync(Listing listing, CancellationToken ct = default);
    Task<bool> ExistsByMlsIdAsync(Guid tenantId, string externalMlsId, CancellationToken ct = default);
}
