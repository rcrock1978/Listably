using Listably.Domain.Common;

namespace Listably.Application.Common.Interfaces;

public sealed record BrandTemplateInfo(
    Guid Id, Guid? BrokerageId, string Name,
    string? PrimaryColor, string? SecondaryColor,
    string? LogoUrl, string? FontFamily, string? Tone, bool IsDefault);

public interface IBrandTemplateRepository
{
    Task<BrandTemplateInfo?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<BrandTemplateInfo?> GetDefaultByBrokerageAsync(Guid brokerageId, CancellationToken ct = default);
    Task<BrandTemplateInfo?> GetGlobalDefaultAsync(CancellationToken ct = default);
}
