using Listably.Domain.Common;
using MediatR;

namespace Listably.Application.Features.Marketing.BuildKit;

public record BuildMarketingKitCommand(
    Guid ListingId,
    Guid DescriptionId,
    List<string> Platforms,
    Guid? BrandTemplateId) : IRequest<Result<MarketingKitResult>>;

public record MarketingKitResult(
    Guid Id,
    List<SocialPostResult> SocialPosts,
    string EmailTemplate,
    DateTime GeneratedAt);

public record SocialPostResult(string Platform, string Content);
