using Listably.Application.Common.Interfaces;
using Listably.Domain.Common;
using Listably.Domain.Entities;
using MediatR;

namespace Listably.Application.Features.Marketing.BuildKit;

public class BuildMarketingKitHandler : IRequestHandler<BuildMarketingKitCommand, Result<MarketingKitResult>>
{
    private readonly IMarketingService _marketingService;
    private readonly IListingRepository _listingRepository;
    private readonly IBrandTemplateRepository _brandTemplateRepository;

    public BuildMarketingKitHandler(
        IMarketingService marketingService,
        IListingRepository listingRepository,
        IBrandTemplateRepository brandTemplateRepository)
    {
        _marketingService = marketingService;
        _listingRepository = listingRepository;
        _brandTemplateRepository = brandTemplateRepository;
    }

    public async Task<Result<MarketingKitResult>> Handle(
        BuildMarketingKitCommand request, CancellationToken cancellationToken)
    {
        var listing = await _listingRepository.GetByIdAsync(request.ListingId, cancellationToken);
        if (listing is null)
            return Result.Failure<MarketingKitResult>("Listing not found");

        // Brand template inheritance: request override → per-listing override → global default → null
        Guid? resolvedTemplateId = request.BrandTemplateId;
        if (resolvedTemplateId is null && listing.BrandTemplateId.HasValue)
        {
            resolvedTemplateId = listing.BrandTemplateId;
        }
        if (resolvedTemplateId is null)
        {
            var defaultTemplate = await _brandTemplateRepository.GetGlobalDefaultAsync(cancellationToken);
            resolvedTemplateId = defaultTemplate?.Id;
        }

        var aiResult = await _marketingService.BuildKitAsync(
            new MarketingKitRequest
            {
                ListingId = request.ListingId,
                DescriptionId = request.DescriptionId,
                Platforms = request.Platforms,
                BrandTemplateId = resolvedTemplateId
            },
            cancellationToken);

        if (aiResult.IsFailure)
            return Result.Failure<MarketingKitResult>(aiResult.Error!);

        var kit = new MarketingKit
        {
            ListingId = request.ListingId,
            DescriptionId = request.DescriptionId,
            SocialPosts = System.Text.Json.JsonSerializer.Serialize(aiResult.Value!.SocialPosts),
            EmailTemplate = aiResult.Value.EmailTemplate,
            BrandTemplateId = resolvedTemplateId,
            GeneratedAt = DateTime.UtcNow
        };

        var posts = aiResult.Value.SocialPosts
            .Select(s => new SocialPostResult(s.Platform, s.Content)).ToList();

        return Result.Success(new MarketingKitResult(
            kit.Id, posts, kit.EmailTemplate, kit.GeneratedAt));
    }
}
