using Listably.Application.Common.Interfaces;
using Listably.Domain.Common;
using Listably.Domain.Entities;
using MediatR;

namespace Listably.Application.Features.Cma.GenerateDraft;

public class GenerateCmaDraftHandler : IRequestHandler<GenerateCmaDraftCommand, Result<CmaDraftResult>>
{
    private readonly ICmaService _cmaService;
    private readonly IListingRepository _listingRepository;

    public GenerateCmaDraftHandler(ICmaService cmaService, IListingRepository listingRepository)
    {
        _cmaService = cmaService;
        _listingRepository = listingRepository;
    }

    public async Task<Result<CmaDraftResult>> Handle(
        GenerateCmaDraftCommand request, CancellationToken cancellationToken)
    {
        var listing = await _listingRepository.GetByIdAsync(request.ListingId, cancellationToken);
        if (listing is null)
            return Result.Failure<CmaDraftResult>("Listing not found");

        var aiResult = await _cmaService.GenerateAsync(
            new CmaRequest { ListingId = listing.Id, PropertyData = listing.PropertyData },
            cancellationToken);

        if (aiResult.IsFailure)
            return Result.Failure<CmaDraftResult>(aiResult.Error!);

        var draft = new CmaDraft
        {
            ListingId = listing.Id,
            ComparableProperties = System.Text.Json.JsonSerializer.Serialize(aiResult.Value!.ComparableProperties),
            SuggestedPriceRangeLow = aiResult.Value.SuggestedPriceRangeLow,
            SuggestedPriceRangeHigh = aiResult.Value.SuggestedPriceRangeHigh,
            MarketNotes = aiResult.Value.MarketNotes,
            GeneratedAt = DateTime.UtcNow
        };

        var properties = aiResult.Value.ComparableProperties
            .Select(c => new ComparablePropertyResult(c.Address, c.Price, c.Sqft, c.Distance)).ToList();

        return Result.Success(new CmaDraftResult(
            draft.Id, properties, draft.SuggestedPriceRangeLow,
            draft.SuggestedPriceRangeHigh, draft.MarketNotes, draft.GeneratedAt));
    }
}
