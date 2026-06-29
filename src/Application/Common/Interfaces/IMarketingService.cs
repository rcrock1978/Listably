using Listably.Domain.Common;

namespace Listably.Application.Common.Interfaces;

public sealed record MarketingKitRequest
{
    public Guid ListingId { get; set; }
    public Guid DescriptionId { get; set; }
    public List<string> Platforms { get; set; } = [];
    public Guid? BrandTemplateId { get; set; }
}

public sealed record MarketingKitResponse
{
    public List<SocialPost> SocialPosts { get; set; } = [];
    public string EmailTemplate { get; set; } = string.Empty;
}

public sealed record SocialPost
{
    public string Platform { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
}

public interface IMarketingService
{
    Task<Result<MarketingKitResponse>> BuildKitAsync(MarketingKitRequest request, CancellationToken ct = default);
}
