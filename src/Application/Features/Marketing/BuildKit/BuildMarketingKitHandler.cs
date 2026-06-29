using Listably.Application.Common.Interfaces;
using Listably.Domain.Common;
using Listably.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Listably.Application.Features.Marketing.BuildKit;

public class BuildMarketingKitHandler : IRequestHandler<BuildMarketingKitCommand, Result<MarketingKitResult>>
{
    private readonly IMarketingService _marketingService;
    private readonly IListingRepository _listingRepository;
    private readonly IBrandTemplateRepository _brandTemplateRepository;
    private readonly ILogger<BuildMarketingKitHandler> _logger;

    public BuildMarketingKitHandler(
        IMarketingService marketingService,
        IListingRepository listingRepository,
        IBrandTemplateRepository brandTemplateRepository,
        ILogger<BuildMarketingKitHandler> logger)
    {
        _marketingService = marketingService;
        _listingRepository = listingRepository;
        _brandTemplateRepository = brandTemplateRepository;
        _logger = logger;
    }

    public async Task<Result<MarketingKitResult>> Handle(
        BuildMarketingKitCommand request, CancellationToken cancellationToken)
    {
        _logger.LogDebug("[CRUD] [CREATE] Starting marketing kit for listing {ListingId}, platforms={Platforms}",
            request.ListingId, string.Join(",", request.Platforms));

        var listing = await _listingRepository.GetByIdAsync(request.ListingId, cancellationToken);
        if (listing is null)
        {
            _logger.LogWarning("Marketing kit failed: listing {ListingId} not found", request.ListingId);
            return Result.Failure<MarketingKitResult>("Listing not found");
        }

        // Brand template inheritance: request override → per-listing override → global default → null
        Guid? resolvedTemplateId = request.BrandTemplateId;
        if (resolvedTemplateId is null && listing.BrandTemplateId.HasValue)
        {
            _logger.LogTrace("Using per-listing brand template {TemplateId} for listing {ListingId}",
                listing.BrandTemplateId, listing.Id);
            resolvedTemplateId = listing.BrandTemplateId;
        }
        if (resolvedTemplateId is null)
        {
            var defaultTemplate = await _brandTemplateRepository.GetGlobalDefaultAsync(cancellationToken);
            if (defaultTemplate is not null)
            {
                _logger.LogTrace("Using global default brand template {TemplateId}", defaultTemplate.Id);
                resolvedTemplateId = defaultTemplate.Id;
            }
        }

        _logger.LogInformation("Building marketing kit for listing {ListingId} with template {TemplateId}, {Count} platforms",
            request.ListingId, resolvedTemplateId, request.Platforms.Count);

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
        {
            _logger.LogWarning("Marketing AI service failed for listing {ListingId}: {Error}", request.ListingId, aiResult.Error);
            return Result.Failure<MarketingKitResult>(aiResult.Error!);
        }

        var kit = new MarketingKit
        {
            ListingId = request.ListingId,
            DescriptionId = request.DescriptionId,
            SocialPosts = System.Text.Json.JsonSerializer.Serialize(aiResult.Value!.SocialPosts),
            EmailTemplate = aiResult.Value.EmailTemplate,
            BrandTemplateId = resolvedTemplateId,
            GeneratedAt = DateTime.UtcNow
        };

        _logger.LogInformation("[CRUD] [CREATE] Marketing kit {KitId} created for listing {ListingId}, {PostCount} posts",
            kit.Id, request.ListingId, aiResult.Value.SocialPosts.Count);

        var posts = aiResult.Value.SocialPosts
            .Select(s => new SocialPostResult(s.Platform, s.Content)).ToList();

        return Result.Success(new MarketingKitResult(
            kit.Id, posts, kit.EmailTemplate, kit.GeneratedAt));
    }
}
