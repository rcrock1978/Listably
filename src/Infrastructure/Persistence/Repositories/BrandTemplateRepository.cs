using Listably.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Listably.Infrastructure.Persistence.Repositories;

public class BrandTemplateRepository : IBrandTemplateRepository
{
    private readonly AppDbContext _db;

    public BrandTemplateRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<BrandTemplateInfo?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var t = await _db.BrandTemplates.FirstOrDefaultAsync(x => x.Id == id, ct);
        return t is null ? null : Map(t);
    }

    public async Task<BrandTemplateInfo?> GetDefaultByBrokerageAsync(Guid brokerageId, CancellationToken ct = default)
    {
        var t = await _db.BrandTemplates
            .Where(x => x.BrokerageId == brokerageId && x.IsDefault)
            .FirstOrDefaultAsync(ct);
        return t is null ? null : Map(t);
    }

    public async Task<BrandTemplateInfo?> GetGlobalDefaultAsync(CancellationToken ct = default)
    {
        var t = await _db.BrandTemplates
            .Where(x => x.IsDefault)
            .FirstOrDefaultAsync(ct);
        return t is null ? null : Map(t);
    }

    private static BrandTemplateInfo Map(Domain.Entities.BrandTemplate t) => new(
        t.Id, t.BrokerageId, t.Name,
        t.PrimaryColor, t.SecondaryColor,
        t.LogoUrl, t.FontFamily, t.Tone, t.IsDefault);
}
