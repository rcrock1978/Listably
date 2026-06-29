using Listably.Application.Common.Interfaces;
using Listably.Domain.Common;
using Listably.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Listably.Application.Features.Cma.GenerateDraft;

public class GenerateCmaDraftHandler : IRequestHandler<GenerateCmaDraftCommand, Result<CmaDraftResult>>
{
    private readonly ICmaService _cmaService;
    private readonly IListingRepository _listingRepository;
    private readonly ILogger<GenerateCmaDraftHandler> _logger;

    public GenerateCmaDraftHandler(ICmaService cmaService, IListingRepository listingRepository,
        ILogger<GenerateCmaDraftHandler> logger)
    {
        _cmaService = cmaService;
        _listingRepository = listingRepository;
        _logger = logger;
    }

    public async Task<Result<CmaDraftResult>> Handle(
        GenerateCmaDraftCommand request, CancellationToken cancellationToken)
    {
        _logger.LogDebug("[CRUD] [CREATE] Starting CMA draft for listing {ListingId}", request.ListingId);

        var listing = await _listingRepository.GetByIdAsync(request.ListingId, cancellationToken);
        if (listing is null)
        {
            _logger.LogWarning("CMA draft failed: listing {ListingId} not found", request.ListingId);
            return Result.Failure<CmaDraftResult>("Listing not found");
        }

        _logger.LogTrace("Calling CMA AI service for listing {ListingId}", listing.Id);
        var aiResult = await _cmaService.GenerateAsync(
            new CmaRequest { ListingId = listing.Id, PropertyData = listing.PropertyData },
            cancellationToken);

        if (aiResult.IsFailure)
        {
            _logger.LogWarning("CMA AI service failed for listing {ListingId}: {Error}", listing.Id, aiResult.Error);
            return Result.Failure<CmaDraftResult>(aiResult.Error!);
        }

        var draft = new CmaDraft
        {
            ListingId = listing.Id,
            ComparableProperties = System.Text.Json.JsonSerializer.Serialize(aiResult.Value!.ComparableProperties),
            SuggestedPriceRangeLow = aiResult.Value.SuggestedPriceRangeLow,
            SuggestedPriceRangeHigh = aiResult.Value.SuggestedPriceRangeHigh,
            MarketNotes = aiResult.Value.MarketNotes,
            GeneratedAt = DateTime.UtcNow
        };

        _logger.LogInformation("[CRUD] [CREATE] CMA draft {DraftId} created for listing {ListingId}, comparables={Count}, range=${Low}-${High}",
            draft.Id, listing.Id, aiResult.Value.ComparableProperties.Count,
            draft.SuggestedPriceRangeLow, draft.SuggestedPriceRangeHigh);

        var properties = aiResult.Value.ComparableProperties
            .Select(c => new ComparablePropertyResult(c.Address, c.Price, c.Sqft, c.Distance)).ToList();

        return Result.Success(new CmaDraftResult(
            draft.Id, properties, draft.SuggestedPriceRangeLow,
            draft.SuggestedPriceRangeHigh, draft.MarketNotes, draft.GeneratedAt));
    }
}
