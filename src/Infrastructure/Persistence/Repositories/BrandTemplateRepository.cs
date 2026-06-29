using Listably.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Listably.Infrastructure.Persistence.Repositories;

public class BrandTemplateRepository : IBrandTemplateRepository
{
    private readonly AppDbContext _db;
    private readonly ILogger<BrandTemplateRepository> _logger;

    public BrandTemplateRepository(AppDbContext db, ILogger<BrandTemplateRepository> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<BrandTemplateInfo?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        _logger.LogTrace("Querying brand template by ID {TemplateId}", id);
        var t = await _db.BrandTemplates.FirstOrDefaultAsync(x => x.Id == id, ct);
        _logger.LogDebug("Brand template lookup by ID {TemplateId}: {Found}", id, t is not null ? "found" : "not found");
        return t is null ? null : Map(t);
    }

    public async Task<BrandTemplateInfo?> GetDefaultByBrokerageAsync(Guid brokerageId, CancellationToken ct = default)
    {
        _logger.LogTrace("Querying default brand template for brokerage {BrokerageId}", brokerageId);
        var t = await _db.BrandTemplates
            .Where(x => x.BrokerageId == brokerageId && x.IsDefault)
            .FirstOrDefaultAsync(ct);
        _logger.LogDebug("Default brand template for brokerage {BrokerageId}: {Found}", brokerageId, t is not null ? "found" : "not found");
        return t is null ? null : Map(t);
    }

    public async Task<BrandTemplateInfo?> GetGlobalDefaultAsync(CancellationToken ct = default)
    {
        _logger.LogTrace("Querying global default brand template");
        var t = await _db.BrandTemplates
            .Where(x => x.IsDefault)
            .FirstOrDefaultAsync(ct);
        _logger.LogDebug("Global default brand template: {Found}", t is not null ? "found" : "not found");
        return t is null ? null : Map(t);
    }

    private static BrandTemplateInfo Map(Domain.Entities.BrandTemplate t) => new(
        t.Id, t.BrokerageId, t.Name,
        t.PrimaryColor, t.SecondaryColor,
        t.LogoUrl, t.FontFamily, t.Tone, t.IsDefault);
}
